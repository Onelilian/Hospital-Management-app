<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SupplierAdd.ascx.cs" Inherits="includeadm_SupplierAdd" %>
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
</style>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Supplier</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Administation</li>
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
                            <h4 class="panel-title">Add Supplier Record</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Supplier Name</label>
                                        <asp:TextBox ID="txtsupN" runat="server" Class="form-control" AutoComplete="Off"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtsupN" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtsupN" ErrorMessage="Allowed special characters are - and '" ValidationExpression="[A-Za-z '-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Supplier Address</label>
                                        <asp:TextBox ID="txtAdd" runat="server" Class="form-control" TextMode="MultiLine"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtAdd" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator10" runat="server" ForeColor="Red" ControlToValidate="txtAdd" ErrorMessage="Special characters: ,./-" ValidationExpression="[A-Za-z 0-9 ,./-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Supplier Mobile</label>
                                        <asp:TextBox ID="txtSupM" runat="server" Class="form-control" placeholder="e.g 2347060564456"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtSupM" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtSupM" ErrorMessage="Enter numeric characters only" ValidationExpression="[0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                    </div>
                                </div>
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Registration Date</label>
                                        <asp:TextBox ID="txtReg" runat="server" Class="form-control" TextMode="Date"></asp:TextBox>
                                       <%-- <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server"
                                            Format="yyyy-MM-dd" PopupButtonID="txtReg" CssClass="Calendar"
                                            TargetControlID="txtReg">
                                        </ajaxToolkit:CalendarExtender>--%>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtReg" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                            </div>
                            <div class="col-sm-6">
                                <div class="clearfix"></div>
                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="CancelButton" runat="server" Text="Cancel" class="btn btn-dark" />
                            </div>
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
    document.getElementById("app4").classList.add("active");
    document.getElementById("app4").nextElementSibling.style.display = "block";

</script>
