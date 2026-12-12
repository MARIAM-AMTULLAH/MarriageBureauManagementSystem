using System;

namespace MarriageBureauManagementSystem_OOP
{
    /// <summary>
    /// A request sent from one member to another, seen from the current
    /// member's side: "Other..." fields describe the other person.
    /// </summary>
    public class MatchRequest
    {
        public int RequestID { get; set; }
        public int OtherClientID { get; set; }
        public string OtherName { get; set; }
        public string OtherCity { get; set; }
        public DateTime OtherDateOfBirth { get; set; }
        public string OtherPhone { get; set; }      // only filled after the request is accepted
        public string Message { get; set; }
        public string Status { get; set; }
        public DateTime SentAt { get; set; }

        public int OtherAge
        {
            get { return Person.CalculateAge(OtherDateOfBirth, DateTime.Today); }
        }

        public bool IsPending
        {
            get { return Status == RequestStatus.Pending; }
        }
    }

    public static class RequestStatus
    {
        public const string Pending = "Pending";
        public const string Accepted = "Accepted";
        public const string Rejected = "Rejected";
    }
}
