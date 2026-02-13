using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using FinalAct731;

namespace FinalAct731
{
    public partial class Home : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPosts();
            }
        }

        private void LoadPosts()
        {
            try
            {
                string search = txtSearch.Text.Trim();
                string query = @"
                    SELECT p.PostId, p.Title, p.Description, p.Likes, p.Dislikes,
                           s.SubjectName, u.Username, ISNULL(COUNT(c.CommentId), 0) AS CommentCount
                    FROM Posts p
                    JOIN Subjects s ON p.SubjectId = s.SubjectId
                    JOIN Users u ON p.UserId = u.UserId
                    LEFT JOIN Comments c ON p.PostId = c.PostId
                    WHERE 1=1";

                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (p.Title LIKE @Search OR s.SubjectName LIKE @Search)";
                }

                query += " GROUP BY p.PostId, p.Title, p.Description, p.Likes, p.Dislikes, s.SubjectName, u.Username";
                query += " ORDER BY p.Likes DESC";

                SqlParameter[] parameters = null;
                if (!string.IsNullOrEmpty(search))
                {
                    parameters = new SqlParameter[] { new SqlParameter("@Search", "%" + search + "%") };
                }

                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    rptPosts.DataSource = dt;
                    rptPosts.DataBind();
                    lblNoPost.Visible = false;
                }
                else
                {
                    rptPosts.DataSource = null;
                    rptPosts.DataBind();
                    lblNoPost.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblNoPost.Text = "Error: " + ex.Message;
                lblNoPost.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            LoadPosts();
        }

        protected void Repeater_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string command = e.CommandName;

            if (command == "Like" || command == "Dislike")
            {
                LikeDislike_Command(source, e);
            }
            else if (command == "Bookmark")
            {
                Bookmark_Command(source, e);
            }
        }

        protected void LikeDislike_Command(object sender, RepeaterCommandEventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            int postId = Convert.ToInt32(e.CommandArgument);
            string command = e.CommandName;

            try
            {
                // Check if user already voted
                string checkQuery = "SELECT VoteType FROM PostVotes WHERE UserId = @UserId AND PostId = @PostId";
                SqlParameter[] checkParams = { 
                    new SqlParameter("@UserId", userId), 
                    new SqlParameter("@PostId", postId) 
                };
                object existingVote = DbConnection.ExecuteScalar(checkQuery, checkParams);

                if (command == "Like")
                {
                    if (existingVote == null)
                    {
                        // No vote yet - add like
                        string insertQuery = "INSERT INTO PostVotes (UserId, PostId, VoteType) VALUES (@UserId, @PostId, 'Like')";
                        SqlParameter[] insertParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@PostId", postId) 
                        };
                        DbConnection.ExecuteNonQuery(insertQuery, insertParams);

                        string updateQuery = "UPDATE Posts SET Likes = Likes + 1 WHERE PostId = @PostId";
                        SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Dislike")
                    {
                        // Was dislike, change to like
                        string updateVoteQuery = "UPDATE PostVotes SET VoteType = 'Like' WHERE UserId = @UserId AND PostId = @PostId";
                        SqlParameter[] voteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@PostId", postId) 
                        };
                        DbConnection.ExecuteNonQuery(updateVoteQuery, voteParams);

                        // Dislike counted as -1, Like counts as +1, so total change is +2
                        string updateQuery = "UPDATE Posts SET Likes = Likes + 2 WHERE PostId = @PostId";
                        SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Like")
                    {
                        // Already liked - remove vote
                        string deleteQuery = "DELETE FROM PostVotes WHERE UserId = @UserId AND PostId = @PostId";
                        SqlParameter[] deleteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@PostId", postId) 
                        };
                        DbConnection.ExecuteNonQuery(deleteQuery, deleteParams);

                        string updateQuery = "UPDATE Posts SET Likes = CASE WHEN Likes > 0 THEN Likes - 1 ELSE 0 END WHERE PostId = @PostId";
                        SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                }
                else if (command == "Dislike")
                {
                    if (existingVote == null)
                    {
                        // No vote yet - add dislike
                        string insertQuery = "INSERT INTO PostVotes (UserId, PostId, VoteType) VALUES (@UserId, @PostId, 'Dislike')";
                        SqlParameter[] insertParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@PostId", postId) 
                        };
                        DbConnection.ExecuteNonQuery(insertQuery, insertParams);

                        // Dislike is -1
                        string updateQuery = "UPDATE Posts SET Likes = CASE WHEN Likes > 0 THEN Likes - 1 ELSE 0 END WHERE PostId = @PostId";
                        SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Like")
                    {
                        // Was like, change to dislike (total change -2)
                        string updateVoteQuery = "UPDATE PostVotes SET VoteType = 'Dislike' WHERE UserId = @UserId AND PostId = @PostId";
                        SqlParameter[] voteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@PostId", postId) 
                        };
                        DbConnection.ExecuteNonQuery(updateVoteQuery, voteParams);

                        // Undo like (+1 removed), add dislike (-1) = -2 total
                        string updateQuery = "UPDATE Posts SET Likes = CASE WHEN Likes >= 2 THEN Likes - 2 ELSE 0 END WHERE PostId = @PostId";
                        SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Dislike")
                    {
                        // Already disliked - remove vote
                        string deleteQuery = "DELETE FROM PostVotes WHERE UserId = @UserId AND PostId = @PostId";
                        SqlParameter[] deleteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@PostId", postId) 
                        };
                        DbConnection.ExecuteNonQuery(deleteQuery, deleteParams);

                        // Dislike was -1, so removing it is +1
                        string updateQuery = "UPDATE Posts SET Likes = Likes + 1 WHERE PostId = @PostId";
                        SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                }

                LoadPosts();
            }
            catch (Exception ex)
            {
                lblNoPost.Text = "Error: " + ex.Message;
                lblNoPost.Visible = true;
            }
        }

        protected void Bookmark_Command(object sender, RepeaterCommandEventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int postId = Convert.ToInt32(e.CommandArgument);
            int userId = Convert.ToInt32(Session["UserId"]);

            try
            {
                // Check if already bookmarked
                string checkQuery = "SELECT COUNT(*) FROM Bookmarks WHERE UserId = @UserId AND PostId = @PostId";
                SqlParameter[] checkParams = {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@PostId", postId)
                };
                object result = DbConnection.ExecuteScalar(checkQuery, checkParams);

                if (result != null && (int)result > 0)
                {
                    // Remove bookmark - create new parameters
                    string delQuery = "DELETE FROM Bookmarks WHERE UserId = @UserId AND PostId = @PostId";
                    SqlParameter[] delParams = {
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@PostId", postId)
                    };
                    DbConnection.ExecuteNonQuery(delQuery, delParams);
                }
                else
                {
                    // Add bookmark - create new parameters
                    string insertQuery = "INSERT INTO Bookmarks (UserId, PostId) VALUES (@UserId, @PostId)";
                    SqlParameter[] insertParams = {
                        new SqlParameter("@UserId", userId),
                        new SqlParameter("@PostId", postId)
                    };
                    DbConnection.ExecuteNonQuery(insertQuery, insertParams);
                }

                LoadPosts();
            }
            catch (Exception ex)
            {
                lblNoPost.Text = "Error: " + ex.Message;
                lblNoPost.Visible = true;
            }
        }
    }
}
