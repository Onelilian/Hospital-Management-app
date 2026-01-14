<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DrugsViewuc.ascx.cs" Inherits="includeadm_DrugsView" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDrug") %>',
                    data: "{ 'prefix': '" + request.term + "'}",
                    dataType: "json",
                    type: "POST",
                    contentType: "application/json; charset=utf-8",
                    success: function (data) {
                        response($.map(data.d, function (item) {
                            return {
                                label: item.split('-')[0],
                                val: item.split('-')[1]
                            }
                        }))
                    },
                    error: function (response) {
                        alert(response.responseText);
                    },
                    failure: function (response) {
                        alert(response.responseText);
                    }
                });
            },
            select: function (e, i) {
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Drug View</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Pharmacy</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Search Drug</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Drug Name</label>
                                                <asp:TextBox ID="txtSearch" class="form-control" runat="server"></asp:TextBox>
                                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">DRUG RECORDS</h4>
                        </div>
                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100" visible="false">
                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                <tr class="altRow bg-dark text-white">
                                    <td><b>No</b> </td>
                                    <td><b>Drug Name</b> </td>
                                    <td><b>Hospital Price</b> </td>
                                    <td><b>Date Created</b> </td>
                                    <td><b>Action</b> </td>
                                </tr>
                                <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                    <ItemTemplate>
                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                            <td>
                                                <%#Container.DataItemIndex+1%>
                                            </td>
                                            <td>
                                                <%#Eval("DrugDescription")%>
                                            </td>
                                            <td>
                                                <%#Eval("HospPrice")%>
                                            </td>
                                            <td>
                                                <%#Eval("CreatedDate")%>
                                            </td>

                                            <td>
                                                <%--//==== Here we have used CommandName property to distinguish which button is 
                        clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                <%--<asp:ImageButton ID="imgBtnEdit" CausesValidation="false" runat="server" CommandArgument='<%#Bind("DrugId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>
                                                <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Staff Record" CommandArgument='<%#Eval("DrugId")%>' ForeColor="#808080" runat="server"><i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>
                                                <asp:ImageButton ID="imgBtnDelete" CausesValidation="false" runat="server" CommandArgument='<%#Eval("DrugId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <EmptyDataTemplate>
                                        No data
                                    </EmptyDataTemplate>
                                </asp:ListView>
                                <tr class="altRow">
                                    <td colspan="12">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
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
