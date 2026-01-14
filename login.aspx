<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <meta name="description" content="E.M.A. HILTON HOSPITAL, Ambulance services" />
    <meta name="author" content="" />
    <link rel="icon" type="image/png" sizes="16x16" href="/favicon.ico" />
    <title>FEMISH HOSPITAL APP :: LOGIN</title>
    <link href="/dist/css/style.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server" style="width: 100% !important; padding: 0 !important">
        <div class="main-wrapper">
            <div class="preloader">
                <div class="lds-ripple">
                    <div class="lds-pos"></div>
                    <div class="lds-pos"></div>
                </div>
            </div>

            <div class="auth-wrapper d-flex no-block justify-content-center align-items-center position-relative"
                style="background: url(/assets/images/big/auth-bg.jpg) no-repeat center center;">
                <div class="auth-box row" style="width: 100% !important">
                    <div class="col-lg-7 col-md-5 modal-bg-img" style="background-image: url(/assets/images/big/bgAuth.jpg);">
                    </div>
                    <div class="col-lg-5 col-md-7 bg-white">
                        <div class="p-3">
                            <div class="text-center">
                                <img src="/assets/images/logo.png" alt="logo" />
                            </div>
                            <h3 class="mt-4 text-center" runat="server" id="appName">App Name</h3>
                            <form class="mt-4">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <div class="form-group mt-4">
                                            <label class="text-dark" for="uname">Username</label>
                                            <asp:TextBox ID="txtStaffNo" runat="server" placeholder="Enter Staff Number" class="form-control"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-lg-12">
                                        <div class="form-group">
                                            <label class="text-dark" for="pwd">Password</label>
                                            <asp:TextBox ID="txtPass" runat="server" placeholder="Enter Password" class="form-control" TextMode="Password"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-lg-12 text-center">
                                        <asp:Button ID="SubmitButton" runat="server" Text="SIGN IN" class="btn btn-block btn-primary" OnClick="SubmitButton_Click" />
                                    </div>
                                    <div class="col-lg-12 text-center">
                                        <asp:Label ID="lblMessage" runat="server" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>
                            </form>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <script src="/assets/libs/jquery/dist/jquery.min.js "></script>
        <script src="/assets/libs/popper.js/dist/umd/popper.min.js "></script>
        <script src="/assets/libs/bootstrap/dist/js/bootstrap.min.js "></script>
        <script>
            $(".preloader ").fadeOut();
    </script>
    </form>
</body>
</html>
