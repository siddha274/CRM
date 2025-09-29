using System;
using System.Web.UI;

namespace CRM
{
    public partial class Site : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            // Show admin menu only for admin users
            if (Session["Role"] != null && Session["Role"].ToString() == "Admin")
            {
                AdminMenu.Visible = true;
            }
        }
    }
}