<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PlantDashboard.aspx.cs" Inherits="SPC_System.PlantManagerDashboard" Async="true" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SPC | Plant Manager Dashboard</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    <style>
        :root { --spc-navy: #003366; --spc-blue: #004a99; --accent: #00d2ff; }
        body { background-color: #f4f7fa; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }
        .sidebar { width: 280px; height: 100vh; background: var(--spc-navy); color: white; position: fixed; }
        .main-content { margin-left: 280px; padding: 40px; }
        .card-custom { background: white; border-radius: 15px; border: none; box-shadow: 0 4px 20px rgba(0,0,0,0.05); padding: 25px; }
        .grid-header { background: var(--spc-navy) !important; color: white !important; }
        .btn-modern { border-radius: 8px; font-weight: 600; transition: 0.3s; }
        .btn-spc { background: var(--spc-navy); color: white; }
        .btn-spc:hover { background: var(--spc-blue); color: white; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="sidebar d-flex flex-column p-4">
            <h3 class="fw-bold text-white mb-1">SPC <span style="color:var(--accent)">PLANT</span></h3>
            <p class="small text-white-50 mb-5">Manufacturing Management</p>
            
            <asp:Button ID="btnProdTab" runat="server" Text="🏭 Production Floor" CssClass="btn text-white text-start w-100 mb-2 p-3" style="background: rgba(255,255,255,0.1); border-left: 4px solid var(--accent);" />
            
            <div class="mt-auto">
                <asp:LinkButton ID="btnLogout" runat="server" CssClass="text-danger text-decoration-none fw-bold" OnClick="btnLogout_Click">
                    <i class="fa fa-power-off me-2"></i>Logout
                </asp:LinkButton>
            </div>
        </div>

        <div class="main-content">
            <div class="container-fluid">
                <h2 class="fw-bold mb-4" style="color: var(--spc-navy)">OPERATIONS DASHBOARD</h2>

                <div class="row g-4">
                    <div class="col-xl-4">
                        <div class="card-custom">
                            <h5 class="fw-bold mb-4"><i class="fa fa-plus-circle me-2 text-primary"></i>Log Produced Batch</h5>
                            
                            <div class="mb-3">
                                <label class="form-label small fw-bold">SELECT DRUG</label>
                                <asp:DropDownList ID="ddlPlantDrugs" runat="server" CssClass="form-select bg-light border-0" DataTextField="DrugName" DataValueField="DrugID">
                                </asp:DropDownList>
                            </div>

                            <div class="mb-3">
                                <label class="form-label small fw-bold">TOTAL QUANTITY</label>
                                <asp:TextBox ID="txtPlantQty" runat="server" CssClass="form-control bg-light border-0" TextMode="Number" placeholder="e.g. 5000"></asp:TextBox>
                            </div>

                            <asp:Button ID="btnShipToWarehouse" runat="server" Text="Dispatch to Warehouse" CssClass="btn btn-spc btn-modern w-100 py-2 mt-2" OnClick="btnShipToWarehouse_Click" />
                        </div>
                    </div>

                    <div class="col-xl-8">
                        <div class="card-custom">
                            <div class="d-flex justify-content-between align-items-center mb-4">
                                <h5 class="fw-bold m-0">Warehouse Stock Snapshot</h5>
                                
                                <div class="d-flex gap-2">
                                    <div class="input-group">
                                        <span class="input-group-text bg-light border-0"><i class="fa fa-search text-muted"></i></span>
                                        <asp:TextBox ID="txtSearchStock" runat="server" CssClass="form-control bg-light border-0" placeholder="Search drug..."></asp:TextBox>
                                    </div>
                                    <asp:Button ID="btnSearch" runat="server" Text="Filter" CssClass="btn btn-primary btn-modern" OnClick="btnSearch_Click" />
                                    <asp:LinkButton ID="btnRefresh" runat="server" CssClass="btn btn-outline-secondary btn-modern" OnClick="btnRefresh_Click">
                                        <i class="fa fa-sync"></i>
                                    </asp:LinkButton>
                                </div>
                            </div>

                            <div class="table-responsive" style="max-height: 450px;">
                                <asp:GridView ID="gvWarehouseSnapshot" runat="server" CssClass="table table-hover align-middle border-0" AutoGenerateColumns="true">
                                    <HeaderStyle CssClass="grid-header" />
                                </asp:GridView>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>