<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientAdmissionViewuc.ascx.cs" Inherits="includeadm_PatientAdmissionViewuc" %>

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

    /*.altRow {
        background-color: #EFEFEF;
    }*/
</style>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Admitted Patient</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Admission Management</li>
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
                    <p style="color: #FF0000; text-align: center">
                        <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                    </p>
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="card-title">SEARCH ADMISSION BY PATIENT NAME OR NUMBER</h4>
                        </div>
                        <div class="row">
                            <div class="col-sm-10">
                                <div class="form-group">
                                    <label>Patient Name</label>
                                    <asp:TextBox ID="txtSearch" class="form-control" runat="server"></asp:TextBox>
                                    <asp:HiddenField ID="hfSearchId" runat="server" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-sm-2">
                                <div class="clearfix"></div>
                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>


            <div class="container-fluid">
                <div class="row">
                    <div class="col-12" id="grid1" runat="server" visible="false">
                        <div class="card">
                            <div class="card-body">
                                <div class="col-sm-12">
                                    <h4 class="card-title">PATIENTS ADMISSION RECORDS</h4>
                                    <div class="table-responsive">
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow bg-dark text-white">
                                                <td><b>No</b></td>
                                                <td><b>Patient Name</b></td>
                                                <td><b>Ward Name</b> </td>
                                                <td><b>Date Admitted</b></td>
                                                <td><b>Status</b></td>
                                                <td><b>Action</b></td>
                                            </tr>
                                            <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PatientName")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("WardName")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("AdmissionDate")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("AdmissionStatus")%>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <asp:LinkButton ID="imgBtnEdit" CausesValidation="false" runat="server" CommandArgument='<%#Bind("AdmissionId") %>' CommandName="Edt" ToolTip="Edit record."><i class="fa fa-edit" style="color:orange"></i><la>Edit </la></asp:LinkButton>&nbsp;&nbsp;<asp:LinkButton ID="imgBtnChart" CausesValidation="false" runat="server" CommandArgument='<%#Bind("PatientId") %>' CommandName="Chart" ToolTip="Treatment Sheet."><i class="fa fa-stethoscope" style="color:black"></i><la>Treatment Sheet</la></asp:LinkButton>&nbsp;&nbsp;
                                        <asp:LinkButton ID="imgBtnDelete" CausesValidation="false" Visible="false" runat="server" CommandArgument='<%#Bind("AdmissionId") %>' CommandName="Del" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete record"><i class="fa fa-trash" style="color:red">&nbsp;Delete</i></asp:LinkButton>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:ListView>
                                            <tr class="altRow">
                                                <td colspan="7">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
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
    document.getElementById("app4").classList.add("active");
    document.getElementById("app4").nextElementSibling.style.display = "block";
</script>
