using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace Midterm_03241_WebForms
{
    public partial class ViewBooks : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBooks();
            }
        }

        private void LoadBooks()
        {
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["ExamDB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT Id, Title, Author, Category, Price FROM Books ORDER BY Id", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    gvItems.DataSource = dt;
                    gvItems.DataBind();
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Impossible d'afficher la liste des livres. Veuillez réessayer.";
            }
        }
    }
}