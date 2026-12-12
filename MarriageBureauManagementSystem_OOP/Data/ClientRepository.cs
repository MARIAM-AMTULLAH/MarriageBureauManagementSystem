using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Database operations for members: register, login, profile and search.
    /// </summary>
    public class ClientRepository
    {
        private const string SelectClient = @"
            SELECT c.ClientID, c.FullName, c.Username, c.PasswordHash, c.Gender, c.DateOfBirth,
                   c.City, c.Phone, c.Email, c.Education, c.Profession, c.MaritalStatus, c.About,
                   c.PackageID, p.PackageName, c.IsActive
            FROM dbo.Clients c
            INNER JOIN dbo.Packages p ON p.PackageID = c.PackageID";

        public bool UsernameExists(string username)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, "SELECT COUNT(*) FROM dbo.Clients WHERE Username = @Username"))
            {
                cmd.Parameters.AddWithValue("@Username", username.Trim());
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Creates the account and returns the new ClientID.</summary>
        public int Register(Client client, string password)
        {
            const string sql = @"
                INSERT INTO dbo.Clients (FullName, Username, PasswordHash, Gender, DateOfBirth, City, Phone, Email)
                OUTPUT INSERTED.ClientID
                VALUES (@FullName, @Username, @PasswordHash, @Gender, @DateOfBirth, @City, @Phone, @Email)";

            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, sql))
            {
                cmd.Parameters.AddWithValue("@FullName", client.FullName);
                cmd.Parameters.AddWithValue("@Username", client.Username.Trim());
                cmd.Parameters.AddWithValue("@PasswordHash", PasswordHasher.Hash(password));
                cmd.Parameters.AddWithValue("@Gender", client.Gender);
                cmd.Parameters.AddWithValue("@DateOfBirth", client.DateOfBirth.Date);
                cmd.Parameters.AddWithValue("@City", client.City.Trim());
                cmd.Parameters.AddWithValue("@Phone", client.Phone.Trim());
                cmd.Parameters.AddWithValue("@Email", Db.NullIfEmpty(client.Email));
                return (int)cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// Returns the member if the username and password are correct and the
        /// account is active; otherwise null.
        /// </summary>
        public Client Login(string username, string password)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, SelectClient + " WHERE c.Username = @Username"))
            {
                cmd.Parameters.AddWithValue("@Username", (username ?? "").Trim());
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    if (!(bool)reader["IsActive"]) return null;
                    if (!PasswordHasher.Verify(password, Db.ReadString(reader, "PasswordHash"))) return null;
                    return Map(reader);
                }
            }
        }

        public Client GetById(int clientId)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, SelectClient + " WHERE c.ClientID = @ClientID"))
            {
                cmd.Parameters.AddWithValue("@ClientID", clientId);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    return reader.Read() ? Map(reader) : null;
                }
            }
        }

        public void UpdateProfile(Client client)
        {
            const string sql = @"
                UPDATE dbo.Clients
                SET City = @City, Phone = @Phone, Email = @Email, Education = @Education,
                    Profession = @Profession, MaritalStatus = @MaritalStatus, About = @About
                WHERE ClientID = @ClientID";

            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, sql))
            {
                cmd.Parameters.AddWithValue("@City", client.City.Trim());
                cmd.Parameters.AddWithValue("@Phone", client.Phone.Trim());
                cmd.Parameters.AddWithValue("@Email", Db.NullIfEmpty(client.Email));
                cmd.Parameters.AddWithValue("@Education", Db.NullIfEmpty(client.Education));
                cmd.Parameters.AddWithValue("@Profession", Db.NullIfEmpty(client.Profession));
                cmd.Parameters.AddWithValue("@MaritalStatus", client.MaritalStatus);
                cmd.Parameters.AddWithValue("@About", Db.NullIfEmpty(client.About));
                cmd.Parameters.AddWithValue("@ClientID", client.ClientID);
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Finds active members matching the filters (null/empty = any).
        /// The current member is never included. Phone numbers are not
        /// shown in search results; they are only shared after a request is accepted.
        /// </summary>
        public List<Client> Search(int currentClientId, string gender, int minAge, int maxAge,
            string city, string education)
        {
            // Convert the age range into a date-of-birth range
            DateTime today = DateTime.Today;
            DateTime latestBirthDate = today.AddYears(-minAge);
            DateTime earliestBirthDate = today.AddYears(-(maxAge + 1)).AddDays(1);

            string sql = SelectClient + @"
                WHERE c.ClientID <> @Me
                  AND c.IsActive = 1
                  AND c.DateOfBirth BETWEEN @Earliest AND @Latest";

            if (!string.IsNullOrEmpty(gender)) sql += " AND c.Gender = @Gender";
            if (!string.IsNullOrEmpty(city)) sql += " AND c.City = @City";
            if (!string.IsNullOrEmpty(education)) sql += " AND c.Education = @Education";
            sql += " ORDER BY c.CreatedAt DESC";

            List<Client> results = new List<Client>();
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, sql))
            {
                cmd.Parameters.AddWithValue("@Me", currentClientId);
                cmd.Parameters.AddWithValue("@Earliest", earliestBirthDate);
                cmd.Parameters.AddWithValue("@Latest", latestBirthDate);
                if (!string.IsNullOrEmpty(gender)) cmd.Parameters.AddWithValue("@Gender", gender);
                if (!string.IsNullOrEmpty(city)) cmd.Parameters.AddWithValue("@City", city);
                if (!string.IsNullOrEmpty(education)) cmd.Parameters.AddWithValue("@Education", education);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Client c = Map(reader);
                        c.Phone = null;   // privacy: hidden in search
                        c.Email = null;
                        results.Add(c);
                    }
                }
            }
            return results;
        }

        private static Client Map(SqlDataReader r)
        {
            return new Client
            {
                ClientID = (int)r["ClientID"],
                FullName = Db.ReadString(r, "FullName"),
                Username = Db.ReadString(r, "Username"),
                Gender = Db.ReadString(r, "Gender"),
                DateOfBirth = (DateTime)r["DateOfBirth"],
                City = Db.ReadString(r, "City"),
                Phone = Db.ReadString(r, "Phone"),
                Email = Db.ReadString(r, "Email"),
                Education = Db.ReadString(r, "Education"),
                Profession = Db.ReadString(r, "Profession"),
                MaritalStatus = Db.ReadString(r, "MaritalStatus"),
                About = Db.ReadString(r, "About"),
                PackageID = (int)r["PackageID"],
                PackageName = Db.ReadString(r, "PackageName")
            };
        }
    }
}
