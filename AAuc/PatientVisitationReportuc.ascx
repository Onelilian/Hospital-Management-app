<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientVisitationReportuc.ascx.cs" Inherits="Reports_PatientVisitationReportuc" %>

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
</style>
<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetPatientCategory") %>',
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


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Visitation Report</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Report</li>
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
                            <h4 class="panel-title">&nbsp;<strong>Patients&#39; Hospital Visitation Report</strong></h4>
                        </div>

                        <div class="panel-body">
                            <div class="col-sm-12">

                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-3" runat="server" id="PatCatDiv">
                                            <div class="form-group">
                                                <label>Search By Patient Type</label>
                                                <asp:DropDownList ID="ddlPatientCategory" runat="server" class="form-control"></asp:DropDownList>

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
                                            <asp:Button ID="SubmitButton" runat="server" OnClick="Submit" class="btn btn-info" Text="Search" />

                                            &nbsp;&nbsp;&nbsp;&nbsp;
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

        <div class="row">
            <div class="col-sm-12">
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
                        <div runat="server" id="titlep" class="lt" style="color: #fff; font-size: 22px; text-transform: uppercase; background-color: #555555; text-align: center; flex-basis: 100%; flex-wrap: wrap;">
                            PATIENTS&#39; HOSPITAL VISITATION REPORT
                        </div>

                    </div>
                    <br />

                    <asp:GridView ID="PatientPatmentGridView" runat="server" AutoGenerateColumns="False"
                        BorderColor="White" BorderStyle="Solid" BorderWidth="1px" CaptionAlign="Top"
                        CellPadding="2" EmptyDataText="No Record Found" ForeColor="#333333"
                        GridLines="Vertical" HorizontalAlign="Justify" PageSize="100"
                        Style="margin-bottom: 0px; font-size: small; font-family: Cambria;"
                        Width="100%">
                        <AlternatingRowStyle BackColor="White" BorderColor="White" BorderStyle="Solid"
                            BorderWidth="1px" ForeColor="#284775" HorizontalAlign="Justify"
                            VerticalAlign="Middle" />
                        <Columns>
                            <asp:TemplateField HeaderText="NO.">
                                <ItemTemplate>
                                    <%#Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:BoundField DataField="Name" HeaderText="PATIENT NAME" />
                            <asp:TemplateField HeaderText="PATIENT TYPE">
                                <ItemTemplate>
                                    <asp:HyperLink ID="HyperLink4" Text='<%# Bind("PatCategory")%>' ForeColor="Green" Font-Bold="true" runat="server" ItemStyle-HorizontalAlign="Justify"></asp:HyperLink>
                                </ItemTemplate>
                                <FooterTemplate></FooterTemplate>
                            </asp:TemplateField>

                            <asp:BoundField DataField="ReferenceCardNumber" HeaderText="REFERENCE #" />
                            <asp:BoundField DataField="Gender" HeaderText="GENDER" />
                            <%--<asp:BoundField DataField="GenoType" HeaderText="BLOOD GROUP" />                           
                                      <asp:BoundField DataField="GenoType" HeaderText="GENOTYPE" />--%>
                            <asp:BoundField DataField="VisitDate" HeaderText="VISIT DATE" />


                        </Columns>
                        <EditRowStyle BackColor="#999999" />
                        <FooterStyle BackColor="#5D7B9D" Font-Bold="True" ForeColor="White" />
                        <HeaderStyle BackColor="#C5D9F1" BorderColor="#ffffff" BorderWidth="0px"
                            Font-Bold="True" ForeColor="Black" HorizontalAlign="Justify"
                            VerticalAlign="Middle" />
                        <PagerStyle BackColor="#284775" BorderColor="White" BorderStyle="Solid"
                            BorderWidth="1px" ForeColor="White" HorizontalAlign="Justify" />
                        <RowStyle BackColor="#E8EDF1" BorderColor="white" BorderStyle="Solid"
                            BorderWidth="1px" ForeColor="#333333" HorizontalAlign="Justify"
                            VerticalAlign="Middle" />
                    </asp:GridView>


                </div>

            </div>
        </div>

        <script type="text/javascript">
            function PrintPayroll() {
                var panel = document.getElementById("<%=PrintReport.ClientID %>");
                var printWindow = window.open('', '', 'width=100%');
                printWindow.document.write('<html><head><title>PATIENT LIST REPORT</title>');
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
<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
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
