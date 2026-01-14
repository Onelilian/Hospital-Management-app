<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientProceureuc.ascx.cs" Inherits="includeadm_PatientProceureuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetPatient") %>',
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">LIST OF PATIENT PRESCRIBED PROCEDURES</h4>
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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">SEARCH PATIENT PROCEDURE BY PATIENT NAME</h4>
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
                                                <label>Patient Name or File Number</label>
                                                <asp:TextBox ID="txtSearch" class="form-control" runat="server"></asp:TextBox>
                                                <asp:HiddenField ID="hfSearchId" runat="server" />
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-success" Text="Search" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row">
            <div class="col-sm-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">LIST OF PATIENT PRESCRIBED PROCEDURES</h4>
                        </div>

                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto" width="100">
                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                <tr class="altRow bg-dark text-white">
                                    <td><b>No</b></td>
                                    <td><b>Patient Name</b></td>
                                    <td><b>Procedure Name</b></td>
                                    <td><b>Description</b></td>
                                    <td style="text-align: right"><b>Total</b></td>
                                    <td><b>Date</b></td>
                                    <td runat="server" visible="false"><b>Action</b></td>
                                </tr>
                                <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand">
                                    <ItemTemplate>
                                        <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                            <td><%#Container.DataItemIndex+1 %></td>
                                            <td><%#Eval("PatientName") %></td>
                                            <td><%#Eval("ProcedureName") %></td>
                                            <td><%#Eval("ProcedureDescription") %></td>
                                            <td style="text-align: right; color: #15bf49"><%#Eval("Total") %></td>
                                            <td><%#Eval("ProceedureDate") %></td>
                                            <td runat="server" visible="false">
                                                <asp:ImageButton ID="imgBtnEdit" Visible="false" runat="server" CommandArgument='<%#Bind("PatientProcedureID") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit  record" />
                                                <asp:ImageButton ID="imgBtnDelete" Visible="false" runat="server" CommandArgument='<%#Bind("PatientProcedureID") %>' CommandName="Del" Enabled="false" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" dToolTip="Delete a record" />
                                            </td>
                                    </ItemTemplate>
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

<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("PharmacyMenu").classList.add("active");
    document.getElementById("PharmacyMenu").nextElementSibling.style.display = "block";
</script>
