<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientHistoryView.ascx.cs" Inherits="includeadm_PatientHistoryView" %>
<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        height:100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    .normalRow {
        background-color: lightgray;
    }

    .altRow {
        background-color: antiquewhite;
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
                    <h4 class="panel-title">PATIENT PAST HISTORY RECORD</h4>
                </div>               
                <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: scroll;" width="100">
                    <asp:HiddenField ID="hfContactId" runat="server" />
                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                        <tr class="altRow">
                            <td><b>No</b></td>
                            <td><b>Patient</b></td>
                            <td><b>You take alcohol?</b></td>
                             <td><b>Are you Asthmatic?</b></td>
                             <td><b>COPD</b></td>
                             <td><b>Are you epileptic?</b></td>
                             <td><b>High blood pressure?</b></td>
                             <td><b>Known Allergies?</b></td>
                             <td><b>Had Any operation/surgery?</b></td>
                             <td><b>Other Health Issues</b></td>
                             <td><b>Past Hospital Admission(s)</b></td>
                        </tr>
                        <asp:ListView ID="GridViewData" runat="server" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                            <ItemTemplate>
                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                    <td>
                                        <%#Container.DataItemIndex+1%>
                                    </td>
                                    <td>
                                        <%#Eval("ContactName")%>
                                    </td>
                                    <td>
                                        <%#Eval("Alcohol")%>
                                    </td>
                                     <td>
                                        <%#Eval("Asthma")%>
                                    </td>
                                     <td>
                                        <%#Eval("COPD")%>
                                    </td>
                                     <td>
                                        <%#Eval("Epilepsy")%>
                                    </td>
                                     <td>
                                        <%#Eval("HBP")%>
                                    </td>
                                     <td>
                                        <%#Eval("KnownAlergy")%>
                                    </td>
                                     <td>
                                        <%#Eval("OperationSurgery")%>
                                    </td>
                                     <td>
                                        <%#Eval("Others")%>
                                    </td>
                                     <td>
                                        <%#Eval("PastHospitalAdmission")%>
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