<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabResult.ascx.cs" Inherits="include_LabResult" %>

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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">HMO Patient Full Report </h4>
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
                                    <div class="form-group" style="margin-top:25px;">
                                        <asp:Button ID="GenerateReport" runat="server" class="btn btn-info" Text="Generate Report"  />
                                    </div>
                                </div>
                                <div class="col-sm-2">
                                    <div class="form-group" style="margin-top:25px;">
                                        <asp:Button ID="PrintButton" runat="server" class="btn btn-info" Text="Print Report"  OnClientClick="return PrintPayroll();"  />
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
            <div class="report_card" runat="server" id="PrintReport" style="width:100%; 
        margin:auto;
        margin-top:50px;
        margin-bottom:40px;
        border: 1px solid rgba(0,0,0,0.06);
        padding:5px;
        background-color:#F8F7F7;
        height:auto;">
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
                <div class="label" style="width:100%;padding:5px;background-color:#555555;height:auto;position:relative;display:flex;
        justify-content:flex-start; margin-top:10px;margin-bottom:5px;">
                    <div class="lt" style="color:#fff;font-size:22px;text-transform:uppercase; background-color:#555555;text-align:center;
        flex-basis:100%;flex-wrap:wrap;">LABORATORY REQUEST / RESULT FORM</div>
                    
                </div>
                <div style="width:100%;height:auto;margin-bottom:15px;margin-top:15px;">
                    <table style="width:99%;height:auto;margin:auto;">
                        <tr style="font-size:16px;">
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;border-left: 1px dashed #191142;"><b>NAME </b></td>
                            <td colspan="2" style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblName" runat="server">  </asp:Label></td>
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-left:5px;"><b>Lab No. </b></td>
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblLabNo" runat="server"> 009</asp:Label></td>
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-left:5px; white-space:nowrap;"><b>Hospital No. </b></td>
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblHospNo" runat="server"> 000298-90</asp:Label></td>
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-left:5px;"><b>Date </b></td>
                            <td style="border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblDate" runat="server">  </asp:Label></td>
                        </tr>
                        <tr style="font-size:16px;">
                            <td style="border-bottom: 1px dashed #191142;padding-top:15px;border-left: 1px dashed #191142;"><b>Diagnosis </b></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblDiagnosis" runat="server"> Maleria </asp:Label></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-left:5px;"><b>Dr. </b></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblDoc" runat="server"> Matthew Jerry</asp:Label></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-left:5px;"><b>Age </b></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblAge" runat="server"> 48</asp:Label></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-left:5px;"><b>Sex </b></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblSex" runat="server"> Male </asp:Label></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;padding-left:5px;"><b>Ward </b></td>
                            <td style="padding-top:15px;border-bottom: 1px dashed #191142;border-top: 1px dashed #191142;padding-right:5px; border-right:2px solid #191142"><asp:Label ID="lblWard" runat="server"> 012 </asp:Label></td>
                        </tr>
                    </table>
                </div>

                <div style="width:100%;padding:5px;height:auto;position:relative;display:flex;justify-content:space-between; margin-top:10px;margin-bottom:5px;">
                    <div class="lt" style="color:#000;font-size:14px;flex-basis:48%;flex-wrap:wrap;">
                        <table style="width:100%;padding:3px;border:1px solid #808080">
                            <thead>
                                <tr>
                                    <th style="border:1px solid #808080;padding:2px;padding-left:6px;"></th>
                                    <th style="border:1px solid #808080;padding:2px;padding-left:6px;">RESULT</th>
                                    <th style="border:1px solid #808080;padding:2px;padding-left:6px;">REF. VALUES</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Haemoglobin</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHaemoglobin" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">130-180 uglop</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result2" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">120-165g/dif</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Haematocrit (PCV)</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHaematocrit" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">44 - 54 % age 0</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result4" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">34 - 40 % age 2-5</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result5" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">35 - 45 % age 6-12</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result6" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">40 - 47 - 0%m</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result7" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">36 - 45.0 %F</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">WBC count </td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtWBC" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">4000 - 11,000MM</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><strong>Differential counts</strong></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtDifferential" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><strong>Percentage</strong></td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Neutrophils</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtNeutrophils" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	40-77%</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Lymphocytes</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtLymphocytes" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	20-45%</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">MID</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtMID" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	1.0 - 15.0%</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">RBC count</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtRBCCount" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	3.9 - 5.5</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Platelet count</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtPlatelet" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	100 - 400MM</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">MCH</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtMCH" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	27 - 32%</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">MCHC</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtMCHC" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	30 - 35%</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">ESR</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtESR" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	0 - 5m</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result18" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">0 - 7F mm/hr</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="Result19" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">0.2 - 20</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Retics count</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtReticsCount" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">C-Reactive Protein</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtCReactiveProtein" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">HB Genotype</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHBGenotype" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Blood Group</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtBloodGroup" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Microfilaria</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtMicroFilia" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">VDRL</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtVDRL" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">TB</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtTB" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">HCV</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHCV" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Pregnancy blood/urine test</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtPregnancyBlood" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Hiv 1&2 screening</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHIV12Screening" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">HbsAg screening</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHbsAgScreening" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Bleeding time</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtBleedingTime" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Clothing time</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtClothingTime" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">1 --6mins</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Prothrombin time	</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtProthrombinTime" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	4 - 10mins</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">PTTK</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtPTTK" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	10 - 15 secs</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">H-Pyloric</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHPyloric" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Indirect Comb</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtIndirectComb" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Direct Comb</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtDirectComb" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Rheumatoid Factor</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtRheumatoidFactor" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">HBAIC</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHBAIC" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">MP</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtMP" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>

                                <tr style="padding-bottom:40px; border:1px solid #808080;">
<%--                                    <td style="padding:2px;padding-left:6px;padding-bottom:40px;">Film Comment</td>--%>
                                    <td colspan="3" style="padding:2px;padding-left:6px;padding-bottom:40px;"><asp:Label ID="txtFilmComment" runat="server"></asp:Label></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>

                    <div class="rt" style="color:#000;font-size:14px;flex-basis:48%;flex-wrap:wrap;">
                        <table style="width:100%;padding:3px;border:1px solid #808080">
                            <thead>
                                <tr>
                                    <th style="border:1px solid #808080;padding:2px;padding-left:6px;"></th>
                                    <th style="border:1px solid #808080;padding:2px;padding-left:6px;">RESULT</th>
                                    <th style="border:1px solid #808080;padding:2px;padding-left:6px;">REF. VALUES</th>
                                </tr>
                            </thead>
                            <tbody>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Fasting Glucose</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtFastingGlucose" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">4-3-6.0 mmo/L</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Random glucose</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtRandomglucose" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	4-2-8.0 mmo/L</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">24 HR P.P</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txt24HRPP" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	4.2-8.0 mmo/L</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><strong>LIPID PROFILE</strong></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Chloresterol</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtChloresterol" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	150 - 250 mg/dl</td>
                                </tr>
                                 <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Hdl chloresterol</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtHdlChloresterol" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">29 - 61 mg/dl</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Ldl cholesterol</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtLdlCholesterol" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	< 150 mg/dl</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Triglyceride</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtTriglyceride" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	74 - 172 mg/dl</td>
                                </tr>
                                 <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Albumin</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtAlbumin" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	3.5 - 5.3 mg/dl</td>
                                </tr>
                                <tr style="background-color:#FAF6E8">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Total protein</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtTotalprotein" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	6.3 - 8.0 mg/dl</td>
                                </tr>
                                 <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><strong>LIVER FUNCTION TEST</strong></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">SGOT/AST</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSGOTAST" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	<12 u/L</td>
                                </tr>
                                <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">SGAT/ALT</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSGATALT" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	<12 u/L</td>
                                </tr>
                                 <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Direct Billirubin</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtDirectBillirubin" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">0.4 mg/dl</td>
                                </tr>
                                <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Alkaline phosphotase</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtAlkalinephosphotase" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	<300 u/L</td>
                                </tr>
                                <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Acid phosphotase</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtAcidphosphotase" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	1.1 - 4.0 mg/dl</td>
                                </tr>
                                 <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Total billirubin</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtTotalbillirubin" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	0.2 - 1.2 mg/dl</td>
                                </tr>
                                <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Calcium</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtCalcium" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	8.5 - 11 0mg/dl</td>
                                </tr>
                                 <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Total Calcium</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtTotalCalcium" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	2.30 - 2.70mg/dl</td>
                                </tr>
                                <tr>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Phosphorus</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtPhosphorus" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	2.4 - 4.5 mg/dl</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><strong>ELECTROLYTES</strong></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Sodium</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSodium" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	135 - 155 mmo/L</td>
                                </tr>
                                 <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Potassium</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtPotassium" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	3.5 - 5.5 mmo/L</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Chloride</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtChloride" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	96 - 108 mmo/L</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Bicarbonate</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtBicarbonate" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	20 - 35 mmo/L</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">OTHERS</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">CSF</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtCSF" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	3.0 - 4.5 mg/dl</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">CSF Protein</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtCSFProtein" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	0.15 - 0.45 g'L</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Urea</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtUrea" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	10 - 50 mg/dl</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Creatinine</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtCreatinine" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	0.7 1.4 mg/dl</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Uric acid</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtricacid" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	2.5 - 7.0 mg/dl</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">LDH</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtLDH" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	<320 u/L</td>
                                </tr>
                                <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">Amylase</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtAmylase" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"></td>
                                </tr>
                                 <tr style="background-color:#F2FAF3">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">GGT</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtGGT" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">	<28 u/L</td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:4px;padding-left:6px;"><strong>WIDAL REACTION</strong></td>
                                    <td style="border:1px solid #808080;padding:4px;padding-left:6px;"><asp:Label ID="Label36" runat="server" style="font-weight: 700"> O</asp:Label></td>
                                    <td style="border:1px solid #808080;padding:4px;padding-left:6px;"><strong>H</strong></td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">SalmonellaTyphi</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSalmonellaTyphiO" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSalmonellaTyphiH" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">S. Paratyphi A</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSParatyphiAO" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSParatyphiAH" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">S. Paratyphi B</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSParatyphiBO" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSParatyphiBH" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">S. Paratyphi C</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSParatyphiCO" runat="server"></asp:Label></td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;"><asp:Label ID="txtSParatyphiCH" runat="server"></asp:Label></td>
                                </tr>
                                <tr style="background-color:#FAF2F4">
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                    <td style="border:1px solid #808080;padding:2px;padding-left:6px;">&nbsp;</td>
                                </tr>
                              
                               
                                <tr style="padding-bottom:40px; border:1px solid #808080;">
                                    <td style="padding:2px;padding-left:6px;padding-bottom:40px;">Comment: </td>
                                    <td colspan="2" style="padding:2px;padding-bottom:40px;"><asp:Label ID="Label39" runat="server">Titre of >= 1/160 is significant</asp:Label></td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                    
                </div>

                <div>
                    <asp:PlaceHolder runat="server" ID="StudentReport"></asp:PlaceHolder>
                </div>
            </div>
        </div>
    </div>
</div></div>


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