using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web;

namespace Midterm_03241_WebForms
{
    public partial class DeleteBook : System.Web.UI.Page
    {
        private string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["ExamDB"].ConnectionString; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // La page affiche seulement la confirmation (GET).
            // La suppression se fait uniquement au clic sur le bouton (POST).
            if (!IsPostBack)
            {
                ShowBook();
            }
        }

        private bool TryGetId(out int id)
        {
            return int.TryParse(Request.QueryString["id"], out id) && id > 0;
        }

        private void ShowBook()
        {
            int id;
            if (!TryGetId(out id))
            {
                litDetails.Text = "";
                lblMessage.Text = "Identifiant invalide. Retournez à la liste et choisissez un livre.";
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(ConnStr))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT Title, Author, Category, Price FROM Books WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            string price = Convert.ToDecimal(dr["Price"])
                                .ToString("0.00", CultureInfo.InvariantCulture);

                            litDetails.Text =
                                "<strong>Title:</strong> " + HttpUtility.HtmlEncode(dr["Title"].ToString()) + "<br />" +
                                "<strong>Author:</strong> " + HttpUtility.HtmlEncode(dr["Author"].ToString()) + "<br />" +
                                "<strong>Category:</strong> " + HttpUtility.HtmlEncode(dr["Category"].ToString()) + "<br />" +
                                "<strong>Price:</strong> " + price;
                        }
                        else
                        {
                            litDetails.Text = "";
                            lblMessage.Text = "Ce livre est introuvable. Il a peut-être déjà été supprimé.";
                        }
                    }
                }
            }
            catch (Exception)
            {
                litDetails.Text = "";
                lblMessage.Text = "Impossible de charger le livre. Veuillez réessayer.";
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            int id;
            if (!TryGetId(out id))
            {
                lblMessage.Text = "Identifiant invalide. Retournez à la liste et choisissez un livre.";
                return;
            }

            try
            {
                int rows;
                using (SqlConnection con = new SqlConnection(ConnStr))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Books WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                    con.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                if (rows == 0)
                {
                    litDetails.Text = "";
                    lblMessage.Text = "Ce livre est introuvable. Il a peut-être déjà été supprimé.";
                    return;
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Une erreur est survenue lors de la suppression. Veuillez réessayer.";
                return;
            }

            Response.Redirect("ViewBooks.aspx");
        }
    }
}