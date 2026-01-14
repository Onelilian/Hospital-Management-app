<%@ Control Language="C#" AutoEventWireup="true" CodeFile="patientView.ascx.cs" Inherits="includeadm_patientView" %>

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
                    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                </p>
<div class="content">
    <div class="row">
        <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">PATIENT RECORDS</h4>
                </div> 
                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: scroll;" width="100" visible="false">
                                <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow">
                                        <td><b>No</b> </td>
                                        <td><b>Photo</b> </td>
                                        <td><b>Patient</b> </td>
                                        <td><b>Gender</b> </td>
                                         <td><b>Phone Number</b> </td>
                                        <td><b>Blood Group</b> </td> 
                                         <td><b>GenoType</b> </td>  
                                        <td><b>Reference Card Number</b> </td> 
                                        <td><b>Admission Date</b> </td>
                                        <%--<td><b>Discharge Date</b> </td> 
                                         <td><b>Diagnoses</b> </td> --%>
                                        <td><b>Registered Date</b> </td>  
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                 <td>
                                                   <asp:Image ID="PatientPix" ImageUrl='<%# Bind("Photo")%>' Width="30px" Height="30px" runat="server" ImageAlign="Middle" /></td>
                                                <td>
                                                    <%#Eval("Name")%>
                                                </td>

                                                <td>
                                                    <%#Eval("Gender")%>
                                                </td>
                                                   <td>
                                                    <%#Eval("Phone")%>
                                                </td>
                                                <td>
                                                    <%#Eval("BloodGroup")%>
                                                </td>
                                                <td>
                                                    <%#Eval("GenoType")%>
                                                </td>     
                                                   <td>
                                                    <%#Eval("ReferenceCardNumber")%>
                                                </td>   
                                                <td>
                                                    <%#Eval("AdmissionDate")%>
                                                </td>   
                                                <%--<td>
                                                    <%#Eval("DischargeDate")%> 
                                                </td>  
                                                <td>
                                                    <%#Eval("DiagnosDescr")%>
                                                </td>     --%>
                                                 <td>
                                                    <%#Eval("CreatedDate")%>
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";
</script>