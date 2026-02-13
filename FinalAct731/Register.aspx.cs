using System;
using System.Data.SqlClient;
using FinalAct731;

namespace FinalAct731
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] != null)
            {
                Response.Redirect("~/Home.aspx");
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();
            string role = ddlRole.SelectedValue;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(role))
            {
                lblError.Text = "All fields are required";
                return;
            }

            try
            {
                // Check if username already exists
                string checkUsernameQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                SqlParameter[] checkUsernameParams = { new SqlParameter("@Username", username) };
                object usernameResult = DbConnection.ExecuteScalar(checkUsernameQuery, checkUsernameParams);

                if (usernameResult != null && (int)usernameResult > 0)
                {
                    lblError.Text = "Username already exists";
                    return;
                }

                // Check if email already exists
                string checkEmailQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                SqlParameter[] checkEmailParams = { new SqlParameter("@Email", email) };
                object emailResult = DbConnection.ExecuteScalar(checkEmailQuery, checkEmailParams);

                if (emailResult != null && (int)emailResult > 0)
                {
                    lblError.Text = "Email already registered";
                    return;
                }

                // Insert new user
                string insertQuery = "INSERT INTO Users (Username, Email, Password, Role) VALUES (@Username, @Email, @Password, @Role)";
                SqlParameter[] insertParams = {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@Email", email),
                    new SqlParameter("@Password", password),
                    new SqlParameter("@Role", role)
                };

                DbConnection.ExecuteNonQuery(insertQuery, insertParams);
                lblError.Text = "";
                Response.Redirect("~/Login.aspx");
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
