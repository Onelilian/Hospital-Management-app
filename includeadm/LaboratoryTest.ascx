<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LaboratoryTest.ascx.cs" Inherits="include_LaboratoryTest" %>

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
                            <li class="breadcrumb-item text-muted active" aria-current="page">LABORATORY</li>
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
            <div class="col-12 col-sm-12 col-md-12">
                <div class="report_card" runat="server" id="PrintReport" style="width: 100%; margin: auto; margin-top: 50px; margin-bottom: 40px; border: 1px solid rgba(0,0,0,0.06); padding: 5px; background-color: #fff; height: auto;">
                    <div class="report_header" style="display: flex; justify-content: flex-start;">
                        <div class="school_logo" style="flex-basis: 15%; flex-wrap: wrap">
                        </div>
                        <div class="school_logo" style="flex-basis: 5%; flex-wrap: wrap; text-align: right">
                            <img src="../image/Logo.png" style="width: 160px; height: 130px;" />
                        </div>
                        <div class="school_details" style="flex-basis: 60%; flex-wrap: wrap">
                            <h1 style="font-size: 52px; font-weight: 800; outline-color: #fff; text-shadow: 10px 10px 10px 10px; color: #191142; text-align: center;">ANGELIC-CARE</h1>
                            <p style="font-size: 20px; font-weight: 600; color: #000; text-align: center;">(Hospital & Maternity)</p>
                            <div class="address" style="display: flex; justify-content: space-around; margin-top: 10px;">

                                <div style="flex-basis: 100%; flex-wrap: wrap; font-size: 14px; color: #000; text-align: center; display: inline-block;">
                                    No 19, Ngwa Close, Garki Area 3 Off Funmilayo Ransome Kuti Road Abuja.
                                <br />
                                    P.O. Box 18523, Area 10 Garki Abuja. |  TEL: +2348055605011, 092910594
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="label" style="width: 100%; padding: 5px; background-color: #555555; height: auto; position: relative; display: flex; justify-content: flex-start; margin-top: 10px; margin-bottom: 5px;">
                        <div class="lt" style="color: #fff; font-size: 22px; text-transform: uppercase; background-color: #555555; text-align: center; flex-basis: 100%; flex-wrap: wrap;">
                            LABORATORY TEST RESULT
                        </div>

                    </div>

                    <div style="width: 100%; height: auto; margin-bottom: 15px; margin-top: 15px;">
                        <table style="width: 100%; height: auto; margin: auto;">
                            <tr style="font-size: 16px; width: 100%">
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; border-left: 1px dashed #191142;"><b>NAME </b></td>
                                <td colspan="2" style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblName" runat="server"> Gideo Best </asp:Label></td>
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-left: 5px;"><b>Lab No. </b></td>
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblLabNo" runat="server"> 009</asp:Label></td>
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-left: 5px;"><b>Hospital No. </b></td>
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblHospNo" runat="server"> 000298-90</asp:Label></td>
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-left: 5px;"><b>Date </b></td>
                                <td style="border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblDate" runat="server"> April 10, 2020 </asp:Label></td>
                            </tr>
                            <tr style="font-size: 16px; width: 100%">
                                <td style="border-bottom: 1px dashed #191142; padding-top: 15px; border-left: 1px dashed #191142;"><b>Diagnosis </b></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblDiagnosis" runat="server"> Maleria </asp:Label></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-left: 5px;"><b>Dr. </b></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblDoc" runat="server"> Matthew Jerry</asp:Label></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-left: 5px;"><b>Age </b></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblAge" runat="server"> 48</asp:Label></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-left: 5px;"><b>Sex </b></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblSex" runat="server"> Male </asp:Label></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; padding-left: 5px;"><b>Ward </b></td>
                                <td style="padding-top: 15px; border-bottom: 1px dashed #191142; border-top: 1px dashed #191142; padding-right: 5px; border-right: 2px solid #191142">
                                    <asp:Label ID="lblWard" runat="server"> 012 </asp:Label></td>
                            </tr>
                        </table>
                    </div>



                    <div style="width: 100%; padding: 5px; height: auto; position: relative; margin-top: 10px; margin-bottom: 5px;">
                        <div style="width: 100%; height: auto; margin-bottom: 15px; margin-top: 15px;">
                            <table style="width: 100%; height: auto; margin: auto; border: 1px solid #555555;">
                                <thead>
                                    <tr style="border-bottom: 1px solid #555555;">
                                        <th style="padding-left: 5px;">URINALYSIS</th>
                                        <th style="border-left: 1px solid #191142;">RESULT</th>
                                        <th style="border-left: 1px solid #555555; padding-left: 5px;">MICROSCOPY</th>
                                        <th style="border-left: 1px solid #191142;">RESULT</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px; width: 25%;">APPEARANCE</td>
                                        <td style="border-left: 1px solid #191142; width: 25%;">
                                            <asp:Label ID="txtAppearance" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px; width: 25%;">PUS CELLS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtPUScells" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">GLUCOSE</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtGlucose" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">EPITHELIA CELLS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtEpithelia" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">KETONE</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtKetone" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">BACTERIA CELLS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtBacteria" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">PROTEIN</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtProtein" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">YEAST CELLS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtYeastCells" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">NITRATE</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtNitrate" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">T.HEAMATOBIUM </td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtHeamatobium" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">ASCORBIC ACID</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtAscorbic" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">VAGINALIS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtVaginalis" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">UROBILIRUBIN</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtUrobilirubin" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">CRYSTALS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtCrystals" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">BILIRUBIN</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtBilirubin" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">CASTS</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtCasts" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">BLOOD</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtBlood" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">RBC</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtRBC" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">LEUCOCYTES</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtLecocytes" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #191142;"></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">PH</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtPH" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #191142;"></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">SPECIFIC GRAVITY</td>
                                        <td style="border-left: 1px solid #191142;">
                                            <asp:Label ID="txtSpecificGravity" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #191142;"></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>

                        <div style="width: 100%; height: auto; margin-bottom: 35px; margin-top: 35px;">
                            <table style="width: 100%; height: auto; margin: auto; border: 1px solid #555555;">
                                <thead>
                                    <tr style="border-bottom: 1px solid #555555;">
                                        <th style="padding-left: 5px;">SPECIMEN</th>
                                        <th style="border-left: 1px solid #555555; padding-left: 5px;">CULTURE RESULT</th>
                                        <th style="border-left: 1px solid #555555; padding-left: 5px;">SENSITIVE</th>
                                        <th style="border-left: 1px solid #555555; padding-left: 5px;">RESISTANT</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px; width: 25%;">URINE</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px; width: 25%;">
                                            <asp:Label ID="txtUrine" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px; width: 25%;">
                                            <asp:Label ID="txtUrineSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px; width: 25%;">
                                            <asp:Label ID="txtUrineResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">STOOL</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtStool" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtStoolSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtStoolResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">HVS</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtHVS" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtHVSSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtHVSResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">ASPIRATES</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtAspirates" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtAspirateSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtAspiratesResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">BLOOD</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtBloodSpecimen" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtBloodSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtBloodResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">ECS</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtECS" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtECSSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtECSResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">WOUND</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtWound" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtWoundSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtWoundResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">SWABS</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtSwabs" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtSwabsSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtSwabsResistant" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">SEMEN</td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtSemen" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtSemenSensitive" runat="server"></asp:Label>
                                        </td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">
                                            <asp:Label ID="txtSemenResistant" runat="server"></asp:Label></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <div style="width: 100%; height: auto; margin-bottom: 15px; margin-top: 15px;">
                            <table style="width: 100%; height: auto; margin: auto; border: 1px solid #555555;">
                                <thead>
                                    <tr style="border-bottom: 1px solid #555555;">
                                        <th style="padding-left: 5px;">SEMEN MACROSCOF</th>
                                        <th style="border-left: 1px solid #555555">REPORT</th>
                                        <th style="border-left: 1px solid #555555; padding-left: 5px;">SEMEN MICROSCOPY</th>
                                        <th style="border-left: 1px solid #555555">REPORT</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px; width: 25%;">TIME PRODUCED</td>
                                        <td style="border-left: 1px solid #555555;">
                                            <asp:Label ID="txtTimeProduced" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px; width: 25%;">NORMAL</td>
                                        <td style="border-left: 1px solid #555555;">
                                            <asp:Label ID="txtNormal" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">TIME RECEIVED</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtTimeReceive" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">SMALL</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtSmall" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">TIME TESTED</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtTimeTested" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">LARGE</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtLarge" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">APPEARANCE</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtAppearanceSemen" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">TAPERING</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtTapering" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">VISCOSITY >2cm</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtViscosity" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">ABNORMALITIES</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtAbNormalities" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">VOLUME</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtVolume" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">DOUBLE HEAD</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtDoubleHead" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">PH (7.2)</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtPHSemen" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">DOUBLE TAIL</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtDoubleTail" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;">SMELL</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtSmell" runat="server"></asp:Label></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">RAPID PROGRESS</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtRapidProgress" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #555555"></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">MOTILITY</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtMobility" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #555555"></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">SLUGGISH MOTILITY</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtSluggish" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #555555"></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">NON</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtNon" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr style="border-bottom: 1px solid #555555">
                                        <td style="padding-left: 5px;"></td>
                                        <td style="border-left: 1px solid #555555"></td>
                                        <td style="border-left: 1px solid #555555; padding-left: 5px;">SPERM COUNT</td>
                                        <td style="border-left: 1px solid #555555">
                                            <asp:Label ID="txtSpermCount" runat="server"></asp:Label></td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <div style="margin-top: 20px;">
                            <asp:Label ID="Label69" runat="server" Font-Bold="true">MEDICAL LABORATORY SCIENTIST SIGNATURE: </asp:Label>
                            <asp:Label ID="lblScientistSign" runat="server" Text=""></asp:Label>
                        </div>

                    </div>

                </div>
            </div>
        </div>
    </div>
</div>
<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
<script type="text/javascript" src="https://www.google.com/jsapi"></script>
<script type="text/javascript">
    function PrintPayroll() {
        var panel = document.getElementById('ContentPlaceHolder1_LaboratoryTest_PrintReport');
        var printWindow = window.open('', '', 'height=800,width=1000');
        printWindow.document.write('<html><head><title>Patient Summary Report</title>');
        printWindow.document.write('</head><body >');
        printWindow.document.write(panel.innerHTML);
        printWindow.document.write('</body></html>');
        printWindow.document.close();
        setTimeout(function () {
            printWindow.print();
        }, 1000);
        return false;
    }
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
