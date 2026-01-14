<%@ Control Language="C#" AutoEventWireup="true" CodeFile="AntenatalCardFormuc.ascx.cs" Inherits="InPatient_AntenatalCardFormuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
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

    .req {
        color: #F00F00;
    }

    .noUndl {
        text-decoration: none !important;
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
                $("[id$=hfSearchId]").val(i.item.val);
            },
            minLength: 3
        });
    });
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

    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body" runat="server" id="hidePrimaryAsstSection" visible="true">
                        <h4 class="card-title">PRIMARY ASSESSMENT</h4>
                        <div class="form-body">
                            <h4 class="panel-title"></h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <br />
                        <%--<br />--%>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row mb-2" style="padding: 10px; margin-top: -20px; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>HISTORY OF PRESENT PREGNANCY</label>
                                    </div>

                                    <div class="row" style="margin-top: 10px">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Patient Name</label>
                                                <asp:TextBox ID="txtSearch" runat="server" class="form-control" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" AutoComplete="off"></asp:TextBox>
                                                <asp:HiddenField ID="hfSearchId" runat="server" />
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Examiner</label>
                                                <asp:DropDownList ID="ddlStaffName" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Bleeding</label>
                                                <asp:TextBox ID="txtBleeding" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Discharge</label>
                                                <asp:TextBox ID="txtDischarge" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Urinary Symptoms</label>
                                                <asp:TextBox ID="txtUrinarySymptoms" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Swelling of Ankles</label>
                                                <asp:TextBox ID="txtSwellingAnkles" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Other Symptoms</label>
                                                <asp:TextBox ID="txtOtherSymptoms" TextMode="MultiLine" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Details</label>
                                                <asp:TextBox ID="txtDetails" TextMode="MultiLine" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row mt-2 mb-2" style="padding: 10px; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>PHYSICAL EXAMINATION</label>
                                    </div>

                                    <div class="row" style="margin-top: 10px" aria-disabled="false">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>General Condition</label>
                                                <asp:TextBox ID="txtGenCondition" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Oedema</label>
                                                <asp:TextBox ID="txtOedema" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Anaemia</label>
                                                <asp:TextBox ID="txtAnaemia" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Respiratory System</label>
                                                <asp:TextBox ID="txtRespSystem" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Cardiovascular System</label>
                                                <asp:TextBox ID="txtCardioSystem" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Abdomen</label>
                                                <asp:TextBox ID="txtAbdomen" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Spleen (cm)</label>
                                                <asp:TextBox ID="txtSpleen" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Liver (cm)</label>
                                                <asp:TextBox ID="txtLiver" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Vagina Examination</label>
                                                <asp:TextBox ID="txtVaginaExam" runat="server" AutoComplete="off" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6" style="width: 100% !important">
                                            <div class="form-group">
                                                <label>Other Abnormalities</label>
                                                <asp:TextBox ID="txtOtherAbnorm" runat="server" TextMode="MultiLine" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row mt-2 mb-2" style="padding: 10px; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>PATIENT VITALS & OTHER CHECKS</label>
                                    </div>

                                    <div class="row" style="margin-top: 10px">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Height</label>
                                                <asp:TextBox ID="txtHeight" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Weight</label>
                                                <asp:TextBox ID="txtWeight" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>B.P</label>
                                                <asp:TextBox ID="txtBP" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Urine</label>
                                                <asp:TextBox ID="txtUrine" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Breast & Nipples</label>
                                                <asp:TextBox ID="txtBreastNipple" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>HB</label>
                                                <asp:TextBox ID="txtHB" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Genotype</label>
                                                <asp:TextBox ID="txtGenotype" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Kahn</label>
                                                <asp:TextBox ID="txtKahn" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Group Rh.</label>
                                                <asp:TextBox ID="txtGroupRh" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Chest X-Ray</label>
                                                <asp:TextBox ID="txtChestXRay" runat="server" class="form-control" AutoComplete="off">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Comments <span class="req">(Normally Completed by Consultant at Second Visit)</span></label>
                                                <asp:TextBox ID="txtComments" runat="server" class="form-control" TextMode="MultiLine">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Special Instructions Regarding Puerperium</label>
                                                <asp:TextBox ID="txtSpecInstr" runat="server" class="form-control" TextMode="MultiLine">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" class="btn btn-info" Text="Register & Continue" OnClick="SubmitButton_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card" runat="server" id="hideSubAsstSection" visible="false">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">ASSESSMENT & FOLLOW-UP VISITS</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabelAsst" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row mb-2" style="padding: 10px; margin-top: -20px; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>ASSESSMENT</label>
                                    </div>

                                    <div class="row" style="margin-top: 10px">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Assessment</label>
                                                <asp:TextBox ID="txtAssessment" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Hb Genotype</label>
                                                <asp:TextBox ID="txtHBGenotype" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Chest X-Ray (Action)</label>
                                                <asp:TextBox ID="txtChestXRayAction" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Rhesus (Action)</label>
                                                <asp:TextBox ID="txtRhesusAction" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Kahn (Action)</label>
                                                <asp:TextBox ID="txtKahnAction" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Anti-Malaria & Specific Therapy</label>
                                                <asp:TextBox ID="txtAntiMalTherapy" TextMode="MultiLine" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Forecast <span class="req">(Special Instructions About Delivery)</span></label>
                                                <asp:TextBox ID="txtDeliveryForeCast" TextMode="MultiLine" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row mt-2 mb-2" style="padding: 10px; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>FOLLOW-UP VISITS</label>
                                    </div>

                                    <div class="row" runat="server" id="hideGrid" visible="true">
                                        <div class="col-sm-12">
                                            <div class="table-responsive" style="overflow-x: auto">
                                                <table id="tblFollowUpVst" class="table table-bordered">
                                                    <tr>
                                                        <td class="maxMinHgtDat">
                                                            <b>Date</b>
                                                        </td>
                                                        <td>
                                                            <b>Height of Fundus</b>
                                                        </td>
                                                        <td>
                                                            <b>Presentation & Position</b>
                                                        </td>
                                                        <td>
                                                            <b>Relation to Presenting Part of Brim</b>
                                                        </td>
                                                        <td>
                                                            <b>Foetal Heart</b>
                                                        </td>
                                                        <td>
                                                            <b>Urine</b>
                                                        </td>
                                                        <td>
                                                            <b>B.P.</b>
                                                        </td>
                                                        <td>
                                                            <b>Weight</b>
                                                        </td>
                                                        <td>
                                                            <b>Hb.</b>
                                                        </td>
                                                        <td>
                                                            <b>Oedema</b>
                                                        </td>
                                                        <td>
                                                            <b>Remarks</b>
                                                        </td>
                                                        <td>
                                                            <b>Return</b>
                                                        </td>
                                                        <td>
                                                            <b>Action</b>
                                                        </td>
                                                    </tr>

                                                    <asp:ListView ID="grdSiblingRecords" OnItemCommand="grdSiblingRecords_ItemCommand" runat="server" Visible="false">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <asp:HiddenField runat="server" ID="PatientVisitationId" Value='<%# Eval("PatientVisitationId")%>' />
                                                                    <asp:HiddenField runat="server" ID="FollowUpVisitId" Value='<%# Eval("FollowUpVisitId")%>' />
                                                                    <asp:TextBox ID="Date" TextMode="Date" runat="server" class="form-control" Text='<%# Eval("Date")%>'>
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="HeightOfFundus" runat="server" class="form-control" Text='<%# Eval("HeightOfFundus")%>' Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="PresentationPosition" runat="server" class="form-control" Text='<%# Eval("PresentationPosition")%>' Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="RelationToBrimPart" Text='<%# Eval("RelationToBrimPart")%>' Width="100px" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="FoetalHeart" Text='<%# Eval("FoetalHeart")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Urine" Text='<%# Eval("Urine")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="BP" Text='<%# Eval("BP")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Weight" Text='<%# Eval("Weight")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="HB" Text='<%# Eval("HB")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Oedema" Text='<%# Eval("Oedema")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Remarks" Text='<%# Eval("Remarks")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="ReturnDesc" Text='<%# Eval("ReturnDesc")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td style="white-space: nowrap">
                                                                    <asp:LinkButton ID="lnkRemove" CssClass="noUndl" runat="server" CommandArgument='<%#Eval("FollowUpVisitId") %>' CommandName="Del" OnClientClick="javascript:return confirm('Are you sure to delete this record.? You will not be able to get this record anywhere once deleted. Do you still want to continue?')" ToolTip="Delete record."><i class="fa fa-trash" style="color:firebrick"></i>&nbsp;Delete</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:ListView>
                                                    <asp:ListView ID="lvNewRecord" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <asp:HiddenField runat="server" ID="PatientVisitationId" Value='<%# Eval("PatientVisitationId")%>' />
                                                                    <asp:TextBox ID="Date" TextMode="Date" runat="server" class="form-control" Text='<%# Eval("Date")%>'>
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="HeightOfFundus" runat="server" class="form-control" Text='<%# Eval("HeightOfFundus")%>' Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="PresentationPosition" runat="server" class="form-control" Text='<%# Eval("PresentationPosition")%>' Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="RelationToBrimPart" Text='<%# Eval("RelationToBrimPart")%>' Width="100px" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="FoetalHeart" Text='<%# Eval("FoetalHeart")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Urine" Text='<%# Eval("Urine")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="BP" Text='<%# Eval("BP")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Weight" Text='<%# Eval("Weight")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="HB" Text='<%# Eval("HB")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Oedema" Text='<%# Eval("Oedema")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Remarks" Text='<%# Eval("Remarks")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td colspan="2">
                                                                    <asp:TextBox runat="server" ID="ReturnDesc" Text='<%# Eval("ReturnDesc")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:ListView>

                                                    <tr>
                                                        <td colspan="13" style="text-align: right">
                                                            <button id="ButtonAdd" class="btn btn-primary fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more&nbsp;</button>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>

                            <div style="text-align: center; margin-top: 10px">
                                <asp:CheckBox runat="server" ID="chkLabourSectionOption" AutoPostBack="true" OnCheckedChanged="chkLabourSectionOption_CheckedChanged" />&nbsp;<label runat="server" id="lblShowHideText">Show Labour Section</label>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card col-sm-12" runat="server" id="hideLabourRecordSection" visible="false">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">LABOUR RECORD</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabelLabour" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row mb-2" style="padding: 10px; margin-top: -20px; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>PATIENT LABOUR RECORD</label>
                                    </div>

                                    <div class="row" style="margin-top: 10px; margin-bottom: 10px">
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Labour Date</label>
                                                <asp:TextBox ID="txtLabourDate" runat="server" class="form-control" TextMode="Date"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Time of Onset of Labour</label>
                                                <asp:TextBox ID="txtLabourOnsetTimeOfLabour" TextMode="Time" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Time of Membrane Rupture</label>
                                                <asp:TextBox ID="txtLabourMembraneRupture" TextMode="Time" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Pulse</label>
                                                <asp:TextBox ID="txtLabourPulse" runat="server" class="form-control" AutoComplete="off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Temp</label>
                                                <asp:TextBox ID="txtLabourTemp" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>BP</label>
                                                <asp:TextBox ID="txtLabourBP" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Uninalysis</label>
                                                <asp:TextBox ID="txtLabourUrinalysis" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Albumirin Acetone Sugar</label>
                                                <asp:TextBox ID="txtLabourAcetoneSugar" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Presentation</label>
                                                <asp:TextBox ID="txtLabourPresentation" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Position</label>
                                                <asp:TextBox ID="txtLabourPos" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Engagement</label>
                                                <asp:TextBox ID="txtLabourEngagement" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6" style="width: 100% !important">
                                            <div class="form-group">
                                                <label>Initial Vagina Examination</label>
                                                <asp:TextBox ID="txtLabourInitVaginaExam" TextMode="MultiLine" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-6" style="width: 100% !important">
                                            <div class="form-group">
                                                <label>Labour Notes</label>
                                                <asp:TextBox ID="txtLabourNotes" TextMode="MultiLine" AutoComplete="off" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row mt-2 mb-2" runat="server" id="hideLabourTable" visible="true">
                                        <div class="col-sm-12 mt-2">
                                            <div class="table-responsive" style="overflow-x: scroll">
                                                <table id="tblLabourTable" class="table table-bordered">
                                                    <tr>
                                                        <td class="maxMinHgtDat">
                                                            <b>Date</b>
                                                        </td>
                                                        <td class="maxMinHgtDat">
                                                            <b>Time</b>
                                                        </td>
                                                        <td>
                                                            <b>FH</b>
                                                        </td>
                                                        <td>
                                                            <b>T</b>
                                                        </td>
                                                        <td>
                                                            <b>P</b>
                                                        </td>
                                                        <td>
                                                            <b>BP</b>
                                                        </td>
                                                        <td>
                                                            <b>Urine</b>
                                                        </td>
                                                        <td>
                                                            <b>Freg. of Cont.</b>
                                                        </td>
                                                        <td>
                                                            <b>Note</b>
                                                        </td>
                                                        <td>
                                                            <b>Action</b>
                                                        </td>
                                                    </tr>

                                                    <asp:ListView ID="lvLabourTablePullBack" OnItemCommand="lvLabourTablePullBack_ItemCommand" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <asp:HiddenField runat="server" ID="PatientVisitationId" Value='<%# Eval("PatientVisitationId")%>' />
                                                                    <asp:HiddenField runat="server" ID="AntenatalLabourDetailId" Value='<%# Eval("AntenatalLabourDetailId")%>' />
                                                                    <asp:TextBox ID="Date" TextMode="Date" runat="server" class="form-control" Text='<%# Eval("Date")%>'>
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="Time" runat="server" class="form-control" Text='<%# Eval("Time")%>' Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="FH" runat="server" class="form-control" Text='<%# Eval("FH")%>' Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="T" Text='<%# Eval("T")%>' Width="100px" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="P" Text='<%# Eval("P")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="BP" Text='<%# Eval("BP")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Urine" Text='<%# Eval("Urine")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="FregOfCont" Text='<%# Eval("FregOfCont")%>' CssClass="form-control" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Note" Text='<%# Eval("Note")%>' CssClass="form-control" TextMode="MultiLine" Width="250px"></asp:TextBox>
                                                                </td>
                                                                <td style="white-space: nowrap">
                                                                    <asp:LinkButton ID="lnkRemove" CssClass="noUndl" runat="server" CommandArgument='<%#Eval("AntenatalLabourDetailId") %>' CommandName="Del" OnClientClick="javascript:return confirm('Are you sure to delete this record.? You will not be able to get this record anywhere once deleted. Do you still want to continue?')" ToolTip="Delete record."><i class="fa fa-trash" style="color:firebrick"></i>&nbsp;Delete</asp:LinkButton>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:ListView>
                                                    <asp:ListView ID="lvLabourNewRecord" runat="server">
                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <asp:HiddenField runat="server" ID="PatientVisitationId" Value='<%# Eval("PatientVisitationId")%>' />
                                                                    <asp:TextBox ID="Date" TextMode="Date" runat="server" class="form-control" Text='<%# Eval("Date")%>'>
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="Time" runat="server" class="form-control" Text='<%# Eval("Time")%>' TextMode="MultiLine" Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="FH" runat="server" class="form-control" Text='<%# Eval("FH")%>' TextMode="MultiLine" Width="100px">
                                                                    </asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="T" Text='<%# Eval("T")%>' Width="100px" CssClass="form-control" TextMode="MultiLine" AutoComplete="off"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="P" Text='<%# Eval("P")%>' CssClass="form-control" TextMode="MultiLine" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="BP" Text='<%# Eval("BP")%>' CssClass="form-control" TextMode="MultiLine" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="Urine" Text='<%# Eval("Urine")%>' CssClass="form-control" TextMode="MultiLine" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox runat="server" ID="FregOfCont" Text='<%# Eval("FregOfCont")%>' CssClass="form-control" TextMode="MultiLine" AutoComplete="off" Width="100px"></asp:TextBox>
                                                                </td>
                                                                <td colspan="2">
                                                                    <asp:TextBox runat="server" ID="Note" Text='<%# Eval("Note")%>' CssClass="form-control" TextMode="MultiLine" Width="320px"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                    </asp:ListView>

                                                    <tr>
                                                        <td colspan="13" style="text-align: right">
                                                            <button id="ButtonLabourAdd" class="btn btn-primary fa fa-plus" onserverclick="ButtonLabourAdd_ServerClick" causesvalidation="false" runat="server">&nbsp;Add more&nbsp;</button>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row mb-2" style="padding: 10px; margin-top: 30px !important; margin-left: 0 !important; margin-right: 0 !important; background: #000000; color: #FFFFFF">
                                        <label>PATIENT DELIVERY SUMMARY</label>
                                    </div>

                                    <div class="row mt-4 mb-2" style="margin-top: 10px">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Doctor's Name</label>
                                                <asp:DropDownList ID="ddlDocName" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Duration First Stage</label>
                                                <asp:TextBox ID="txtDurationFirstStage" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Duration Second Stage</label>
                                                <asp:TextBox ID="txtDurationSecStage" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Laceration</label>
                                                <asp:TextBox ID="txtLaceration" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Epistomy</label>
                                                <asp:TextBox ID="txtEpistomy" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Sucture</label>
                                                <asp:TextBox ID="txtSuture" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6" style="width: 100% !important">
                                            <div class="form-group">
                                                <label>Note</label>
                                                <asp:TextBox ID="txtDeliveryNote" TextMode="MultiLine" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Method of Placenta Delivery</label>
                                                <asp:TextBox ID="txtDelivMethod" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Examination Of Placenta</label>
                                                <asp:TextBox ID="txtPlacentaExam" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Blood Loss</label>
                                                <asp:TextBox ID="txtBloodLoss" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-8">
                                            <div class="form-group">
                                                <label>Drugs Used</label>
                                                <asp:TextBox ID="txtDrugUsed" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Infant</label>
                                                <asp:TextBox ID="txtInfant" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Child Weight</label>
                                                <asp:TextBox ID="txtChildWeight" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Gender</label>
                                                <asp:DropDownList ID="ddlGender" runat="server" class="form-control">
                                                    <asp:ListItem>Select Gender</asp:ListItem>
                                                    <asp:ListItem>Male</asp:ListItem>
                                                    <asp:ListItem>Female</asp:ListItem>
                                                    <asp:ListItem>Both</asp:ListItem>
                                                    <asp:ListItem>Other</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Infant Length</label>
                                                <asp:TextBox ID="txtChildLength" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>SHC</label>
                                                <asp:TextBox ID="txtSHC" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>HC</label>
                                                <asp:TextBox ID="txtHC" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>CRL</label>
                                                <asp:TextBox ID="txtCRL" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>APGAR Min</label>
                                                <asp:TextBox ID="txtAPGARMin" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Resuscitation</label>
                                                <asp:TextBox ID="txtResuscitation" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Date Delivered</label>
                                                <asp:TextBox ID="txtDateDelivered" runat="server" class="form-control" TextMode="Date">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Time Delivered</label>
                                                <asp:TextBox ID="txtTimeDelivered" runat="server" class="form-control" TextMode="Time"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Deformity</label>
                                                <asp:TextBox ID="txtDeformity" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-8">
                                            <div class="form-group">
                                                <label>Deformity (Explained)</label>
                                                <asp:TextBox ID="txtDeformityExplained" TextMode="MultiLine" runat="server" class="form-control"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label class="req">Antenatal & Delivery Status</label>
                                                <asp:DropDownList ID="ddlAntenatalStatus" runat="server" class="form-control req">
                                                    <asp:ListItem>Ongoing</asp:ListItem>
                                                    <asp:ListItem>Completed</asp:ListItem>
                                                    <asp:ListItem>Cancelled</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                    <div class="card" runat="server" id="hideSubmitAllBtn" visible="false">
                        <div class="card-body">
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="row">
                                        <div class="clearfix"></div>
                                        <asp:Button ID="btnSubmitAll" runat="server" CausesValidation="true" class="btn btn-info" Text="Submit" OnClick="btnSubmitAll_Click" />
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
    document.getElementById("app10").classList.add("active");
    document.getElementById("app10").nextElementSibling.style.display = "block";
</script>
