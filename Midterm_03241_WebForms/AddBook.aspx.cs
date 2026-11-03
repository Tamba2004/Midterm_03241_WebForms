using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace Midterm_03241_WebForms
{
    public partial class AddBook : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "";

            // 1. Champs obligatoires (validateurs de la page)
            if (!Page.IsValid)
                return;

            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();
            string category = txtCategory.Text.Trim();

            // 2. Longueurs maximales (comme dans la table)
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

            // 3. Prix : nombre valide, positif, 2 décimales maximum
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

            // 4. Insertion avec requête paramétrée
            try
            {
                string cs = ConfigurationManager.ConnectionStrings["ExamDB"].ConnectionString;

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Books (Title, Author, Category, Price) " +
                    "VALUES (@Title, @Author, @Category, @Price)", con))
                {
                    cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = title;
                    cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 50).Value = author;
                    cmd.Parameters.Add("@Category", SqlDbType.NVarChar, 50).Value = category;

                    SqlParameter pPrice = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
                    pPrice.Precision = 10;
                    pPrice.Scale = 2;
                    pPrice.Value = price;

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                lblMessage.Text = "Une erreur est survenue lors de l'enregistrement du livre. Veuillez réessayer.";
                return;
            }

            // 5. Retour à la liste après succès
            Response.Redirect("ViewBooks.aspx");
        }
    }
}