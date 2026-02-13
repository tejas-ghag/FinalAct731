using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using FinalAct731;

namespace FinalAct731
{
    public partial class Bookmark : System.Web.UI.Page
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
                LoadBookmarks();
            }
        }

        private void LoadBookmarks()
        {
            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string query = @"
                    SELECT p.PostId, p.Title, p.Description, p.Likes, p.Dislikes,
                           s.SubjectName, u.Username, p.ImagePath
                    FROM Bookmarks b
                    JOIN Posts p ON b.PostId = p.PostId
                    JOIN Subjects s ON p.SubjectId = s.SubjectId
                    JOIN Users u ON p.UserId = u.UserId
                    WHERE b.UserId = @UserId
                    ORDER BY p.PostId DESC";

                SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };
                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    rptBookmarks.DataSource = dt;
                    rptBookmarks.DataBind();
                    lblNoBookmarks.Visible = false;
                }
                else
                {
                    rptBookmarks.DataSource = null;
                    rptBookmarks.DataBind();
                    lblNoBookmarks.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void Bookmarks_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                RemoveBookmark_Command(source, e);
            }
        }

        protected void RemoveBookmark_Command(object sender, RepeaterCommandEventArgs e)
        {
            int postId = Convert.ToInt32(e.CommandArgument);
            int userId = Convert.ToInt32(Session["UserId"]);

            try
            {
                string query = "DELETE FROM Bookmarks WHERE UserId = @UserId AND PostId = @PostId";
                SqlParameter[] parameters = {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@PostId", postId)
                };

                DbConnection.ExecuteNonQuery(query, parameters);
                LoadBookmarks();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
