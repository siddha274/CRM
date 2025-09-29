using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRM
{
    public partial class EditTicket : Page
    {
        private int TicketID
        {
            get { return ViewState["TicketID"] != null ? (int)ViewState["TicketID"] : 0; }
            set { ViewState["TicketID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    TicketID = Convert.ToInt32(Request.QueryString["id"]);
                    LoadAgents();
                    LoadTicket();
                }
                else
                {
                    Response.Redirect("~/Tickets.aspx");
                }
            }
        }

        private void LoadAgents()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID, FullName FROM Users WHERE Role = 'Agent' AND IsActive = 1 ORDER BY FullName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlAssignTo.DataSource = dt;
                ddlAssignTo.DataTextField = "FullName";
                ddlAssignTo.DataValueField = "UserID";
                ddlAssignTo.DataBind();

                ddlAssignTo.Items.Insert(0, new ListItem("Unassigned", ""));
            }
        }

        private void LoadTicket()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT t.*, 
                               c.FirstName + ' ' + c.LastName as CustomerName,
                               u.FullName as CreatedByName
                               FROM Tickets t
                               INNER JOIN Customers c ON t.CustomerID = c.CustomerID
                               LEFT JOIN Users u ON t.CreatedBy = u.UserID
                               WHERE t.TicketID = @TicketID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@TicketID", TicketID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblTicketID.Text = reader["TicketID"].ToString();
                    txtTitle.Text = reader["Title"].ToString();
                    txtDescription.Text = reader["Description"].ToString();
                    ddlStatus.SelectedValue = reader["Status"].ToString();
                    ddlPriority.SelectedValue = reader["Priority"].ToString();

                    if (reader["AssignedToUserID"] != DBNull.Value)
                    {
                        ddlAssignTo.SelectedValue = reader["AssignedToUserID"].ToString();
                    }

                    txtCustomer.Text = reader["CustomerName"].ToString();
                    txtCreatedBy.Text = reader["CreatedByName"].ToString();
                    txtCreatedDate.Text = Convert.ToDateTime(reader["CreatedDate"]).ToString("MM/dd/yyyy HH:mm");
                }
                else
                {
                    Response.Redirect("~/Tickets.aspx");
                }
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Tickets SET 
                               Status = @Status, 
                               Priority = @Priority, 
                               AssignedToUserID = @AssignedToUserID, 
                               UpdatedDate = GETDATE(),
                               ResolvedDate = CASE WHEN @Status = 'Resolved' THEN GETDATE() ELSE ResolvedDate END
                               WHERE TicketID = @TicketID";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                cmd.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue);
                cmd.Parameters.AddWithValue("@AssignedToUserID", string.IsNullOrEmpty(ddlAssignTo.SelectedValue) ? DBNull.Value : (object)ddlAssignTo.SelectedValue);
                cmd.Parameters.AddWithValue("@TicketID", TicketID);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Response.Redirect("~/Tickets.aspx");
                }
                catch (Exception ex)
                {
                    ShowError("An error occurred: " + ex.Message);
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Tickets.aspx");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            ErrorPanel.Visible = true;
        }
    }
}