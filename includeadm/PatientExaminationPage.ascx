<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientExaminationPage.ascx.cs" Inherits="includeadm_patientAddx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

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

    #tblEmpDetails2 {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetails2 td {
            padding: 5px;
        }

    #tblEmpDetailsx {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
        border-collapse: collapse;
    }

        #tblEmpDetailsx td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    /*.altRow {
        background-color: #EFEFEF;
    }*/
</style>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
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

<%--<p style="color: #FF0000; text-align: center">
    <asp:Label ID="Label1" runat="server"></asp:Label>
</p>
<div style="width: 45%; margin: auto; text-align: center">
    Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
    <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server"
        ValidationExpression="[a-zA-Z0-9 ]*$" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
    <asp:HiddenField ID="hfStaffId" runat="server" />
    <br />
    <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-success" Text="Search" />
</div>

<br />--%>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PATIENT'S CURRENT TREATMENT</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Nurse Treatment</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>

    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>

    <div class="container-fluid mt-4">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="row">
                            <div class="col-md-10">
                                <div class="form-group">
                                    <label>Patient Name</label>
                                    <asp:TextBox ID="txtSearch" class="form-control" runat="server"></asp:TextBox>
                                    <asp:HiddenField ID="hfStaffId" runat="server" />
                                </div>
                            </div>
                            <div class="col-sm-2">
                                <div class="form-group">
                                    <label>&nbsp;</label>
                                    <br />
                                    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><b>WAITING PATIENT(S)</b></h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div id="grid3WaitingPat" runat="server" class="grid-view table-responsive" style="height: auto; overflow: scroll;" width="100">
                                        <asp:HiddenField ID="HiddenField4" runat="server" />
                                        <table id="tblEmpDetailsx" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow">
                                                <td><b>No.</b> </td>
                                                <td><b>Name</b> </td>
                                                <td><b>Room No.</b> </td>
                                                <td><b>UHID No.</b> </td>
                                                <td><b>Patient ID</b> </td>
                                                <td><b>Ward</b> </td>
                                                <td><b>Patient Category</b> </td>
                                                <td><b>Doctor's Name</b> </td>
                                                <td><b>Mobile No.</b> </td>
                                                <td><b>Admission Date</b> </td>
                                                <td><b>Status</b> </td>
                                                <td><b>Age</b> </td>
                                                <td><b>File Category</b> </td>
                                            </tr>
                                            <asp:ListView ID="GridWaitingPat" runat="server" OnItemCommand="GridWaitingPat_ItemCommand" OnPagePropertiesChanging="GridWaitingPat_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Name")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("RoomNo")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("UHIDNo")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PatientId")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Ward")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PatientCat")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("DoctorName")%> 
                                                        </td>
                                                        <td>
                                                            <%#Eval("Mobile")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("DateAdmitted")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Status")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Age")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("FileCategory")%>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                            <tr class="altRow">
                                                <td colspan="13">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridWaitingPat" PageSize="10">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-success" NumericButtonCssClass="btn btn-warning" NextPreviousButtonCssClass="btn btn-warning" />
                        </Fields>
                    </asp:DataPager>
                                                </td>
                                            </tr>
                                        </table>
                                        <asp:HiddenField ID="HiddenField5" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><b>PATIENT VITALS</b></h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                        <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow">
                                                <td><b>NAME</b> </td>
                                                <td><b>TEMP</b> </td>
                                                <td><b>W</b> </td>
                                                <td><b>PB</b> </td>
                                                <td><b>H</b> </td>
                                                <td><b>RR</b> </td>
                                                <td><b>PR</b> </td>
                                                <td><b>BMI</b> </td>
                                            </tr>
                                            <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Eval("Name")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Temp")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("W")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PB")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("H")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("RR")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("PR")%> 
                                                        </td>
                                                        <td>
                                                            <%#Eval("BMI")%>
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                        </table>
                                        <asp:HiddenField ID="HiddenField1" runat="server" />
                                    </div>

                                    <div id="grid2" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                        <asp:HiddenField ID="HiddenField2" runat="server" />
                                        <table id="tblEmpDetails2" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow">
                                                <td><b>DISEASE</b> </td>
                                                <td><b>DURATION</b> </td>
                                                <td><b>SIDE</b> </td>
                                                <td><b>BODY PART</b> </td>
                                                <td><b>FOOD ALLERGY</b> </td>
                                                <td><b>DRUG ALLERGY</b> </td>
                                                <td><b>OTHER</b> </td>
                                            </tr>
                                            <asp:ListView ID="GridViewData2" runat="server" OnItemCommand="GridViewData2_ItemCommand" OnPagePropertiesChanging="GridViewData2_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr>
                                                        <td>
                                                            <%#Eval("Disease")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Duration")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Side")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("BodyPart")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("FoodAllergy")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("DrugAllergy")%>
                                                        </td>
                                                        <td>
                                                            <%#Eval("Other")%> 
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                        </table>
                                        <asp:HiddenField ID="HiddenField3" runat="server" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><b>PATIENT EXAMINATION</b></h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>

                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Presenting Complaint</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator10" runat="server" ForeColor="Red" ControlToValidate="txtPresentingComplaint" ErrorMessage="Allowed Special Characters: / & , . ' ( ) and -" ValidationExpression="[A-Za-z 0-9 ()/&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtPresentingComplaint" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>History of Presenting Complaint</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator11" runat="server" ForeColor="Red" ControlToValidate="txtComplaintHistory" ErrorMessage="Allowed Special Characters: / & , . ' ( ) and -" ValidationExpression="[A-Za-z 0-9 ()/&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtComplaintHistory" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Systematic Review</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator12" runat="server" ForeColor="Red" ControlToValidate="txtSystematicReview" ErrorMessage="Allowed Special Characters: / & , . ' ( ) and -" ValidationExpression="[A-Za-z 0-9 ()/&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtSystematicReview" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Past Medical History</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator14" runat="server" ForeColor="Red" ControlToValidate="txtPastMedHistory" ErrorMessage="Allowed Special Characters: / & , . ' ( ) and -" ValidationExpression="[A-Za-z 0-9 ()/&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtPastMedHistory" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>General Examination</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtGenExam" ErrorMessage="Allowed Special Characters: / & , . ' and -" ValidationExpression="[A-Za-z 0-9 /&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtGenExam" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>IPD/Dressing</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtIPDDressing" ErrorMessage="Allowed Special Characters: / & , . ' and -" ValidationExpression="[A-Za-z 0-9 /&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtIPDDressing" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Diagnosis</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtDiagnosis" ErrorMessage="Allowed Special Characters: / & , . ' and -" ValidationExpression="[A-Za-z 0-9 /&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtDiagnosis" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Investigation</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ForeColor="Red" ControlToValidate="txtInvestigation" ErrorMessage="Allowed Special Characters: / & , . ' and -" ValidationExpression="[A-Za-z 0-9 /&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtInvestigation" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>X-Ray/ECO/USG</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ForeColor="Red" ControlToValidate="txtXrayEcoUSG" ErrorMessage="Allowed Special Characters: / & , . ' and -" ValidationExpression="[A-Za-z 0-9 /&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtXrayEcoUSG" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Medicine Advised</label>
                                                <div id="PrescriptionDiv" runat="server" class="grid-view table-responsive" style="height: auto;" width="100%">
                                                    <asp:HiddenField ID="HiddenField6" runat="server" />
                                                    <table id="tblEmpDetailsPrescription" class="table table-striped table-bordered" style="width: 100%">
                                                        <tr class="altRow">
                                                            <td><b>S/N</b> </td>
                                                            <td><b>Type</b> </td>
                                                            <td><b>Med. Name</b> </td>
                                                            <td><b>Qty</b> </td>
                                                            <td><b>Doses</b> </td>
                                                            <td><b>Now to Take</b> </td>
                                                            <td><b>Duration</b> </td>

                                                        </tr>
                                                        <asp:ListView ID="gvPrescription" runat="server" OnItemDataBound="gvPrescription_ItemDataBound">
                                                            <ItemTemplate>
                                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                                    <td>
                                                                        <%#Container.DataItemIndex+1%>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtType" Text='<%# Eval("dosagetxt") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>

                                                                    <td>
                                                                        <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("PrescriptionId") %>'></asp:HiddenField>
                                                                        <asp:DropDownList ID="ddlDrug" Class="form-control" runat="server"></asp:DropDownList>
                                                                        <asp:HiddenField ID="txtDrugid" runat="server" Value='<%# Eval("DrugIdd") %>' />
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtQuantity" Text='<%# Eval("dosagetxt") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDosage" Text='<%# Eval("dosagetxt") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtTakeNow" Text='<%# Eval("dosagetxt") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                    <td>
                                                                        <asp:TextBox ID="txtDuration" Text='<%# Eval("dosagetxt") %>' runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:ListView>
                                                    </table>
                                                </div>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Remark</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator8" runat="server" ForeColor="Red" ControlToValidate="txtRemark" ErrorMessage="Allowed Special Characters: / & , . ' ( ) and -" ValidationExpression="[A-Za-z 0-9 ()/&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-12">
                                            <div class="form-group">
                                                <label>Add Stamp</label>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator9" runat="server" ForeColor="Red" ControlToValidate="txtAddStamp" ErrorMessage="Allowed Special Characters: / & , . ' ( ) and -" ValidationExpression="[A-Za-z 0-9 ()/&,.'-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                <asp:TextBox ID="txtAddStamp" runat="server" TextMode="MultiLine" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Revisit Date</label>
                                                <asp:TextBox ID="txtRevisitDate" runat="server" Placeholder="yyyy-MM-dd" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <ajaxToolkit:CalendarExtender ID="CalendarExtender3" runat="server"
                                                    Format="yyyy-MM-dd" PopupButtonID="txtRevisitDate" CssClass="Calendar"
                                                    TargetControlID="txtRevisitDate">
                                                </ajaxToolkit:CalendarExtender>
                                            </div>
                                        </div>
                                    </div>

                                    <br />

                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                            &nbsp;<asp:Button ID="CancelButton" runat="server" OnClick="CancelButton_Click"
                                                OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-warning" Text="Cancel" />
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";
</script>
