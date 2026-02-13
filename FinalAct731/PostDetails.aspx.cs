using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using FinalAct731;

namespace FinalAct731
{
    public partial class PostDetails : System.Web.UI.Page
    {
        private int postId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["PostId"], out postId))
            {
                Response.Redirect("~/Home.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadPostDetails();
                LoadComments();
                pnlAddComment.Visible = (Session["UserId"] != null);
                hlLogin.Visible = (Session["UserId"] == null);
            }
        }

        private void LoadPostDetails()
        {
            try
            {
                string query = @"
                    SELECT p.PostId, p.Title, p.Description, p.Likes, p.Dislikes, p.ImagePath,
                           s.SubjectName, u.Username
                    FROM Posts p
                    JOIN Subjects s ON p.SubjectId = s.SubjectId
                    JOIN Users u ON p.UserId = u.UserId
                    WHERE p.PostId = @PostId";

                SqlParameter[] parameters = { new SqlParameter("@PostId", postId) };
                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    lblTitle.Text = dt.Rows[0]["Title"].ToString();
                    lblSubject.Text = dt.Rows[0]["SubjectName"].ToString();
                    lblAuthor.Text = dt.Rows[0]["Username"].ToString();
                    lblDescription.Text = dt.Rows[0]["Description"].ToString();

                    int likes = Convert.ToInt32(dt.Rows[0]["Likes"]);
                    int dislikes = Convert.ToInt32(dt.Rows[0]["Dislikes"]);
                    int likeCount = likes - dislikes;
                    if (likeCount < 0) likeCount = 0;

                    lblLikeCount.Text = likeCount.ToString();

                    if (dt.Rows[0]["ImagePath"] != DBNull.Value)
                    {
                        imgPost.ImageUrl = dt.Rows[0]["ImagePath"].ToString();
                        imgPost.Visible = true;
                    }
                }
                else
                {
                    Response.Redirect("~/Home.aspx");
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        private void LoadComments()
        {
            try
            {
                string query = @"
                    SELECT c.CommentId, c.CommentText, u.Username
                    FROM Comments c
                    JOIN Users u ON c.UserId = u.UserId
                    WHERE c.PostId = @PostId
                    ORDER BY c.CommentId DESC";

                SqlParameter[] parameters = { new SqlParameter("@PostId", postId) };
                DataTable dt = DbConnection.ExecuteQuery(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    lblCommentCount.Text = dt.Rows.Count.ToString();
                    rptComments.DataSource = dt;
                    rptComments.DataBind();
                    lblNoComments.Visible = false;
                }
                else
                {
                    lblCommentCount.Text = "0";
                    lblNoComments.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void btnAddComment_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (string.IsNullOrEmpty(txtComment.Text.Trim()))
            {
                lblError.Text = "Comment cannot be empty";
                return;
            }

            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                string commentText = txtComment.Text.Trim();

                string query = "INSERT INTO Comments (PostId, UserId, CommentText) VALUES (@PostId, @UserId, @CommentText)";
                SqlParameter[] parameters = {
                    new SqlParameter("@PostId", postId),
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@CommentText", commentText)
                };

                DbConnection.ExecuteNonQuery(query, parameters);
                txtComment.Text = "";
                LoadComments();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void lbtnLike_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            try
            {
                // Check if user already voted
                string checkQuery = "SELECT VoteType FROM PostVotes WHERE UserId = @UserId AND PostId = @PostId";
                SqlParameter[] checkParams = { 
                    new SqlParameter("@UserId", userId), 
                    new SqlParameter("@PostId", postId) 
                };
                object existingVote = DbConnection.ExecuteScalar(checkQuery, checkParams);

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

                LoadPostDetails();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void lbtnDislike_Click(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);

            try
            {
                // Check if user already voted
                string checkQuery = "SELECT VoteType FROM PostVotes WHERE UserId = @UserId AND PostId = @PostId";
                SqlParameter[] checkParams = { 
                    new SqlParameter("@UserId", userId), 
                    new SqlParameter("@PostId", postId) 
                };
                object existingVote = DbConnection.ExecuteScalar(checkQuery, checkParams);

                if (existingVote == null)
                {
                    // No vote yet - add dislike
                    string insertQuery = "INSERT INTO PostVotes (UserId, PostId, VoteType) VALUES (@UserId, @PostId, 'Dislike')";
                    SqlParameter[] insertParams = { 
                        new SqlParameter("@UserId", userId), 
                        new SqlParameter("@PostId", postId) 
                    };
                    DbConnection.ExecuteNonQuery(insertQuery, insertParams);

                    string updateQuery = "UPDATE Posts SET Likes = CASE WHEN Likes > 0 THEN Likes - 1 ELSE 0 END WHERE PostId = @PostId";
                    SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                    DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                }
                else if (existingVote.ToString() == "Like")
                {
                    // Was like, change to dislike
                    string updateVoteQuery = "UPDATE PostVotes SET VoteType = 'Dislike' WHERE UserId = @UserId AND PostId = @PostId";
                    SqlParameter[] voteParams = { 
                        new SqlParameter("@UserId", userId), 
                        new SqlParameter("@PostId", postId) 
                    };
                    DbConnection.ExecuteNonQuery(updateVoteQuery, voteParams);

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

                    string updateQuery = "UPDATE Posts SET Likes = Likes + 1 WHERE PostId = @PostId";
                    SqlParameter[] updateParams = { new SqlParameter("@PostId", postId) };
                    DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                }

                LoadPostDetails();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }

        protected void Comments_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            int userId = Convert.ToInt32(Session["UserId"]);
            int commentId = Convert.ToInt32(e.CommandArgument);
            string command = e.CommandName;

            try
            {
                // Check if user already voted on this comment
                string checkQuery = "SELECT VoteType FROM CommentVotes WHERE UserId = @UserId AND CommentId = @CommentId";
                SqlParameter[] checkParams = { 
                    new SqlParameter("@UserId", userId), 
                    new SqlParameter("@CommentId", commentId) 
                };
                object existingVote = DbConnection.ExecuteScalar(checkQuery, checkParams);

                if (command == "Like")
                {
                    if (existingVote == null)
                    {
                        // No vote yet - add like
                        string insertQuery = "INSERT INTO CommentVotes (UserId, CommentId, VoteType) VALUES (@UserId, @CommentId, 'Like')";
                        SqlParameter[] insertParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@CommentId", commentId) 
                        };
                        DbConnection.ExecuteNonQuery(insertQuery, insertParams);

                        string updateQuery = "UPDATE Comments SET Likes = Likes + 1 WHERE CommentId = @CommentId";
                        SqlParameter[] updateParams = { new SqlParameter("@CommentId", commentId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Dislike")
                    {
                        // Was dislike, change to like
                        string updateVoteQuery = "UPDATE CommentVotes SET VoteType = 'Like' WHERE UserId = @UserId AND CommentId = @CommentId";
                        SqlParameter[] voteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@CommentId", commentId) 
                        };
                        DbConnection.ExecuteNonQuery(updateVoteQuery, voteParams);

                        string updateQuery = "UPDATE Comments SET Likes = Likes + 2 WHERE CommentId = @CommentId";
                        SqlParameter[] updateParams = { new SqlParameter("@CommentId", commentId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Like")
                    {
                        // Already liked - remove vote
                        string deleteQuery = "DELETE FROM CommentVotes WHERE UserId = @UserId AND CommentId = @CommentId";
                        SqlParameter[] deleteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@CommentId", commentId) 
                        };
                        DbConnection.ExecuteNonQuery(deleteQuery, deleteParams);

                        string updateQuery = "UPDATE Comments SET Likes = CASE WHEN Likes > 0 THEN Likes - 1 ELSE 0 END WHERE CommentId = @CommentId";
                        SqlParameter[] updateParams = { new SqlParameter("@CommentId", commentId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                }
                else if (command == "Dislike")
                {
                    if (existingVote == null)
                    {
                        // No vote yet - add dislike
                        string insertQuery = "INSERT INTO CommentVotes (UserId, CommentId, VoteType) VALUES (@UserId, @CommentId, 'Dislike')";
                        SqlParameter[] insertParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@CommentId", commentId) 
                        };
                        DbConnection.ExecuteNonQuery(insertQuery, insertParams);

                        string updateQuery = "UPDATE Comments SET Likes = CASE WHEN Likes > 0 THEN Likes - 1 ELSE 0 END WHERE CommentId = @CommentId";
                        SqlParameter[] updateParams = { new SqlParameter("@CommentId", commentId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Like")
                    {
                        // Was like, change to dislike
                        string updateVoteQuery = "UPDATE CommentVotes SET VoteType = 'Dislike' WHERE UserId = @UserId AND CommentId = @CommentId";
                        SqlParameter[] voteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@CommentId", commentId) 
                        };
                        DbConnection.ExecuteNonQuery(updateVoteQuery, voteParams);

                        string updateQuery = "UPDATE Comments SET Likes = CASE WHEN Likes >= 2 THEN Likes - 2 ELSE 0 END WHERE CommentId = @CommentId";
                        SqlParameter[] updateParams = { new SqlParameter("@CommentId", commentId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                    else if (existingVote.ToString() == "Dislike")
                    {
                        // Already disliked - remove vote
                        string deleteQuery = "DELETE FROM CommentVotes WHERE UserId = @UserId AND CommentId = @CommentId";
                        SqlParameter[] deleteParams = { 
                            new SqlParameter("@UserId", userId), 
                            new SqlParameter("@CommentId", commentId) 
                        };
                        DbConnection.ExecuteNonQuery(deleteQuery, deleteParams);

                        string updateQuery = "UPDATE Comments SET Likes = Likes + 1 WHERE CommentId = @CommentId";
                        SqlParameter[] updateParams = { new SqlParameter("@CommentId", commentId) };
                        DbConnection.ExecuteNonQuery(updateQuery, updateParams);
                    }
                }

                LoadComments();
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
