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
    public partial class SupplierDashboard : System.Web.UI.Page
    {
        private static readonly HttpClient client = new HttpClient();

        protected void Page_Load(object sender, EventArgs e)
        {
      
            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

            if (!IsPostBack)
            {
                if (Session["UserID"] == null || Session["SupplierID"] == null)
                {
                    Response.Redirect("Home.aspx");
                    return;
                }

              
                lblSupplierLicense.Text = Session["SupplierName"]?.ToString() ?? "Supplier Portal";
                mvSupplier.ActiveViewIndex = 0;
                RegisterAsyncTask(new PageAsyncTask(LoadOpenTenders));
            }
        }

        private async Task LoadOpenTenders()
        {
            try
            {
                var response = await client.GetStringAsync("https://localhost:44360/api/tenders/open");
                gvOpenTenders.DataSource = JsonConvert.DeserializeObject<DataTable>(response);
                gvOpenTenders.DataBind();
                upMain.Update(); 
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine(ex.Message); }
        }

        protected void gvOpenTenders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "SubmitProposal")
            {
                int index = Convert.ToInt32(e.CommandArgument);
                int tenderID = Convert.ToInt32(gvOpenTenders.DataKeys[index].Value);

                GridViewRow row = gvOpenTenders.Rows[index];
                TextBox txtPrice = (TextBox)row.FindControl("txtOfferPrice");
                TextBox txtQty = (TextBox)row.FindControl("txtOfferQty");

                if (txtPrice != null && txtQty != null && !string.IsNullOrEmpty(txtPrice.Text))
                {
                    string priceValue = txtPrice.Text;
                    string qtyValue = txtQty.Text;

                    RegisterAsyncTask(new PageAsyncTask(() => SubmitProposalAsync(tenderID, priceValue, qtyValue)));
                }
            }
        }

        private async Task SubmitProposalAsync(int tID, string pStr, string qStr)
        {
            try
            {
                
                int sID = int.Parse(Session["SupplierID"].ToString());

                var proposal = new
                {
                    TenderID = tID,
                    SupplierID = sID,
                    OfferedPrice = decimal.Parse(pStr, System.Globalization.CultureInfo.InvariantCulture),
                    Quantity = int.Parse(qStr)
                };

                string json = JsonConvert.SerializeObject(proposal);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var res = await client.PostAsync("https://localhost:44360/api/tender-proposals", content);

                if (res.IsSuccessStatusCode)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "ok", "alert('Bid Submitted Successfully!');", true);
                    await LoadOpenTenders();
                }
                else
                {
                    string error = await res.Content.ReadAsStringAsync();
                    ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Submission Failed: {error.Replace("'", "")}');", true);
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "ge", $"alert('Error: {ex.Message}');", true);
            }
        }

        private async Task LoadMyProposals()
        {
            try
            {
               
                string sID = Session["SupplierID"]?.ToString();
                if (string.IsNullOrEmpty(sID)) return;

                string url = $"https://localhost:44360/api/tender-proposals/by-supplier/{sID}";
                var response = await client.GetAsync(url);

                if (response.IsSuccessStatusCode)
                {
                    string json = await response.Content.ReadAsStringAsync();
                    var data = JsonConvert.DeserializeObject(json);

                    gvMyProposals.DataSource = data;
                    gvMyProposals.DataBind();

                    upMain.Update(); 
                }
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "err", $"alert('Load Error: {ex.Message}');", true);
            }
        }

        protected void SwitchTab(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            int idx = int.Parse(b.CommandArgument);
            mvSupplier.ActiveViewIndex = idx;

            btnTab1.CssClass = "nav-btn" + (idx == 0 ? " active-tab" : "");
            btnTab2.CssClass = "nav-btn" + (idx == 1 ? " active-tab" : "");

            if (idx == 0)
                RegisterAsyncTask(new PageAsyncTask(LoadOpenTenders));
            else
                RegisterAsyncTask(new PageAsyncTask(LoadMyProposals));

            upMain.Update();
        }

        public string GetDrugName(object id)
        {
            try
            {
                
                var res = client.GetAsync($"https://localhost:44389/api/drugs/get/{id}").Result;
                dynamic d = JsonConvert.DeserializeObject(res.Content.ReadAsStringAsync().Result);
                return d.DrugName;
            }
            catch { return "Drug ID: " + id; }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Home.aspx");
        }
    }
}