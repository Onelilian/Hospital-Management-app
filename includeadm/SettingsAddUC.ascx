<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SettingsAddUC.ascx.cs" Inherits="includeadm_SettingsAddUC" %>
<style type="text/css">
    #tblEmpDetails {
         width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

     #tblEmpDetails td {
        padding: 5px;
    }

    .normalRow {
        background-color: #FFFFFF;
    }

    input[type="radio"]{
        margin-right:5px !important;
    }

    .altRow {
        background-color: #EFEFEF;
    }
</style>
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
</p>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Settings</h4>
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
                    <h4 class="panel-title">Add Settings</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>
                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                             <div class="row">
                                <div class="col-sm-4">
                            <div class="form-group">
                            <label>Payment Pattern</label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server"
                            ControlToValidate="ddlPaymentPattern" ForeColor="Red" Display="Dynamic" Text="Payment Pattern is required"></asp:RequiredFieldValidator>
                                <asp:RadioButtonList ID="ddlPaymentPattern" runat="server" TextMode="MultiLine" AutoComplete="Off" Class="form-control" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="Before Service">Before Service&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                    <asp:ListItem Value="After Service">After Service</asp:ListItem>
                                </asp:RadioButtonList>
                            
                           </div>
                        </div>
                                 <div class="col-sm-4">
                            <div class="form-group">
                            <label>Multiple  Consultant</label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server"
                            ControlToValidate="ddlMultipleConstant" ForeColor="Red" Display="Dynamic" Text="Consultant Type required"></asp:RequiredFieldValidator>
                                <asp:RadioButtonList ID="ddlMultipleConstant" runat="server" AutoComplete="Off" Class="form-control" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="Yes">Yes&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                    <asp:ListItem Value="No">No</asp:ListItem>
                                </asp:RadioButtonList>
                           
                           </div>
                        </div>
                                 <div class="col-sm-4">
                            <div class="form-group">
                            <label>Family members share Consultation Fee?</label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server"
                            ControlToValidate="ddlConsultationFee" ForeColor="Red" Display="Dynamic" Text="Whether Every Family Member is included"></asp:RequiredFieldValidator>
                                <asp:RadioButtonList ID="ddlConsultationFee" runat="server" AutoComplete="Off" Class="form-control" RepeatDirection="Horizontal">
                                    <asp:ListItem Value="Yes">Yes &nbsp;&nbsp;&nbsp;</asp:ListItem>
                                    <asp:ListItem Value="No">No</asp:ListItem>
                                </asp:RadioButtonList>
                            
                           </div>
                        </div>
                                 <div class="col-sm-4">
                            <div class="form-group">
                            <label>Minimum Deposit</label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server"
                            ControlToValidate="txtInitialDeposit" ForeColor="Red" Display="Dynamic" Text="What is the Minimum Deposit required"></asp:RequiredFieldValidator>
                                
                                    <asp:TextBox ID="txtInitialDeposit" runat="server" class="form-control"></asp:TextBox>
                                    
                                
                            
                           </div>
                        </div>
                                 <div class="col-sm-4">
                            <div class="form-group">
                            <label>Drug Maximum Amount</label>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server"
                            ControlToValidate="txtDrugMaxAmount" ForeColor="Red" Display="Dynamic" Text="Drug we cannot Buy"></asp:RequiredFieldValidator>
                                
                                    <asp:TextBox ID="txtDrugMaxAmount" runat="server" class="form-control"></asp:TextBox>
                                    
                                
                            
                           </div>
                        </div>
                                 </div>

                            
                            <div class="row">
                                <div class="col-sm-4">
                            <div class="form-group">
                    <div class="clearfix"></div>               
                                    <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit"/>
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

        <div class="row">
        <div class="col-sm-12">
            <div class="card panel-default">
            <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">Settings Records</h4>
                </div>          
            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                    <tr class="altRow bg-dark text-white">
                        <td><b>No</b></td>
                        <td><b>Payment Pattern</b></td>
                        <td><b>Multiple Consultant</b></td>
                        <td><b>Family Sharing Fee</b></td>
                         <td><b>Initial Deposit</b></td>
                         <td><b>Drug Max Amount</b></td>
                         <td><b>Action</b></td>
                    </tr>
                    <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand" OnPagePropertiesChanging="ListViewData_PagePropertiesChanging">
                        <ItemTemplate>
                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                <td>
                                    <%#Container.DataItemIndex+1%>                                    
                                </td>
                                <td><%#Eval("PaymentParttern")%></td>
                                <td><%#Eval("MultipleConsultant")%></td>
                                <td><%#Eval("FamilyConsultationFee")%></td>
                                <td><%#Eval("InitialDeposit")%></td>
                                <td><%#Eval("DrugMaxAmount")%></td>
                                <td>
                                    <%--//==== Here we have used CommandName property to distinguish which button is 
                                     clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                   <%-- <asp:ImageButton ID="imgBtnEdit" CausesValidation="false" runat="server" CommandArgument='<%#Bind("SettingID") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>
                                    <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Bind("SettingID") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>
                                    <asp:ImageButton ID="imgBtnDelete" CausesValidation="false" runat="server" CommandArgument='<%#Eval("SettingID") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                </td>
                            </tr>
                        </ItemTemplate>
                        <EmptyDataTemplate>
                            No data
                        </EmptyDataTemplate>                       
                    </asp:ListView>
                     <tr class="altRow">
                            <td colspan="7">Go to page: &nbsp; &nbsp;
                            <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-success" NumericButtonCssClass="btn btn-warning" NextPreviousButtonCssClass="btn btn-warning" />
                        </Fields>
                    </asp:DataPager>
                            </td>
                        </tr>
                </table>
            </div></div></div></div></div>
                  </div>
        </div>
        <script src="/assets/libs/jquery/dist/jquery.min.js"></script>
        </div>
   </div>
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