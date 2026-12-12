using System.Collections.Generic;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// Education levels offered in the profile and search screens.
    /// </summary>
    internal class Education
    {
        public int id;
        public string name;

        public Education()
        {
        }

        public Education(int id, string name)
        {
            this.id = id;
            this.name = name;
        }

        public static List<Education> All()
        {
            return new List<Education>
            {
                new Education(1, "Matric"),
                new Education(2, "Intermediate"),
                new Education(3, "Bachelors"),
                new Education(4, "Masters"),
                new Education(5, "MPhil / PhD"),
                new Education(6, "Other")
            };
        }

        public static string[] Names()
        {
            List<Education> all = All();
            string[] names = new string[all.Count];
            for (int i = 0; i < all.Count; i++) names[i] = all[i].name;
            return names;
        }

        public override string ToString()
        {
            return name;
        }
    }

    /// <summary>Fixed lists shared by several screens.</summary>
    internal static class Lookups
    {
        public static readonly string[] Cities =
        {
            "Karachi", "Lahore", "Islamabad", "Rawalpindi", "Faisalabad", "Multan",
            "Hyderabad", "Peshawar", "Quetta", "Sialkot", "Other"
        };

        public static readonly string[] MaritalStatuses = { "Never Married", "Divorced", "Widowed" };

        public static readonly string[] Genders = { "Male", "Female" };
    }
}
