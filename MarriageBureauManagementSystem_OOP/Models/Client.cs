namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// A registered member of the bureau (inherits from Person).
    /// </summary>
    public class Client : Person
    {
        public int ClientID { get; set; }
        public string Username { get; set; }
        public string City { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Education { get; set; }
        public string Profession { get; set; }
        public string MaritalStatus { get; set; }
        public string About { get; set; }
        public int PackageID { get; set; }
        public string PackageName { get; set; }

        public override string Summary()
        {
            return base.Summary() + " (" + City + ")";
        }
    }
}
