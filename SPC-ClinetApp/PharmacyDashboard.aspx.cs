using System;
using System.Data;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;

namespace SPC_System
{
    public partial class PharmacyDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();
        private const int PHARMACY_ID = 1;

        protected void Page_Load(object sender, EventArgs e)
        {
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            if (!IsPostBack)
            {
                mvPharmacy.ActiveViewIndex = 0;
                RegisterAsyncTask(new PageAsyncTask(LoadCatalogData));
            }
        }

        private async Task LoadCatalogData()
        {
            try
            {
                string query = txtSearchDrug.Text.Trim();
                string url = string.IsNullOrEmpty(query)
                    ? "https://localhost:44389/api/drugs/all"
                    : $"https://localhost:44373/api/drugs/search?name={query}";

                var response = await client.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    DataTable dt = JsonConvert.DeserializeObject<DataTable>(json);
                    gvDrugResults.DataSource = dt;
                    gvDrugResults.DataBind();
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Error: " + ex.Message); }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(LoadCatalogData));
        }

        protected void gvDrugResults_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Order")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int drugID = Convert.ToInt32(gvDrugResults.Rows[index].Cells[0].Text);
                TextBox txtQty = (TextBox)gvDrugResults.Rows[index].FindControl("txtQty");

                int qty;
                if (!int.TryParse(txtQty.Text, out qty)) qty = 1;

                RegisterAsyncTask(new PageAsyncTask(async () => {
                    try
                    {
                        var orderObj = new { PharmacyID = PHARMACY_ID, DrugID = drugID, Quantity = qty };
                        var content = new StringContent(JsonConvert.SerializeObject(orderObj), Encoding.UTF8, "application/json");
                        var response = await client.PostAsync("https://localhost:44373/api/orders/place", content);

                        if (response.IsSuccessStatusCode)
                            ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('Order Placed Successfully!');", true);
                        else
                            ScriptManager.RegisterStartupScript(this, GetType(), "fail", "alert('Order Failed: " + response.StatusCode + "');", true);
                    }
                    catch (Exception ex) { ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('Connection Error: " + ex.Message + "');", true); }
                }));
            }
        }

        protected void SwitchTab(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int viewIndex = int.Parse(btn.CommandArgument);
            mvPharmacy.ActiveViewIndex = viewIndex;

            btnTab1.CssClass = (viewIndex == 0) ? "nav-btn active-tab" : "nav-btn";
            btnTab2.CssClass = (viewIndex == 1) ? "nav-btn active-tab" : "nav-btn";

            if (viewIndex == 1)
            {
               
                RegisterAsyncTask(new PageAsyncTask(LoadOrderHistory));
            }
        }

       
        private async Task LoadOrderHistory()
        {
            try
            {
                var response = await client.GetStringAsync("https://localhost:44360/api/orders");
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(response);

                if (dt != null)
                {
                    DataView dv = new DataView(dt);
                
                    dv.RowFilter = "Status <> 'Received' AND Status <> 'Delivered'";

                    gvOrderHistory.DataSource = dv;
                    gvOrderHistory.DataBind();
                }
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("Error: " + ex.Message); }
        }

        protected void gvOrderHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "MarkReceived")
            {
                string orderId = e.CommandArgument.ToString();

                RegisterAsyncTask(new PageAsyncTask(async () => {
                    try
                    {
                        string statusValue = "Received";
                        var content = new StringContent(JsonConvert.SerializeObject(statusValue), Encoding.UTF8, "application/json");
                        var response = await client.PutAsync($"https://localhost:44360/api/orders/update-status/{orderId}", content);

                        if (response.IsSuccessStatusCode)
                        {
                            await LoadOrderHistory(); 
                            ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('Order #" + orderId + " marked as Received!');", true);
                        }
                    }
                    catch (Exception ex) { ScriptManager.RegisterStartupScript(this, GetType(), "err", "alert('Connection Error: " + ex.Message + "');", true); }
                }));
            }
        }

        protected void btnRefreshHistory_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(LoadOrderHistory));
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Home.aspx");
        }
    }
}