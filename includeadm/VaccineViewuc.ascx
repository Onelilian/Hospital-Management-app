<%@ Control Language="C#" AutoEventWireup="true" CodeFile="VaccineViewuc.ascx.cs" Inherits="includeadm_VaccineViewucuc" %>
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

    .altRow {
        background-color: #EFEFEF;
    }
</style>




<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">VACCINE RECORDS</h4>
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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="MessageLabel" runat="server"></asp:Label>
    </p>
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="card-title"><b>VACCINE RECORDS</b></h4>
                        </div>
                        <div class="row">
                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100">
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow bg-dark text-white">
                                        <td><b>No</b></td>
                                        <td><b>Vaccine Name</b></td>
                                        <td><b>Amount</b></td>
                                        <td><b>Action</b></td>
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("VaccinationName")%>
                                                </td>
                                                <td>
                                                    <%#Eval("VaccinePrice")%>
                                                </td>
                                                <td>
                                                    <%--<asp:ImageButton ID="imgBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%#Bind("VaccinationId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%><asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Bind("VaccinationId") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>

                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                    <tr class="altRow">
                                        <td colspan="4">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-primary" NextPreviousButtonCssClass="btn btn-dark" />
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
