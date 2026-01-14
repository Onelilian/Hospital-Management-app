<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientDepositsDetails.ascx.cs" Inherits="Reports_PatientDepositsDetails" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="AjaxToolkit" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<script>
    $(function () {
        $('.print').click(function () {
            $("body").addClass("print-wrapper");
            window.print();
            $("body").removeClass("print-wrapper");
        });
    })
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
    /*
    .altRow {
        background-color: #EFEFEF;
    }*/

    #tblEmpDetailx {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetailx td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    /*.altRow {
        background-color: #EFEFEF;
    }*/
    .excelImg {
        height: 35px;
        width: 44px;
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

        table .table-striped .table-bordered {
            background-color: #FFFFFF;
        }

        .table-striped .table-bordered .normalRow {
            background-color: #FFFFFF;
        }

        .table-striped .table-bordered .altRow {
            background-color: #FFFFFF;
        }

        .Details {
            border: hidden;
        }
    }

    .spaceright {
        margin-right: 10px;
    }

    .excelImg {
        height: 35px;
        width: 44px;
    }

    .Calendar .ajax__calendar_container {
        background-color: #DEF1F4;
        border: solid 1px #77D5F7;
        width: 250px;
    }

    .Calendar .ajax__calendar_body {
        width: 200px;
        height: 180px; /* modified */
        position: relative;
        background-color: #DEF1F4;
        border: solid 1px #77D5F7;
    }

    .Calendar .ajax__calendar_day {
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 11px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        border: solid 1px #E0E0E0;
        text-transform: uppercase;
        margin: 1px;
        width: 25px !important;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 25px; /* added */
    }

    .Calendar .ajax__calendar_year {
        border: solid 1px #E0E0E0;
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 10px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        vertical-align: middle;
        margin: 1px;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 40px; /* added */
    }

    .Calendar .ajax__calendar_month {
        border: solid 1px #E0E0E0;
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 10px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        vertical-align: middle;
        margin: 1px;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 40px; /* added */
    }
</style>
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
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>


<script type="text/javascript">
    function ChangeCalendarView(sender, args) {
        sender._switchMode("Days", true);
    }
</script>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Register New Staff</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Staff Management</li>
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
                        <%--<h4 class="card-title">Add Staff Record</h4>--%>
                        <div class="form-body">
                            <div class="row">
                                <div class="col-sm-12 hide-me">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h4 class="panel-title">&nbsp;<strong>Patient Deposit Report</strong></h4>
                                        </div>

                                        <div class="panel-body">
                                            <div class="col-sm-12">

                                                <div class="panel-body">



                                                    <div class="row">
                                                        <div class="col-sm-3" runat="server" id="patId" visible="false">
                                                            <div class="form-group">
                                                                <label>Search Patient</label>
                                                                <asp:TextBox ID="txtSearch" class="form-control" runat="server"></asp:TextBox>
                                                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                                            </div>
                                                        </div>
                                                        <div class="col-md-6" runat="server" visible="false">
                                                            <div class="form-group">
                                                                <label>Scheme/HMO Name </label>
                                                                &nbsp;<asp:DropDownList ID="ddlSchemeName" runat="server" class="form-control"></asp:DropDownList>

                                                            </div>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Bill Start-Date </label>
                                                                &nbsp;<asp:TextBox ID="txtSearchDate" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                                                <AjaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" PopupPosition="TopRight"
                                                                    CssClass="Calendar"
                                                                    Format="yyyy-MM-dd" PopupButtonID="txtSearchDate" TargetControlID="txtSearchDate">
                                                                </AjaxToolkit:CalendarExtender>
                                                            </div>
                                                        </div>

                                                        <div class="col-md-3">
                                                            <div class="form-group">
                                                                <label>Bill End-Date</label>
                                                                <asp:TextBox ID="EndDateTextBox" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                                                <AjaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server" PopupPosition="TopRight" CssClass="Calendar"
                                                                    Format="yyyy-MM-dd" PopupButtonID="EndDateTextBox" TargetControlID="EndDateTextBox">
                                                                </AjaxToolkit:CalendarExtender>
                                                            </div>
                                                        </div>
                                                    </div>

                                                    <div class="row">
                                                        <div class="col-sm-6">
                                                            <div class="clearfix"></div>
                                                            <asp:Button ID="SubmitButton" runat="server" OnClick="Submit" class="btn btn-primary" Text="Search" />

                                                            &nbsp;&nbsp;&nbsp;&nbsp;
                                                     <asp:Button ID="PrintButton" runat="server" class="btn btn-info" Text="Print Report" OnClientClick="return PrintPayroll();" />
                                                        </div>


                                                    </div>
                                                    <div class="row" style="float: right">
                                                        <div class="option hide-me" runat="server" id="Div1" visible="true" style="float: right; text-align: right; width: 100%">
                                                            <div class="row">
                                                                <div class="col-sm-2" style="margin-right: 16%">
                                                                </div>
                                                                <%--<div class="col-sm-2">
                                                                    <button class="print btn"><i class="fa fa-print"></i>&nbsp;Print</button>
                                                                </div>--%>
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
            </div>

            <div class="col-sm-12 print-me" id="panel1" runat="server" style="margin-bottom: 0px" width="100%">
                <div class="report_card" runat="server" id="PrintReport" style="width: 100%; margin: auto; margin-top: 50px; margin-bottom: 40px; border: 1px solid rgba(0,0,0,0.06); padding: 5px; background-color: #fff; height: auto;">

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
                                    <label runat="server" id="lblAddress"></label>
                                    <br />
                                    <label runat="server" id="lblTelephone"></label>
                                    <br />
                                    <label runat="server" id="lblEmailWebsite"></label>
                                </div>
                            </div>
                        </div>
                    </div>

                    <hr />
                    <div class="label" style="width: 100%; padding: 5px; background-color: #555555; height: auto; position: relative; display: flex; justify-content: flex-start; margin-top: 10px; margin-bottom: 5px;">
                        <div runat="server" id="titleId" class="lt" style="color: #fff; font-size: 22px; text-transform: uppercase; background-color: #555555; text-align: center; flex-basis: 100%; flex-wrap: wrap;">
                            PATIENT DEPOSIT STATEMENT REPORT FOR
                        </div>

                    </div>
                    <br />
                    <div class="grid-view table-responsive" id="grid1" runat="server">
                        <asp:GridView ID="PatientPatmentGridView" runat="server" AutoGenerateColumns="False"
                            BorderColor="White" BorderStyle="Solid" BorderWidth="1px" CaptionAlign="Top"
                            CellPadding="2" EmptyDataText="No Record Found" ForeColor="#333333"
                            GridLines="Vertical" HorizontalAlign="Center"
                            Style="margin-bottom: 0px; font-size: small; font-family: Cambria;"
                            Width="100%" class="table table-striped table-bordered" OnRowCommand="PatientPatmentGridView_RowCommand">
                            <AlternatingRowStyle BackColor="White" BorderColor="White" BorderStyle="Solid"
                                BorderWidth="1px" ForeColor="#284775" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="NO.">
                                    <ItemTemplate>
                                        <%#Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="Name" HeaderText="PATIENT NAME" />
                                <asp:BoundField DataField="PatCategory" HeaderText="PATIENT CATEGORY" />
                                <asp:BoundField DataField="Description" HeaderText="PAYMENT DESCRIPTION" />
                                <asp:BoundField DataField="BillType" HeaderText="BILLTYPE DESCRIPTION" />

                                <asp:TemplateField HeaderText="TOTAL AMOUNT">
                                    <ItemTemplate>
                                        <asp:HyperLink ID="HyperLink4" Text='<%# Bind("Amount")%>' ForeColor="Green" Font-Bold="true" runat="server" ItemStyle-Width="60" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Left"></asp:HyperLink>
                                    </ItemTemplate>
                                    <FooterTemplate></FooterTemplate>
                                </asp:TemplateField>

                                <asp:BoundField DataField="BillDate" HeaderText="BILL DATE" />

                            </Columns>
                            <EditRowStyle BackColor="#999999" />
                            <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                            <HeaderStyle BackColor="#C5D9F1" BorderColor="#ffffff" BorderWidth="0px"
                                Font-Bold="True" ForeColor="Black" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                            <PagerStyle BackColor="#284775" BorderColor="White" BorderStyle="Solid"
                                BorderWidth="1px" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#E8EDF1" BorderColor="White" BorderStyle="Solid"
                                BorderWidth="1px" ForeColor="#333333" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                        </asp:GridView>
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
    function PrintPayroll() {
        var panel = document.getElementById("<%=PrintReport.ClientID %>");
        var printWindow = window.open('', '', 'height=700,width=1000');
        printWindow.document.write('<html><head><title>PATIENT BILLING STATEMENT REPORT</title>');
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





</div>
</div>

<script>
    $(function () {
        $("#beginTextBox").datepicker({ dateFormat: "dd-mm-yyyy" });
    });
</script>

<script type="text/javascript">
    $(document).ready(function () {

        $('#tblEmpDetails').DataTable();
    });
</script>

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app13").classList.add("active");
</script>
