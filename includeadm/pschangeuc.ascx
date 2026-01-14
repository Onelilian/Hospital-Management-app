<%@ Control Language="C#" AutoEventWireup="true" CodeFile="pschangeuc.ascx.cs" Inherits="Config_pschangeuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStaff") %>',
                    data: "{ 'prefix': '" + request.term + "'}",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    success: function (data) {
                        response($.map(data.d, function (item) {
                            return {
                                label: item.split('-')[0],
                                val: item.split('-')[1]
                            }
                        }))
                    },
                    error: function (response) {
                        alert(response.responseText);
                    },
                    failure: function (response) {
                        alert(response.responseText);
                    }
                });
            },
            select: function (e, i) {
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Reset User Password</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Administation</li>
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
                               <%-- <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Staff Name</label>
                                        <asp:DropDownList ID="staffDropDownList1" runat="server" class="form-control"></asp:DropDownList>
                                        <span style="color: red">Staff can change this password after this. </span>
                                    </div>
                                </div>--%>

                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Staff Name </label>
                                        <asp:TextBox ID="txtSearch" class="form-control" AutoComplete="Off" runat="server"></asp:TextBox>
                                        <asp:HiddenField ID="hfStaffId" runat="server" />
                                    </div>
                                </div>

                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Reset Password Code: </label>
                                        <asp:TextBox runat="server" class="form-control" ID="resetpasstxLabel" ForeColor="Red" Font-Bold="true" BackColor="White"></asp:TextBox>
                                    </div>
                                </div>

                                <%--<div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Change of Password Reason:</label>
                                        <asp:DropDownList ID="reasonDropDownList2" runat="server" class="form-control">
                                            <asp:ListItem>Select Reason</asp:ListItem>
                                            <asp:ListItem Value="Forget Password"></asp:ListItem>
                                            <asp:ListItem>Others</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>--%>
                            </div>

                            <div class="row">
                                <%--<div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Admin Comment</label>
                                        <asp:TextBox ID="hrcommentTextBox2" runat="server" AutoComplete="Off" class="form-control"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="hrcommentTextBox2" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>--%>
                            </div>

                            <div class="row">
                                <div class="col-sm-6">
                                    <%--                                    <asp:Button ID="GeneratePasswordButton" runat="server" CausesValidation="true"
                                        OnClick="GeneratePasswordButton_Click" class="btn btn-info"
                                        Text="Generate Password" />--%>
                                    <asp:Button ID="resetButton" runat="server" Text="Submit Reset Password"
                                        OnClick="resetButton_Click" class="btn btn-info" Visible="true" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app4").classList.add("active");
</script>
