<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientFullReportHMO.ascx.cs" Inherits="Reports_PatientFullReportHMO" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="AjaxToolkit" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />


<style type="text/css">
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

    #PrintReport .btn btn-primary {
        padding: 10px;
        background: #903278;
        color: #fff;
        border: 1px solid #903278;
        font-size: 12px;
        text-transform: uppercase;
        font-weight: 700;
        -moz-border-radius: 3px;
        -webkit--radius: 3px;
        border-radius: 3px;
        outline: none;
    }
    /* Print Button Hover Effects*/
    #PrintReport .btn-success:hover {
        background: #4061A3;
        border: 1px solid #4061A3;
        transition: ease-in 0.65s;
    }

    @media print {
        .print-wrapper #admin-wrapper #sidebar {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .body {
            -webkit-print-color-adjust: exact;
            width: 105%;
        }

        .print-wrapper #admin-wrapper #main, #admin-wrapper.collapse-sidebar #main {
            padding-left: 0;
            margin-left: -120px;
            -webkit-print-color-adjust: exact;
        }

            .print-wrapper #admin-wrapper #main .top-bar-wrapper {
                display: none;
                -webkit-print-color-adjust: exact;
            }

        .print-wrapper .content {
            padding-top: 10px;
            width: 105%;
            margin-left: -120px;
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
            width: 105%;
            margin-left: -120px;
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

<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetHMOPatient") %>',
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
                        <div class="row">

                            <div class="col-sm-12">
                                <div class="panel panel-default">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">&nbsp;<strong>Patient Bill Statement</strong></h4>
                                    </div>

                                    <div class="panel-body">
                                        <div class="col-sm-12 hide-me">

                                            <div class="panel-body">



                                                <div class="row">
                                                    <div class="col-sm-3" runat="server" id="patId" visible="false">
                                                        <div class="form-group">
                                                            <label>Search Patient </label>
                                                            <asp:TextBox ID="txtSearch" class="form-control" runat="server" ReadOnly="false"></asp:TextBox>
                                                            <asp:HiddenField ID="hfStaffId" runat="server" />
                                                        </div>
                                                    </div>
                                                    <div class="col-md-6">
                                                        <div class="form-group">
                                                            <label>Scheme/HMO Name </label>
                                                            &nbsp;<asp:DropDownList ID="ddlSchemeName" runat="server" class="form-control"></asp:DropDownList>

                                                        </div>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>Start Date </label>
                                                            &nbsp;<asp:TextBox ID="StartDateTextBox" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                            <AjaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" PopupPosition="TopRight" CssClass="Calendar"
                                                                Format="yyyy-MM-dd" PopupButtonID="StartDateTextBox" TargetControlID="StartDateTextBox">
                                                            </AjaxToolkit:CalendarExtender>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-3">
                                                        <div class="form-group">
                                                            <label>End Date</label>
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
                                                     <asp:Button ID="Button1" runat="server" class="btn btn-info" Text="Print Report" OnClientClick="return PrintPayroll();" />

                                                        &nbsp;&nbsp;&nbsp;&nbsp;
                                    <button class="print btn"><i class="fa fa-print"></i>&nbsp;Print</button>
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
        <div runat="server" id="PrintReport">
            <div class="row">
                <div class="col-sm-12 print-me" style="margin-left: 0px; width: 100%;">
                    <div class="report_card" style="width: 100%; margin: auto; margin-top: 50px; margin-left: 0px; margin-bottom: 40px; border: 1px solid rgba(0,0,0,0.06); padding: 5px; background-color: #fff; height: auto;">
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
                                PATIENTS' HMO BILLING REPORT FOR
                            </div>

                        </div>

                        <br />
                        <asp:GridView ID="PatientPatmentGridView" runat="server" AutoGenerateColumns="False"
                            BorderColor="White" BorderStyle="Solid" BorderWidth="1px" CaptionAlign="Top"
                            CellPadding="2" EmptyDataText="No Record Found" ForeColor="#333333"
                            GridLines="Vertical" HorizontalAlign="Center"
                            Style="margin-bottom: 0px; font-size: small; font-family: Cambria;"
                            Width="100%" ShowFooter="true">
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
                                <%-- <asp:BoundField DataField="PatientTypes" HeaderText="PATIENT TYPE"  />--%>
                                <asp:BoundField DataField="PatientScheme" HeaderText="HMO SCHEME" />

                                <asp:BoundField DataField="Description" HeaderText="PAYMENT DESCRIPTION" FooterText="TOTALS:" />

                                <asp:BoundField DataField="TotalAmount" HeaderText="AMOUNT PAYABLE" ItemStyle-Font-Bold="true" ItemStyle-ForeColor="Blue" ItemStyle-Width="60" DataFormatString="{0:N2}" ItemStyle-HorizontalAlign="Left" FooterStyle-Font-Bold="true" ItemStyle-Wrap="false" FooterStyle-Wrap="false" />



                                <asp:BoundField DataField="CreatedDate" HeaderText="BILL DATE" />

                            </Columns>
                            <EditRowStyle BackColor="#999999" />
                            <FooterStyle BackColor="#C5D9F1" BorderColor="#ffffff" Font-Bold="True" ForeColor="Black" />
                            <HeaderStyle BackColor="#C5D9F1" BorderColor="#ffffff" BorderWidth="0px"
                                Font-Bold="True" ForeColor="Black" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                            <PagerStyle BackColor="#284775" BorderColor="White" BorderStyle="Solid"
                                BorderWidth="1px" ForeColor="White" HorizontalAlign="Center" />
                            <RowStyle BackColor="#E8EDF1" BorderColor="White" BorderStyle="Solid"
                                BorderWidth="1px" ForeColor="#333333" HorizontalAlign="Center"
                                VerticalAlign="Middle" />
                        </asp:GridView>
                        <br />
                    </div>
                </div>
            </div>
            <div class="row">
                <div style="width: 98%; font-family: Arial; font-size: small">
                    <asp:Repeater ID="Repeater1" runat="server">
                        <ItemTemplate>
                            <div class="btn btn-primary" style="color: white; font-weight: bolder; width: 99%; text-align: left;">
                                <span><%#Container.ItemIndex+1%>. </span>&nbsp;<label style="color: white; font-weight: bolder;">PATIENT'S NAME: &nbsp; </label>
                                <asp:LinkButton ID="lblPatient" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" CommandArgument='<%#Eval("PatientId")%>' Text='<%#
          DataBinder.Eval(Container.DataItem,"Name") %>'
                                    Enabled="false"></asp:LinkButton>
                                &nbsp;&nbsp;&nbsp;&nbsp;| &nbsp;&nbsp;&nbsp;&nbsp;VISIT DATE: 
                                            <asp:LinkButton ID="LinkButton1" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("VisitDate") %>' Enabled="false"></asp:LinkButton>
                                &nbsp;&nbsp;| &nbsp;&nbsp;TREATMENT CODE: 
                                            <asp:LinkButton ID="LinkButton2" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("HMOTreatmentCode") %>' Enabled="false"></asp:LinkButton><br />
                                | &nbsp;&nbsp;HMO NAME:
                                            <asp:LinkButton ID="LinkButton3" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("SchemeName") %>' Enabled="false"></asp:LinkButton>
                                | &nbsp;&nbsp;GENDER:
                                            <asp:LinkButton ID="LinkButton4" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("GenderAge") %>' Enabled="false"></asp:LinkButton>
                                <asp:HiddenField ID="hfDOB" runat="server" Value='<%#Eval("DOB")%>' />
                                <asp:HiddenField ID="PatientVisitRecordIdx" runat="server" Value='<%#Eval("PatientVisitRecordId")%>' />
                            </div>
                            <br />
                            <div class="col-sm-12">
                                <div class="panel-heading">
                                    <h4 class="panel-title">PATIENT'S CURRENT TREATMENT HISTORY </h4>
                                </div>
                                <div class="col-sm-12" runat="server" id="ComplaintHisDiv" visible="false">
                                    <asp:DataList ID="dlComplaintPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" RepeatColumns="2" CellSpacing="3" RepeatLayout="Table">
                                        <ItemTemplate>
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr>
                                                    <th colspan="4">
                                                        <b><%# Eval("PatientVisitDesc") %></b>
                                                    </th>
                                                </tr>
                                                <tr>
                                                    <td>Patient Complaint(s) :
                                                    </td>
                                                    <td>
                                                        <%# Eval("Complaints") %>
                    
                                                    </td>
                                                    <td>
                                                        <%# Eval("ComplainsDescSecond") %>
                    
                                                    </td>
                                                    <td>
                                                        <%# Eval("DiagnosisNote") %>
                    
                                                    </td>
                                                </tr>


                                            </table>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </div>
                                <div runat="server" id="TreatmentHisDiv" visible="false">
                                    <asp:DataList ID="dlTreatmentPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" RepeatColumns="2" CellSpacing="3" RepeatLayout="Table">
                                        <ItemTemplate>
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr>
                                                    <th colspan="3">
                                                        <b><%# Eval("PatientVisitDesc") %></b>
                                                    </th>
                                                </tr>
                                                <tr>
                                                    <td>Treatment(s) :
                                                    </td>
                                                    <td>
                                                        <%# Eval("TreatmentDesc")%>
                                                    </td>
                                                    <td>
                                                        <%# Eval("TreatmentDescrSecond")%>
                                                    </td>
                                                </tr>
                                            </table>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </div>
                            </div>
                            <br />
                            <%--<div class="container-fluid">--%>
                            <div class="col-sm-12" runat="server" id="LabHisDiv" visible="false">
                                <div class="table-responsive">
                                    <table id="tblEmpDetailsxx" class="table table-striped table-bordered display" style="width: 100%">
                                        <thead>
                                            <tr class="altRow">
                                                <td colspan="5"><b>
                                                    <label id="titleLaboratory" runat="server">Patient's Laboratory Test Record(s)</label></b></td>
                                            </tr>
                                            <tr class="altRow">
                                                <td><b>No.</b></td>
                                                <td><b>Patient Visitation</b></td>

                                                <td><b>Lab Test</b></td>
                                                <td><b>Test Result</b></td>
                                                <td><b>LabTest Price</b></td>
                                            </tr>
                                            <asp:ListView ID="dlLabPatientHistory" runat="server">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td><%#Container.DataItemIndex+1%></td>
                                                        <td>
                                                            <%#Eval("PatientVisitDesc")%>
                                                        </td>

                                                        <td>
                                                            <%#Eval("Labtestname")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Testresult")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("TestFee")%>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                    </table>
                                </div>
                            </div>
                            <div class="col-sm-12" runat="server" id="PrescriptionHisDiv" visible="false">
                                <table id="tblEmpDetailsxxc" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow">
                                        <td colspan="4"><b>
                                            <label id="titlePrescription" runat="server">Patient's Prescription Record(s)</label></b></td>
                                    </tr>
                                    <tr class="altRow">
                                        <td><b>No.</b></td>
                                        <td><b>Patient Visitation</b></td>
                                        <td><b>Drug Name</b></td>
                                        <td><b>Prescription</b></td>
                                        <td><b>Drug Price</b></td>
                                    </tr>
                                    <asp:ListView ID="dlPrescriptionPatientHistory" runat="server">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td><%#Container.DataItemIndex+1%></td>
                                                <td>
                                                    <%#Eval("PatientVisitDesc")%>
                                                </td>

                                                <td>
                                                    <%#Eval("DrusDescription")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Prescription")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Price")%>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                </table>
                            </div>
                        </ItemTemplate>
                    </asp:Repeater>
                    <br />
                    <br />
                </div>
            </div>
        </div>
        <script src="/assets/libs/jquery/dist/jquery.min.js"></script>
        <script type="text/javascript">
            function PrintPayroll() {
                var panel = document.getElementById("<%=PrintReport.ClientID %>");
                var printWindow = window.open('', '', 'height=700,width=1000');
                printWindow.document.write('<html><head><title>PATIENT LABORATORY RESULT</title>');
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
    document.getElementById("app2").classList.add("active");
</script>
