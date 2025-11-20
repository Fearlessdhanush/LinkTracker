using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AdTracherWebForm
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\dhanu\\OneDrive\\Documents\\pt.mdf;Integrated Security=True;Connect Timeout=30;";
   

        protected void btnSubmit_Click1(object sender, EventArgs e)
        {
            string idStr, title;
            idStr=txtID.Text;
            title=txtTitle.Text;
      
            if (int.TryParse(idStr, out int id))
            {
                if (InsertDataIntoDatabase(id, title))
                {
                    ShowSuccessMessage("Data added successfully!");
                }
                else
                {
                    ShowErrorMessage("Error adding data to the database. Please try again.");
                }
            }
            else
            {
                ShowErrorMessage("Invalid ID format. Please enter a valid number.");
            }
        }

        private bool InsertDataIntoDatabase(int id, string title)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    string query = "INSERT INTO ads (Id, title, clicks) VALUES (@Id, @title, 0)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", id);
                        command.Parameters.AddWithValue("@title", title);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        private void ShowSuccessMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{message}');", true);
        }

        private void ShowErrorMessage(string message)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{message}');", true);
        }

        protected void btnSubmit_Click2(object sender, EventArgs e)
        {
            string url = txtLink.Text;

            if (IsValidUrl(url))
            {

                ClientScript.RegisterStartupScript(this.GetType(), "openNewTab", $"window.open('{url}', '_blank');", true);
                string idStr = txtID.Text;
                if (int.TryParse(idStr, out int id))
                {
                    IncrementClicksCount(id);
                    
                }
                else
                {
                    ShowErrorMessage("Invalid ID format. Please enter a valid number.");
                }
            }
            else
            {
                ShowErrorMessage("Invalid URL format. Please enter a valid URL.");
            }
        }

        private bool IsValidUrl(string url)
        {
            return Uri.TryCreate(url, UriKind.Absolute, out _);
        }

        protected void btnSubmit_Click3(object sender, EventArgs e)
        {
            string idStr = txtID.Text;
            if (int.TryParse(idStr, out int id))
            {
                string details = GetDetailsFromDatabase(id);

                if (!string.IsNullOrEmpty(details))
                {
                    ShowDetails(details);
                }
                else
                {
                    ShowErrorMessage("Details not found for the specified ID.");
                }
            }
            else
            {
                ShowErrorMessage("Invalid ID format. Please enter a valid number.");
            }
        }

        private string GetDetailsFromDatabase(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    string query = "SELECT title, clicks FROM ads WHERE Id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string title = reader["title"].ToString();
                                string clicks = reader["clicks"].ToString();
                                return $"Title: {title}, Clicks: {clicks}";
                            }
                            else
                            {
                                return string.Empty; 
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
        }

        private void ShowDetails(string details)
        {
            ClientScript.RegisterStartupScript(this.GetType(), "showDetails", $"alert('{details}');", true);
        }

        private bool IncrementClicksCount(int id)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    string query = "UPDATE ads SET clicks = ISNULL(clicks, 0) + 1 WHERE Id = @id";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        protected void btnSubmit_Click4(object sender, EventArgs e)
        {
            txtID.Text = string.Empty;
            txtTitle.Text = string.Empty;
            txtLink.Text = string.Empty;
        }
    }

}