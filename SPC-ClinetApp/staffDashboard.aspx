<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="staffDashboard.aspx.cs" Inherits="SPC_System.StaffDashboard" Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>SPC | Command Center</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        :root { --spc-navy: #003366; --spc-blue: #004a99; --accent: #00d2ff; }
        body { background: #f4f7f6; font-family: 'Segoe UI', sans-serif; }
        .sidebar { width: 280px; height: 100vh; background: var(--spc-navy); color: white; position: fixed; }
        .nav-btn { width: 100%; border: none; background: none; color: #b8c7ce; padding: 15px 25px; text-align: left; transition: 0.3s; font-weight: 600; }
        .nav-btn:hover, .active-tab { background: rgba(255,255,255,0.1); color: white; border-left: 4px solid var(--accent); }
        .main { margin-left: 280px; padding: 40px; }
        .stat-card { background: white; border-radius: 15px; padding: 20px; box-shadow: 0 4px 20px rgba(0,0,0,0.05); border: none; }
        .grid-header { background: var(--spc-navy) !important; color: white !important; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
       <div class="sidebar d-flex flex-column">
    <div class="p-4 mb-3"><h3 class="fw-bold">SPC Staff</h3></div>
    
    <asp:Button ID="btnTab1" runat="server" Text="📦 Inventory Hub" CssClass="nav-btn" OnClick="SwitchTab" CommandArgument="0" />
    <asp:Button ID="btnTab2" runat="server" Text="🛒 Pharmacy Orders" CssClass="nav-btn" OnClick="SwitchTab" CommandArgument="1" />
    <asp:Button ID="btnTab3" runat="server" Text="📜 Procurement & Tenders" CssClass="nav-btn" OnClick="SwitchTab" CommandArgument="2" />
    <asp:Button ID="btnTab4" runat="server" Text="🤝 Review Proposals" CssClass="nav-btn" OnClick="SwitchTab" CommandArgument="3" />

    <div class="mt-auto p-3">
        <asp:LinkButton ID="btnLogout" runat="server" CssClass="nav-btn text-danger border-top border-secondary pt-3" OnClick="btnLogout_Click">
            <i class="fa fa-sign-out-alt me-2"></i> Logout System
        </asp:LinkButton>
    </div>
</div>

        <div class="main">
            <asp:MultiView ID="mvDashboard" runat="server" ActiveViewIndex="0">
                
           <asp:View ID="vwInventory" runat="server">
    <h2 class="fw-bold mb-4">Inventory Management</h2>

    <div class="row">
        <div class="col-md-6">
            <div class="stat-card mb-4">
                <h5 class="fw-bold"><i class="fa fa-plus-circle me-2"></i>1. Register New Drug Type</h5>
                <p class="small text-muted">Add a drug to the system before adding stock.</p>
                <div class="mb-2">
                    <asp:TextBox ID="txtAddDrugName" runat="server" CssClass="form-control mb-2" placeholder="Drug Name (e.g. Paracetamol)"></asp:TextBox>
                    <asp:TextBox ID="txtAddDrugType" runat="server" CssClass="form-control mb-2" placeholder="Type (e.g. Tablet / Syrup)"></asp:TextBox>
                    <asp:Button ID="btnAddDrug" runat="server" Text="Register Drug Type" CssClass="btn btn-primary w-100" OnClick="btnAddDrug_Click" />
                </div>
            </div>
        </div>

        <div class="col-md-6">
            <div class="stat-card mb-4">
                <h5 class="fw-bold"><i class="fa fa-truck-loading me-2"></i>2. Add Physical Stock</h5>
                <p class="small text-muted">Select a registered drug and enter quantity.</p>
                <div class="mb-2">
                    <asp:DropDownList ID="ddlDrugList" runat="server" CssClass="form-select mb-2" DataTextField="DrugName" DataValueField="DrugID">
                    </asp:DropDownList>
                    <asp:TextBox ID="txtStockQty" runat="server" CssClass="form-control mb-2" placeholder="Quantity to Add" TextMode="Number"></asp:TextBox>
                    <asp:Button ID="btnAddStock" runat="server" Text="Update Inventory" CssClass="btn btn-success w-100" OnClick="btnAddStock_Click" />
                </div>
            </div>
        </div>
    </div>

    <div class="stat-card">
        <div class="d-flex justify-content-between align-items-center mb-3">
            <h5 class="fw-bold mb-0">Warehouse Stock Levels</h5>
            <div class="d-flex gap-2">
                <asp:TextBox ID="txtSearchStock" runat="server" CssClass="form-control" placeholder="Search drug name..."></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-outline-primary" OnClick="btnSearch_Click" />
                <asp:Button ID="btnRefresh" runat="server" Text="Reset" CssClass="btn btn-outline-secondary" OnClick="btnRefresh_Click" />
            </div>
        </div>
        <asp:GridView ID="gvInventory" runat="server" CssClass="table table-hover" AutoGenerateColumns="true">
            <EmptyDataTemplate>
                <div class="p-3 text-center">No stock found matching your search.</div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:View>

                <asp:View ID="vwOrders" runat="server">
                    <h2 class="fw-bold mb-4">Incoming Pharmacy Orders</h2>
                    <div class="stat-card">
                        <asp:GridView ID="gvOrders" runat="server" CssClass="table" AutoGenerateColumns="False" OnRowCommand="gvOrders_RowCommand">
                            <Columns>
                                <asp:BoundField DataField="OrderID" HeaderText="Order ID" />
                                <asp:BoundField DataField="DrugName" HeaderText="Item" />
                                <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                                <asp:BoundField DataField="Status" HeaderText="Status" />
                             <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button runat="server" 
                                CommandName="UpdateStatus" 
                                CommandArgument='<%# Eval("OrderID") %>' 
                                Text='<%# Eval("Status").ToString() == "Delivering" ? "In Transit" : "Dispatch" %>' 
                                CssClass='<%# Eval("Status").ToString() == "Delivering" ? "btn btn-sm btn-secondary" : "btn btn-sm btn-success" %>' 
                                Enabled='<%# Eval("Status").ToString() == "Pending" %>' />

                            <asp:Button runat="server" 
                                CommandName="GoTender" 
                                CommandArgument='<%# Eval("DrugID") %>' 
                                Text="Out of Stock? Tender" 
                                CssClass="btn btn-sm btn-warning" />
                        </ItemTemplate>
                    </asp:TemplateField>
                                                </Columns>
                        </asp:GridView>
                    </div>
                </asp:View>



      <asp:View ID="vwTenders" runat="server">
    <h2 class="fw-bold mb-4">Procurement & Tenders</h2>
    
    <div class="stat-card mb-4 shadow-sm p-4 bg-white rounded">
        <h5 class="mb-3 text-primary"><i class="fa fa-plus-circle me-2"></i>Publish New Tender</h5>
        <div class="row g-3">
            <div class="col-md-5">
                <label class="form-label small fw-bold">Select Drug</label>
                <asp:DropDownList ID="ddlTenderDrugs" runat="server" CssClass="form-select" DataTextField="DrugName" DataValueField="DrugID">
                </asp:DropDownList>
            </div>
            <div class="col-md-3">
                <label class="form-label small fw-bold">Required Quantity</label>
                <asp:TextBox ID="txtTenderQty" runat="server" CssClass="form-control" placeholder="e.g. 500" TextMode="Number"></asp:TextBox>
            </div>
            <div class="col-md-4 d-flex align-items-end">
                <asp:Button ID="btnCreateTender" runat="server" Text="Publish Tender" CssClass="btn btn-dark w-100" OnClick="btnCreateTender_Click" />
            </div>
        </div>
    </div>

    <div class="stat-card shadow-sm p-4 bg-white rounded">
        <h5 class="mb-3 text-success"><i class="fa fa-list-ul me-2"></i>Active Tenders</h5>
        <asp:GridView ID="gvTenders" runat="server" CssClass="table table-striped table-hover mt-2" 
            AutoGenerateColumns="False">
            <Columns>
                <asp:BoundField DataField="TenderID" HeaderText="Tender ID" />
                
                <%-- Fetch Drug Name instead of showing ID --%>
                <asp:TemplateField HeaderText="Drug Name">
                    <ItemTemplate>
                        <%# GetDrugName(Eval("DrugID")) %>
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="RequestedQuantity" HeaderText="Requested Qty" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                
                <asp:TemplateField HeaderText="Actions">
                    <ItemTemplate>
                        <asp:Button ID="btnDirectClose" runat="server" 
                            Text="Close" 
                            CssClass="btn btn-sm btn-outline-danger" 
                            OnClick="btnDirectClose_Click" 
                            CommandArgument='<%# Eval("TenderID") + "|" + Eval("RequestedQuantity") %>'
                            OnClientClick="return confirm('Are you sure you want to close this tender?');"
                            CausesValidation="false" />
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <EmptyDataTemplate>
                <div class="alert alert-info text-center">No active tenders found.</div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:View>

<asp:View ID="vwProposals" runat="server">
    <h2 class="fw-bold mb-4 text-uppercase">Supplier Proposals Overview</h2>
    
    <asp:Repeater ID="rptTenders" runat="server" OnItemDataBound="rptTenders_ItemDataBound">
        <ItemTemplate>
            <div class="card mb-4 shadow-sm border-primary">
                <div class="card-header bg-primary text-white d-flex justify-content-between">
                    <h5 class="mb-0">
                        Tender #<%# Eval("TenderID") %> - <%# GetDrugName(Eval("DrugID")) %>
                    </h5>
                    <span class="fw-bold">Qty Needed: <%# Eval("RequestedQuantity") %></span>
                </div>
                <div class="card-body">
                    <asp:GridView ID="gvProposals" runat="server" AutoGenerateColumns="false" 
                        CssClass="table table-hover border-0" OnRowCommand="gvProposals_RowCommand">
                        <Columns>
                            <asp:BoundField DataField="ProposalID" HeaderText="Prop ID" />
                            <asp:TemplateField HeaderText="Supplier">
                                <ItemTemplate><%# GetSupplierName(Eval("SupplierID")) %></ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="OfferedPrice" HeaderText="Price" DataFormatString="${0:N2}" />
                            <asp:BoundField DataField="Status" HeaderText="Status" />
                            <asp:TemplateField HeaderText="Decision">
    <ItemTemplate>
        <div class="btn-group">
            <asp:LinkButton ID="btnApprove" runat="server" 
                CommandName="Approve" 
                CommandArgument='<%# Eval("ProposalID") %>' 
                CssClass="btn btn-sm btn-success">
                <i class="fa fa-check"></i> Approve
            </asp:LinkButton>
            
            <asp:LinkButton ID="btnReject" runat="server" 
                CommandName="Reject" 
                CommandArgument='<%# Eval("ProposalID") %>' 
                CssClass="btn btn-sm btn-danger">
                <i class="fa fa-times"></i> Reject
            </asp:LinkButton>
        </div>
    </ItemTemplate>
</asp:TemplateField>
                        </Columns>
                        <EmptyDataTemplate>
                            <div class="text-muted italic p-2">No proposals yet for this tender.</div>
                        </EmptyDataTemplate>
                    </asp:GridView>
                </div>
            </div>
        </ItemTemplate>
    </asp:Repeater>
</asp:View> 





            </asp:MultiView>
        </div>
    </form>
</body>
</html>