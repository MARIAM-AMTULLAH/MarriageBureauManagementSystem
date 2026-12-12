using System.Data.SqlClient;

namespace MarriageBureauManagementSystem_OOP
{
    public class ContactRepository
    {
        public void Save(int clientId, string subject, string message)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, @"
                INSERT INTO dbo.ContactMessages (ClientID, Subject, Message)
                VALUES (@ClientID, @Subject, @Message)"))
            {
                cmd.Parameters.AddWithValue("@ClientID", clientId);
                cmd.Parameters.AddWithValue("@Subject", subject.Trim());
                cmd.Parameters.AddWithValue("@Message", message.Trim());
                cmd.ExecuteNonQuery();
            }
        }
    }
}
