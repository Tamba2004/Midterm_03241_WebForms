using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Midterm_03241_WebForms
{
    public partial class EditBook : System.Web.UI.Page
    {
        private string ConnStr
        {
            get { return ConfigurationManager.ConnectionStrings["ExamDB"].ConnectionString; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadBook();
            }
        }

       
        private bool TryGetId(out int id)
        {
            return int.TryParse(Request.QueryString["id"], out id) && id > 0;
        }

        private void ShowNotFound(string message)
        {
            lblMessage.Text = message;
            txtTitle.Enabled = false;
            txtAuthor.Enabled = false;
            txtCategory.Enabled = false;
            txtPrice.Enabled = false;
            btnSave.Enabled = false;
        }

        private void LoadBook()
        {
            int id;
            if (!TryGetId(out id))
            {
                ShowNotFound("Identifiant invalide. Retournez à la liste et choisissez un livre.");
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
                            txtTitle.Text = dr["Title"].ToString();
                            txtAuthor.Text = dr["Author"].ToString();
                            txtCategory.Text = dr["Category"].ToString();
                            txtPrice.Text = Convert.ToDecimal(dr["Price"])
                                .ToString("0.00", CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            ShowNotFound("Ce livre est introuvable. Il a peut-être été supprimé.");
                        }
                    }
                }
            }
            catch (Exception)
            {
                ShowNotFound("Impossible de charger le livre. Veuillez réessayer.");
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            if (!Page.IsValid)
                return;

            int id;
            if (!TryGetId(out id))
            {
                lblMessage.Text = "Identifiant invalide. Retournez à la liste et choisissez un livre.";
                return;
            }

            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string category = txtCategory.Text.Trim();

            if (title.Length > 100)
            {
                lblMessage.Text = "Le titre ne doit pas dépasser 100 caractères.";
                return;
            }
            if (author.Length > 50)
            {
                lblMessage.Text = "L'auteur ne doit pas dépasser 50 caractères.";
                return;
            }
            if (category.Length > 50)
            {
                lblMessage.Text = "La catégorie ne doit pas dépasser 50 caractères.";
                return;
            }

            decimal price;
            string priceText = txtPrice.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out price))
            {
                lblMessage.Text = "Le prix doit être un nombre valide (exemple : 29.99).";
                return;
            }
            if (price < 0 || price >= 100000000)
            {
                lblMessage.Text = "Le prix doit être compris entre 0 et 99999999.99.";
                return;
            }
            price = Math.Round(price, 2);

            try
            {
                int rows;
                using (SqlConnection con = new SqlConnection(ConnStr))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Books SET Title = @Title, Author = @Author, " +
                    "Category = @Category, Price = @Price WHERE Id = @Id", con))
                {
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = title;
                    cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 50).Value = author;
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;

                    SqlParameter pPrice = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
                    pPrice.Precision = 10;
                    pPrice.Scale = 2;
                    pPrice.Value = price;

                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

                    con.Open();
                    rows = cmd.ExecuteNonQuery();
                }

                if (rows == 0)
                {
                    ShowNotFound("Ce livre est introuvable. Il a peut-être été supprimé.");
                    return;
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Une erreur est survenue lors de la modification. Veuillez réessayer.";
                return;
            }

            Response.Redirect("ViewBooks.aspx");
        }
    }
}