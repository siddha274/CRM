using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRM
{
    public partial class AddTicket : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCustomers();
                LoadAgents();
            }
        }

        private void LoadCustomers()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT CustomerID, FirstName + ' ' + LastName + ' (' + Email + ')' as CustomerName FROM Customers ORDER BY FirstName";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                ddlCustomer.DataSource = dt;
                ddlCustomer.DataTextField = "CustomerName";
                ddlCustomer.DataValueField = "CustomerID";
                ddlCustomer.DataBind();

                ddlCustomer.Items.Insert(0, new ListItem("Select Customer", "0"));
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

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Tickets (Title, Description, Status, Priority, CustomerID, AssignedToUserID, CreatedBy) 
                               VALUES (@Title, @Description, @Status, @Priority, @CustomerID, @AssignedToUserID, @CreatedBy)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Title", txtTitle.Text.Trim());
                cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                cmd.Parameters.AddWithValue("@Status", "Open");
                cmd.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue);
                cmd.Parameters.AddWithValue("@CustomerID", ddlCustomer.SelectedValue);
                cmd.Parameters.AddWithValue("@AssignedToUserID", string.IsNullOrEmpty(ddlAssignTo.SelectedValue) ? DBNull.Value : (object)ddlAssignTo.SelectedValue);
                cmd.Parameters.AddWithValue("@CreatedBy", Session["UserID"]);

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