using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FinalAct731
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                bool isLoggedIn = Session["UserId"] != null;

                // Show login/register or user info based on session
                hlLogin.Visible = !isLoggedIn;
                hlRegister.Visible = !isLoggedIn;
                lbtnUserInfo.Visible = isLoggedIn;
                lbtnLogout.Visible = isLoggedIn;
                hlCreatePost.Visible = isLoggedIn;
                hlMyDoubts.Visible = isLoggedIn;
                if (hlBookmarks != null)
                    hlBookmarks.Visible = isLoggedIn;

                if (isLoggedIn)
                {
                    lbtnUserInfo.Text = "Welcome, " + Session["Username"].ToString();
                }
            }
        }

        protected void lbtnUserInfo_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Profile.aspx");
        }

        protected void lbtnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Home.aspx");
        }
    }
}