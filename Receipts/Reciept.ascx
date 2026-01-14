<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Reciept.ascx.cs" Inherits="JLS_add_Reciept" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />

<style>
    .Calendar .ajax__calendar_container {
        background-color: #359FDC;
        border: solid 1px #77D5F7;
        width: 250px;
    }

    .Calendar .ajax__calendar_body {
        width: 200px;
        height: 180px; /* modified */
        position: relative;
        background-color: #359FDC;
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Print Consultation Receipt</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Payment & Receipts</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12" id="Panel2" runat="server">
                <div class="card">
                    <div class="card-body">
                        <div class="panel panel-default">
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-sm-6">
                                            </div>
                                            <div class="col-sm-3">
                                            </div>
                                            <div class="col-sm-3">
                                                <div class="form-group">
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-5">
                                                <div class="form-group">
                                                    <label>Click Payment Date</label>
                                                    <asp:TextBox ID="txtDate" runat="server" AutoComplete="Off" class="form-control" OnTextChanged="txtDate_TextChanged" TextMode="Date" AutoPostBack="True"></asp:TextBox>
                                                    <%-- <ajaxToolkit:CalendarExtender ID="CalendarExtender4" runat="server" 
                                    Format="yyyy-MM-dd" PopupButtonID="Image1"  PopupPosition="TopRight" CssClass="Calendar" 
                                    TargetControlID="txtDate"></ajaxToolkit:CalendarExtender>--%>
                                                </div>
                                            </div>
                                            <div class="col-sm-7" id="infoLabel1" runat="server" visible="false">
                                                <div class="form-group">
                                                    <label>Patient Information</label>
                                                    <asp:DropDownList ID="CustomerDropDownList" runat="server" class="form-control" Visible="False">
                                                    </asp:DropDownList>
                                                    <br />
                                                    <asp:Button ID="searchButton" runat="server" OnClick="searchButton_Click" Text="Preview" Visible="false" class="btn  btn-success" />
                                                    <asp:Button ID="PrintPayrollButton" runat="server" class="btn  btn-info"
                                                        OnClick="PrintPayrollButton_Click"
                                                        Text="Print Reciept" Visible="False" />
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-6" id="Panel1" runat="server" visible="false">
                        <div class="panel panel-default">
                            <asp:Panel runat="server" Style="margin-bottom: 0px;" Width="100%" class="grid-view table-responsive">
                                <table style="width: 98%; margin: 10px 10px 10px 10px">
                                    <tr>
                                        <td>
                                            <img src="../Image/logo.png" style="width: 50px; height: 60px;" runat="server" />
                                        </td>
                                        <td colspan="2" style="text-align: center">
                                            <asp:Label ID="CompanyNameLabel" runat="server"
                                                Style="font-weight: 700"></asp:Label>
                                            <br />
                                            <asp:Label ID="AddressLabel" runat="server"
                                                Style="font-weight: 300"></asp:Label>
                                            <br />
                                            <asp:Label ID="TelephoneLabel" runat="server" Style="font-weight: 300"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: left; font-weight: 900; font-size: medium;">
                                            <p>PAYMENT RECEIPT</p>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: left; font-weight: 300;">MODE OF PAYMENT: &nbsp;
                                 &nbsp;&nbsp;&nbsp;&nbsp;
                                 <asp:Label ID="BranchLabel" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: left; font-weight: 300;">COLLECTED BY : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                  &nbsp;
                                  <asp:Label ID="StafNamelabel" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: left; font-weight: 300;">RECEIPT NO : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                 &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                 <asp:Label ID="invoiceNoLabel" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="text-align: left; font-weight: 300;">PAYMENT DATE : &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                 <asp:Label ID="transDateLabel" runat="server"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" style="font-weight: 300;">
                                            <asp:PlaceHolder ID="PlaceHolder2" runat="server"></asp:PlaceHolder>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td style="font-weight: 600;">Total(Payable):</td>
                                        <td style="text-align: center; font-weight: 600;">
                                            <asp:Label ID="Totallabel" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <%--                         <tr>
                            <td style=" font-weight: 600;">GrandTotal:</td>
                            <td  style=" text-align: center; font-weight: 600;">
                                <asp:Label ID="GrandTotalLabel" runat="server"></asp:Label>
                            </td>
                        </tr> --%>
                                    <tr>
                                        <td colspan="1">&nbsp;</td>
                                        <td
                                            style="text-align: right; font-weight: 300;">&nbsp;</td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: 300;">Amount Paid:</td>
                                        <td style="text-align: center; color: blue; font-weight: 600;">
                                            <asp:Label ID="CashPayLabel" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="font-weight: 300;">Balance:</td>
                                        <td style="text-align: center; color: red; font-weight: 600;">
                                            <asp:Label ID="BalanceLabel" runat="server"></asp:Label>
                                        </td>
                                    </tr>

                                    <%-- <tr>
                            <td colspan="2">&nbsp;</td>
                            <td
                                style=" text-align: right; font-weight: 300;">&nbsp;</td>                            
                        </tr>
                         <tr>
                            <td  colspan="3" style="  text-align: left;">
                               <asp:Label ID="MssgLabel" runat="server"></asp:Label></td>                            
                        </tr>--%>
                                </table>
                            </asp:Panel>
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
    document.getElementById("app7").classList.add("active");
</script>
