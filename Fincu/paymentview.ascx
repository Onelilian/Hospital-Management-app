<%@ Control Language="C#" AutoEventWireup="true" CodeFile="paymentview.ascx.cs" Inherits="includeadm_paymentview" %>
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

    /*.altRow {
        background-color: #EFEFEF;
    }*/
</style>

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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
    </p>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body">
                        <h4 class="card-title">PATIENT PAYMENT RECORDS</h4>
                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100">
                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                            <div class="table-responsive">
                                <table id="tblEmpDetails" class="table table-striped table-bordered display" style="width: 100%">
                                    <thead>
                                        <tr class="altRow">
                                            <td><b>No</b> </td>
                                            <td><b>PatientName</b> </td>
                                            <td><b>Description</b> </td>
                                            <td><b>TotalAmount</b> </td>
                                            <td><b>AmountPaid</b> </td>
                                            <td><b>Balance</b> </td>
                                            <td><b>ModeOfPayment</b> </td>
                                            <td><b>CreatedDate</b> </td>
                                        </tr>
                                    </thead>
                                    <tbody>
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
                                                        <%#Eval("TotalAmount")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("AmountPaid")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("Balance")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("ModeOfPayment")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("CreatedDate")%>
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                            <EmptyDataTemplate>
                                                No data
                                            </EmptyDataTemplate>
                                        </asp:ListView>
                                    </tbody>
                                    <tr class="altRow">
                                        <td colspan="9">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="50">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";

</script>
