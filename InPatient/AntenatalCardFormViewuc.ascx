<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AntenatalCardFormViewuc.ascx.cs" Inherits="InPatient_AntenatalPageViewuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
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

    .noUndl {
        text-decoration: none !important;
    }
</style>

<script type="text/javascript">
    function PrintPayroll() {
        var panel = document.getElementById("<%=hideReport.ClientID %>");
        var printWindow = window.open('', '', 'height=700,width=1000');
        printWindow.document.write('<html><head><title>ANTENATAL RECORD</title>');
        printWindow.document.write('</head><body >');
        printWindow.document.write(panel.innerHTML);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        setTimeout(function () {
            printWindow.print();
        }, 800);
        return false;
    }
</script>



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
            minLength: 1
        });
    });
</script>

<p style="color: #FF0000; text-align: center">
    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
</p>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Antenatal Records</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Maternity Mgt.</li>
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
                        <h4 class="card-title">ANTENATAL REGISTRATION RECORD</h4>
                        <div class="form-body">
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Search By Patient Name/File Number</label>
                                                <asp:TextBox ID="txtSearch" runat="server" class="form-control" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" AutoComplete="off"></asp:TextBox>
                                                <asp:HiddenField ID="hfSearchId" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>&nbsp; </label>
                                                <br />
                                                <asp:Button ID="PrintButton" runat="server" class="btn btn-info" Text="Print Report" OnClientClick="return PrintPayroll();" />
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

        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body" runat="server" id="hideReport" visible="true">
                        <asp:Label runat="server" ID="lblReportTitle"></asp:Label><br />
                        <br />
                        <%--<h4 class="card-title">STAFF CATEGORY RECORDS</h4>--%>
                        <div class="table-responsive">
                            <table class="table table-striped table-bordered display" style="width: 100%">
                                <thead>
                                    <tr>
                                        <td><b>S/No.</b></td>
                                        <td><b>Patient Name</b></td>
                                        <td><b>Date Registered</b></td>
                                        <td><b>Status</b></td>
                                        <td><b>Action</b></td>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView ID="lvData" OnItemCommand="lvData_ItemCommand" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("PatientName")%>
                                                </td>
                                                <td>
                                                    <%#Eval("DateRegistered")%>
                                                </td>
                                                <td>
                                                    <%#Eval("AntenatalStatus")%>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <asp:LinkButton ID="lnkEdit" CssClass="noUndl" runat="server" CommandArgument='<%#Eval("AntenatalId") %>' CommandName="Edt"><i class="fa fa-edit" style="color:darkorange"></i>&nbsp;Edit</asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                </tbody>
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
    document.getElementById("app10").classList.add("active");
    document.getElementById("app10").nextElementSibling.style.display = "block";
</script>
