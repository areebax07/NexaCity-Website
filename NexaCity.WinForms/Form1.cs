using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Windows.Forms;
using NexaCity.Shared;

namespace NexaCity.WinForms
{
    public partial class Form1 : Form
    {
        // Using your exact API port number discovered in launchSettings
        private readonly HttpClient _http = new() { BaseAddress = new Uri("https://localhost:7142/") };

        // Visual Studio controls built through code for zero designer drag-and-drop complexity
        private DataGridView dgvComplaints;
        private Button btnRefresh;
        private Button btnInProgress;
        private Button btnResolve;
        private Label lblTitle;

        public Form1()
        {
            InitializeComponent();
            SetupCustomLayout();
        }

        private void SetupCustomLayout()
        {
            this.Text = "NexaCity - Admin Desktop Console";
            this.Size = new System.Drawing.Size(850, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title
            lblTitle = new Label
            {
                Text = "Administrative Complaint Registry Control Panel",
                Font = new System.Drawing.Font("Segoe UI", 14, System.Drawing.FontStyle.Bold),
                Location = new System.Drawing.Point(20, 15),
                Size = new System.Drawing.Size(500, 30)
            };

            // Grid View to show data rows
            dgvComplaints = new DataGridView
            {
                Location = new System.Drawing.Point(20, 60),
                Size = new System.Drawing.Size(790, 320),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = System.Drawing.Color.White,
                BorderStyle = BorderStyle.Fixed3D
            };

            // Buttons
            btnRefresh = new Button
            {
                Text = "Fetch Records",
                Location = new System.Drawing.Point(20, 400),
                Size = new System.Drawing.Size(130, 35),
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            };
            btnRefresh.Click += async (s, e) => await LoadComplaintsFromApi();

            btnInProgress = new Button
            {
                Text = "Mark In Progress",
                Location = new System.Drawing.Point(530, 400),
                Size = new System.Drawing.Size(130, 35),
                BackColor = System.Drawing.Color.LightCyan
            };
            btnInProgress.Click += async (s, e) => await UpdateComplaintStatus("In Progress");

            btnResolve = new Button
            {
                Text = "Mark Resolved",
                Location = new System.Drawing.Point(680, 400),
                Size = new System.Drawing.Size(130, 35),
                BackColor = System.Drawing.Color.LightGreen,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            };
            btnResolve.Click += async (s, e) => await UpdateComplaintStatus("Resolved");

            // Add controls to the Window form workspace container
            this.Controls.AddRange(new Control[] { lblTitle, dgvComplaints, btnRefresh, btnInProgress, btnResolve });
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadComplaintsFromApi();
        }

        private async System.Threading.Tasks.Task LoadComplaintsFromApi()
        {
            try
            {
                btnRefresh.Enabled = false;
                var list = await _http.GetFromJsonAsync<List<Complaint>>("api/NexaCity/complaints");

                dgvComplaints.DataSource = null;
                if (list != null)
                {
                    dgvComplaints.DataSource = list;
                    // Hide unneeded tracking IDs to make the table look clean for evaluation
                    if (dgvComplaints.Columns["CitizenID"] != null) dgvComplaints.Columns["CitizenID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not establish connection to the backend API:\n{ex.Message}", "Network Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                btnRefresh.Enabled = true;
            }
        }

        private async System.Threading.Tasks.Task UpdateComplaintStatus(string targetStatus)
        {
            if (dgvComplaints.CurrentRow == null)
            {
                MessageBox.Show("Please highlight a complaint row from the table first.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedComplaint = (Complaint)dgvComplaints.CurrentRow.DataBoundItem;

            try
            {
                var response = await _http.PutAsJsonAsync($"api/NexaCity/complaints/{selectedComplaint.ComplaintID}/status", targetStatus);
                if (response.IsSuccessStatusCode)
                {
                    await LoadComplaintsFromApi();
                }
                else
                {
                    MessageBox.Show("API rejected status transmission.", "Operation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Communication error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}