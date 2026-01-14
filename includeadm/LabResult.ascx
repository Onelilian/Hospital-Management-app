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
        padding: 0px 2px;
    }

    table th {
        background-color: #808080;
        color: #FFF;
        border-right: 1px solid #000000 !important;
        font-size: 16px !important;
    }

    .lt {
        white-space: normal !important;
    }

    .mt-2 {
        margin-top: 2px !important;
        color: #F00F00;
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">GENERATE LABORATORY RESULT</h4>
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

            <div class="col-sm-12">
                <div class="report_card" runat="server" id="PrintReport" style="width: 100%; margin: auto; margin-bottom: 10px; border: 1px solid rgba(0,0,0,0.06); padding: 5px; background-color: #FFFFFF; height: auto;">
                   <div class="report_header" style="display: flex; justify-content: flex-start;">
                        <div class="school_logo" style="flex-basis: 15%; flex-wrap: wrap">
                        </div>
                        <div class="school_logo" style="flex-basis: 5%; flex-wrap: wrap; text-align: right">
                            <img src="/image/hilton.png" style="width: 120px; height: 100px;" />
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

                            <%-- OTHER NON-TABULAR RESULT STARTS HERE --%>
                            <div runat="server" id="hideOtherResultBox" visible="false">
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <thead>
                                        <tr>
                                            <th style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px;">LAB SPECIMEN</th>
                                            <th style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px;">LAB TEST NAME</th>
                                            <th style="border: 1px solid #808080; padding: 2px; padding-left: 6px;">RESULT</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <asp:ListView runat="server" ID="lstTestRecord">
                                            <ItemTemplate>
                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                    <td style="border: 1px solid #808080; padding: 2px; color: #0f2ace"><%#Eval("SpecimenDescr")%></td>
                                                    <td style="border: 1px solid #808080; padding: 2px; color: #0f2ace"><%#Eval("LaboratoryName1")%></td>
                                                    <td style="border: 1px solid #808080; padding: 10px">
                                                        <%#Eval("LabTechnicianRemark")%></td>
                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>

                                    </tbody>
                                </table>
                            </div>
                            <%-- OTHER NON-TABULAR RESULT ENDS HERE --%>

                            <%-- WIDAL RESULT STARTS HERE --%>
                            <div runat="server" id="hideWIDALResult" visible="false" style="width: 100%; padding: 3px; border: 1px solid #808080; margin-top: 10px">
                                <h4 class="mt-2"><b>WIDAL TEST RESULT</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <thead>
                                        <tr>
                                            <th style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px">WIDAL REACTION</th>
                                            <th style="border: 1px solid #808080; padding: 2px; padding-left: 6px">O</th>
                                            <th style="border: 1px solid #808080; padding: 2px; padding-left: 6px">H</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Sal. Typhi D</td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalTyphiDORes"></asp:Label>
                                            </td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalTyphiDHRes"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Sal. Paratyphi A</td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalParatyphiAORes"></asp:Label>
                                            </td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalParatyphiAHRes"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Sal. Paratyphi B</td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalParatyphiBORes"></asp:Label>
                                            </td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalParatyphiBHRes"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Sal. Paratyphi C</td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalParatyphiCORes"></asp:Label>
                                            </td>
                                            <td style="border: 1px solid #808080; padding: 2px; padding-left: 6px">
                                                <asp:Label runat="server" ID="lblSalParatyphiCHRes"></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <%-- WIDAL CULTURE --%>
                            <div runat="server" id="hideWidalCulture" visible="false" style="width: 100%; padding: 3px; border: 1px solid #808080; margin-top: 10px">
                                <h4 class="mt-2"><b>WIDAL CULTURE</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <tr>
                                        <td style="width: 100% !important">
                                            <label runat="server" id="lblWidalCulture"></label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <%-- WIDAL ENDS HERE --%>


                            <%-- SEMEN ANALYSIS RESULT STARTS HERE --%>
                            <div runat="server" id="hideSemenAnalysisResult" visible="false" style="margin-top: 10px">
                                <h4 class="mt-2"><b>SEMINALYSIS RESULT</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <thead>
                                        <tr>
                                            <th style="border: 1px solid #808080; padding: 1px; white-space: nowrap; padding-left: 6px">SEMEN ANALYSIS</th>
                                            <th style="border: 1px solid #808080; padding: 1px; padding-left: 6px">RESULT VALUE</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Time Produced</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtTimeProduced"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Time Examined</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtTimeExamined"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Volume</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtVolume"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Color</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtColor"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Liquification</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtLiquification"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Viscosity</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtViscosity"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Active</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtActive"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Sluggish</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtSluggish"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Non-Motile</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtNonMotile"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">WBC</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtWBC"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Yeast Cells</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtYeastCells"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Morphology</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtMorphology"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Number</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtNumber"></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <%-- SEMEN ANALYSIS CULTURE --%>
                            <div runat="server" id="hideSemCulture" visible="false" style="width: 100%; padding: 3px; border: 1px solid #808080; margin-top: 10px">
                                <h4 class="mt-2"><b>SEMEN ANALYSIS CULTURE</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <tr>
                                        <td style="width: 100% !important">
                                            <label runat="server" id="lblSemAnalysisCulture"></label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <%-- SEMEN ANALYSIS RESULT ENDS HERE --%>

                            <%-- LFT RESULT STARTS HERE --%>
                            <div runat="server" id="hideLFTResult" visible="false" style="margin-top: 10px">
                                <h4 class="mt-2"><b>LFT RESULT</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <thead>
                                        <tr>
                                            <th style="border: 1px solid #808080; padding: 1px; white-space: nowrap; padding-left: 6px">LFT TEST NAME</th>
                                            <th style="border: 1px solid #808080; padding: 1px; padding-left: 6px">RESULT VALUE</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">SGOT</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtSGOT"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">SGPT</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtSGPT"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Total Billirubin</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtTotalBillirubin"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Direct Billirubin</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtDirectBillirubin"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Alkaline Phosphate</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtAlkalinePhosphate"></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <%-- LFT CULTURE --%>
                            <div runat="server" id="hideLFTCulture" visible="false" style="width: 100%; padding: 3px; border: 1px solid #808080; margin-top: 10px">
                                <h4 class="mt-2"><b>LFT CULTURE</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <tr>
                                        <td style="width: 100% !important">
                                            <label runat="server" id="lblLFTCulture"></label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <%-- LFT RESULT ENDS HERE --%>

                            <%-- SER UREA RESULT STARTS HERE --%>
                            <div runat="server" id="hideSERUrea" visible="false" style="margin-top: 10px">
                                <h4 class="mt-2"><b>SER UREA RESULT</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <thead>
                                        <tr>
                                            <th style="border: 1px solid #808080; padding: 1px; white-space: nowrap; padding-left: 6px">SER UREA TEST NAME</th>
                                            <th style="border: 1px solid #808080; padding: 1px; padding-left: 6px">RESULT VALUE</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Electrolyte</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtElectrolyte"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Urea</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtUrea"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Creatinine</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtCreatinine"></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <%-- SER UREA CULTURE --%>
                            <div runat="server" id="hideSERUreaCulture" visible="false" style="width: 100%; padding: 3px; border: 1px solid #808080; margin-top: 10px">
                                <h4 class="mt-2"><b>SER UREA CULTURE</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <tr>
                                        <td style="width: 100% !important">
                                            <label runat="server" id="lblSERUreaCulture"></label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <%-- SER UREA RESULT ENDS HERE --%>

                            <%-- FBC RESULT STARTS HERE --%>
                            <div runat="server" id="hideFBCResult" visible="false" style="margin-top: 10px">
                                <h4 class="mt-2"><b>FBC TEST RESULT</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <thead>
                                        <tr>
                                            <th style="border: 1px solid #808080; padding: 1px; white-space: nowrap; padding-left: 6px">FBC TEST NAME</th>
                                            <th style="border: 1px solid #808080; padding: 1px; padding-left: 6px">RESULT VALUE</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">PCV</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtFBCPCV"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">HB</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtFBCHB"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">WBC (T)</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtWBCT"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="text-align: center; color: #f00f00">
                                            <td colspan="2"><b>WBC DIFFERENTIAL</b></td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Neutrophil</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtNeutrophil"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Lymphocyte</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtLymphocyte"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Eosinophil</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtEosinophil"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Monocytes</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtMonocytes"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="border: 1px solid #808080; padding: 2px; white-space: nowrap; padding-left: 6px; color: #0f2ace">Basophils</td>
                                            <td style="border: 1px solid #808080; padding: 1px; padding-left: 6px">
                                                <asp:Label runat="server" ID="txtBasophils"></asp:Label>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>

                            <%-- FBC CULTURE --%>
                            <div runat="server" id="hideFBCCulture" visible="false" style="width: 100%; padding: 3px; border: 1px solid #808080; margin-top: 10px">
                                <h4 class="mt-2"><b>FBC CULTURE</b></h4>
                                <table style="width: 100%; padding: 3px; border: 1px solid #808080">
                                    <tr>
                                        <td style="width: 100% !important">
                                            <label runat="server" id="lblFBCCulture"></label>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <%-- FBC RESULT ENDS HERE --%>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>

<script src="/assets/libs/jquery/dist/jquery.min.js"></script>

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app13").classList.add("active");
</script>
