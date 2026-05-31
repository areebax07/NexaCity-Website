using System;

namespace NexaCity.Shared
{
    public class User
    {
        public int UserID { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "Citizen"; // 'Citizen', 'Admin', 'Staff'
    }

    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class Complaint
    {
        public int ComplaintID { get; set; }
        public int CitizenID { get; set; }
        public string CitizenName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;    // 'Traffic', 'Waste', 'Utility', 'General'
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = "Medium";       // 'Low', 'Medium', 'High', 'Critical'
        public string Location { get; set; } = string.Empty;    // Specific Area Address
        public int? AssignedWorkerID { get; set; }             // Nullable if unassigned
        public string AssignedWorkerName { get; set; } = "Unassigned"; // Helper for UI display
        public string Status { get; set; } = "Pending";        // 'Pending', 'In Progress', 'Resolved'
        public DateTime DateCreated { get; set; } = DateTime.Now;
    }

    public class ActivityLog
    {
        public int LogID { get; set; }
        public int ComplaintID { get; set; }
        public string ActionDescription { get; set; } = string.Empty;
        public DateTime LogDate { get; set; } = DateTime.Now;
    }

    // Helper payload class for advanced staff dispatching actions
    public class AssignmentUpdate
    {
        public string Status { get; set; } = string.Empty;
        public int? AssignedWorkerID { get; set; }
    }
}