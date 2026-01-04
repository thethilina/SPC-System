using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web.UI;

namespace SPC_System
{
    public partial class Home : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string role = ddlRole.SelectedValue;
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter all credentials.";
                return;
            }

            if (role == "Supplier")
            {
         
                RegisterAsyncTask(new PageAsyncTask(() => AuthenticateSupplier(username, password)));
            }
            else
            {
          
                AuthenticateInternal(role, username, password);
            }
        }

        private async Task AuthenticateSupplier(string license, string pass)
        {
            var loginObj = new { LicenseNumber = license, Password = pass };
            var content = new StringContent(JsonConvert.SerializeObject(loginObj), Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync("https://localhost:44360/api/suppliers/login", content);

                if (response.IsSuccessStatusCode)
                {
                    
                    string responseData = await response.Content.ReadAsStringAsync();

                 
                    dynamic result = JsonConvert.DeserializeObject(responseData);

                 
                    Session["Role"] = "Supplier";
                    Session["UserID"] = license; 

                 
                    Session["SupplierID"] = result.SupplierID.ToString();
                    Session["SupplierName"] = result.SupplierName.ToString();

                
                    Response.Redirect("SupplierDashboard.aspx", false);
                    Context.ApplicationInstance.CompleteRequest();
                }
                else
                {
                    lblMessage.Text = "Invalid License Number or Password.";
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Login Error: " + ex.Message;
            }
        }

        private void AuthenticateInternal(string role, string user, string pass)
        {
            bool isAuthenticated = false;

          
            switch (role)
            {
                case "Staff":
                    if (user == "spc_staff" && pass == "staff123") isAuthenticated = true;
                    break;
                case "Plant":
                    if (user == "plant_manager" && pass == "plant123") isAuthenticated = true;
                    break;
                case "Pharmacy":
                    if (user == "pharmacy_user" && pass == "pharmacy123") isAuthenticated = true;
                    break;
                default:
                    lblMessage.Text = "Invalid Role Selection.";
                    return;
            }

            if (isAuthenticated)
            {
                Session["Role"] = role;
                Session["UserID"] = user;

              
                Response.Redirect(role + "Dashboard.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid credentials for " + role;
            }
        }
    }
}