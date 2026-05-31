using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using NexaCity.Shared;

namespace NexaCity.Web.Services
{
    public class ApiService
    {
        private readonly HttpClient _http;

        // CRITICAL FIX: Exposes the internal HttpClient instance publicly so pages can call raw Put/Post endpoints
        public HttpClient HttpClient => _http;

        // Tracks the logged-in session state globally across your Blazor pages
        public User? CurrentUser { get; set; }

        public ApiService(HttpClient http)
        {
            _http = http;
        }

        // Handles login and caches the session state locally
        public async Task<User?> LoginAsync(LoginRequest request)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/nexacity/login", request);
                if (response.IsSuccessStatusCode)
                {
                    CurrentUser = await response.Content.ReadFromJsonAsync<User>();
                    return CurrentUser;
                }
            }
            catch { }
            return null;
        }

        // Handles registration
        public async Task<bool> RegisterAsync(User user)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/nexacity/register", user);
                return response.IsSuccessStatusCode;
            }
            catch { }
            return false;
        }

        // Clears out the current user session state
        public void Logout()
        {
            CurrentUser = null;
        }

        // Retrieves all complaints for metrics engine and sector portals
        public async Task<List<Complaint>> GetAllComplaintsAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync<List<Complaint>>("api/nexacity/complaints") ?? new List<Complaint>();
            }
            catch
            {
                return new List<Complaint>();
            }
        }

        // Creates a new municipal ticket entry
        public async Task<bool> CreateComplaintAsync(Complaint complaint)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/nexacity/complaints", complaint);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        // Retrieves available staff workers
        public async Task<List<User>> GetAvailableStaffAsync()
        {
            try
            {
                return await _http.GetFromJsonAsync<List<User>>("api/nexacity/users/staff") ?? new List<User>();
            }
            catch
            {
                return new List<User>();
            }
        }

        // Assigns workers to an issue ticket code line
        public async Task<bool> AssignComplaintAsync(int complaintId, int workerId)
        {
            try
            {
                var response = await _http.PutAsJsonAsync($"api/NexaCity/complaints/{complaintId}/assign", workerId);
                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }
    }
}