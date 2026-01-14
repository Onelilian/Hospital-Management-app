<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DrugsAdduc.ascx.cs" Inherits="includeadm_DrugsAdd" %>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add New Drugs</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Pharmacy</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12" id="Panel1" runat="server">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Add Drugs</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Drug Name</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                                                    ControlToValidate="txtItemName" ForeColor="Red" Text="Drug name is required"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtItemName" runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtItemName" ErrorMessage="Special Characters allowed are , & . / ' - ( ) only" ValidationExpression="[A-Za-z 0-9 ,&./'-()]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Hospital Price</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                                                    ControlToValidate="txtHospPrice" ForeColor="Red" Text="Price is required"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtHospPrice" runat="server" Height="40px" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtHospPrice" ErrorMessage="Special Characters allowed is . only" ValidationExpression="[0-9 .]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Quantity</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                                                    ControlToValidate="txtQuantity" ForeColor="Red" Text="Quantity is required"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtQuantity" runat="server" Placeholder="e.g 2" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ControlToValidate="txtQuantity" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Unit Type</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                                                    ControlToValidate="txtUType" ForeColor="Red" Text="Required"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtUType" runat="server" Placeholder="e.g BOT" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtUType" ErrorMessage="Special Characters allowed are - , & / and . only" ValidationExpression="[A-Za-z -&/.,]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <div class="clearfix"></div>
                                                <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                                &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="CancelButton" runat="server" Text="Cancel" class="btn btn-dark" OnClick="CancelButton_Click" />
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
    document.getElementById("app9").classList.add("active");
    document.getElementById("app9").nextElementSibling.style.display = "block";
</script>
