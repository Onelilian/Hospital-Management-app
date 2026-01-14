<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintReceiptHistoryuc.ascx.cs" Inherits="JLS_add_Receipt2" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
<style>
    @page {
        size: auto;
        margin: 0;
    }
</style>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Receipt Print History</h4>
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
                        <div class="col-sm-6" id="Panel1" runat="server" visible="false">
                            <div class="panel panel-default">
                                <asp:Panel runat="server" Style="margin: auto; width: 30%" class="grid-view table-responsive">
                                    <table style="margin: 10px 10px 10px 10px; width: 100%">
                                        <tr>
                                            <td colspan="3" style="text-align: center">
                                                <img src="../image/Logo.png" width="30" height="30" />
                                                <asp:Label ID="CompanyNameLabel" runat="server"
                                                    Style="font-weight: 700"></asp:Label>
                                                <br />
                                                <asp:Label ID="AddressLabel" runat="server"
                                                    Style="font-weight: 300; font-size: 10px"></asp:Label>
                                                <br />
                                                <asp:Label ID="TelephoneLabel" runat="server" Style="font-weight: 300; font-size: 10px"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>

                                    <table style="margin: 10px 10px 10px 10px; width: 100%">
                                        <tr>
                                            <td style="text-align: left; font-weight: 900; font-size: larger;">
                                                <p style="font-size: 10px"><b>BILL INVOICE</b></p>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left; font-weight: 300; font-size: 9px; margin-right: 0px !important;">BILL POINT : </td>
                                            <td style="font-size: 9px; margin-left: 0px !important;">
                                                <asp:Label ID="BranchLabel" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left; font-weight: 300; font-size: 9px;">COLLECTED BY : </td>
                                            <td style="font-size: 9px">
                                                <asp:Label ID="StafNamelabel" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left; font-weight: 300; font-size: 9px;">INVOICE NO : </td>
                                            <td style="font-size: 9px">
                                                <asp:Label ID="invoiceNoLabel" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left; font-weight: 300; font-size: 9px;">TRANS. DATE : </td>
                                            <td style="font-size: 9px">
                                                <asp:Label ID="transDateLabel" runat="server"></asp:Label></td>
                                        </tr>
                                        <tr>
                                            <td style="text-align: left; font-weight: 300; font-size: 9px;">CURRENCY : </td>
                                            <td style="font-size: 9px">
                                                <asp:Label ID="currencyLabel" runat="server" Text="Naira (₦)"></asp:Label></td>
                                        </tr>
                                    </table>
                                    <table style="width: 100%; margin: 10px 10px 10px 15px;">
                                        <tr>
                                            <td colspan="2" style="font-weight: 300; padding-right: 10px">
                                                <asp:PlaceHolder ID="PlaceHolder2" runat="server"></asp:PlaceHolder>
                                            </td>
                                        </tr>

                                        <tr style="font-size: 11px;">
                                            <td style="font-weight: 600;">Total(Payable):</td>
                                            <td style="text-align: right; font-weight: 600;">
                                                <asp:Label ID="Totallabel" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="font-size: 11px;" runat="server" visible="false">
                                            <td style="font-weight: 300;">Voucher/Point
                          <%--  <asp:Label ID="Label1" runat="server"></asp:Label>--%>      
                                            </td>
                                            <td style="text-align: right; color: red; font-weight: 300;">
                                                <asp:Label ID="Discountlabel" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="font-size: 11px;">
                                            <td style="font-weight: 600;">GrandTotal:</td>
                                            <td style="text-align: right; font-weight: 600;">
                                                <asp:Label ID="GrandTotalLabel" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td colspan="1">&nbsp;</td>
                                            <td
                                                style="text-align: right; font-weight: 300;">&nbsp;</td>
                                        </tr>
                                        <tr style="font-size: 11px;">
                                            <td style="font-weight: 300;">Cash Payment:</td>
                                            <td style="text-align: right; color: blue; font-weight: 600;">
                                                <asp:Label ID="CashPayLabel" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr style="font-size: 11px;">
                                            <td style="font-weight: 300;">Balance:</td>
                                            <td style="text-align: right; color: red; font-weight: 600;">
                                                <asp:Label ID="BalanceLabel" runat="server"></asp:Label>
                                            </td>
                                        </tr>


                                    </table>
                                    <h3 style="text-align: center; font-size: 8px">* All payments made are non-refundable.</h3>
                                    <h3 style="text-align: center; font-size: 10px">Thank you for being there for us always.</h3>
                                </asp:Panel>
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
    document.getElementById("app7").classList.add("active");
</script>
