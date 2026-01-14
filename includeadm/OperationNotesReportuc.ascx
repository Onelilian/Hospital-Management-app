<%@ Control Language="C#" AutoEventWireup="true" CodeFile="OperationNotesReportuc.ascx.cs" Inherits="include_OperationNotesReportuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />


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
                $("[id$=hfPatientId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<style type="text/css">
    #assets-data-table {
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

    #tblEmpDetailx {
        width: 100%;
        border: 1px solid black;
        padding: 0px;
        margin: 0px;
        border-collapse: collapse;
    }

        #tblEmpDetailx td {
            padding: 5px;
        }

    #tblEmpDetailxx {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetailxx td {
            padding: 5px;
        }


    .report-info table tr td {
        padding: 3px 32px 2px 5px !important;
        text-transform: uppercase;
    }

    .Details.others table tr th {
        padding: 3px 10px 2px 5px !important;
    }

    .Details.others table tr td {
        padding: 3px 10px 2px 5px !important;
    }

    table{
        width: 100% !important;
    }

    .table > tbody > tr > td, .table > tbody > tr > th, .table > tfoot > tr > td, .table > tfoot > tr > th, .table > thead > tr > td, .table > thead > tr > th {
        padding: 3px !important;
        line-height: 1.42857143;
        vertical-align: top;
        border-top: 1px solid #ddd;
    }

    @media(min-width:401px) {
        .school_logo {
            flex-basis: 15% !important;
            flex-wrap: wrap !important;
        }

        .school_details {
            flex-basis: 68% !important;
            flex-wrap: wrap !important;
        }

        .report_header {
            display: flex !important;
        }

        .student-avatar {
            flex-basis: 15% !important;
            flex-wrap: wrap !important;
        }

        .myPanel {
            display: flex !important;
        }

        .myInnerPanel {
            flex-basis: 35% !important;
            flex-wrap: wrap !important;
        }

        .school_details h1 {
            font-size: 38px !important;
        }

        .school_details #txtTitle {
            font-size: 38px !important;
        }
    }

    @media(max-width:400px) {
        .school_logo {
            flex-basis: auto !important;
        }

        .school_details {
            flex-basis: auto !important;
        }

        .report_header {
            display: normal !important;
        }

        .lm {
            margin-left: 18% !important;
        }

        .school_details h1 {
            font-size: 22px !important;
        }

        .school_details #txtTitle {
            font-size: 22px !important;
        }

        .lt {
            font-size: 11px !important;
        }
    }

    @media print {
        .print-wrapper #admin-wrapper #sidebar {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .body {
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper #admin-wrapper #main, #admin-wrapper.collapse-sidebar #main {
            padding-left: 0;
            -webkit-print-color-adjust: exact;
        }

            .print-wrapper #admin-wrapper #main .top-bar-wrapper {
                display: none;
                -webkit-print-color-adjust: exact;
            }

        .print-wrapper .content {
            padding-top: 10px;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper #banner-wrapper {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .navigation {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .sub-main {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .print-me {
            display: block;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .hide-me, .print .hide-me {
            display: none !important;
            -webkit-print-color-adjust: exact;
        }
    }

    .lbl {
        border: 0 !important;
    }
</style>

<script>
    $(function () {
        $('.print').click(function () {
            $("body").addClass("print-wrapper");
            window.print();
            $("body").removeClass("print-wrapper");
        });
    })
</script>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Operation Note Report</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Medical Services</li>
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
                            <div class="page-header hide-me" style="margin-bottom: 0px; margin-top: 0px;">
                                <div class="breadcrumb-line" style="background-color: white; margin-left: 10px; margin-right: 10px; margin-bottom: 0px; margin-top: 0px;">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Patient Name or File Number</label>
                                                <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" class="form-control"></asp:TextBox>
                                                <asp:HiddenField runat="server" ID="hfPatientId" />
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="option hide-me" runat="server" id="hidePrintButton">
                                                <div class="form-col">
                                                    <label>&nbsp;&nbsp;</label><br />
                                                    <button class="print btn btn-info"><i class="fa fa-print"></i>&nbsp;Print</button>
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


        <div class="row">
            <asp:HiddenField runat="server" ID="hfCount" />
            <div class="col-sm-12 print-me" id="Div1" runat="server" style="margin-bottom: 2%" width="100%" visible="false">
                <asp:Panel class="report_card" runat="server" ID="PrintReport" Style="width: 100%; padding: 3%; background-color: #ffffff; height: auto;">
                    <div class="grid-view table-responsive">
                         <div class="report_header" style="display: flex; justify-content: flex-start;">
                        <div class="school_logo" style="flex-basis: 15%; flex-wrap: wrap">
                        </div>
                        <div class="school_logo" style="flex-basis: 5%; flex-wrap: wrap; text-align: right">
                            <img src="/image/Hilton.png" style="width: 120px; height: 100px;" />
                        </div>
                        <div class="school_details" style="flex-basis: 60%; flex-wrap: wrap">
                            <h3 style="font-size: 30px; font-weight: 800; outline-color: #fff; text-shadow: 10px 10px 10px 10px; color: #191142; text-align: center"><span runat="server" id="lblAppName"></span></h3>

                            <div class="address" style="display: flex; justify-content: space-around; margin-top: 10px;">
                                <div style="flex-basis: 100%; flex-wrap: wrap; font-size: 14px; color: #000; text-align: center; display: inline-block">
                                   <label runat="server" id="lblAddress"></label><br />
                                   <label runat="server" id="lblTelephone"></label><br />
                                   <label runat="server" id="lblEmailWebsite"></label>
                                </div>
                            </div>
                        </div>
                    </div>
                    </div>

                    <hr style="border: 2px solid #000 !important; margin-bottom: 2px !important; padding-bottom: 0 !important" />
                    <hr style="border: 1px solid #000 !important; margin-top: 0 !important; padding-top: 0 !important" />

                    <div class="table-responsive" style="margin-top: 4% !important">
                        <div class="panel-heading" style="text-align: center;">
                            <h4 class="panel-title"><b>OPERATION & POST-OPERATION TREATMENT NOTES</b></h4>
                        </div>
                        <table id="tblListOfPatientRecords" class="table table-bordered">

                            <tr>
                                <td>
                                    <b>Date</b>
                                </td>
                                <td style="white-space: nowrap">
                                    <b>Notes</b>
                                </td>

                                <td style="white-space: nowrap">
                                    <b>Remark</b>
                                </td>
                            </tr>

                            <asp:ListView ID="grdPatientOperationRecords" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <asp:HiddenField runat="server" ID="OperationNotesId" Value='<%# Eval("OperationNotesId")%>' />

                                            <label ID="OperationDate" class="lbl" TextMode="Date" runat="server" Text='<%# Eval("OperationDate")%>'>
                                            </label>
                                        </td>
                                        <td>
                                            <label runat="server" ID="NotesAndPrescriptions" Text='<%# Eval("NotesAndPrescriptions")%>' AutoComplete="off"></label>
                                        </td>
                                        <td>
                                            <label runat="server" ID="OperationRemark" Text='<%# Eval("OperationRemark")%>' AutoComplete="off"></label>
                                        </td>


                                    </tr>
                                </ItemTemplate>
                            </asp:ListView>

                        </table>
                    </div>
                </asp:Panel>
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
    document.getElementById("app7b").classList.add("active");
</script>
