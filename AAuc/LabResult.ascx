<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabResult.ascx.cs" Inherits="include_LabResult" %>

<style>
    .normalRow {
        background-color: #F2FAF3;
        margin-bottom: 15px;
    }

    .altRow {
        background-color: #FAF2F4;
        margin-bottom: 15px;
    }

    table td {
        border: 1px solid #000000 !important;
        padding: 5px;
    }

    .lt {
        white-space: normal !important;
    }
</style>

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

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Lab Result</h4>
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
                            <h4 class="panel-title">GENERATE LABORATORY RESULT</h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">

                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Patient Number </label>
                                                <asp:DropDownList ID="ddlPatient" runat="server" AutoPostBack="True" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group" style="margin-top: 25px;">
                                                <asp:Button ID="GenerateReport" runat="server" class="btn btn-info" Text="Generate Report" />
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group" style="margin-top: 25px;">
                                                <asp:Button ID="PrintButton" runat="server" class="btn btn-info" Text="Print Report" OnClientClick="return PrintPayroll();" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12">
                <div class="report_card" runat="server" id="PrintReport" style="width: 100%; margin: auto; margin-top: 50px; margin-bottom: 40px; border: 1px solid rgba(0,0,0,0.06); padding: 5px; background-color: #FFFFFF; height: auto;">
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
                    <div class="label" style="width: 100%; padding: 5px; background-color: #555555; height: auto; position: relative; display: flex; justify-content: flex-start; margin-top: 10px; margin-bottom: 5px;">
                        <div class="lt" style="color: #fff; font-size: 22px; text-transform: uppercase; background-color: #555555; text-align: center; flex-basis: 100%; flex-wrap: wrap;">
                            LABORATORY REQUEST / RESULT FORM
                        </div>

                    </div>
                    <div style="width: 100%; height: auto; margin-bottom: 15px; margin-top: 15px;">
                        <div class="table-responsive">
                            <table style="width: 99%; height: auto; margin: auto">
                                <tr>
                                    <td><b>PATIENT NAME </b></td>
                                    <td colspan="2">
                                        <asp:Label ID="lblName" runat="server">  </asp:Label></td>
                                    <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-left: 5px"><b>FILE NUMBER</b></td>
                                    <td>
                                        <asp:Label ID="lblFileNumber" runat="server"></asp:Label></td>
                                    <td><b>VISITATION ID</b></td>
                                    <td style="width: 100px">
                                        <asp:Label ID="lblVisitationId" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td><b>RESULT DATE</b></td>
                                    <td colspan="2">
                                        <asp:Label ID="lblDate" runat="server">  </asp:Label></td>
                                    <td><b>DR.</b></td>
                                    <td colspan="3">
                                        <asp:Label ID="lblDoc" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td><b>DIAGNOSIS</b></td>
                                    <td colspan="7">
                                        <asp:Label ID="lblDiagnosis" runat="server"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td><b>AGE </b></td>
                                    <td colspan="2">
                                        <asp:Label ID="lblAge" runat="server"></asp:Label></td>
                                    <td><b>GENDER</b></td>
                                    <td colspan="3">
                                        <asp:Label ID="lblSex" runat="server"></asp:Label></td>
                                </tr>
                            </table>
                        </div>
                    </div>

                    <div style="width: 100%; padding: 5px; height: auto; position: relative; display: flex; justify-content: space-between; margin-top: 10px; margin-bottom: 5px;">
                        <div class="lt" style="color: #000; font-size: 14px; flex-basis: 100%; flex-wrap: wrap;">
                            <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                <thead>
                                    <tr>
                                        <th style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px;">LAB TEST NAME</th>
                                        <th style="border: 1px solid #808080; padding: 2px; padding-left: 6px;">RESULT</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView runat="server" ID="lstTestRecord">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td style="border: 1px solid #808080; padding: 10px; color: #0f2ace"><%#Eval("LaboratoryName1")%></td>
                                                <td style="border: 1px solid #808080; padding: 10px">
                                                    <%#Eval("LabTechnicianRemark")%></td>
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
    document.getElementById("app13").classList.add("active");
</script>
