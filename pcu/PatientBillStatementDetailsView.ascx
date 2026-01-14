<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientBillStatementDetailsView.ascx.cs" Inherits="includeadm_PatientBillStatementDetailsView" %>
<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    .normalRow {
        background-color:lightgray;
    }

    .altRow {
        background-color:antiquewhite;
    }
</style>
    <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>
<div class="content">
    <div class="row">        
        <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">PATIENT BILL STATEMENT RECORDS</h4>
                </div> 
                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: scroll;" width="100">
                                <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow">
                                        <td><b>No</b> </td>                                        
                                        <td><b>PatientName</b> </td> 
                                         <td><b>Visit Description</b> </td> 
                                         <td><b>Billing Type</b> </td>    
                                         <td><b>Amount</b> </td>    
                                         <td><b>Bill Date</b> </td> 
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("Name")%>
                                                </td>
                                                 <td>
                                                    <%#Eval("Description")%>
                                                </td> 
                                                <td>
                                                    <%#Eval("BillType")%>
                                                </td> 
                                                <td>
                                                    <%#Eval("Amount")%>
                                                </td> 
                                                <td>
                                                    <%#Eval("BillDate")%>
                                                </td>   
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                    <tr class="altRow">
                                        <td colspan="12">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="20">
                        <Fields>
                          <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-success" NumericButtonCssClass="btn btn-warning" NextPreviousButtonCssClass="btn btn-warning" />
                        </Fields>
                    </asp:DataPager>
                                        </td>
                                    </tr>
                                </table>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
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
    document.getElementById("app8").classList.add("active");
    document.getElementById("app8").nextElementSibling.style.display = "block";

</script>