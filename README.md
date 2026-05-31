# 🌆 NexaCity – Capital Territory Civic Portal

A modern, multi-platform municipal management ecosystem engineered explicitly for automated infrastructure monitoring, workforce dispatching, and citizen grievance resolution within the Islamabad Capital Territory. 

---

## 📌 Project Overview
**NexaCity** bridges the operational gap between public residents, field workers, and civic administrators. The system streamlines how municipal breakdowns—such as waste management issues, faulty street lighting grids, and utility main line failures—are reported and handled across the capital's sectors. 

By separating duties across a high-performance web application, administrative controls, and direct database pipelines, NexaCity transforms manual city reporting into a digitally optimized smart city framework.

---

## ⚙️ Core System Architecture & Roles

The platform enforces strict role-based access control (RBAC) to isolate data boundaries and optimize distinct municipal operations:

### 1. Citizen Portal (Blazor Web App)
* **Sector-Specific Tracking:** Highly localized overview zones tailored to the specific infrastructure needs of **E-Sectors**, **F-Sectors**, and **G-Sectors**.
* **Grievance Logging:** Citizens can seamlessly register detailed complaints, specify landmark references (e.g., near Faisal Mosque or Jinnah Avenue), and submit requests.
* **Live Status Dashboard:** Transparent tracking allows residents to view real-time updates on their active municipal ticket strings.

### 2. Administrative Control Panel (The Command Tier)
* **Workflow Monitoring:** Global analytical authority over all active municipal tasks across the capital.
* **Workforce Dispatching:** Direct administrative tools to assign incoming tickets instantly to specialized, on-ground field crews.
* **Auditing & Metrics:** Tools to evaluate workforce efficiency, track overall sector health, and manage system users safely.

### 3. Field Workforce Module
* **Task Management:** Real-time assignment dashboards for utility workers and field crews to view their active dispatch queue.
* **Status Updates:** On-ground workers can update maintenance logs, directly pushing progress reports back into the central system.

---

## 🛠️ Tech Stack & Infrastructure

| Layer / Component | Technology Used | Description |
| :--- | :--- | :--- |
| **Frontend Web UI** | Blazor Web App (C# / HTML / CSS) | Responsive, high-performance interactive SPA framework. |
| **Database Engine** | SQL Server (MS SQL) | Secure, centralized relational database managing accounts, sectors, and tickets. |
| **Data Access Layer** | ADO.NET | Direct, optimized data pipelines driving raw SQL commands for instant data propagation. |
| **Architecture Pattern** | Decoupled MVC Paradigm | Separation of concerns ensuring UI code remains distinct from core database operations. |

---

## 📐 Capital Sector Specifications

The system dynamically categorizes workflows based on real-world municipal profiles:

* **E-Sectors (Modern Urban Greenery):** Focused on waste disposal grids, green belt conservation initiatives, and municipal services centering around the Faisal Mosque parameters.
* **F-Sectors (Margalla Base / Commercial):** Focused on structural road networks, automated traffic signaling, and local market sanitation tracking across the Margalla foothills.
* **G-Sectors (Blue Area / Utility Hubs):** Tailored toward heavy commercial infrastructure, high-capacity water pipelines, and main line utility distribution boxes throughout the business district.

---

## 🚀 Setup & Installation

To run this project locally, follow these configuration steps:

### 1. Database Setup
1. Open **SQL Server Management Studio (SSMS)**.
2. Right-click the **Databases** folder and select **Restore Database...**
3. Choose **Device**, locate the provided backup file (`NexaCityDB.bak`), and execute the restore operation.

### 2. Connection String Configuration
Update your local connection string inside the `appsettings.json` file to match your SQL Server instance instance name:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME\\SQLEXPRESS;Database=NexaCityDB;Trusted_Connection=True;"
}
