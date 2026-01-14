<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabTestNamesViewuc.ascx.cs" Inherits="includeadm_lLabTestNamesViewuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />
<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetLabTest") %>',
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
                $("[id$=hfSearchId]").val(i.item.val);
            },
            minLength: 2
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">View Laboratory test Name  </h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Laboratory</li>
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
                            <h4 class="panel-title">SEARCH LAB TEST BY NAME</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-10">
                                            <div class="form-group">
                                                <label>Lab Test Name</label>
                                                <asp:TextBox ID="txtSearch" class="form-control" runat="server"></asp:TextBox>
                                                <asp:HiddenField ID="hfSearchId" runat="server" />
                                            </div>
                                        </div>
                                        
                                        <div class="col-sm-2">
                                            <label>&nbsp; </label>
											<br />
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-info" Text="Search" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="panel-heading">
                                            <h4 class="panel-title">LIST OF LAB TESTS </h4>
                                        </div>

                                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow bg-dark text-white">
                                                    <td><b>No</b></td>
                                                    <td><b>Lab Category</b></td>
                                                    <td><b>Lab Name</b></td>
                                                    <td><b>TestFee</b></td>
                                                    <td><b>Action</b></td>
                                                </tr>
                                                <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand">
                                                    <ItemTemplate>
                                                        <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                                            <td><%#Container.DataItemIndex+1 %></td>
                                                            <td><%#Eval("LaboratoryCategoryDesc") %></td>
                                                            <td><%#Eval("LaboratoryName1") %></td>
                                                            <td><%#Eval("TestFee") %></td>

                                                            <td>
                                                                <%--<asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("LaboratoryNameId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit  record" />--%>

                                                                <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Bind("LaboratoryNameId") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                                </asp:LinkButton>
                                                                <%--<asp:LinkButton ID="AddSubDetails" CssClass="linkClass" CommandName="AddSub" ToolTip="Click to add Lab details" CommandArgument='<%#Eval("LaboratoryNameId")%>' runat="server" ForeColor="#808080"><i style="color:red" class="fa fa-plus"></i>&nbsp;Add Details</asp:LinkButton>--%>

                                                                <asp:ImageButton ID="imgBtnDelete" runat="server" CommandArgument='<%#Bind("LaboratoryNameId") %>' CommandName="Del" Enabled="false" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" dToolTip="Delete a record" Visible="false" />
                                                            </td>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>

                                                </asp:ListView>
                                                <tr class="altRow">
                                                    <td colspan="15">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
        </div>
    </div>
</div>
<%--<script src="/assets/libs/jquery/dist/jquery.min.js"></script>--%>
