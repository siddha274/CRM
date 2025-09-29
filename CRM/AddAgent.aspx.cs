using System;
using System.Data.SqlClient;
using System.Configuration;
using System.Web.UI;

namespace CRM
{
    public partial class AddAgent : Page
    {
        private int UserID
        {
            get { return ViewState["UserID"] != null ? (int)ViewState["UserID"] : 0; }
            set { ViewState["UserID"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is admin
            if (Session["Role"] == null || Session["Role"].ToString() != "Admin")
            {
                Response.Redirect("~/Dashboard.aspx");
            }

            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    UserID = Convert.ToInt32(Request.QueryString["id"]);
                    LoadAgent();
                    lblTitle.Text = "Edit Agent";
                    btnSave.Text = "Update Agent";
                    rfvPassword.Enabled = false;
                }
            }
        }

        private void LoadAgent()
        {
            string connectionString = ConfigurationManager.ConnectionStrings["CRMConnectionString"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Users WHERE UserID = @UserID AND Role = 'Agent'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", UserID);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    txtUsername.Text = reader["Username"].ToString();
                    txtFullName.Text = reader["FullName"].ToString();
                    txtEmail.Text = reader["Email"].ToString();
                    txtPhone.Text = reader["Phone"].ToString();
                    chkIsActive.Checked = Convert.ToBoolean(reader["IsActive"]);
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

                if (UserID > 0)
                {
                    // Update existing agent
                    if (string.IsNullOrEmpty(txtPassword.Text))
                    {
                        query = @"UPDATE Users SET 
                                 Username = @Username, 
                                 FullName = @FullName, 
                                 Email = @Email, 
                                 Phone = @Phone, 
                                 IsActive = @IsActive 
                                 WHERE UserID = @UserID";
                    }
                    else
                    {
                        query = @"UPDATE Users SET 
                                 Username = @Username, 
                                 Password = @Password,
                                 FullName = @FullName, 
                                 Email = @Email, 
                                 Phone = @Phone, 
                                 IsActive = @IsActive 
                                 WHERE UserID = @UserID";
                    }

                    cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", UserID);
                }
                else
                {
                    // Check if username or email already exists
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE (Username = @Username OR Email = @Email)";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    conn.Close();

                    if (count > 0)
                    {
                        ShowError("Username or email already exists.");
                        return;
                    }

                    // Insert new agent
                    query = @"INSERT INTO Users (Username, Password, Email, FullName, Phone, Role, IsActive) 
                             VALUES (@Username, @Password, @Email, @FullName, @Phone, 'Agent', @IsActive)";

                    cmd = new SqlCommand(query, conn);
                }

                cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                if (!string.IsNullOrEmpty(txtPassword.Text) || UserID == 0)
                {
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);
                }
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                cmd.Parameters.AddWithValue("@Phone", string.IsNullOrEmpty(txtPhone.Text) ? DBNull.Value : (object)txtPhone.Text.Trim());
                cmd.Parameters.AddWithValue("@IsActive", chkIsActive.Checked);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    Response.Redirect("~/Agents.aspx");
                }
                catch (Exception ex)
                {
                    ShowError("An error occurred: " + ex.Message);
                }
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Agents.aspx");
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            ErrorPanel.Visible = true;
        }
    }
}