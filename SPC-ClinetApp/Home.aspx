<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="SPC_System.Home" Async="true" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>SPC | Digital Portal</title>
    <link href="https://fonts.googleapis.com/css2?family=Poppins:wght@300;400;600&display=swap" rel="stylesheet">
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.4.0/css/all.min.css" />
    
    <style>
        :root {
            --primary-blue: #0061ff;
            --accent-cyan: #00d2ff;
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
        .logo-box img { width: 112px;
            height: 114px;
        }

       
        .feature-container {
            display: flex;
            gap: 50px;
            margin-top: 60px;
        }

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
            font-weight: 600;
            font-size: 1rem;
            letter-spacing: 0.5px;
            text-transform: uppercase;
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

        .login-container { width: 100%; max-width: 380px; }

        .form-control, .form-select {
            background-color: #f8fafc;
            border: 2px solid #f1f5f9;
            padding: 14px;
            border-radius: 12px;
            font-size: 0.95rem;
        }

        .btn-login {
            background: linear-gradient(45deg, var(--primary-blue), var(--accent-cyan));
            color: white; border: none; padding: 16px; border-radius: 12px;
            width: 100%; font-weight: 600; cursor: pointer;
            transition: 0.3s; margin-top: 10px;
        }

        .btn-login:hover { transform: translateY(-3px); box-shadow: 0 12px 25px rgba(0, 97, 255, 0.3); }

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
                            <h1 class="fw-bold mb-0" style="font-size: 3.5rem; letter-spacing: -1px;">SPC Digital</h1>
                            <span class="opacity-75 tracking-widest text-uppercase">State Pharmaceutical Cooperation</span>
                        </div>
                    </div>

                    <h2 class="display-5 fw-bold mb-3">National Health Excellence Portal</h2>
                    <p class="lead opacity-75" style="max-width: 800px;">Integrated management system for global suppliers, local manufacturing, and nationwide pharmacy networks.</p>
                    
                    <div class="feature-container">
                        <div class="feature-item">
                            <i class="fa-solid fa-microscope"></i>
                            <span class="feature-text">Quality Assured</span>
                        </div>
                        <div class="feature-item">
                            <i class="fa-solid fa-rotate"></i>
                            <span class="feature-text">Real-time Sync</span>
                        </div>
                        <div class="feature-item">
                            <i class="fa-solid fa-file-signature"></i>
                            <span class="feature-text">Smart Tenders</span>
                        </div>
                    </div>
                </div>
            </div>

            <div class="right-panel">
                <div class="login-container">
                    <div class="mb-5 text-center">
                        <h2 class="fw-bold text-dark">Portal Access</h2>
                        <p class="text-muted">Select your department and sign in.</p>
                    </div>

                    <div class="mb-4">
                        <label class="form-label fw-semibold small text-secondary text-uppercase">Access Role</label>
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-select">
                            <asp:ListItem Value="Supplier">Supplier Portal</asp:ListItem>
                            <asp:ListItem Value="Staff">SPC Warehouse Staff</asp:ListItem>
                            <asp:ListItem Value="Plant">Manufacturing Plant</asp:ListItem>
                            <asp:ListItem Value="Pharmacy">Linked Pharmacy</asp:ListItem>
                        </asp:DropDownList>
                    </div>

                    <div class="mb-3">
                        <label class="form-label fw-semibold small text-secondary text-uppercase">Identification</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" placeholder="License / User ID"></asp:TextBox>
                    </div>

                    <div class="mb-4">
                        <label class="form-label fw-semibold small text-secondary text-uppercase">Security Key</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" placeholder="••••••••"></asp:TextBox>
                    </div>

                    <asp:Button ID="btnLogin" runat="server" Text="Log In to Portal" CssClass="btn-login mb-4" OnClick="btnLogin_Click" />

                    <div class="text-center">
                        <p class="text-muted small">Are you a new supplier? <br />
                            <a href="Register.aspx" class="fw-bold text-primary text-decoration-none" style="font-size: 1rem;">Start Registration</a>
                        </p>
                    </div>
                    <asp:Label ID="lblMessage" runat="server" CssClass="d-block text-danger small text-center mt-3"></asp:Label>
                </div>
            </div>
        </div>
    </form>
</body>
</html>