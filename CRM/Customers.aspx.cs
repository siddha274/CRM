using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRM
{
    public partial class Customers : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCustomers();
            }
        }

        private void LoadCustomers()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT c.*, u.FullName as CreatedByName 
                               FROM Customers c 
                               LEFT JOIN Users u ON c.CreatedBy = u.UserID 
                               ORDER BY c.CreatedDate DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                gvCustomers.DataSource = dt;
                gvCustomers.DataBind();
            }
        }

        protected void btnAddCustomer_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/AddCustomer.aspx");
        }

        protected void gvCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "EditCustomer")
            {
                int customerID = Convert.ToInt32(e.CommandArgument);
                Response.Redirect($"~/AddCustomer.aspx?id={customerID}");
            }
        }

        protected void gvCustomers_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int customerID = Convert.ToInt32(gvCustomers.DataKeys[e.RowIndex].Value);

            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Check if customer has tickets
                string checkQuery = "SELECT COUNT(*) FROM Tickets WHERE CustomerID = @CustomerID";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@CustomerID", customerID);

                conn.Open();
                int ticketCount = (int)checkCmd.ExecuteScalar();

                if (ticketCount > 0)
                {
                    ShowMessage("Cannot delete customer with existing tickets.", false);
                    e.Cancel = true;
                    return;
                }

                // Delete customer
                string deleteQuery = "DELETE FROM Customers WHERE CustomerID = @CustomerID";
                SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn);
                deleteCmd.Parameters.AddWithValue("@CustomerID", customerID);

                deleteCmd.ExecuteNonQuery();
                ShowMessage("Customer deleted successfully.", true);
            }

            LoadCustomers();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            lblMessage.Text = message;
            MessagePanel.CssClass = isSuccess ? "alert alert-success" : "alert alert-danger";
            MessagePanel.Visible = true;
        }
    }
}