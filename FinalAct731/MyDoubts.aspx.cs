using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using FinalAct731;

namespace FinalAct731
{
    public partial class MyDoubts : System.Web.UI.Page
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
                LoadMyPosts();
            }
        }

        private void LoadMyPosts()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string query = @"
                    SELECT p.PostId, p.Title, p.Description, p.Likes, p.Dislikes,
                           s.SubjectName, p.ImagePath
                    FROM Posts p
                    JOIN Subjects s ON p.SubjectId = s.SubjectId
                    WHERE p.UserId = @UserId
                    ORDER BY p.PostId DESC";

                SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };
                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    rptMyPosts.DataSource = dt;
                    rptMyPosts.DataBind();
                    lblNoPost.Visible = false;
                }
                else
                {
                    rptMyPosts.DataSource = null;
                    rptMyPosts.DataBind();
                    lblNoPost.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void MyPosts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Delete")
            {
                Delete_Command(source, e);
            }
        }

        protected void Delete_Command(object sender, RepeaterCommandEventArgs e)
        {
            int postId = Convert.ToInt32(e.CommandArgument);

            try
            {
                // Delete associated comments first (foreign key constraint)
                string deleteCommentsQuery = "DELETE FROM Comments WHERE PostId = @PostId";
                SqlParameter[] delComParams = { new SqlParameter("@PostId", postId) };
                DbConnection.ExecuteNonQuery(deleteCommentsQuery, delComParams);

                // Delete associated bookmarks
                string deleteBookmarksQuery = "DELETE FROM Bookmarks WHERE PostId = @PostId";
                SqlParameter[] delBookParams = { new SqlParameter("@PostId", postId) };
                DbConnection.ExecuteNonQuery(deleteBookmarksQuery, delBookParams);

                // Delete post votes
                string deleteVotesQuery = "DELETE FROM PostVotes WHERE PostId = @PostId";
                SqlParameter[] delVotesParams = { new SqlParameter("@PostId", postId) };
                DbConnection.ExecuteNonQuery(deleteVotesQuery, delVotesParams);

                // Delete post
                string deletePostQuery = "DELETE FROM Posts WHERE PostId = @PostId";
                SqlParameter[] delPostParams = { new SqlParameter("@PostId", postId) };
                DbConnection.ExecuteNonQuery(deletePostQuery, delPostParams);

                LoadMyPosts();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
