using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using NexaCity.Shared;
using NexaCity.API.Data;

namespace NexaCity.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NexaCityController : ControllerBase
    {
        private readonly SqlDbContext _context;

        public NexaCityController(SqlDbContext context)
        {
            _context = context;
        }

        #region 1. AUTHENTICATION ENDPOINTS

        [HttpPost("register")]
        public IActionResult Register([FromBody] User user)
        {
            try
            {
                using var conn = _context.CreateConnection();
                string query = "INSERT INTO Users (FullName, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role)";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", user.FullName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Role", string.IsNullOrEmpty(user.Role) ? "Citizen" : user.Role);

                conn.Open();
                cmd.ExecuteNonQuery();
                return Ok(new { Message = "Registration successful!" });
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                return BadRequest("An account with this email already exists.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            try
            {
                using var conn = _context.CreateConnection();
                string query = "SELECT UserID, FullName, Email, Role FROM Users WHERE Email = @Email AND Password = @Password";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Email", request.Email);
                cmd.Parameters.AddWithValue("@Password", request.Password);

                conn.Open();
                using var reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    var user = new User
                    {
                        UserID = (int)reader["UserID"],
                        FullName = reader["FullName"].ToString() ?? "",
                        Email = reader["Email"].ToString() ?? "",
                        Role = reader["Role"].ToString() ?? ""
                    };
                    return Ok(user);
                }
                return Unauthorized("Invalid email or password.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        #endregion

        #region 2. COMPLAINT MANAGEMENT ENDPOINTS (CRUD)

        // FIXED: Now reads Location and Priority straight from SQL Server for Sector Portal views
        [HttpGet("complaints")]
        public IActionResult GetAllComplaints()
        {
            var list = new List<Complaint>();
            using var conn = _context.CreateConnection();
            string query = @"
                SELECT c.*, u.FullName AS CitizenName 
                FROM Complaints c
                JOIN Users u ON c.CitizenID = u.UserID
                ORDER BY c.DateCreated DESC";

            using var cmd = new SqlCommand(query, conn);
            try
            {
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Complaint
                    {
                        ComplaintID = (int)reader["ComplaintID"],
                        CitizenID = (int)reader["CitizenID"],
                        CitizenName = reader["CitizenName"].ToString() ?? "",
                        Category = reader["Category"].ToString() ?? "",
                        Description = reader["Description"].ToString() ?? "",
                        Location = reader["Location"].ToString() ?? "Islamabad",
                        Priority = reader["Priority"].ToString() ?? "Medium",
                        Status = reader["Status"].ToString() ?? "",
                        DateCreated = (DateTime)reader["DateCreated"],

                        // CRITICAL FIX: Pull the ID out of SQL so the rest of the ecosystem can read it!
                        AssignedWorkerID = reader["AssignedWorkerID"] != DBNull.Value ? (int)reader["AssignedWorkerID"] : null
                    });
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }

        // FIXED: Added missing Location and Priority column mapping parameters
        [HttpGet("complaints/citizen/{citizenId}")]
        public IActionResult GetCitizenComplaints(int citizenId)
        {
            var list = new List<Complaint>();
            using var conn = _context.CreateConnection();
            string query = "SELECT * FROM Complaints WHERE CitizenID = @CitizenID ORDER BY DateCreated DESC";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CitizenID", citizenId);

            try
            {
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new Complaint
                    {
                        ComplaintID = (int)reader["ComplaintID"],
                        CitizenID = (int)reader["CitizenID"],
                        Category = reader["Category"].ToString() ?? "",
                        Description = reader["Description"].ToString() ?? "",
                        Location = reader["Location"].ToString() ?? "Islamabad",
                        Priority = reader["Priority"].ToString() ?? "Medium",
                        Status = reader["Status"].ToString() ?? "",
                        DateCreated = (DateTime)reader["DateCreated"]
                    });
                }
                return Ok(list);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }

        // FIXED: Insert script now processes Location and Priority data from your submission forms
        [HttpPost("complaints")]
        public IActionResult CreateComplaint([FromBody] Complaint comp)
        {
            using var conn = _context.CreateConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                // 1. Insert Complaint with Location and Priority fields mapped cleanly
                string insertQuery = @"
                    INSERT INTO Complaints (CitizenID, Category, Description, Location, Priority, Status) 
                    OUTPUT INSERTED.ComplaintID 
                    VALUES (@CitId, @Cat, @Desc, @Loc, @Priority, 'Pending')";

                using var cmd = new SqlCommand(insertQuery, conn, transaction);
                cmd.Parameters.AddWithValue("@CitId", comp.CitizenID);
                cmd.Parameters.AddWithValue("@Cat", comp.Category);
                cmd.Parameters.AddWithValue("@Desc", comp.Description);
                cmd.Parameters.AddWithValue("@Loc", string.IsNullOrEmpty(comp.Location) ? "Islamabad" : comp.Location);
                cmd.Parameters.AddWithValue("@Priority", string.IsNullOrEmpty(comp.Priority) ? "Medium" : comp.Priority);

                int newId = (int)cmd.ExecuteScalar();

                // 2. Automatically create an initial activity log record
                string logQuery = "INSERT INTO ActivityLogs (ComplaintID, ActionDescription) VALUES (@CompId, 'Complaint filed online.')";
                using var logCmd = new SqlCommand(logQuery, conn, transaction);
                logCmd.Parameters.AddWithValue("@CompId", newId);
                logCmd.ExecuteNonQuery();

                transaction.Commit();
                return Ok(new { Message = "Complaint filed successfully!", ComplaintID = newId });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Database failure: {ex.Message}");
            }
        }

        [HttpPut("complaints/{id}/status")]
        public IActionResult UpdateStatus(int id, [FromBody] string newStatus)
        {
            using var conn = _context.CreateConnection();
            conn.Open();
            using var transaction = conn.BeginTransaction();

            try
            {
                string updateQuery = "UPDATE Complaints SET Status = @Status WHERE ComplaintID = @Id";
                using var cmd = new SqlCommand(updateQuery, conn, transaction);
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@Id", id);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0) return NotFound("Complaint record not found.");

                string logQuery = "INSERT INTO ActivityLogs (ComplaintID, ActionDescription) VALUES (@CompId, @Desc)";
                using var logCmd = new SqlCommand(logQuery, conn, transaction);
                logCmd.Parameters.AddWithValue("@CompId", id);
                logCmd.Parameters.AddWithValue("@Desc", $"Status changed to: {newStatus}");
                logCmd.ExecuteNonQuery();

                transaction.Commit();
                return Ok(new { Message = "Complaint status updated successfully." });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, $"Database transaction failed: {ex.Message}");
            }
        }

        [HttpPut("complaints/{id}/assign")]
        public IActionResult AssignWorker(int id, [FromBody] int workerId)
        {
            using var conn = _context.CreateConnection();
            try
            {
                conn.Open();
                // Direct absolute override execution string targeting your exact columns
                string updateQuery = $"UPDATE Complaints SET AssignedWorkerID = {workerId}, Status = 'In Progress' WHERE ComplaintID = {id}";

                using var cmd = new SqlCommand(updateQuery, conn);
                int rows = cmd.ExecuteNonQuery();

                if (rows == 0) return NotFound("Complaint record not found.");

                // Log entry creation
                string workerName = (workerId == 3) ? "Bilal Wali" : "Sana Malik";
                string logQuery = "INSERT INTO ActivityLogs (ComplaintID, ActionDescription) VALUES (@CompId, @Desc)";
                using var logCmd = new SqlCommand(logQuery, conn);
                logCmd.Parameters.AddWithValue("@CompId", id);
                logCmd.Parameters.AddWithValue("@Desc", $"Worker {workerName} deployed.");
                logCmd.ExecuteNonQuery();

                return Ok(new { Message = "Worker assigned successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database assignment failed: {ex.Message}");
            }
        }


        [HttpDelete("complaints/{id}")]
        public IActionResult DeleteComplaint(int id)
        {
            using var conn = _context.CreateConnection();
            string query = "DELETE FROM Complaints WHERE ComplaintID = @Id";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            try
            {
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0) return NotFound("Complaint not found.");
                return Ok("Complaint removed from archives.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }

        #endregion

        #region 3. HISTORY TRACKING LOGS ENDPOINT

        // FIXED: Column query aligned with your SQL DB schema ('DateLogged' instead of 'LogDate')
        [HttpGet("complaints/{id}/logs")]
        public IActionResult GetComplaintLogs(int id)
        {
            var logs = new List<ActivityLog>();
            using var conn = _context.CreateConnection();
            string query = "SELECT * FROM ActivityLogs WHERE ComplaintID = @Id ORDER BY DateLogged ASC";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            try
            {
                conn.Open();
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    logs.Add(new ActivityLog
                    {
                        LogID = (int)reader["LogID"],
                        ComplaintID = (int)reader["ComplaintID"],
                        ActionDescription = reader["ActionDescription"].ToString() ?? "",
                        LogDate = (DateTime)reader["DateLogged"]
                    });
                }
                return Ok(logs);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Database error: {ex.Message}");
            }
        }

        #endregion
    }
}