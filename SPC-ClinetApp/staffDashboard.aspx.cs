using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using System.Web.UI.WebControls;
using Newtonsoft.Json;
using System.Linq;
using System.Data;

namespace SPC_System
{
    public partial class StaffDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                mvDashboard.ActiveViewIndex = 0;
                RegisterAsyncTask(new PageAsyncTask(LoadAllData));
            }
        }

        private async Task LoadAllData()
        {
            await PopulateDrugDropdown(); 
            await LoadInventory();
            await LoadOrders();
            await LoadOpenTenders();
        }

        protected void SwitchTab(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int viewIndex = int.Parse(btn.CommandArgument);
            mvDashboard.ActiveViewIndex = viewIndex;

            switch (viewIndex)
            {
                case 0: RegisterAsyncTask(new PageAsyncTask(LoadInventory)); break;
                case 1: RegisterAsyncTask(new PageAsyncTask(LoadOrders)); break;
                case 2: RegisterAsyncTask(new PageAsyncTask(LoadOpenTenders)); break;
                case 3: 
                    RegisterAsyncTask(new PageAsyncTask(LoadAllProposalsView));
                    break;
            }
        }
     

        private async Task LoadInventory()
        {
            try
            {
                var stockResp = await client.GetStringAsync("https://localhost:44389/api/inventory/all");
                gvInventory.DataSource = JsonConvert.DeserializeObject<DataTable>(stockResp);
                gvInventory.DataBind();

                var drugResp = await client.GetStringAsync("https://localhost:44389/api/drugs/all");
                DataTable dtDrugs = JsonConvert.DeserializeObject<DataTable>(drugResp);
                ddlDrugList.DataSource = dtDrugs;
                ddlDrugList.DataBind();
                ddlDrugList.Items.Insert(0, new ListItem("-- Select Drug --", "0"));
            }
            catch { }
        }

        protected void btnAddDrug_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                var newDrug = new { DrugName = txtAddDrugName.Text, DrugType = txtAddDrugType.Text };
                var content = new StringContent(JsonConvert.SerializeObject(newDrug), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://localhost:44389/api/drugs/add", content);
                if (response.IsSuccessStatusCode)
                {
                    txtAddDrugName.Text = ""; txtAddDrugType.Text = "";
                    await LoadInventory();
                    await PopulateDrugDropdown();
                }
            }));
        }


        protected void btnAddStock_Click(object sender, EventArgs e)
        {
            if (ddlDrugList.SelectedValue == "0" || string.IsNullOrEmpty(txtStockQty.Text)) return;
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                var stockReq = new { DrugID = int.Parse(ddlDrugList.SelectedValue), Quantity = int.Parse(txtStockQty.Text) };
                var content = new StringContent(JsonConvert.SerializeObject(stockReq), Encoding.UTF8, "application/json");
                await client.PutAsync("https://localhost:44389/api/inventory/add-stock", content);
                txtStockQty.Text = "";
                await LoadInventory();
            }));
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                string query = txtSearchStock.Text.Trim();
                var response = await client.GetStringAsync($"https://localhost:44389/api/inventory/check-stock?drugName={query}");
                gvInventory.DataSource = JsonConvert.DeserializeObject<DataTable>(response);
                gvInventory.DataBind();
            }));
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchStock.Text = "";
            RegisterAsyncTask(new PageAsyncTask(LoadInventory));
        }

       

        private async Task LoadOrders()
        {
            try
            {
                var response = await client.GetStringAsync("https://localhost:44360/api/orders");
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(response);

                if (dt != null)
                {
                    DataView dv = new DataView(dt);

           
                    dv.RowFilter = "Status <> 'Delivered' AND Status <> 'Received'";

                    gvOrders.DataSource = dv;
                    gvOrders.DataBind();
                }
            }
            catch (Exception ex)
            {
         
                System.Diagnostics.Debug.WriteLine("Order Load Error: " + ex.Message);
            }
        }

        protected void gvOrders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandArgument == null || string.IsNullOrEmpty(e.CommandArgument.ToString())) return;
            string arg = e.CommandArgument.ToString();

            if (e.CommandName == "UpdateStatus")
            {
                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    try
                    {
                        var jsonBody = "\"Delivering\"";
                        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                        string url = $"https://localhost:44360/api/orders/update-status/{arg}";
                        var response = await client.PutAsync(url, content);
                        if (response.IsSuccessStatusCode) await LoadOrders();
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "alert", $"alert('Error: {ex.Message}');", true);
                    }
                }));
            }
            else if (e.CommandName == "GoTender")
            {
              
                mvDashboard.ActiveViewIndex = 2;
              
                if (ddlTenderDrugs.Items.FindByValue(arg) != null)
                {
                    ddlTenderDrugs.ClearSelection();
                    ddlTenderDrugs.SelectedValue = arg;
                }
            }
        }


        private async Task PopulateDrugDropdown()
        {
            try
            {
                var response = await client.GetStringAsync("https://localhost:44389/api/drugs/all");
                DataTable dt = JsonConvert.DeserializeObject<DataTable>(response);
                ddlTenderDrugs.DataSource = dt;
                ddlTenderDrugs.DataTextField = "DrugName";
                ddlTenderDrugs.DataValueField = "DrugID";
                ddlTenderDrugs.DataBind();
                ddlTenderDrugs.Items.Insert(0, new ListItem("-- Select Drug --", "0"));
            }
            catch { }
        }

        private async Task LoadOpenTenders()
        {

            try
            {
                var response = await client.GetStringAsync("https://localhost:44360/api/tenders/open");
                gvTenders.DataSource = JsonConvert.DeserializeObject<DataTable>(response);
                gvTenders.DataBind();
            }
            catch { }
        }

        protected void btnCreateTender_Click(object sender, EventArgs e)
        {
            if (ddlTenderDrugs.SelectedValue == "0" || string.IsNullOrEmpty(txtTenderQty.Text)) return;
            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                var newTender = new { DrugID = int.Parse(ddlTenderDrugs.SelectedValue), RequestedQuantity = int.Parse(txtTenderQty.Text), Status = "Open" };
                var content = new StringContent(JsonConvert.SerializeObject(newTender), Encoding.UTF8, "application/json");
                var response = await client.PostAsync("https://localhost:44360/api/tenders", content);
                if (response.IsSuccessStatusCode)
                {
                    txtTenderQty.Text = "";
                    await LoadOpenTenders();
                }
            }));
        }

        public string GetDrugName(object drugId)
        {
            if (drugId == null || string.IsNullOrEmpty(drugId.ToString()))
                return "N/A";

            try
            {
               
                string url = $"https://localhost:44389/api/drugs/get/{drugId}";

              
                var response = client.GetAsync(url).Result;

                if (response.IsSuccessStatusCode)
                {
                    var json = response.Content.ReadAsStringAsync().Result;
          
                    dynamic drug = JsonConvert.DeserializeObject(json);
                    return drug.DrugName;
                }
            }
            catch
            {
                return "Error Loading Name";
            }

            return "Not Found";
        }
        protected void gvTenders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "CloseTender")
            {
                string tenderId = e.CommandArgument.ToString();

                RegisterAsyncTask(new PageAsyncTask(async () =>
                {
                    try
                    {

                        var debugData = new { RequestedQuantity = 700, Status = "Closed" };
                        string jsonBody = JsonConvert.SerializeObject(debugData);
                        string url = $"https://localhost:44360/api/tenders/update-status/{tenderId}";

                     
                        string debugInfo = $"Sending to: {url} | Body: {jsonBody}";
                        ScriptManager.RegisterStartupScript(this, GetType(), "debug", $"alert('DEBUG INFO: {debugInfo}');", true);

           
                        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
                        var response = await client.PutAsync(url, content);

                        if (response.IsSuccessStatusCode)
                        {
                            await LoadOpenTenders();
                        }
                        else
                        {
                            string error = await response.Content.ReadAsStringAsync();
                           
                            ScriptManager.RegisterStartupScript(this, GetType(), "error",
                                $"alert('SERVER REJECTED: {response.StatusCode}\\nDetail: {error}');", true);
                        }
                    }
                    catch (Exception ex)
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "catch", $"alert('C# CRASH: {ex.Message}');", true);
                    }
                }));
            }
        }

        protected void btnDirectClose_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;
            string[] args = btn.CommandArgument.ToString().Split('|');

            if (args.Length < 2) return;

            string tenderId = args[0];
            string actualQty = args[1];

            RegisterAsyncTask(new PageAsyncTask(async () =>
            {
                try
                {

                    var body = new
                    {
                        RequestedQuantity = int.Parse(actualQty),
                        Status = "Closed"
                    };

                    var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");


                    string url = $"https://localhost:44360/api/tenders/{tenderId}";

                    var response = await client.PutAsync(url, content);

                    if (response.IsSuccessStatusCode)
                    {

                        await LoadOpenTenders();


                        ScriptManager.RegisterStartupScript(this, GetType(), "success", "alert('Tender marked as Closed.');", true);
                    }
                    else
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Server error: {response.StatusCode}');", true);
                    }
                }
                catch (Exception ex)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Connection failed: {ex.Message}');", true);
                }
            }));
        }

       
        private async Task LoadAllProposalsView()
        {
            try
            {
         
                rptTenders.DataSource = null;
                rptTenders.DataBind();

            
                var response = await client.GetAsync("https://localhost:44360/api/tenders/open");

                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();

                    if (json == "[]")
                    {
                     
                        return;
                    }

                    DataTable dt = JsonConvert.DeserializeObject<DataTable>(json);
                    rptTenders.DataSource = dt;
                    rptTenders.DataBind();
                }
                else
                {
              
                    string error = await response.Content.ReadAsStringAsync();
                    ScriptManager.RegisterStartupScript(this, GetType(), "apiErr", $"alert('API Error: {response.StatusCode}');", true);
                }
            }
            catch (Exception ex)
            {
              
                ScriptManager.RegisterStartupScript(this, GetType(), "catchErr", $"alert('Connection Error: {ex.Message}');", true);
            }
        }
      
        protected void rptTenders_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                GridView gv = (GridView)e.Item.FindControl("gvProposals");
                string tenderId = DataBinder.Eval(e.Item.DataItem, "TenderID").ToString();

                try
                {
                
                    var resp = client.GetStringAsync($"https://localhost:44360/api/tender-proposals/by-tender/{tenderId}").Result;
                    gv.DataSource = JsonConvert.DeserializeObject<DataTable>(resp);
                    gv.DataBind();
                }
                catch { }
            }
        }

       
        protected void gvProposals_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string propId = e.CommandArgument.ToString();
            string status = (e.CommandName == "Approve") ? "Approved" : "Rejected";

            RegisterAsyncTask(new PageAsyncTask(async () => {
                var body = new { Status = status };
                var content = new StringContent(JsonConvert.SerializeObject(body), Encoding.UTF8, "application/json");

                var resp = await client.PutAsync($"https://localhost:44360/api/tender-proposals/{propId}", content);
                if (resp.IsSuccessStatusCode)
                {
                    await LoadAllProposalsView(); 
                }
            }));
        }

      
        protected string GetSupplierName(object supplierId)
        {
            if (supplierId == null) return "Unknown";
            try
            {
                var res = client.GetAsync($"https://localhost:44360/api/suppliers/get/{supplierId}").Result;
                if (res.IsSuccessStatusCode)
                {
                    dynamic data = JsonConvert.DeserializeObject(res.Content.ReadAsStringAsync().Result);
                    return data.SupplierName;
                }
            }
            catch { }
            return "ID: " + supplierId;
        }




        protected void btnLogout_Click(object sender, EventArgs e)
        {
         
            Session.Clear();
            Session.Abandon();

       
            Response.Redirect("Home.aspx");
        }


    }

}