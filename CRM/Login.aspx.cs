using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace CRM
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] != null)
            {
                RedirectBasedOnRole();
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT UserID, Username, FullName, Email, Role 
                               FROM Users 
                               WHERE Username = @Username AND Password = @Password AND IsActive = 1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Set session variables
                        Session["UserID"] = reader["UserID"];
                        Session["Username"] = reader["Username"];
                        Session["FullName"] = reader["FullName"];
                        Session["Email"] = reader["Email"];
                        Session["Role"] = reader["Role"];

                        RedirectBasedOnRole();
                    }
                    else
                    {
                        ShowError("Invalid username or password");
                    }
                }
                catch (Exception ex)
                {
                    ShowError("An error occurred: " + ex.Message);
                }
            }
        }

        private void RedirectBasedOnRole()
        {
            string role = Session["Role"]?.ToString();

            if (role == "Admin")
            {
                Response.Redirect("~/AdminDashboard.aspx");
            }
            else if (role == "Agent")
            {
                Response.Redirect("~/AgentDashboard.aspx");
            }
            else
            {
                Response.Redirect("~/Dashboard.aspx");
            }
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            ErrorPanel.Visible = true;
        }
    }
}