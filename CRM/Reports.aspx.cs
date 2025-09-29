using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Text;

namespace CRM
{
    public partial class Reports : Page
    {
        public string StatusLabels { get; set; }
        public string StatusData { get; set; }
        public string PriorityLabels { get; set; }
        public string PriorityData { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadStatistics();
                LoadChartData();
                LoadAgentPerformance();
            }
        }

        private void LoadStatistics()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Total Tickets
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Tickets", conn);
                lblTotalTickets.Text = cmd.ExecuteScalar().ToString();

                // Open Tickets
                cmd = new SqlCommand("SELECT COUNT(*) FROM Tickets WHERE Status = 'Open'", conn);
                lblOpenTickets.Text = cmd.ExecuteScalar().ToString();

                // Resolved Tickets
                cmd = new SqlCommand("SELECT COUNT(*) FROM Tickets WHERE Status = 'Resolved'", conn);
                lblResolvedTickets.Text = cmd.ExecuteScalar().ToString();

                // Total Customers
                cmd = new SqlCommand("SELECT COUNT(*) FROM Customers", conn);
                lblTotalCustomers.Text = cmd.ExecuteScalar().ToString();
            }
        }

        private void LoadChartData()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Status Chart Data
                string query = "SELECT Status, COUNT(*) as Count FROM Tickets GROUP BY Status";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dtStatus = new DataTable();
                adapter.Fill(dtStatus);

                StringBuilder labels = new StringBuilder("[");
                StringBuilder data = new StringBuilder("[");

                foreach (DataRow row in dtStatus.Rows)
                {
                    labels.Append($"'{row["Status"]}',");
                    data.Append($"{row["Count"]},");
                }

                StatusLabels = labels.ToString().TrimEnd(',') + "]";
                StatusData = data.ToString().TrimEnd(',') + "]";

                // Priority Chart Data
                query = "SELECT Priority, COUNT(*) as Count FROM Tickets GROUP BY Priority ORDER BY CASE Priority WHEN 'Low' THEN 1 WHEN 'Medium' THEN 2 WHEN 'High' THEN 3 WHEN 'Urgent' THEN 4 END";
                adapter = new SqlDataAdapter(query, conn);
                DataTable dtPriority = new DataTable();
                adapter.Fill(dtPriority);

                labels = new StringBuilder("[");
                data = new StringBuilder("[");

                foreach (DataRow row in dtPriority.Rows)
                {
                    labels.Append($"'{row["Priority"]}',");
                    data.Append($"{row["Count"]},");
                }

                PriorityLabels = labels.ToString().TrimEnd(',') + "]";
                PriorityData = data.ToString().TrimEnd(',') + "]";
            }
        }

        private void LoadAgentPerformance()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT 
                        u.FullName as AgentName,
                        COUNT(t.TicketID) as TotalAssigned,
                        SUM(CASE WHEN t.Status = 'Open' THEN 1 ELSE 0 END) as OpenTickets,
                        SUM(CASE WHEN t.Status = 'In Progress' THEN 1 ELSE 0 END) as InProgressTickets,
                        SUM(CASE WHEN t.Status = 'Resolved' THEN 1 ELSE 0 END) as ResolvedTickets,
                        SUM(CASE WHEN t.Status = 'Closed' THEN 1 ELSE 0 END) as ClosedTickets,
                        AVG(CASE 
                            WHEN t.ResolvedDate IS NOT NULL 
                            THEN DATEDIFF(day, t.CreatedDate, t.ResolvedDate) 
                            ELSE NULL 
                        END) as AvgResolutionTime
                    FROM Users u
                    LEFT JOIN Tickets t ON u.UserID = t.AssignedToUserID
                    WHERE u.Role = 'Agent'
                    GROUP BY u.UserID, u.FullName
                    ORDER BY TotalAssigned DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvAgentPerformance.DataSource = dt;
                gvAgentPerformance.DataBind();
            }
        }
    }
}