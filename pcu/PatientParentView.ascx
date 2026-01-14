<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientParentView.ascx.cs" Inherits="includeadm_PatientParentView" %>
<p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                </p>
<div class="content">
    <div class="row">
        <div class="col-sm-12">
            <div class="panel panel-default">                          
                <div class="panel-heading">
                    <h4 class="panel-title">PATIENT PARENT RECORDS</h4>
               </div>
                 <div id="grid1" class="grid-view table-responsive" style="height: auto; overflow: scroll;" width="100" runat="server">
                     <asp:HiddenField ID="hfselectedRecord" runat="server" />
                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                        <tr class="altRow">
                            <td><b>No</b></td>
                            <td><b>Patient Name</b></td>
                            <td><b>Parent Name</b> </td>
                            <td><b>Email</b> </td>
                            <td><b>Mobile No1</b> </td>
                            <td><b>Mobile No2</b> </td> 
                            <td><b>Address</b> </td>  
                             <td><b>Parent Pin No.</b> </td> 
                        </tr>
                         <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand" OnPagePropertiesChanging="ListViewData_PagePropertiesChanging">
                            <ItemTemplate>
                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                     <td><%#Eval("patientFirstName")%></td>
                                    <td><%#Eval("ParentName")%></td>
                                    <td><%#Eval("Email")%></td> 
                                    <td><%#Eval("MobileNo1")%></td>
                                    <td><%#Eval("MobileNo2")%></td>
                                    <td><%#Eval("Address")%></td>
                                    <td><%#Eval("ParentPinNum")%></td>
                                   </tr>
                                         </ItemTemplate>
                                            <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>
                          
                                        </asp:ListView>
                                                 <tr class="altRow">
                                                                <td colspan="8">Go to page: &nbsp; &nbsp;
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";

</script>