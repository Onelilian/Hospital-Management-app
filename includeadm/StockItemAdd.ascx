<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StockItemAdd.ascx.cs" Inherits="includeadm_StockItemAdd" %>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Stock Item Record</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Records</li>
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
                <div class="panel-heading">
                    <h4 class="panel-title">Add Stock Item Record</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
                </p>
                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                       <label>Item</label>
                                        <asp:DropDownList ID="ddlItem" Class="form-control" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Size</label>
                                        <asp:TextBox ID="txtSize" runat="server" Class="form-control" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtSize" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtSize" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                       <label>Pack Size</label>
                                       <asp:TextBox ID="txtPackSize" Class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtPackSize" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtPackSize" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>
                                 <div class="col-sm-3">
                                    <div class="form-group">
                                        <label>Maximum Stock</label>
                                         <asp:TextBox ID="txtMax" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>
                                         <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtMax" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>                                   
                                    </div>
                                </div>                              
                            </div>

                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                       <label>In Date</label>
                                        <asp:TextBox ID="txtInD" Class="form-control" runat="server" TextMode="Date" AutoComplete="Off"></asp:TextBox>
                                       <%-- <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server"
                                            Format="yyyy/MMM/dd" PopupButtonID="txtInD" CssClass="Calendar"
                                            TargetControlID="txtInD">
                                        </ajaxToolkit:CalendarExtender>--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtInD" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        </div>
                                    </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Company Supplier</label>
                                         <asp:DropDownList ID="ddlSup" class="form-control" runat="server"></asp:DropDownList>                                      
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Invoice Number</label>
                                        <asp:TextBox ID="txtInV" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>
                                         <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtInV" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ControlToValidate="txtInV" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                 <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Quantity</label>
                                        <asp:TextBox ID="txtQuan" class="form-control" runat="server" TextMode="Number" AutoComplete="Off"></asp:TextBox>
                                         <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="Required" ControlToValidate="txtQuan" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ForeColor="Red" ControlToValidate="txtQuan" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>                                
                            </div>

                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Unit Cost from supplier</label>
                                        <asp:TextBox ID="txtUnitCost" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>
                                         <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="Required" ControlToValidate="txtUnitCost" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ForeColor="Red" ControlToValidate="txtUnitCost" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                 <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Balance Stock Quantity</label>
                                        <asp:TextBox ID="txtBal" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="Required" ControlToValidate="txtBal" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ForeColor="Red" ControlToValidate="txtBal" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                 <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Staff Remark</label>
                                        <asp:TextBox ID="txtStockRemark" class="form-control" runat="server" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="Required" ControlToValidate="txtStockRemark" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ForeColor="Red" ControlToValidate="txtStockRemark" ErrorMessage="Allowed special characters are , and . only" ValidationExpression="[A-Za-z ,.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                 <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Unit of Measurement</label>
                                        <asp:DropDownList ID="ddlUnitM" class="form-control" runat="server">
                                            <asp:ListItem>Kg</asp:ListItem>
                                            <asp:ListItem>Pack</asp:ListItem>
                                            <asp:ListItem>Grams</asp:ListItem>
                                        </asp:DropDownList>                                        
                                    </div>
                                </div>
                            </div>

                             <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" Class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />
                                            &nbsp;&nbsp;&nbsp;&nbsp; 
                      <asp:Button ID="CancelButton" runat="server" Text="Cancel" Class="btn btn-warning" />
                            </div>
                        </div>
                    </div>
                </div>
                    </div></div>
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
    document.getElementById("app5").classList.add("active");
    document.getElementById("app5").nextElementSibling.style.display = "block";
</script>