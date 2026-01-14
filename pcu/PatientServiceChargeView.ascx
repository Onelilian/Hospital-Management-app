<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientServiceChargeView.ascx.cs" Inherits="includeadm_PatientServiceChargeView" %>

<div class="content">
    <div class="row">
        <div class="col-sm-12">
            <div class="panel panel-default">                          
                <div class="panel-heading">
                    <h4 class="panel-title">Patient Service Charge</h4>
               </div>
                 <div id="grid1" class="grid-view table-responsive" style="height: auto; overflow: scroll;" width="100" runat="server">
                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                        <tr class="altRow">
                            <td><b>No</b></td>
                            <td><b>Patient</b> </td>
                            <td><b>Description</b> </td>
                            <td><b>Service Rendered</b> </td>
                            <td><b>Price</b> </td> 
                            <td><b>Created Date</b> </td> 
                        </tr>
                        <asp:ListView ID="ListViewData" runat="server" OnPagePropertiesChanging="ListViewData_PagePropertiesChanging">
                            <ItemTemplate>
                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                    <td><%#Container.DataItemIndex+1%></td>
                                    <td><%#Eval("PatientId")%></td>
                                    <td><%#Eval("Description")%></td> 
                                    <td><%#Eval("ServiceChargeListID")%></td>
                                    <td><%#Eval("Price")%></td>
                                    <td><%#Eval("ServiceDate")%></td>
                                   </tr>
                                   </ItemTemplate>
                                   <EmptyDataTemplate>No data</EmptyDataTemplate>
                                   </asp:ListView>
                                   <tr class="altRow">
                                        <td colspan="6">Go to page: &nbsp; &nbsp;
                                            <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="20">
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