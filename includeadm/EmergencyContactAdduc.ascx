<%@ Control Language="C#" AutoEventWireup="true" CodeFile="EmergencyContactAdduc.ascx.cs" Inherits="includeadm_EmergencyContactAdd" %>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Emergency Contact</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Medical Services</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Add Emergency Contact</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Contact Name</label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                                            ControlToValidate="txtContactName" ForeColor="Red" Text="Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtContactName" runat="server" Class="form-control" AutoComplete="Off"></asp:TextBox>
                                       <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtContactName" ErrorMessage="Enter alphabetic characters" ValidationExpression="[A-Za-z-' ]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Mobile Number</label>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                            ControlToValidate="txtMobile" ForeColor="Red" Text="Required"></asp:RequiredFieldValidator>
                                        <asp:TextBox ID="txtMobile" runat="server" AutoComplete="Off" Class="form-control" MaxLength="13" Placeholder="eg 2348160357664"></asp:TextBox>
                                        <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtMobile" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                    </div>
                                </div>
                            </div>

                            <div class="clearfix"></div>
                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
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
    document.getElementById("app").classList.add("active");
    document.getElementById("app").nextElementSibling.style.display = "block";
</script>
