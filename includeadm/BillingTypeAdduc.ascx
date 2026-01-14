<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BillingTypeAdduc.ascx.cs" Inherits="includeadm_BillingTypeAdd" %>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Billing Type</h4>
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
                                <h4 class="panel-title">Add Billing Type</h4>
                            </div>
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
</p>
<div class="panel-body">
    <div class="row">
        <div class="col-sm-6">
            <div class="form-group">
                <label>Description</label>
                <asp:TextBox ID="txtFDesc" runat="server" Class="form-control"></asp:TextBox>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtFDesc" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtFDesc" ErrorMessage="Enter alphanumeric characters only" ValidationExpression="[A-Za-z 0-9 ,.&/-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-6">
            <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
            &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="CancelButton" runat="server" OnClick="CancelButton_Click" Text="Cancel" class="btn btn-dark" />
        </div>
    </div>
</div>
</div>
                    </div>
                </div>

                <div class="col-sm-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="panel-heading">
                                <h4 class="panel-title">BILL TYPE RECORD</h4>
                            </div>

                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto" visible="false">
                                <asp:HiddenField ID="hfFluidtypeId" runat="server" />
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow bg-dark text-white">
                                        <td><b>No.</b></td>
                                        <td><b>Bill Name</b> </td>
                                        <td><b>Action</b> </td>
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("BillingTypeDesc")%>
                                                </td>
                                                <td>
                                                    <%--<asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("BillingTypeId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>

                                                    <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Staff Record" CommandArgument='<%#Eval("BillingTypeId")%>' ForeColor="#808080" runat="server"><i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>

                                                    <asp:ImageButton ID="imgBtnDelete" runat="server" CommandArgument='<%#Eval("BillingTypeId") %>' CommandName="Del" ImageUrl="/image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                </table>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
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
    document.getElementById("app4").classList.add("active");
    document.getElementById("app4").nextElementSibling.style.display = "block";
</script>
