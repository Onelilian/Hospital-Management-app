<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ServiceChargeListAdd.ascx.cs" Inherits="includeadm_ServiceChargeListAdd" %>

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
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <%--<h4 class="card-title">Add Staff Record</h4>--%>
                        <div class="form-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h4 class="panel-title">Add Service Charge List</h4>
                                        </div>
                                        <p style="color: #FF0000; text-align: center">
                                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                        </p>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Charge Description</label>
                                                    <asp:TextBox ID="txtChLD" runat="server" Class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtChLD" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtChLD" ErrorMessage="Allowed special characters are , - / () and . only" ValidationExpression="[A-Za-z 0-9 ,-/().]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Charge Amount</label>
                                                    <asp:TextBox ID="txtChLA" runat="server" Class="form-control" AutoComplete="Off"></asp:TextBox>
                                                    <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtChLA" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtChLA" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                            &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="CancelButton" runat="server" Text="Cancel" class="btn btn-dark" />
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
</div>
<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";
</script>
