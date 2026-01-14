<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabBillingInfoAdd.ascx.cs" Inherits="includeadm_LabBillingInfoAdd" %>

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
                        <div class="panel panel-default">
                            <div class="panel-heading">
                                <h4 class="panel-title">Add Laboratory Billing Information</h4>
                            </div>
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
                            <div class="col-sm-12">
                                <div class="row">
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Patient</label>
                                            <asp:DropDownList ID="ddlpatient" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Patient Category</label>
                                            <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Patient Type</label>
                                            <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Visit Description</label>
                                            <asp:DropDownList ID="ddlsc" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>


                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Billing Remark</label>
                                            <asp:TextBox ID="txtRemark" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                            <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtRemark" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>--%>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ControlToValidate="txtRemark" ErrorMessage="Enter alphabetic characters only" ValidationExpression="[A-Za-z -/',.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-12" id="cloth" runat="server" visible="true">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body">
                        <%--<h4 class="card-title">STAFF CATEGORY RECORDS</h4>--%>
                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100" visible="false">
                            <asp:HiddenField ID="hfFluidtypeId" runat="server" />
                            <div class="table-responsive">
                                <table class="table table-striped table-bordered display" style="width: 100%">
                                    <thead>
                                        <tr class="altRow">
                                            <td><b>S/N</b> </td>

                                            <td><b>Investigation Description</b> </td>
                                            <td><b>Quantity</b> </td>
                                            <td><b>Unit Price</b> </td>
                                            <td><b>Total</b> </td>
                                            <%--<td><b>Status</b> </td>--%>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:ListView ID="gvPrescription" runat="server" OnItemDataBound="gvPrescription_ItemDataBound">
                                            <ItemTemplate>
                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                    <td>
                                                        <%#Container.DataItemIndex+1%>
                                                        <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("LabBillingFormId") %>'></asp:HiddenField>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox ID="txtInV" Text='<%# Eval("InvestigationDesc") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="*" ControlToValidate="txtInV" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtQuantity" AutoComplete="Off" Text='<%# Eval("quantity") %>' runat="server" Class="form-control"></asp:TextBox>
                                                        <%-- <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="txtQuantity" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator> --%>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtUPrice" Text='<%# Eval("Price") %>' runat="server" AutoComplete="Off" AutoPostBack="true" OnTextChanged="txtUPrice_TextChanged" Class="form-control"></asp:TextBox>
                                                    </td>
                                                    <td>
                                                        <asp:Label ID="lblTotal" Text='<%# Eval("Total") %>' runat="server" Class="form-control"></asp:Label>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>
                                    </tbody>

                                </table>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-sm-6">
                                <div class="clearfix"></div>
                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                &nbsp;<asp:Button ID="CancelButton" runat="server"
                                    OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" />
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
    document.getElementById("app3").classList.add("active");
    document.getElementById("app3").nextElementSibling.style.display = "block";
</script>
