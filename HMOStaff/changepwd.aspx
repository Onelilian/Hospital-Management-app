<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="changepwd.aspx.cs" Inherits="admin_changepwd" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <div class="page-wrapper">
        <div class="page-breadcrumb">
            <div class="row">
                <div class="col-7 align-self-center">
                    <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">My Account</h4>
                    <div class="d-flex align-items-center">
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb m-0 p-0">
                                <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                                <li class="breadcrumb-item text-muted active" aria-current="page">Change Password</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>

        <div class="container-fluid">
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <h4 class="card-title">Add Staff Record</h4>
                            <div class="form-body">
                                <div style="text-align: center">
                                    <asp:Label ID="errorcheck" Visible="false" ForeColor="Red" runat="server"></asp:Label>
                                    <asp:Label ID="chk" ForeColor="Red" runat="server"></asp:Label>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Old Password</label>
                                            <asp:TextBox ID="txtoldpwd" runat="server" class="form-control" TextMode="Password"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>New Password</label>
                                            <asp:TextBox ID="txtnewpwd" runat="server" class="form-control" TextMode="Password"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="Regex4" runat="server" ControlToValidate="txtnewpwd" EnableClientScript="true"
                                                ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*?&])[A-Za-z\d$@$!%*?&]{8,}" SetFocusOnError="True" Display="Dynamic"
                                                ErrorMessage="Password must contain: Minimum 8 characters with atleast 1 UpperCase Alphabet, 1 LowerCase Alphabet, 1 Number and 1 Special Character" ForeColor="Red" />
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Confirm Password</label>
                                            <asp:CompareValidator runat="server" ControlToCompare="txtnewpwd" ForeColor="Red" ControlToValidate="txtconfirm"
                                                Display="Dynamic" ErrorMessage="The new password and confirmation password do not match." />
                                            <asp:TextBox ID="txtconfirm" runat="server" class="form-control" TextMode="Password"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtconfirm" EnableClientScript="true"
                                                ValidationExpression="^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[$@$!%*?&])[A-Za-z\d$@$!%*?&]{8,}" SetFocusOnError="True" Display="Dynamic"
                                                ErrorMessage="Password must contain: Minimum 8 characters with atleast 1 UpperCase Alphabet, 1 LowerCase Alphabet, 1 Number and 1 Special Character" ForeColor="Red" />
                                        </div>
                                    </div>
                                </div>
                                <asp:Button ID="btnLogin" CausesValidation="true" runat="server" Text="Change Password"
                                    OnClientClick="return ValidateDevice()" Class="btn btn-info" OnClick="btnLogin_Click1" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="/assets/libs/jquery/dist/jquery.min.js"></script>
    <script type="text/javascript">

        var list = document.getElementsByTagName("li")
        for (var i = 0; i < list.length; i++) {
            if (list[i].classList.contains('active')) {
                list[i].classList.remove("active");
            }
        }
        document.getElementById("app1").classList.add("active");
        document.getElementById("app1").nextElementSibling.style.display = "block";

    </script>
</asp:Content>

