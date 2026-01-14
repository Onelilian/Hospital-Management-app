<%@ Control Language="C#" AutoEventWireup="true" CodeFile="dashboardkituc.ascx.cs" Inherits="include_dashboarduc" %>


<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />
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

    /*.altRow {
        background-color: #EFEFEF;
    }*/

    .progressBar {
        border-radius: 5px;
        height: 10px;
        padding: 0 !important;
        margin: 0 !important;
        overflow: hidden;
    }

    .bar {
        padding: 0 !important;
        margin: 0 !important;
        max-height: 100%;
    }

    .btn-success {
        max-width: 30px;
    }

    .btn-warning {
        max-width: 30px;
    }

    .linkClass {
        text-decoration: none !important;
    }

    /*To Make The RadioButton Text Aligned on a Straight Line*/
    .form-row .rdbtn label {
        display: inline !important;
    }
</style>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Consultation Bill</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">HMO</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid" runat="server" id="HidePanel" visible="false">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">HMO Patient&#39;s Visitation Records</h4>
                        </div>
                        <div id="hideVisitationRecord" class="grid-view table-responsive" style="height: auto;" width="100" runat="server">

                            <asp:UpdatePanel runat="server" ID="UpdatePanel1" UpdateMode="Always">
                                <ContentTemplate>
                                    <div class="form-row">
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                            <thead>
                                                <tr>
                                                    <th>
                                                        <b>S/N</b>
                                                    </th>
                                                    <th>
                                                        <b>Action</b>
                                                    </th>
                                                    <th>
                                                        <b>Patient Name</b>
                                                    </th>
                                                    <th>
                                                        <b>Patient Category</b>
                                                    </th>
                                                    <th>
                                                        <b>Patient Type</b>
                                                    </th>
                                                    <th>
                                                        <b>Visitation Description</b>
                                                    </th>
                                                    <th>
                                                        <b>Consultation Visit Type</b>
                                                    </th>
                                                    <th>
                                                        <b>Bill Total</b>
                                                    </th>
                                                    <th>
                                                        <b>HMO Billing Status (Click to Update)</b>
                                                    </th>
                                                </tr>
                                            </thead>

                                            <asp:ListView ID="OrderListView" OnItemCommand="OrderListView_ItemCommand" runat="server" OnPagePropertiesChanging="OrderListView_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <asp:LinkButton ID="LinkButton1" CommandName="View" CausesValidation="false" CommandArgument='<%#Eval("PatientVisitRecordId")%>' OnClientClick="HMoPatientVisitationRecord.aspx#hideDetails" runat="server" ForeColor="blue" class="linkClass" Text="View Details"></asp:LinkButton>&nbsp;&nbsp;
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <%#Eval("CustomerName")%>&nbsp;<img src="/images/greenlight.gif" width="120" height="60" runat="server" id="greenlight" visible="false"><img src="/images/orangelight.gif" width="30" height="30" runat="server" id="orangelight" visible="false"><img src="/images/redlight.gif" width="90" height="90" runat="server" id="redlight" visible="false">
                                                            <asp:HiddenField ID="hfPatientVisitRecordId" Value='<%#Eval("PatientVisitRecordId")%>' runat="server" />
                                                        </td>
                                                        <td>
                                                            <%#Eval("CategoryDescription")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("TypeDescription")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Description")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("ConsultationVisitType")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("TotalAmount")%>
                                                        </td>
                                                        <td style="white-space: nowrap">
                                                            <asp:RadioButtonList runat="server" ToolTip="Click to Update Status" Width="100%" AutoPostBack="true" OnSelectedIndexChanged="rdbtnStat_SelectedIndexChanged" class="rdbtn" ID="rdbtnStat" RepeatDirection="Horizontal">
                                                                <asp:ListItem Value="HMO Uncleared">&nbsp;<span style="color:red"><b>&nbsp;Unconfirmed</b></span>&nbsp;</asp:ListItem>
                                                                <asp:ListItem Value="HMO Cleared">&nbsp;<span style="color:green"><b>&nbsp;Confirmed</b></span>&nbsp;</asp:ListItem>
                                                            </asp:RadioButtonList>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                            </asp:ListView>
                                            <tr>
                                                <td style="text-align: center" colspan="9">
                                                    <i class="fa fa-angle-left"></i>&nbsp; &nbsp; 
                                <asp:DataPager ID="lvDataPager1" runat="server" PagedControlID="OrderListView" PageSize="100">
                                    <Fields>
                                        <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
                                    </Fields>
                                </asp:DataPager>
                                                </td>
                                            </tr>
                                        </table>
                                    </div>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row" runat="server" id="hideDetails" visible="false">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">HMO Patient&#39;s Visitation Records</h4>
                        </div>
                        <div id="Div1" class="grid-view table-responsive" style="height: auto;" width="100" runat="server">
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
                                            &nbsp;&nbsp;&nbsp;&nbsp;| &nbsp;&nbsp;&nbsp;&nbsp;HMO TREATMENT CODE: 
                                    <asp:LinkButton ID="LinkButton2" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("HMOTreatmentCode") %>' Enabled="false"></asp:LinkButton>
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
                                                                <th colspan="3">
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
                                                            </tr>


                                                        </table>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </div>
                                            <div class="col-sm-12" runat="server" id="TreatmentHisDiv" visible="false">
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
                                        <div class="col-sm-12" runat="server" id="LabHisDiv" visible="false">
                                            <table id="tblEmpDetailsxx" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow">
                                                    <td colspan="5"><b>
                                                        <label id="titleLaboratory" runat="server">Patient's Laboratory Test Record(s)</label></b></td>
                                                </tr>
                                                <tr class="altRow">
                                                    <td><b>No.</b></td>
                                                    <td><b>Patient Visitation</b></td>
                                                    <td><b>Laboratory Specimen</b></td>
                                                    <td><b>Lab Test</b></td>
                                                    <td><b>Test Result</b></td>
                                                </tr>
                                                <asp:ListView ID="dlLabPatientHistory" runat="server">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td><%#Container.DataItemIndex+1%></td>
                                                            <td>
                                                                <%#Eval("PatientVisitDesc")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("LaboratorySpecimen")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("Labtestname")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("Testresult")%>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>
                                                </asp:ListView>
                                            </table>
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
                </div>
            </div>
        </div>
    </div>

    <script src="/assets/libs/jquery/dist/jquery.min.js"></script>

    <div style="text-align: center; background-color: #FFF; font-size: 16px; padding: 10%; margin-left: 13px; margin-right: 13px" runat="server" id="hideNoRecord" visible="false">
        <p>No HMO Patient's Billing Record Found!</p>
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
