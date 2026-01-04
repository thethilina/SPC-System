<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="SPC_System.Register" Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>SPC | Supplier Registration</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;600&display=swap" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    
    <style>
        :root {
            --primary-blue: #0061ff;
            --accent-cyan: #00d2ff;
            --spc-navy: #003366;
        }

        body, html {
            height: 100%; margin: 0;
            font-family: 'Poppins', sans-serif;
            overflow: hidden;
        }

        .main-wrapper { display: flex; height: 100vh; }

        .left-panel {
            flex: 1.4;
            position: relative;
            background: url('images/medical-bg.jpg') no-repeat center center;
            background-size: cover;
            display: flex;
            flex-direction: column;
            justify-content: center;
            padding: 0 100px;
            color: white;
        }

        .left-panel::before {
            content: "";
            position: absolute;
            top: 0; left: 0; right: 0; bottom: 0;
            background: linear-gradient(to right, rgba(0, 51, 102, 0.95) 30%, rgba(0, 74, 153, 0.6) 100%);
            z-index: 1;
        }

        .content-z { position: relative; z-index: 2; }

        .logo-box { display: flex; align-items: center; gap: 20px; margin-bottom: 40px; }
        .logo-box img { width: 112px; height: 114px; }

        .feature-container { display: flex; gap: 50px; margin-top: 60px; }

        .feature-item {
            display: flex;
            flex-direction: column;
            align-items: flex-start;
            gap: 15px;
            white-space: nowrap;
        }

        .feature-item i {
            font-size: 2.5rem;
            color: var(--accent-cyan);
            text-shadow: 0 0 15px rgba(0, 210, 255, 0.5);
        }

        .feature-text {
            font-weight: 600; font-size: 1rem;
            letter-spacing: 0.5px; text-transform: uppercase;
        }

        .right-panel {
            flex: 0.6;
            background: #ffffff;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 40px;
            z-index: 3;
            box-shadow: -15px 0 40px rgba(0,0,0,0.2);
        }

        .reg-container { width: 100%; max-width: 400px; }

        .form-control {
            background-color: #f8fafc;
            border: 2px solid #f1f5f9;
            padding: 12px;
            border-radius: 12px;
            font-size: 0.9rem;
        }

        .btn-reg {
            background: linear-gradient(45deg, var(--primary-blue), var(--accent-cyan));
            color: white; border: none; padding: 14px; border-radius: 12px;
            width: 100%; font-weight: 600; cursor: pointer;
            transition: 0.3s; margin-top: 10px;
        }

        .btn-reg:hover { transform: translateY(-3px); box-shadow: 0 12px 25px rgba(0, 97, 255, 0.3); }

        .back-link { color: var(--spc-navy); text-decoration: none; font-weight: 600; font-size: 0.9rem; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="main-wrapper">
            <div class="left-panel">
                <div class="content-z">
                    <div class="logo-box">
                        <img src="spc-logo.png" alt="SPC Logo" />
                        <div>
                            <h1 class="fw-bold mb-0" style="font-size: 3rem;">Join SPC</h1>
                            <span class="opacity-75 text-uppercase">Supplier Partnership Program</span>
                        </div>
                    </div>
                    <h2 class="display-6 fw-bold mb-3" style="white-space:nowrap;">Become an Official Supplier</h2>
                    <p class="lead opacity-75" style="white-space:nowrap;">Register your pharmacy or lab to participate in national tenders.</p>
                    
                    <div class="feature-container">
                        <div class="feature-item">
                            <i class="fa-solid fa-file-signature"></i>
                            <span class="feature-text">Tender Access</span>
                        </div>
                        <div class="feature-item">
                            <i class="fa-solid fa-truck-ramp-box"></i>
                            <span class="feature-text">Supply Chain</span>
                        </div>
                    </div>
                </div>
            </div>

            <div class="right-panel">
                <div class="reg-container">
                    <div class="mb-4">
                        <a href="Home.aspx" class="back-link"><i class="fa-solid fa-arrow-left"></i> Back to Login</a>
                        <h2 class="fw-bold text-dark mt-3">Register Account</h2>
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-bold text-secondary">SUPPLIER NAME</label>
                        <asp:TextBox ID="txtSupplierName" runat="server" CssClass="form-control" placeholder="HealthPlus Pharma"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-bold text-secondary">LICENSE NUMBER</label>
                        <asp:TextBox ID="txtLicense" runat="server" CssClass="form-control" placeholder="LN-XXXXX"></asp:TextBox>
                    </div>

                    <div class="mb-3">
                        <label class="form-label small fw-bold text-secondary">CONTACT INFO</label>
                        <asp:TextBox ID="txtContact" runat="server" CssClass="form-control" placeholder="Phone or Email"></asp:TextBox>
                    </div>

                    <div class="mb-4">
                        <label class="form-label small fw-bold text-secondary">SECURE PASSWORD</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnRegister" runat="server" Text="Create Supplier Account" CssClass="btn-reg mb-3" OnClick="btnRegister_Click" />
                    <asp:Label ID="lblStatus" runat="server" CssClass="d-block text-center small"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>