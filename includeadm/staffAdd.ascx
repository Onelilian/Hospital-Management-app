<%@ Control Language="C#" AutoEventWireup="true" CodeFile="staffAdd.ascx.cs" Inherits="includeadm_staffAddx" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Register New Staff</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Staff Management</li>
                        </ol>
                    </nav>
                </div>
            </div>
            <div class="col-5 align-self-center">
                <div class="customize-input float-right">
                    <asp:DropDownList runat="server" class="custom-select custom-select-set form-control bg-white border-0 custom-shadow custom-radius" ID="ddlOptions" AutoPostBack="true" OnSelectedIndexChanged="ddlOptions_SelectedIndexChanged">
                        <asp:ListItem>Select Option</asp:ListItem>
                        <asp:ListItem>View Staff Category</asp:ListItem>
                        <asp:ListItem>View Staff Record</asp:ListItem>
                    </asp:DropDownList>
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
                                <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>First Name <span class="req">*</span></label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtFName" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtFName" MaxLength="50" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Last Name <span class="req">*</span></label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtFName" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtLName" MaxLength="50" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Date of Birth</label>
                                        <asp:TextBox ID="txtDOB" TextMode="Date" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Gender <span class="req">*</span></label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="ddlGender" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:RadioButtonList ID="ddlGender" runat="server" class="form-control"
                                            RepeatDirection="Horizontal">
                                            <asp:ListItem Value="Male">&nbsp;Male&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                            <asp:ListItem Value="Female">&nbsp;Female</asp:ListItem>
                                        </asp:RadioButtonList>
                                    </div>
                                </div>
                                <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Status</label>
                                        <asp:DropDownList runat="server" ID="ddlstat" class="form-control">
                                            <asp:ListItem>Active</asp:ListItem>
                                            <asp:ListItem>Disable</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Staff category <span class="req">*</span></label>
                                        <asp:DropDownList runat="server" ID="ddlStaffCat" class="form-control" AutoComplete="off"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Staff Delegation </label>
                                        <asp:DropDownList runat="server" ID="StaffDropDownList" class="form-control" AutoComplete="off">
                                        </asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Mobile Number <span class="req">*</span></label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtPhone" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red" Display="Dynamic"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtPhone" MaxLength="13" AutoComplete="off" placeholder="e.g: 2348026786543 OR 2348126778970" runat="server" class="form-control"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ControlToValidate="txtPhone" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9; ]*$" SetFocusOnError="true" Display="Dynamic" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Address </label>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ForeColor="Red" ControlToValidate="txtAddress" ErrorMessage="Allowed special characters: ,./-" ValidationExpression="[A-Za-z 0-9 ,./-]*$" SetFocusOnError="true" EnableClientScript="true" Display="Dynamic"></asp:RegularExpressionValidator>
                                        <asp:TextBox ID="txtAddress" MaxLength="200" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Email</label>
                                        <asp:TextBox ID="txtMail" MaxLength="50" runat="server" Class="form-control" AutoComplete="off"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ErrorMessage="Invalid Format"
                                            ControlToValidate="txtMail" Display="Dynamic" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ForeColor="Red"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-sm-6" runat="server" id="PasswordId">
                                    <asp:HiddenField ID="txtPwd" runat="server" />
                                    <div class="form-group">
                                        <label>Password <span class="req">*</span></label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ForeColor="Red" ControlToValidate="txtPassword"
                                            ErrorMessage="Required" Display="Dynamic" SetFocusOnError="True" EnableClientScript="true"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtPassword" ForeColor="Red" autocomplete="false" runat="server" placeholder="Password"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-sm-6" runat="server" visible="false">
                                    <div class="form-group">
                                        <br />
                                        <asp:CheckBox ID="chkShowPassword" runat="server" TextAlign="Right" CausesValidation="false"
                                            OnCheckedChanged="HidePassword_CheckedChanged" Text="ShowPassword" />
                                        <br />

                                    </div>
                                </div>
                            </div>

                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" Class="btn btn-info" Text="Submit" />
                            &nbsp;&nbsp;&nbsp;
                      <asp:Button ID="CancelButton" runat="server" Text="Cancel" OnClick="CancelButton_Click" Class="btn btn-dark" />
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <asp:TextBox runat="server" Visible="false" ID="txtNum"></asp:TextBox>
    </div>
</div>

<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
