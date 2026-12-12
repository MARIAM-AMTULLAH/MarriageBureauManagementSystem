namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// A membership plan. A null MonthlyRequestLimit means unlimited requests.
    /// </summary>
    public class Package
    {
        public int PackageID { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int? DurationMonths { get; set; }
        public int? MonthlyRequestLimit { get; set; }
        public string Features { get; set; }

        public string PriceText
        {
            get { return Price == 0 ? "Free" : "Rs. " + Price.ToString("N0"); }
        }

        public string DurationText
        {
            get { return DurationMonths.HasValue ? DurationMonths.Value + " months" : "No limit"; }
        }

        public string LimitText
        {
            get { return MonthlyRequestLimit.HasValue ? MonthlyRequestLimit.Value.ToString() : "Unlimited"; }
        }
    }
}
