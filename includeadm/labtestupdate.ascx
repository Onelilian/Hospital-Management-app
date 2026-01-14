<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Labtestupdate.ascx.cs" Inherits="scu_Labtestupdatexx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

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

    .altRow {
        background-color: #EFEFEF;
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



<div style="width: 45%; margin: auto; text-align: center" id="editpre" runat="server">
    <%--Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
        ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers are allowed" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
    <asp:HiddenField ID="hfStaffId" runat="server" />
    <br />
    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-success" Text="Search" />--%>
</div>
<%--<br />--%>

<div class="content" id="presV" runat="server">

    <div class="page-wrapper">
        <div class="page-breadcrumb">
            <div class="row">
                <div class="col-7 align-self-center">
                    <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">ADD/UPDATE LABORATORY TEST RECORD</h4>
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
        <p style="color: #FF0000; text-align: center">
            <asp:Label ID="Label1" runat="server"></asp:Label>
        </p>
        <div class="container-fluid">
            <div class="col-sm-12" id="editpre2" runat="server">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="row">
                                    <div class="col-sm-10">
                                        <div class="form-body">
                                            <label>Patient Name</label>
                                            <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                            <asp:HiddenField ID="hfStaffId" runat="server" />
                                        </div>
                                    </div>

                                    <div class="col-sm-2">
                                        <div class="form-body">
                                            <label>&nbsp; </label>
                                            <br />
                                            <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Date of Birth</label>
                                            <asp:TextBox ID="txtAge" class="form-control" runat="server" AutoComplete="off" ReadOnly="true"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Gender</label>
                                            <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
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
                        <div class="card-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">ADD/UPDATE LABORATORY TEST RECORD</h4>
                                    </div>
                                    <p style="color: #FF0000; text-align: center">
                                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                    </p>

                                    <div class="panel-body">
                                        <div class="col-sm-12">
                                            <div class="panel-body">
                                                <div class="row">
                                                    <div class="col-sm-12">
                                                        <asp:Label runat="server" ID="PayStatLabel" ForeColor="Red"></asp:Label>
                                                    </div>
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Patient Name</label>
                                                            <asp:DropDownList ID="ddlPatientId" runat="server" class="form-control"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Patient Category</label>
                                                            <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Patient Type</label>
                                                            <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Lab Specimen</label>
                                                            <asp:DropDownList ID="ddlspecimen" runat="server" class="form-control"></asp:DropDownList>
                                                        </div>
                                                    </div>


                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Lab Category</label>
                                                            <asp:DropDownList ID="ddllabcat" runat="server" class="form-control" OnSelectedIndexChanged="ddllabcat_SelectedIndexChanged"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Lab/Test Name</label>
                                                            <asp:DropDownList ID="ddllabname" runat="server" class="form-control"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Laboratory Test Fee</label>
                                                            <asp:TextBox ID="txtInvFee" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4" runat="server" id="payid" visible="false">
                                                        <div class="form-group">
                                                            <label>Payment Status</label>
                                                            <asp:Label ID="lblPaystatus" runat="server" ForeColor="#ff0000" Font-Bold="true" class="form-control" AutoComplete="Off"></asp:Label>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4" runat="server" visible="false">
                                                        <div class="form-group">
                                                            <label>Lab Scientist Name</label>
                                                            <asp:DropDownList ID="ddlLabTechName" runat="server" class="form-control"></asp:DropDownList>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Patient File Number</label>
                                                            <asp:TextBox ID="txtPatFileNo" runat="server" class="form-control" AutoComplete="Off" Font-Bold="true" ReadOnly="true" ForeColor="Blue" BackColor="White"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Result Out Date </label>
                                                            <asp:TextBox ID="txtresultoutdate" runat="server" AutoComplete="Off" class="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-12" runat="server" visible="false">
                                                        <div class="form-group">
                                                            <label>Lab Test Result</label>
                                                            <asp:TextBox ID="txtTestResult" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off" placeholder="Optional"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="otherResultDiv" visible="true">
                                                        <div class="form-group">
                                                            <label>Laboratory Test Result</label>
                                                            <asp:TextBox ID="txtLabTechResult" runat="server" class="form-control" TextMode="MultiLine" Height="150px" AutoComplete="Off"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="hideWidalResultDiv" visible="false">
                                                        <div class="grid-view table-responsive">
                                                            <h4><b>WIDAL LABORATORY TEST RESULT</b></h4>
                                                            <table id="tblWidalResult" class="table table-striped table-bordered" style="width: 100%">
                                                                <tr>
                                                                    <td><b>WIDAL REACTION</b></td>
                                                                    <td><b>O</b></td>
                                                                    <td><b>H</b></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Sal. Typhi D</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalTyphiDORes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Typhi D. O Result"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalTyphiDHRes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Typhi D. H Result"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Sal. Paratyphi A</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalParatyphiAORes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Paratyphi A. O Result"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalParatyphiAHRes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Paratyphi A. H Result"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Sal. Paratyphi B</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalParatyphiBORes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Paratyphi B. O Result"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalParatyphiBHRes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Paratyphi B. H Result"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Sal. Paratyphi C</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalParatyphiCORes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Paratyphi C. O Result"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSalParatyphiCHRes" runat="server" class="form-control" TextMode="MultiLine" placeholder="Sal. Paratyphi C. H Result"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="hideSemenAnalysisBox" visible="false">
                                                        <div class="grid-view table-responsive">
                                                            <h4><b>SEMEN ANALYSIS (SEMINALYSIS) RESULT</b></h4>
                                                            <table id="tblSeminalysis" class="table table-striped table-bordered" style="width: 100%">
                                                                <tr>
                                                                    <td><b>SUB-TEST NAME</b></td>
                                                                    <td><b>VALUE</b></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Time Produced</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtTimeProduced" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Time Examined</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtTimeExamined" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Volume</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtVolume" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Color</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtColor" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Liquification</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtLiquification" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Viscosity</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtViscosity" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Active</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtActive" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Sluggish</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSluggish" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Non-Motile</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNonMotile" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>WBC</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtWBC" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Yeast Cells</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtYeastCells" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Morphology</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtMorphology" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Number</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNumber" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="hideLFTTest" visible="false">
                                                        <div class="grid-view table-responsive">
                                                            <h4><b>LFT (LIVER FUNCTION TEST) RESULT</b></h4>
                                                            <table id="tblLFT" class="table table-striped table-bordered" style="width: 100%">
                                                                <tr>
                                                                    <td><b>SUB-TEST NAME</b></td>
                                                                    <td><b>VALUE</b></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>SGOT</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSGOTValue" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>SGPT</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtSGPTValue" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Total Billirubin</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtTotalBillirubin" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Direct Billirubin</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDirectBillirubin" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Alkaline Phosphate</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtAlkalinePhosphate" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="hideSERUrea" visible="false">
                                                        <div class="grid-view table-responsive">
                                                            <h4><b>SER UREA RESULT</b></h4>
                                                            <table id="tblSERUrea" class="table table-striped table-bordered" style="width: 100%">
                                                                <tr>
                                                                    <td><b>SUB-TEST NAME</b></td>
                                                                    <td><b>VALUE</b></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Electrolyte</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtElectrolyte" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Urea</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtUrea" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Creatinine</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtCreatinine" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="hideFBC" visible="false">
                                                        <div class="grid-view table-responsive">
                                                            <h4><b>FBC RESULT</b></h4>
                                                            <table id="tblFBC" class="table table-striped table-bordered" style="width: 100%">
                                                                <tr>
                                                                    <td><b>SUB-TEST NAME</b></td>
                                                                    <td><b>VALUE</b></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>PCV</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFBCPCV" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>HB</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFBCHB" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>WBC (T)</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtFBCWBCT" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr style="text-align: center; color: #f00f00">
                                                                    <td colspan="2"><b>WBC DIFFERENTIAL</b></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Neutrophil</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtNeutrophil" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Lymphocyte</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtLymphocyte" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Eosinophil</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtEosinophil" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Monocytes</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtMonocytes" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                                <tr>
                                                                    <td><b>Basophils</b></td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtBasophils" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </table>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-12" runat="server" id="hideCultureSection" visible="false">
                                                        <div class="form-group">
                                                            <label>Test Result Culture</label>
                                                            <asp:TextBox ID="txtTestResultCulture" runat="server" class="form-control" TextMode="MultiLine" Height="150px" AutoComplete="Off"></asp:TextBox>
                                                        </div>
                                                    </div>

                                                    <div class="col-sm-6" runat="server" visible="false">
                                                        <div class="form-group">
                                                            <label>Result Document Upload? Image/pdf files only </label>
                                                            <asp:FileUpload ID="Image5" runat="server" class="form-control" />
                                                        </div>
                                                    </div>
                                                </div>

                                                <div class="row">
                                                    <div class="col-sm-6">
                                                        <div class="clearfix"></div>
                                                        <asp:Button ID="SubmitButton" runat="server" CausesValidation="false" class="btn btn-info" Text="Edit" OnClick="SubmitButton_Click" Width="63px" />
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
</div>

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app3").classList.add("active");
    document.getElementById("app3").nextElementSibling.style.display = "block";

</script>
