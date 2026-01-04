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
    public partial class PlantManagerDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
     
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            if (!IsPostBack)
            {
                RegisterAsyncTask(new PageAsyncTask(LoadInitialData));
            }
        }

        private async Task LoadInitialData()
        {
            try
            {
         
                var drugData = await client.GetStringAsync("https://localhost:44389/api/drugs/all");
                DataTable dtDrugs = JsonConvert.DeserializeObject<DataTable>(drugData);
                ddlPlantDrugs.DataSource = dtDrugs;
                ddlPlantDrugs.DataBind();
                ddlPlantDrugs.Items.Insert(0, new ListItem("-- Select Produced Drug --", "0"));

             
                await LoadWarehouseGrid("https://localhost:44389/api/inventory/all");
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Initial Load Error: {ex.Message}');", true);
            }
        }

        private async Task LoadWarehouseGrid(string url)
        {
            var stockData = await client.GetStringAsync(url);
            gvWarehouseSnapshot.DataSource = JsonConvert.DeserializeObject<DataTable>(stockData);
            gvWarehouseSnapshot.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtSearchStock.Text.Trim();

            RegisterAsyncTask(new PageAsyncTask(async () => {
                try
                {
                  
                    string url = string.IsNullOrEmpty(query)
                        ? "https://localhost:44389/api/inventory/all"
                        : $"https://localhost:44389/api/inventory/check-stock?drugName={Uri.EscapeDataString(query)}";

                    var response = await client.GetAsync(url);

                    if (response.IsSuccessStatusCode)
                    {
                        var jsonString = await response.Content.ReadAsStringAsync();
                        DataTable dt = JsonConvert.DeserializeObject<DataTable>(jsonString);

                        gvWarehouseSnapshot.DataSource = dt;
                        gvWarehouseSnapshot.DataBind();
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                      
                        gvWarehouseSnapshot.DataSource = null;
                        gvWarehouseSnapshot.DataBind();
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Search Error: {ex.Message}');", true);
                }
            }));
        }

        protected void btnShipToWarehouse_Click(object sender, EventArgs e)
        {
            if (ddlPlantDrugs.SelectedValue == "0" || string.IsNullOrEmpty(txtPlantQty.Text))
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "warn", "alert('Select drug and quantity first!');", true);
                return;
            }

            RegisterAsyncTask(new PageAsyncTask(async () => {
                try
                {
                    var payload = new
                    {
                        DrugID = int.Parse(ddlPlantDrugs.SelectedValue),
                        Quantity = int.Parse(txtPlantQty.Text)
                    };
                    var content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
                    var response = await client.PutAsync("https://localhost:44389/api/inventory/add-stock", content);

                    if (response.IsSuccessStatusCode)
                    {
                        txtPlantQty.Text = "";
                        await LoadWarehouseGrid("https://localhost:44389/api/inventory/all");
                        ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('Stock dispatched to SPC Warehouse!');", true);
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Shipment Error: {ex.Message}');", true);
                }
            }));
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchStock.Text = "";
            RegisterAsyncTask(new PageAsyncTask(() => LoadWarehouseGrid("https://localhost:44389/api/inventory/all")));
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Home.aspx");
        }
    }
}