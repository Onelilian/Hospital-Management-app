<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequisitionView.ascx.cs" Inherits="includeadm_RequisitionView" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStaff") %>',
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
            minLength: 1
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">REQUISITION RECORDS</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Records</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Search Staff</h4>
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
                                                <label>Staff Name </label>
                                                <asp:TextBox ID="txtSearch" class="form-control" runat="server" AutoCompleteType="Disabled"></asp:TextBox>
                                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" OnClick="Submit" class="btn btn-info" Text="Search" />
                                            <asp:Label ID="hideId" runat="server" Visible="False"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                        <div class="col-sm-12">
                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100" visible="false">
                            <div class="card panel-default">
                                <div class="card-body">
                       
                            <div class="panel-heading">
                                <h4 class="panel-title">REQUISITION RECORDS</h4>
                            </div>
                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                <tr class="altRow">
                                    <td><b>No.</b> </td>
                                    <td><b>Date</b></td>
                                    <td><b>From</b></td>
                                    <td><b>To</b></td>
                                    <td><b>Drug</b></td>
                                    <td><b>Description</b></td>
                                    <td><b>Quantity</b></td>
                                    <td><b>Units(Kg)</b></td>
                                    <td><b>Cost Per Units</b></td>
                                    <td><b>Value</b></td>
                                    <td><b>Requested By</b></td>
                                    <td><b>RequestedBy Remark</b></td>
                                    <td><b>Requested Date</b></td>
                                    <td><b>Approved By</b> </td>
                                    <td><b>ApprovedBy Remark</b></td>
                                    <td><b>Approved Date</b></td>
                                    <td><b>Action</b></td>
                                </tr>
                                <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="LVData_PagePropertiesChanging">
                                    <ItemTemplate>
                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow"%>'>
                                            <td>
                                                <%#Container.DataItemIndex+1 %>
                                            </td>
                                            <td><%#Eval("RequisitionDate")%></td>
                                            <td><%#Eval("FromWho")%></td>
                                            <td><%#Eval("ToWho")%></td>
                                            <td><%#Eval("DrugId")%></td>
                                            <td><%#Eval("Description")%></td>
                                            <td><%#Eval("QuantityRequired")%></td>
                                            <td><%#Eval("UnitsSupplied")%></td>
                                            <td><%#Eval("CostPerUnitSupplied")%></td>
                                            <td><%#Eval("ValueSupplied")%></td>
                                            <td><%#Eval("RequestedBy")%></td>
                                            <td><%#Eval("RequestedByRemark")%></td>
                                            <td><%#Eval("RequestedDate")%></td>
                                            <td><%#Eval("ApprovedBy")%></td>
                                            <td><%#Eval("ApprovedByRemark")%></td>
                                            <td><%#Eval("ApprovedDate")%></td>
                                            <td>
                                                <%--//==== Here we have used CommandName property to distinguish which button is 
                                                    clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                <asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("DrugRequistionId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />
                                                <asp:ImageButton ID="imgBtnDelete" runat="server" Enabled="false" CommandArgument='<%#Eval("RequisitionId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <EmptyDataTemplate>
                                        No data
                                    </EmptyDataTemplate>
                                </asp:ListView>
                                <tr class="altRow">
                                    <td colspan="17">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-info" NextPreviousButtonCssClass="btn btn-dark" />
                        </Fields>
                    </asp:DataPager>
                                    </td>
                                </tr>
                            </table>
                            <asp:HiddenField ID="HiddenField1" runat="server" />
                        </div>
                    </div>
                                </div></div>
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
