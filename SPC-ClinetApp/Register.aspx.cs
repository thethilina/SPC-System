using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Web.UI;

namespace SPC_System
{
    public partial class Register : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        protected void btnRegister_Click(object sender, EventArgs e)
        {
       
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text) || string.IsNullOrWhiteSpace(txtLicense.Text))
            {
                lblStatus.Text = "Please fill in all fields.";
                lblStatus.ForeColor = System.Drawing.Color.Red;
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(PostSupplierData));
        }

        private async Task PostSupplierData()
        {
           
            var supplierData = new
            {
                SupplierName = txtSupplierName.Text.Trim(),
                LicenseNumber = txtLicense.Text.Trim(),
                ContactInfo = txtContact.Text.Trim(),
                Password = txtPassword.Text.Trim()
            };

            string json = JsonConvert.SerializeObject(supplierData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await client.PostAsync("https://localhost:44360/api/suppliers/register", content);

                if (response.IsSuccessStatusCode)
                {
                    lblStatus.Text = "Registration Successful! Redirecting...";
                    lblStatus.ForeColor = System.Drawing.Color.Green;

                 
                    Response.AddHeader("REFRESH", "2;URL=Home.aspx");
                }
                else
                {
                    lblStatus.Text = "Error: Registration failed. License might already exist.";
                    lblStatus.ForeColor = System.Drawing.Color.Red;
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = "API Error: " + ex.Message;
                lblStatus.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}