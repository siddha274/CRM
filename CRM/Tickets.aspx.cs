using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRM
{
    public partial class Tickets : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadTickets();
            }
        }

        private void LoadTickets()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT t.*, 
                               c.FirstName + ' ' + c.LastName as CustomerName,
                               u.FullName as AssignedTo,
                               cu.FullName as CreatedByName
                               FROM Tickets t
                               INNER JOIN Customers c ON t.CustomerID = c.CustomerID
                               LEFT JOIN Users u ON t.AssignedToUserID = u.UserID
                               LEFT JOIN Users cu ON t.CreatedBy = cu.UserID
                               WHERE 1=1";

                // Apply role-based filtering
                if (Session["Role"].ToString() == "Agent")
                {
                    query += " AND t.AssignedToUserID = @UserID";
                }

                // Apply status filter
                if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                {
                    query += " AND t.Status = @Status";
                }

                // Apply priority filter
                if (!string.IsNullOrEmpty(ddlPriorityFilter.SelectedValue))
                {
                    query += " AND t.Priority = @Priority";
                }

                query += " ORDER BY t.CreatedDate DESC";

                SqlCommand cmd = new SqlCommand(query, conn);

                if (Session["Role"].ToString() == "Agent")
                {
                    cmd.Parameters.AddWithValue("@UserID", Session["UserID"]);
                }

                if (!string.IsNullOrEmpty(ddlStatusFilter.SelectedValue))
                {
                    cmd.Parameters.AddWithValue("@Status", ddlStatusFilter.SelectedValue);
                }

                if (!string.IsNullOrEmpty(ddlPriorityFilter.SelectedValue))
                {
                    cmd.Parameters.AddWithValue("@Priority", ddlPriorityFilter.SelectedValue);
                }

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvTickets.DataSource = dt;
                gvTickets.DataBind();
            }
        }

        protected void btnAddTicket_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AddTicket.aspx");
        }

        protected void gvTickets_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int ticketID = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "ViewTicket")
            {
                Response.Redirect($"~/ViewTicket.aspx?id={ticketID}");
            }
            else if (e.CommandName == "EditTicket")
            {
                Response.Redirect($"~/EditTicket.aspx?id={ticketID}");
            }
        }

        protected void ddlStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected void ddlPriorityFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadTickets();
        }

        protected string GetStatusColor(string status)
        {
            switch (status)
            {
                case "Open": return "primary";
                case "In Progress": return "warning";
                case "Resolved": return "success";
                case "Closed": return "secondary";
                default: return "light";
            }
        }

        protected string GetPriorityColor(string priority)
        {
            switch (priority)
            {
                case "Low": return "info";
                case "Medium": return "primary";
                case "High": return "warning";
                case "Urgent": return "danger";
                default: return "light";
            }
        }
    }
}