<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrintReceipt.ascx.cs" Inherits="Receiptsx_PrintReceipt" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

<link href="/font-awesome/css/font-awesome.min.css" rel="stylesheet" />
<style>
    @page {
        size: auto;
        margin: 0;
    }

    .auto-style5 {
        height: 22px;
        width: 503px;
    }

    .auto-style6 {
        height: 21px;
    }
</style>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Receipt Print</h4>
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
        <div class="row" style="margin-bottom: 15px;">
            <div class="col-sm-9" id="Panel1" runat="server" visible="true" style="padding: 10px; width: 100%; margin-right: 10px">
                <div class="panel panel-default" style="width: 100%;">
                    <asp:Panel runat="server" Style="margin-bottom: 0px; margin-top: 0" Width="100%" class="grid-view table-responsive">
                        <table style="width: 95%; margin: 3px 10px 10px 5px; font-family: Tahoma,'Segoe UI', Geneva, Verdana, sans-serif">
                            <tr style="margin-bottom: 5px">
                                <td style="text-align: left; padding-left: 5px">
                                    <asp:Image ID="Image7" runat="server" Width="90px" Height="80px" ImageUrl="~/images/logobw.png" />
                                </td>
                                <td style="text-align: left; width: 100%; font-size: 16px; padding-left: 2px">
                                    <asp:Label ID="SchoolName" runat="server" Style="font-weight: 900; font-family: Verdana"></asp:Label><br />
                                    <asp:Label ID="AddressLabel" runat="server" Style="font-weight: 300"></asp:Label><br />
                                    <asp:Label ID="TelephoneLabel" runat="server" Style="font-weight: 300">Tel:</asp:Label><br />
                                    <asp:Label ID="EmailLabel" runat="server" Style="font-weight: 300"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;</td>
                            </tr>
                            <tr style="font-size: 12px; margin-top: 10px">
                                <td style="border-top: dotted; text-align: left">PAYMENT RECEIPT</td>
                                <td style="text-align: left; border-top: dotted; padding-left: 5px; font-weight: 600; background-color: #000; color: #fff" class="auto-style1">PATIENT'S COPY
                                </td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Paid By : </td>
                                <td>
                                    <asp:Label ID="lblFrom" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Receipt No : </td>
                                <td>
                                    <asp:Label ID="RecpNolabel" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Payment Date : </td>
                                <td>
                                    <asp:Label ID="lblDate" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px; white-space: nowrap">
                                <td style="text-align: left; font-weight: 300" class="auto-style6">Total Fee Payable : </td>
                                <td class="auto-style6">&#x20a6;<asp:Label ID="lblTotalFee" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px; white-space: nowrap">
                                <td style="text-align: left; font-weight: 300">Amount Paid : </td>
                                <td>&#x20a6;<asp:Label ID="lblAmtPaid" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Amount in Words : </td>
                                <td>
                                    <asp:Label ID="lblAmtInWords" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px; margin-bottom: 10px">
                                <td colspan="2" style="font-weight: 300;">
                                    <asp:PlaceHolder ID="PlaceHolderPatient" runat="server"></asp:PlaceHolder>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;</td>
                            </tr>
                            <tr style="font-size: 3px">
                                <td style="text-align: left; border-bottom: dotted; font-weight: 300"></td>
                                <td style="text-align: left; border-bottom: dotted; font-weight: 300"></td>
                            </tr>
                            <tr style="font-size: 12px; text-align: center">
                                <td colspan="2" style="text-align: center; font-weight: 600;">Outstanding Bal: <span>&#x20a6;&nbsp;<asp:Label runat="server" ID="lblBal"></asp:Label></span></td>
                            </tr>
                            <tr style="font-size: 3px">
                                <td colspan="2" style="text-align: right; padding-bottom: 0; margin-bottom: 0">&nbsp;
                                </td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="font-weight: 300">Mode of Payment : 
                                <asp:Label ID="ModepayLabel" runat="server" Style="font-weight: 600;"></asp:Label>
                                </td>
                                <td style="text-align: right; font-weight: 400;">
                                    <label runat="server" style="font-size: 12px" id="loggedInPerson"></label>
                                    <br />
                                    <label style="font-size: 12px">Accountant</label></td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;</td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td colspan="2" style="text-align: center; font-size: 12px; font-weight: bold; padding-bottom: 0; margin-bottom: 0">&nbsp;<label runat="server" id="BalanceOrFullPayment"></label>
                                </td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;<label><em> ** No Refund of Money After Payment ** </em></label>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
        </div>

        <hr style="font-weight: 900; margin-top: 30px; margin-bottom: 30px" />

        <div class="row" style="margin-top: 15px">
            <div class="col-sm-9" id="Panel1Hosp" runat="server" visible="true" style="padding: 10px; width: 100%; margin-right: 10px">
                <div class="panel panel-default" style="width: 100%;">
                    <asp:Panel runat="server" Style="margin-bottom: 0px; margin-top: 0" Width="100%" class="grid-view table-responsive">
                        <table style="width: 95%; margin: 3px 10px 10px 5px; font-family: Tahoma,'Segoe UI', Geneva, Verdana, sans-serif">
                            <tr style="margin-bottom: 5px">
                                <td style="text-align: left; padding-left: 5px">
                                    <asp:Image ID="Image1" runat="server" Width="90px" Height="80px" ImageUrl="~/images/logobw.png" />
                                </td>
                                <td style="text-align: left; width: 100%; font-size: 16px; padding-left: 2px">
                                    <asp:Label ID="SchoolNameHosp" runat="server" Style="font-weight: 900; font-family: Verdana"></asp:Label><br />
                                    <asp:Label ID="AddressLabelHosp" runat="server" Style="font-weight: 300"></asp:Label><br />
                                    <asp:Label ID="TelephoneLabelHosp" runat="server" Style="font-weight: 300">Tel:</asp:Label><br />
                                    <asp:Label ID="EmailLabelHosp" runat="server" Style="font-weight: 300"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;</td>
                            </tr>
                            <tr style="font-size: 12px; margin-top: 10px">
                                <td style="border-top: dotted; text-align: left">PAYMENT RECEIPT</td>
                                <td style="text-align: left; border-top: dotted; padding-left: 5px; font-weight: 600; background-color: #000; color: #fff" class="auto-style1">PATIENT'S COPY
                                </td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Paid By : </td>
                                <td>
                                    <asp:Label ID="lblFromHosp" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Receipt No : </td>
                                <td>
                                    <asp:Label ID="RecpNolabelHosp" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Payment Date : </td>
                                <td>
                                    <asp:Label ID="lblDateHosp" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px; white-space: nowrap">
                                <td style="text-align: left; font-weight: 300" class="auto-style6">Total Fee Payable : </td>
                                <td class="auto-style6">&#x20a6;<asp:Label ID="lblTotalFeeHosp" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px; white-space: nowrap">
                                <td style="text-align: left; font-weight: 300">Amount Paid : </td>
                                <td>&#x20a6;<asp:Label ID="lblAmtPaidHosp" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="text-align: left; font-weight: 300">Amount in Words : </td>
                                <td>
                                    <asp:Label ID="lblAmtInWordsHosp" runat="server"></asp:Label></td>
                            </tr>
                            <tr style="font-size: 12px; margin-bottom: 10px">
                                <td colspan="2" style="font-weight: 300;">
                                    <asp:PlaceHolder ID="PlaceHolderHosp" runat="server"></asp:PlaceHolder>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;</td>
                            </tr>
                            <tr style="font-size: 3px">
                                <td style="text-align: left; border-bottom: dotted; font-weight: 300"></td>
                                <td style="text-align: left; border-bottom: dotted; font-weight: 300"></td>
                            </tr>
                            <tr style="font-size: 12px; text-align: center">
                                <td colspan="2" style="text-align: center; font-weight: 600;">Outstanding Bal: <span>&#x20a6;&nbsp;<asp:Label runat="server" ID="lblBalHosp"></asp:Label></span></td>
                            </tr>
                            <tr style="font-size: 3px">
                                <td colspan="2" style="text-align: right; padding-bottom: 0; margin-bottom: 0">&nbsp;
                                </td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td style="font-weight: 300">Mode of Payment : 
                                <asp:Label ID="ModepayLabelHosp" runat="server" Style="font-weight: 600;"></asp:Label>
                                </td>
                                <td style="text-align: right; font-weight: 400;">
                                    <label runat="server" style="font-size: 12px" id="loggedInPersonHosp"></label>
                                    <br />
                                    <label style="font-size: 12px">Accountant</label></td>
                                <td>&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;</td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td colspan="2" style="text-align: center; font-size: 12px; font-weight: bold; padding-bottom: 0; margin-bottom: 0">&nbsp;<label runat="server" id="BalanceOrFullPaymentHosp"></label>
                                </td>
                            </tr>
                            <tr style="font-size: 12px">
                                <td colspan="2" style="text-align: center; font-size: 12px; padding-bottom: 0; margin-bottom: 0">&nbsp;<label><em> ** No Refund of Money After Payment ** </em></label>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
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
    document.getElementById("app16").classList.add("active");
</script>
