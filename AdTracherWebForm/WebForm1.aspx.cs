using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AdTracherWebForm
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
          
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string confirm = confirmpas.Text.Trim();

           
            if (IsValidSignUp(username, password))
            {
                if (AddUserToDatabase(username, password))
                {
                   
                    ShowSuccessMessage("User registered successfully!");

                   
                    Response.Redirect("Default.aspx");
                }
                else
                {
                    
                    ShowErrorMessage("Error registering user. Please try again.");
                }
            }
            else
            {
                ShowErrorMessage("Please enter valid details for signup.");
            }
        }

        private bool IsValidSignUp(string username, string password)
        {
          
            return !string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password) ;
        }

        private bool AddUserToDatabase(string username, string password)
        {
           
            string connectionString = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\dhanu\\OneDrive\\Documents\\Project.mdf;Integrated Security=True;Connect Timeout=30;";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "INSERT INTO users (username, password) VALUES (@username, @password)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);
                    

                    int rowsAffected = command.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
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
    }

}