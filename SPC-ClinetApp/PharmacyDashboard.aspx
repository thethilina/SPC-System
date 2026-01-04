<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PharmacyDashboard.aspx.cs" Inherits="SPC_System.PharmacyDashboard" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SPC | Pharmacy Dashboard</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        :root { --spc-navy: #003366; --spc-blue: #004a99; --accent: #2ecc71; --bg-light: #f8f9fa; }
        body { background: var(--bg-light); font-family: 'Segoe UI', sans-serif; }
        .sidebar { width: 280px; height: 100vh; background: var(--spc-navy); color: white; position: fixed; box-shadow: 4px 0 10px rgba(0,0,0,0.1); }
        .sidebar-brand { padding: 30px 25px; border-bottom: 1px solid rgba(255,255,255,0.1); }
        .nav-btn { width: 100%; border: none; background: none; color: #b8c7ce; padding: 15px 25px; text-align: left; transition: 0.3s; font-weight: 600; }
        .nav-btn:hover, .active-tab { background: rgba(255,255,255,0.1); color: white; border-left: 4px solid var(--accent); }
        .main-content { margin-left: 280px; padding: 40px; }
        .card-modern { background: white; border-radius: 12px; padding: 25px; box-shadow: 0 4px 12px rgba(0,0,0,0.03); border: 1px solid #eee; }
        .grid-header { background: var(--spc-navy) !important; color: white !important; font-weight: 600 !important; }
        .btn-order { background: var(--accent); color: white; font-weight: 600; border-radius: 6px; border: none; padding: 6px 18px; transition: 0.3s; }
        .btn-order:hover { background: #27ae60; transform: translateY(-1px); }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="sidebar d-flex flex-column">
            <div class="sidebar-brand">
                <h4 class="fw-bold m-0 text-white">PHARMACY <span style="color:var(--accent)">PORTAL</span></h4>
                <small class="text-white-50">Authorized Dispenser</small>
            </div>
            <asp:Button ID="btnTab1" runat="server" Text="🛒 Order Supplies" CssClass="nav-btn active-tab" OnClick="SwitchTab" CommandArgument="0" />
            <asp:Button ID="btnTab2" runat="server" Text="📦 My Orders" CssClass="nav-btn" OnClick="SwitchTab" CommandArgument="1" />
            <div class="mt-auto p-4">
                <asp:LinkButton ID="btnLogout" runat="server" CssClass="text-danger fw-bold text-decoration-none" OnClick="btnLogout_Click">
                    <i class="fa fa-power-off me-2"></i>Logout
                </asp:LinkButton>
            </div>
        </div>

        <div class="main-content">
            <asp:MultiView ID="mvPharmacy" runat="server" ActiveViewIndex="0">
                
                <asp:View ID="vwMarket" runat="server">
                    <h2 class="fw-bold mb-4" style="color: var(--spc-navy)">Drug Catalog</h2>
                    
                    <div class="card-modern mb-4">
                        <div class="row g-2">
                            <div class="col-md-9">
                                <div class="input-group">
                                    <span class="input-group-text bg-white border-end-0"><i class="fa fa-search text-muted"></i></span>
                                    <asp:TextBox ID="txtSearchDrug" runat="server" CssClass="form-control border-start-0 ps-0" placeholder="Search by drug name..."></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary w-100 fw-bold" OnClick="btnSearch_Click" />
                            </div>
                        </div>
                    </div>

                    <div class="card-modern">
                <asp:GridView ID="gvDrugResults" runat="server" CssClass="table table-hover align-middle border-0" AutoGenerateColumns="false" OnRowCommand="gvDrugResults_RowCommand">
    <Columns>
        <asp:BoundField DataField="DrugID" HeaderText="ID" />
        <asp:BoundField DataField="DrugName" HeaderText="Medicine" ItemStyle-Font-Bold="true" />
        <asp:TemplateField HeaderText="Quantity">
            <ItemTemplate>
                <asp:TextBox ID="txtQty" runat="server" TextMode="Number" CssClass="form-control form-control-sm" style="width:80px" Text="1"></asp:TextBox>
            </ItemTemplate>
        </asp:TemplateField>
        <asp:TemplateField>
            <ItemTemplate>
                <asp:Button runat="server" Text="Order" CommandName="Order" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn btn-success btn-sm" />
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
    <HeaderStyle CssClass="grid-header" />
</asp:GridView>
                    </div>
                </asp:View>
<asp:View ID="vwOrders" runat="server">
    <div class="d-flex justify-content-between align-items-center mb-4">
        <div>
            <h2 class="fw-bold m-0" style="color: var(--spc-navy)">Incoming Shipments</h2>
            <small class="text-muted">Showing all orders not yet marked as Received</small>
        </div>
        <asp:LinkButton ID="btnRefreshHistory" runat="server" CssClass="btn btn-outline-primary btn-sm rounded-pill" OnClick="btnRefreshHistory_Click">
            <i class="fa fa-sync-alt me-1"></i>Refresh List
        </asp:LinkButton>
    </div>

    <div class="card-modern">
        <asp:GridView ID="gvOrderHistory" runat="server" CssClass="table table-hover align-middle border-0" 
            AutoGenerateColumns="false" OnRowCommand="gvOrderHistory_RowCommand">
            <Columns>
                <asp:BoundField DataField="OrderID" HeaderText="Order ID" />
                <asp:BoundField DataField="DrugName" HeaderText="Medicine" />
                <asp:BoundField DataField="Quantity" HeaderText="Qty" />
                <asp:TemplateField HeaderText="Current Status">
                    <ItemTemplate>
                        <span class="badge bg-warning text-dark"><%# Eval("Status") %></span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Right">
                    <ItemTemplate>
                        <asp:LinkButton runat="server" ID="btnMarkReceived" 
                            CommandName="MarkReceived" 
                            CommandArgument='<%# Eval("OrderID") %>' 
                            CssClass="btn btn-sm btn-success fw-bold text-decoration-none shadow-sm">
                            <i class="fa fa-truck-loading me-1"></i>Mark as Received
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
            <HeaderStyle CssClass="grid-header" />
            <EmptyDataTemplate>
                <div class="p-5 text-center text-muted">
                    <i class="fa fa-check-circle fa-3x text-success mb-3"></i>
                    <p class="fw-bold">No Pending Shipments</p>
                    <small>All orders have been successfully received into inventory.</small>
                </div>
            </EmptyDataTemplate>
        </asp:GridView>
    </div>
</asp:View>

            </asp:MultiView>
        </div>
    </form>
</body>
</html>