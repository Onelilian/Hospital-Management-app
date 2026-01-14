<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="changepwd.aspx.cs" Inherits="admin_changepwd" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page-wrapper">
        <div class="page-breadcrumb">
            <div class="row">
                <div class="col-7 align-self-center">
                    <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Change Password</h4>
                    <div class="d-flex align-items-center">
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb m-0 p-0">
                                <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                                <li class="breadcrumb-item text-muted active" aria-current="page">Administration</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid">
            <div class="col-sm-12" id="Panel1" runat="server">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Change Password</h4>
                                </div>
                                <p style="color: #FF0000; text-align: center">
                                    <asp:Label ID="errorcheck" runat="server" Visible="false"></asp:Label>
                                    &nbsp;<asp:Label ID="chk" runat="server"></asp:Label>
                                </p>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Old Password</label>
                                            <asp:TextBox ID="txtoldpwd" runat="server" class="form-control" TextMode="Password"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>New Password</label>
                                            <asp:TextBox ID="txtnewpwd" runat="server" class="form-control" TextMode="Password"></asp:TextBox>
                                        </div>
                                    </div>

                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Confirm Password</label>
                                            <asp:CompareValidator runat="server" ControlToCompare="txtnewpwd" ForeColor="Red" ControlToValidate="txtconfirm"
                                                Display="Dynamic" ErrorMessage="The new password and confirmation password do not match." />
                                            <asp:TextBox ID="txtconfirm" runat="server" class="form-control" TextMode="Password"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-body">
                                            <label>&nbsp; </label>
                                                            <br />
                                            <asp:Button ID="btnLogin" CausesValidation="true" runat="server" Text="Change Password"
                                                OnClientClick="return ValidateDevice()" Class="btn btn-info" OnClick="btnLogin_Click1" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <script src="/assets/libs/jquery/dist/jquery.min.js"></script>
</asp:Content>

