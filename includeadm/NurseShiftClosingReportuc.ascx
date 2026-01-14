<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NurseShiftClosingReportuc.ascx.cs" Inherits="includeadm_NurseShiftClosingReportuc" %>

<%@ Register Assembly="CKEditor.NET" Namespace="CKEditor.NET" TagPrefix="CKEditor" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />




<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Record Nurse Daily-Shift-Closing Report</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Records</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server" Style="color: #FF0000"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">

                        <div class="col-sm-12" runat="server" id="AddNurseTreatment" visible="true">
                            <div class="panel-heading">
                                <h4 class="panel-title">Record Nurse Daily-Shift-Closing Report</h4>
                            </div>
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>

                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-sm-4 form-group">
                                                <label>Date of Report</label>
                                                <asp:TextBox ID="txtReportDate" runat="server" TextMode="Date" class="form-control" Enabled="false"></asp:TextBox>
                                            </div>

                                            <div class="col-sm-4 form-group">
                                                <label>Daily Shift</label>
                                                <asp:DropDownList ID="ddlTimeShift" runat="server" class="form-control" RepeatDirection="Horizontal" Style="color: #800000">
                                                    <asp:ListItem>Select Shift</asp:ListItem>
                                                    <asp:ListItem Value="Morning Shift">Morning Shift</asp:ListItem>
                                                    <asp:ListItem Value="Afternoon Shift">Afternoon Shift</asp:ListItem>
                                                    <asp:ListItem Value="Night Shift">Night Shift</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-sm-4 form-group">
                                                <label>Nurse</label>
                                                <asp:DropDownList ID="ddlNurse" runat="server" class="form-control">
                                                </asp:DropDownList>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-12 form-group">
                                                <label>Shift Closing Report</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtShiftClosingReport" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <%--<asp:TextBox ID="txtShiftClosingReport" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off" Height="500px"></asp:TextBox>--%>
                                                <CKEditor:CKEditorControl ID="txtShiftClosingReport" class="form-control" runat="server">
                                                </CKEditor:CKEditorControl>
                                                <script src="/CkEditor/CkEditor/ckeditor/ckeditor.js"></script>

                                            </div>
                                        </div>


                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="clearfix"></div>
                                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" Text="Submit" class="btn btn-info" OnClick="SubmitButton_Click" />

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
    document.getElementById("app8").classList.add("active");
    document.getElementById("app8").nextElementSibling.style.display = "block";
</script>
