using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using FinalAct731;

namespace FinalAct731
{
    public partial class CreatePost : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect("~/Login.aspx");
            }

            if (!IsPostBack)
            {
                LoadSubjects();
            }
        }

        private void LoadSubjects()
        {
            try
            {
                string query = "SELECT SubjectId, SubjectName FROM Subjects ORDER BY SubjectName";
                DataTable dt = DbConnection.ExecuteQuery(query);

                ddlSubject.DataSource = dt;
                ddlSubject.DataTextField = "SubjectName";
                ddlSubject.DataValueField = "SubjectId";
                ddlSubject.DataBind();

                ddlSubject.Items.Insert(0, new System.Web.UI.WebControls.ListItem("-- Select Subject --", ""));
            }
            catch (Exception ex)
            {
                lblError.Text = "Error loading subjects: " + ex.Message;
            }
        }

        protected void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTitle.Text.Trim()) || string.IsNullOrEmpty(txtDescription.Text.Trim()))
            {
                lblError.Text = "Title and Description are required";
                return;
            }

            if (ddlSubject.SelectedValue == "")
            {
                lblError.Text = "Subject is required";
                return;
            }

            try
            {
                int userId = Convert.ToInt32(Session["UserId"]);
                int subjectId = Convert.ToInt32(ddlSubject.SelectedValue);
                string title = txtTitle.Text.Trim();
                string description = txtDescription.Text.Trim();
                string imagePath = null;

                // Handle image upload
                if (fuImage.HasFile)
                {
                    try
                    {
                        string fileName = Path.GetFileName(fuImage.FileName);
                        string uploadPath = Server.MapPath("~/Uploads/");
                        
                        if (!Directory.Exists(uploadPath))
                        {
                            Directory.CreateDirectory(uploadPath);
                        }

                        string filePath = Path.Combine(uploadPath, Path.GetRandomFileName() + Path.GetExtension(fileName));
                        fuImage.SaveAs(filePath);
                        imagePath = "~/Uploads/" + Path.GetFileName(filePath);
                    }
                    catch (Exception ex)
                    {
                        lblError.Text = "Image upload error: " + ex.Message;
                        return;
                    }
                }

                string query = "INSERT INTO Posts (UserId, SubjectId, Title, Description, ImagePath) VALUES (@UserId, @SubjectId, @Title, @Description, @ImagePath)";
                SqlParameter[] parameters = {
                    new SqlParameter("@UserId", userId),
                    new SqlParameter("@SubjectId", subjectId),
                    new SqlParameter("@Title", title),
                    new SqlParameter("@Description", description),
                    new SqlParameter("@ImagePath", imagePath ?? (object)DBNull.Value)
                };

                DbConnection.ExecuteNonQuery(query, parameters);
                Response.Redirect("~/Home.aspx");
            }
            catch (Exception ex)
            {
                lblError.Text = "Error: " + ex.Message;
            }
        }
    }
}
