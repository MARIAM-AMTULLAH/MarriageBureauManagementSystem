using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Sending, listing and answering match requests, including the
    /// monthly request limit that depends on the member's package.
    /// </summary>
    public class RequestRepository
    {
        /// <summary>
        /// Sends a request. Returns null on success, or a message explaining
        /// why the request was not sent.
        /// </summary>
        public string Send(int senderId, int receiverId, string message)
        {
            if (senderId == receiverId) return "You cannot send a request to yourself.";
            if (message != null && message.Trim().Length > 300) return "Message cannot be longer than 300 characters.";

            using (SqlConnection con = Db.Open())
            {
                // 1. Already connected in either direction?
                using (SqlCommand cmd = Db.Command(con, @"
                    SELECT COUNT(*) FROM dbo.MatchRequests
                    WHERE (SenderID = @A AND ReceiverID = @B) OR (SenderID = @B AND ReceiverID = @A)"))
                {
                    cmd.Parameters.AddWithValue("@A", senderId);
                    cmd.Parameters.AddWithValue("@B", receiverId);
                    if ((int)cmd.ExecuteScalar() > 0)
                        return "A request between you and this member already exists. Check 'My Requests'.";
                }

                // 2. Monthly limit from the package
                int? limit = MonthlyLimit(con, senderId);
                if (limit.HasValue && SentThisMonth(con, senderId) >= limit.Value)
                    return "You have used all " + limit.Value + " requests for this month. Upgrade your package to send more.";

                // 3. Save
                using (SqlCommand cmd = Db.Command(con, @"
                    INSERT INTO dbo.MatchRequests (SenderID, ReceiverID, Message)
                    VALUES (@Sender, @Receiver, @Message)"))
                {
                    cmd.Parameters.AddWithValue("@Sender", senderId);
                    cmd.Parameters.AddWithValue("@Receiver", receiverId);
                    cmd.Parameters.AddWithValue("@Message", Db.NullIfEmpty(message));
                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        // 2627/2601 = unique constraint (two clicks at the same time)
                        if (ex.Number == 2627 || ex.Number == 2601) return "This request was already sent.";
                        throw;
                    }
                }
            }
            return null;
        }

        /// <summary>Requests left this month, or null if unlimited.</summary>
        public int? RemainingThisMonth(int clientId)
        {
            using (SqlConnection con = Db.Open())
            {
                int? limit = MonthlyLimit(con, clientId);
                if (!limit.HasValue) return null;
                return Math.Max(0, limit.Value - SentThisMonth(con, clientId));
            }
        }

        public int PendingReceivedCount(int clientId)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con,
                "SELECT COUNT(*) FROM dbo.MatchRequests WHERE ReceiverID = @Me AND Status = 'Pending'"))
            {
                cmd.Parameters.AddWithValue("@Me", clientId);
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>Requests other members sent to me.</summary>
        public List<MatchRequest> Received(int clientId)
        {
            return Load(clientId, "r.ReceiverID = @Me", "r.SenderID");
        }

        /// <summary>Requests I sent to other members.</summary>
        public List<MatchRequest> Sent(int clientId)
        {
            return Load(clientId, "r.SenderID = @Me", "r.ReceiverID");
        }

        /// <summary>
        /// Accepts or rejects a pending request. Only the receiver can answer,
        /// and only once. Returns false if nothing was updated.
        /// </summary>
        public bool Respond(int requestId, int receiverId, bool accept)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, @"
                UPDATE dbo.MatchRequests
                SET Status = @Status, RespondedAt = SYSDATETIME()
                WHERE RequestID = @RequestID AND ReceiverID = @Me AND Status = 'Pending'"))
            {
                cmd.Parameters.AddWithValue("@Status", accept ? RequestStatus.Accepted : RequestStatus.Rejected);
                cmd.Parameters.AddWithValue("@RequestID", requestId);
                cmd.Parameters.AddWithValue("@Me", receiverId);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        // The phone number of the other member is only returned for accepted requests.
        private List<MatchRequest> Load(int clientId, string whereMine, string otherColumn)
        {
            string sql = @"
                SELECT r.RequestID, r.Message, r.Status, r.SentAt,
                       o.ClientID AS OtherID, o.FullName, o.City, o.DateOfBirth,
                       CASE WHEN r.Status = 'Accepted' THEN o.Phone ELSE NULL END AS Phone
                FROM dbo.MatchRequests r
                INNER JOIN dbo.Clients o ON o.ClientID = " + otherColumn + @"
                WHERE " + whereMine + @"
                ORDER BY r.SentAt DESC";

            List<MatchRequest> list = new List<MatchRequest>();
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, sql))
            {
                cmd.Parameters.AddWithValue("@Me", clientId);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new MatchRequest
                        {
                            RequestID = (int)r["RequestID"],
                            OtherClientID = (int)r["OtherID"],
                            OtherName = Db.ReadString(r, "FullName"),
                            OtherCity = Db.ReadString(r, "City"),
                            OtherDateOfBirth = (DateTime)r["DateOfBirth"],
                            OtherPhone = Db.ReadString(r, "Phone"),
                            Message = Db.ReadString(r, "Message"),
                            Status = Db.ReadString(r, "Status"),
                            SentAt = (DateTime)r["SentAt"]
                        });
                    }
                }
            }
            return list;
        }

        private static int? MonthlyLimit(SqlConnection con, int clientId)
        {
            using (SqlCommand cmd = Db.Command(con, @"
                SELECT p.MonthlyRequestLimit
                FROM dbo.Clients c INNER JOIN dbo.Packages p ON p.PackageID = c.PackageID
                WHERE c.ClientID = @Me"))
            {
                cmd.Parameters.AddWithValue("@Me", clientId);
                object value = cmd.ExecuteScalar();
                return value == null || value == DBNull.Value ? (int?)null : Convert.ToInt32(value);
            }
        }

        private static int SentThisMonth(SqlConnection con, int clientId)
        {
            DateTime monthStart = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            using (SqlCommand cmd = Db.Command(con,
                "SELECT COUNT(*) FROM dbo.MatchRequests WHERE SenderID = @Me AND SentAt >= @MonthStart"))
            {
                cmd.Parameters.AddWithValue("@Me", clientId);
                cmd.Parameters.AddWithValue("@MonthStart", monthStart);
                return (int)cmd.ExecuteScalar();
            }
        }
    }
}
