<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BillTypeViewuc.ascx.cs" Inherits="includeadm_BillTypeView" %>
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">RECORD PATIENT&#39;S PAYMENT</h4>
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
    <div class="container-fluid">
        <div class="col-sm-12" id="Panel1" runat="server">
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                            </p>
                            <div class="content">
                                <div class="row">
                                    <div class="col-sm-12">
                                        <div class="panel panel-default">
                                            <div class="panel-heading">
                                                <h4 class="panel-title">BILL TYPE RECORD</h4>
                                            </div>

                                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100" visible="false">
                                                <asp:HiddenField ID="hfFluidtypeId" runat="server" />
                                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                    <tr class="altRow bg-dark text-white">
                                                        <td><b>N.O</b></td>
                                                        <td><b>Bill Name</b> </td>
                                                        <td><b>Action</b> </td>
                                                    </tr>
                                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%#Container.DataItemIndex+1%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("BillingTypeDesc")%>
                                                                </td>
                                                                <td>
                                                                    <%--//==== Here we have used CommandName property to distinguish which button is 
                        clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                                    <%--<asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("BillingTypeId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>
                                                                    <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Eval("BillingTypeId")%>' ForeColor="#808080" runat="server"><i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>
                                                                    <asp:ImageButton ID="imgBtnDelete" runat="server" CommandArgument='<%#Eval("BillingTypeId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>
                                                    </asp:ListView>
                                                    <tr class="altRow">
                                                        <td colspan="3">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="20">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-primary" NextPreviousButtonCssClass="btn btn-dark" />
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