using System;
using System.Data;
using System.Data.SqlClient;
using FinalAct731;

namespace FinalAct731
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string query = "SELECT UserId, Username, Role FROM Users WHERE UserId = @UserId";
                SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };

                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    txtUsername.Text = dt.Rows[0]["Username"].ToString();
                    ddlRole.SelectedValue = dt.Rows[0]["Role"].ToString();
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNewPassword.Text.Trim()))
            {
                lblError.Text = "New password is required";
                return;
            }

            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string newPassword = txtNewPassword.Text.Trim();

                string query = "UPDATE Users SET Password = @Password WHERE UserId = @UserId";
                SqlParameter[] parameters = {
                    new SqlParameter("@Password", newPassword),
                    new SqlParameter("@UserId", userId)
                };

                DbConnection.ExecuteNonQuery(query, parameters);
                lblSuccess.Text = "Password updated successfully";
                txtNewPassword.Text = "";
                lblError.Text = "";
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void btnUpdateProfile_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string newRole = ddlRole.SelectedValue;

                string query = "UPDATE Users SET Role = @Role WHERE UserId = @UserId";
                SqlParameter[] parameters = {
                    new SqlParameter("@Role", newRole),
                    new SqlParameter("@UserId", userId)
                };

                DbConnection.ExecuteNonQuery(query, parameters);
                Session["Role"] = newRole;
                lblSuccess.Text = "Profile updated successfully";
                lblError.Text = "";
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);

                // Delete user's votes on posts
                string deletePostVotesQuery = "DELETE FROM PostVotes WHERE UserId = @UserId";
                SqlParameter[] params1 = { new SqlParameter("@UserId", userId) };
                DbConnection.ExecuteNonQuery(deletePostVotesQuery, params1);

                // Delete user's votes on comments
                string deleteCommentVotesQuery = "DELETE FROM CommentVotes WHERE UserId = @UserId";
                DbConnection.ExecuteNonQuery(deleteCommentVotesQuery, params1);

                // Delete user's comments
                string deleteCommentsQuery = "DELETE FROM Comments WHERE UserId = @UserId";
                DbConnection.ExecuteNonQuery(deleteCommentsQuery, params1);

                // Delete user's bookmarks
                string deleteBookmarksQuery = "DELETE FROM Bookmarks WHERE UserId = @UserId";
                DbConnection.ExecuteNonQuery(deleteBookmarksQuery, params1);

                // Delete user's posts (this will cascade delete related comments and bookmarks)
                string deletePostsQuery = "DELETE FROM Posts WHERE UserId = @UserId";
                DbConnection.ExecuteNonQuery(deletePostsQuery, params1);

                // Delete user
                string deleteUserQuery = "DELETE FROM Users WHERE UserId = @UserId";
                DbConnection.ExecuteNonQuery(deleteUserQuery, params1);

                Session.Clear();
                Session.Abandon();
                Response.Redirect("~/Home.aspx");
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
