<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SupplierDashboard.aspx.cs" Inherits="SPC_System.SupplierDashboard" Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Supplier Portal | SPC System</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        :root { --sidebar-width: 260px; --primary-color: #00b894; --bg-light: #f8f9fa; }
        body { background-color: var(--bg-light); font-family: 'Segoe UI', sans-serif; }
        .sidebar { width: var(--sidebar-width); height: 100vh; position: fixed; background: #2d3436; color: white; }
        .sidebar-header { padding: 20px; text-align: center; background: #222728; }
        .nav-btn { width: 100%; border: none; background: none; color: #b2bec3; padding: 15px 25px; text-align: left; }
        .active-tab { background: var(--primary-color) !important; color: white !important; font-weight: bold; }
        .main-content { margin-left: var(--sidebar-width); padding: 30px; }
        .header-bar { display: flex; justify-content: space-between; background: white; padding: 20px; border-radius: 12px; box-shadow: 0 4px 6px rgba(0,0,0,0.05); margin-bottom: 20px; }
        .glass-card { background: white; border-radius: 15px; box-shadow: 0 8px 20px rgba(0,0,0,0.06); padding: 20px; }
        .btn-action { background: var(--primary-color); color: white; border: none; border-radius: 5px; padding: 5px 15px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="sm1" runat="server" />
        
        <div class="sidebar">
            <div class="sidebar-header"><h4>SPC SUPPLY</h4></div>
            <div class="nav-container mt-3">
                <asp:Button runat="server" ID="btnTab1" Text="Open Tenders" CommandArgument="0" OnClick="SwitchTab" CssClass="nav-btn active-tab" />
                <asp:Button runat="server" ID="btnTab2" Text="My Proposals" CommandArgument="1" OnClick="SwitchTab" CssClass="nav-btn" />
                <hr class="mx-3 opacity-25" />
                <asp:LinkButton ID="btnLogout" runat="server" OnClick="btnLogout_Click" CssClass="nav-btn text-danger">Logout</asp:LinkButton>
            </div>
        </div>

        <div class="main-content">
            <asp:UpdatePanel ID="upMain" runat="server" UpdateMode="Conditional" ChildrenAsTriggers="true">
                <ContentTemplate>
                    <div class="header-bar">
                        <h3><asp:Label ID="lblSupplierLicense" runat="server" /></h3>
                        <span class="badge bg-success p-2">Status: Active</span>
                    </div>

                    <asp:MultiView ID="mvSupplier" runat="server">
                        <asp:View ID="vwOpenTenders" runat="server">
                            <div class="glass-card">
                                <asp:GridView ID="gvOpenTenders" runat="server" DataKeyNames="TenderID" OnRowCommand="gvOpenTenders_RowCommand" CssClass="table mb-0" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:BoundField DataField="TenderID" HeaderText="ID" />
                                        <asp:TemplateField HeaderText="Drug Name">
                                            <ItemTemplate><%# GetDrugName(Eval("DrugID")) %></ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="RequestedQuantity" HeaderText="Qty Needed" />
                                        <asp:TemplateField HeaderText="Your Bid">
                                            <ItemTemplate>
                                                <div class="input-group input-group-sm">
                                                    <asp:TextBox ID="txtOfferPrice" runat="server" CssClass="form-control" placeholder="Price" />
                                                    <asp:TextBox ID="txtOfferQty" runat="server" CssClass="form-control" placeholder="Qty" />
                                                    <asp:Button runat="server" Text="Bid" CommandName="SubmitProposal" CommandArgument='<%# Container.DataItemIndex %>' CssClass="btn-action" />
                                                </div>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </asp:View>

                        <asp:View ID="vwMyProposals" runat="server">
                            <div class="glass-card">
                                <asp:GridView ID="gvMyProposals" runat="server" CssClass="table mb-0" AutoGenerateColumns="false" EmptyDataText="No proposals found.">
                                    <Columns>
    <asp:BoundField DataField="ProposalID" HeaderText="ID" />
    <asp:BoundField DataField="TenderID" HeaderText="Tender" />
    <asp:BoundField DataField="OfferedPrice" HeaderText="Price" DataFormatString="{0:F2}" />
    <asp:BoundField DataField="Quantity" HeaderText="Qty" />
    <asp:BoundField DataField="Status" HeaderText="Status" />
    <asp:BoundField DataField="ProposalDate" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd}" />
</Columns>
                                </asp:GridView>
                            </div>
                        </asp:View>
                    </asp:MultiView>
                </ContentTemplate>
            </asp:UpdatePanel>
        </div>
    </form>
</body>
</html>