using System;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Base class for any person in the system (abstraction + encapsulation).
    /// </summary>
    public abstract class Person
    {
        private string fullName = "";

        public string FullName
        {
            get { return fullName; }
            set { fullName = (value ?? "").Trim(); }
        }

        public string Gender { get; set; }
        public DateTime DateOfBirth { get; set; }

        /// <summary>Age in completed years (calculated, never stored).</summary>
        public int Age
        {
            get { return CalculateAge(DateOfBirth, DateTime.Today); }
        }

        public static int CalculateAge(DateTime dateOfBirth, DateTime today)
        {
            int age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        /// <summary>Short text used in lists. Subclasses can add more detail.</summary>
        public virtual string Summary()
        {
            return FullName + ", " + Age;
        }
    }
}
