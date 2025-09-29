using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace CRM
{
    public partial class AddCustomer : Page
    {
        private int CustomerID
        {
            get { return ViewState["CustomerID"] != null ? (int)ViewState["CustomerID"] : 0; }
            set { ViewState["CustomerID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    CustomerID = Convert.ToInt32(Request.QueryString["id"]);
                    LoadCustomer();
                    lblTitle.Text = "Edit Customer";
                    btnSave.Text = "Update Customer";
                }
            }
        }

        private void LoadCustomer()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Customers WHERE CustomerID = @CustomerID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@CustomerID", CustomerID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtFirstName.Text = reader["FirstName"].ToString();
                    txtLastName.Text = reader["LastName"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPhone.Text = reader["Phone"].ToString();
                    txtCompany.Text = reader["Company"].ToString();
                    txtAddress.Text = reader["Address"].ToString();
                }
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query;
                SqlCommand cmd;

                if (CustomerID > 0)
                {
                    // Update existing customer
                    query = @"UPDATE Customers SET 
                             FirstName = @FirstName, 
                             LastName = @LastName, 
                             Email = @Email, 
                             Phone = @Phone, 
                             Company = @Company, 
                             Address = @Address 
                             WHERE CustomerID = @CustomerID";

                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                }
                else
                {
                    // Check if email already exists
                    string checkQuery = "SELECT COUNT(*) FROM Customers WHERE Email = @Email";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    conn.Close();

                    if (count > 0)
                    {
                        ShowError("A customer with this email already exists.");
                        return;
                    }

                    // Insert new customer
                    query = @"INSERT INTO Customers (FirstName, LastName, Email, Phone, Company, Address, CreatedBy) 
                             VALUES (@FirstName, @LastName, @Email, @Phone, @Company, @Address, @CreatedBy)";

                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@CreatedBy", Session["UserID"]);
                }

                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text.Trim());
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text.Trim());
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@Company", string.IsNullOrEmpty(txtCompany.Text) ? DBNull.Value : (object)txtCompany.Text.Trim());
                cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim());

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Response.Redirect("~/Customers.aspx");
                }
                catch (Exception ex)
                {
                    ShowError("An error occurred: " + ex.Message);
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Customers.aspx");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            ErrorPanel.Visible = true;
        }
    }
}