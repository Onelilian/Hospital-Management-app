<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ChildDeliveryListAdd.ascx.cs" Inherits="InPatient_ChildDeliveryListAdd" %>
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
    /*
    .altRow {
        background-color: #EFEFEF;
    }*/
</style>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Child Delivery</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="/Dashboard.aspx" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Maternity Mgt.</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>


    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body">
                        <h4 class="card-title">Child Delivery Records</h4>
                        <div class="table-responsive" runat="server" id="grid1">
                            <table class="table table-striped table-bordered display" style="width: 100%">
                                <thead>
                                    <tr class="altRow">
                                        <td><b>No</b></td>
                                        <td><b>Patient  Name</b> </td>
                                        <td><b>Nurse  Name</b> </td>

                                        <td><b>First Stage</b> </td>
                                        <td><b>Second Stage</b></td>
                                        <td><b>Third Stage</b></td>
                                        <td><b>Drug Used</b></td>
                                        <td><b>Date</b></td>
                                        <td><b>Time </b></td>
                                        <td><b>Action</b></td>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand" OnPagePropertiesChanging="ListViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td><%#Eval("PatientID")%></td>
                                                <td><%#Eval("StaffID")%></td>
                                                <td><%#Eval("DurationFirstStage")%></td>
                                                <td><%#Eval("DurationSecondStage")%></td>
                                                <td><%#Eval("DurationThirdStage")%></td>

                                                <td><%#Eval("DrugUseID")%></td>
                                                <td><%#Eval("DateDelivered")%></td>
                                                <td><%#Eval("TimeDelivered")%></td>

                                                <td>
                                                    <%--//==== Here we have used CommandName property to distinguish which button is 
                                                      clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                    <asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("ChildDeliveryID") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />
                                                    <asp:ImageButton ID="imgBtnDelete" runat="server" CommandArgument='<%#Eval("ChildDeliveryID") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." />
                                                </td>

                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>

                                    </asp:ListView>
                                </tbody>
                                <tr class="altRow">
                                    <td colspan="10">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="20">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
