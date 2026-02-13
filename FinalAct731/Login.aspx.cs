using System;
using System.Data;
using System.Data.SqlClient;
using FinalAct731;

namespace FinalAct731
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Home.aspx");
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string userInput = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(userInput) || string.IsNullOrEmpty(password))
            {
                lblError.Text = "Username/Email and password are required";
                return;
            }

            try
            {
                string query = "SELECT UserId, Username, Role FROM Users WHERE (Username = @UserInput OR Email = @UserInput) AND Password = @Password";
                SqlParameter[] parameters = {
                    new SqlParameter("@UserInput", userInput),
                    new SqlParameter("@Password", password)
                };

                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    Session["UserId"] = dt.Rows[0]["UserId"];
                    Session["Username"] = dt.Rows[0]["Username"];
                    Session["Role"] = dt.Rows[0]["Role"];
                    Response.Redirect("~/Home.aspx");
                }
                else
                {
                    lblError.Text = "Invalid username/email or password";
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
