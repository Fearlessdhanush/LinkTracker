using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace AdTracherWebForm
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\dhanu\\OneDrive\\Documents\\Project.mdf;Integrated Security=True;Connect Timeout=30;";

      
            protected void btnLogin_Click(object sender, EventArgs e)
            {
                string name = txtUsername.Text;
                string password = txtPassword.Text;

                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(password))
                {
                SqlConnection connection = new SqlConnection(connectionstring);
                    
                        connection.Open();

                        string query = "SELECT COUNT(*) FROM users WHERE username=@username AND password=@password";
                        using (SqlCommand command = new SqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@username", name);
                            command.Parameters.AddWithValue("@password", password);

                            int count = (int)command.ExecuteScalar();

                            if (count > 0)
                            {
                        Response.Redirect("WebForm2.aspx");

                    }
                    else
                            { ShowErrorMessage("Invalid username or password.");
                            
                        }
                    }
                }
                else
                {
                    ShowErrorMessage("Please enter both username and password.");
                }
            }

            private void ShowErrorMessage(string message)
            {
              
                ClientScript.RegisterStartupScript(this.GetType(), "alert", $"alert('{message}');", true);
            }

        protected void btnLogin_Click1(object sender, EventArgs e)
        {
            Response.Redirect("WebForm1.aspx");
        }
    }
        

    
}