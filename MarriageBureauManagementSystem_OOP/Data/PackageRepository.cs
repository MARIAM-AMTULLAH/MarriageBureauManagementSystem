using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace MarriageBureauManagementSystem_OOP
{
    public class PackageRepository
    {
        public List<Package> GetAll()
        {
            List<Package> list = new List<Package>();
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, @"
                SELECT PackageID, PackageName, Price, DurationMonths, MonthlyRequestLimit, Features
                FROM dbo.Packages ORDER BY Price"))
            using (SqlDataReader r = cmd.ExecuteReader())
            {
                while (r.Read())
                {
                    list.Add(new Package
                    {
                        PackageID = (int)r["PackageID"],
                        Name = Db.ReadString(r, "PackageName"),
                        Price = (decimal)r["Price"],
                        DurationMonths = Db.ReadNullableInt(r, "DurationMonths"),
                        MonthlyRequestLimit = Db.ReadNullableInt(r, "MonthlyRequestLimit"),
                        Features = Db.ReadString(r, "Features")
                    });
                }
            }
            return list;
        }

        /// <summary>
        /// Switches the member to another package (payment is handled at the
        /// bureau office, so it is not part of this app).
        /// </summary>
        public void Subscribe(int clientId, int packageId)
        {
            using (SqlConnection con = Db.Open())
            using (SqlCommand cmd = Db.Command(con, @"
                UPDATE dbo.Clients SET PackageID = @PackageID, PackageStartDate = @Today
                WHERE ClientID = @ClientID"))
            {
                cmd.Parameters.AddWithValue("@PackageID", packageId);
                cmd.Parameters.AddWithValue("@Today", DateTime.Today);
                cmd.Parameters.AddWithValue("@ClientID", clientId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
