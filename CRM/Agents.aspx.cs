using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRM
{
    public partial class Agents : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is admin
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("~/Dashboard.aspx");
            }

            if (!IsPostBack)
            {
                LoadAgents();
            }
        }

        private void LoadAgents()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT UserID, Username, FullName, Email, Phone, IsActive, CreatedDate 
                               FROM Users 
                               WHERE Role = 'Agent' 
                               ORDER BY CreatedDate DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvAgents.DataSource = dt;
                gvAgents.DataBind();
            }
        }

        protected void btnAddAgent_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AddAgent.aspx");
        }

        protected void gvAgents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditAgent")
            {
                int userID = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"~/AddAgent.aspx?id={userID}");
            }
            else if (e.CommandName == "ToggleStatus")
            {
                int userID = Convert.ToInt32(e.CommandArgument);
                ToggleAgentStatus(userID);
            }
        }

        protected void gvAgents_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            // Not implementing hard delete for users
            e.Cancel = true;
        }

        private void ToggleAgentStatus(int userID)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET IsActive = ~IsActive WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);

                conn.Open();
                cmd.ExecuteNonQuery();

                ShowMessage("Agent status updated successfully.", true);
            }

            LoadAgents();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            MessagePanel.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            MessagePanel.Visible = true;
        }
    }
}