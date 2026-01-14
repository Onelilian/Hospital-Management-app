<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NewsLetteruc.ascx.cs" Inherits="include_AdmissionLetteruc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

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

    table {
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">DailyShiftClosingReport</h4>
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

    <div class="page-header hide-me" style="margin-bottom: 0px; margin-top: 0px;">
        <div class="breadcrumb-line" style="background-color: white; margin-left: 10px; margin-right: 10px; margin-bottom: 0px; margin-top: 0px;">
            <div class="row" style="text-align: right">
                <div class="option hide-me" runat="server" id="hidePrintButton" style="float: right; text-align: right; width: 100%">
                    <div class="form-row" style="padding: 15px !important">
                        <div class="form-col">
                            <button class="print btn"><i class="fa fa-print"></i>&nbsp;Print</button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>


    <div class="content">
        <div class="row">
            <asp:HiddenField runat="server" ID="hfCount" />
            <div class="col-sm-12 print-me" id="Div1" runat="server" style="margin-bottom: 2%" width="100%" visible="false">
                <asp:Panel class="report_card" runat="server" ID="PrintReport" Style="width: 100%; padding: 3%; background-color: #ffffff; height: auto;">
                    <div class="grid-view table-responsive">
                        <div class="report_header" style="display: flex; justify-content: flex-start; margin: auto; margin-top: 5px; width: 100%">
                            <div class="school_logo" style="flex-basis: 15%; flex-wrap: wrap; padding-top: 8px; text-align: left">
                                <img src="/Image/logo.png" style="width: 120px; height: 100px;" id="LogoImage" runat="server" />
                            </div>
                            <div class="school_details" style="flex-basis: 85%; text-align: left; flex-wrap: wrap">
                                <h1 id="txtTitle" runat="server" style="font-size: 30px; font-weight: 600; outline-color: #fff; text-shadow: 10px 10px 10px 10px; text-align: left; padding-bottom: 0; padding-top: 0px; margin-top: 0;"><b style="font-family: 'Bookman Old Style'; font-weight: 600"></b></h1>

                                <div style="width: 100%">
                                    <div style="font-size: 16px; text-align: left; display: inline-block" runat="server" id="lblAddEmailPhoneHeader">
                                        <label><b style="padding-top: 0; padding-bottom: 0; margin-top: 0; margin-bottom: 0">ADDRESS: </b><span runat="server" id="txtAddress" style="color: #000"></span></label>
                                        <br />
                                        <label><b style="padding-top: 0; padding-bottom: 0; margin-top: 0; margin-bottom: 0">EMAIL:</b> <span runat="server" id="txtEmailAddress" style="color: #000"></span>&nbsp;&nbsp; <b>TEL:</b> <span runat="server" id="txtTelephone" style="color: #000"></span></label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <hr style="border: 2px solid #000 !important; margin-bottom: 2px !important; padding-bottom: 0 !important" />
                    <hr style="border: 1px solid #000 !important; margin-top: 0 !important; padding-top: 0 !important" />

                    <div style="margin-top: 4% !important">
                        <div style="text-align: right">
                            <h5 runat="server" id="lblEventStartDate"></h5>
                        </div>
                        <div style="font-family: Tahoma !important; font-weight: bold">
                            <h4 runat="server" id="lblNurseName" style="font-weight: bold"></h4>
                        </div>

                        <div style="font-family: Tahoma !important; font-weight: bold">
                            <h4 runat="server" id="lblEventTitle" style="font-weight: bold"></h4>
                        </div>

                        <p style="text-align: justify !important">
                            <label runat="server" id="lblEventDesc"></label>
                        </p>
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
