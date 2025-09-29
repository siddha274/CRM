using System;

namespace CRM
{
    public partial class AgentDashboard : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null || Session["Role"].ToString() != "Agent")
            {
                Response.Redirect("Login.aspx");
            }
        }
    }
}
