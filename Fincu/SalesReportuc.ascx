<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SalesReportuc.ascx.cs" Inherits="Fincu_SalesReportuc" %>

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

    /*.altRow {
        background-color: #EFEFEF;
    }*/
</style>

<script type="text/javascript">
    function PrintPayroll() {
        var panel = document.getElementById("<%=hideReport.ClientID %>");
        var printWindow = window.open('', '', 'height=700,width=1000');
        printWindow.document.write('<html><head><title>DAILY INCOME REPORT</title>');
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
        <asp:Label ID="MessageLabel" runat="server"></asp:Label>
    </p>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <%--<h4 class="card-title">Add Staff Record</h4>--%>
                        <div class="form-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <div class="panel panel-default">
                                        <div class="panel-heading">
                                            <h4 class="panel-title">ACCOUNT REPORT SUMMARY</h4>
                                        </div>

                                        <div class="panel-body">
                                            <div class="col-sm-12">
                                                <div class="row">
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Filter By Date Only</label>
                                                            <asp:TextBox runat="server" ID="txtStartDate" TextMode="Date" AutoPostBack="true" OnTextChanged="txtStartDate_TextChanged" class="form-control"></asp:TextBox>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-4">
                                                        <div class="form-group">
                                                            <label>Filter By Month Only</label>
                                                            <asp:DropDownList runat="server" ID="ddlFilterMonth" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterMonth_SelectedIndexChanged" class="form-control">
                                                                <asp:ListItem>Select Month</asp:ListItem>
                                                                <asp:ListItem Value="1">January</asp:ListItem>
                                                                <asp:ListItem Value="2">February</asp:ListItem>
                                                                <asp:ListItem Value="3">March</asp:ListItem>
                                                                <asp:ListItem Value="4">April</asp:ListItem>
                                                                <asp:ListItem Value="5">May</asp:ListItem>
                                                                <asp:ListItem Value="6">June</asp:ListItem>
                                                                <asp:ListItem Value="7">July</asp:ListItem>
                                                                <asp:ListItem Value="8">August</asp:ListItem>
                                                                <asp:ListItem Value="9">September</asp:ListItem>
                                                                <asp:ListItem Value="10">October</asp:ListItem>
                                                                <asp:ListItem Value="11">November</asp:ListItem>
                                                                <asp:ListItem Value="12">December</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-3">
                                                        <div class="form-group">
                                                            <label>Filter By Year Only</label>
                                                            <asp:DropDownList runat="server" ID="ddlFilterYear" AutoPostBack="true" OnSelectedIndexChanged="ddlFilterYear_SelectedIndexChanged" class="form-control">
                                                                <asp:ListItem>Select Year</asp:ListItem>
                                                                <asp:ListItem Value="2024">2024</asp:ListItem>
                                                                <asp:ListItem Value="2025">2025</asp:ListItem>
                                                                <asp:ListItem Value="2026">2026</asp:ListItem>
                                                                <asp:ListItem Value="2027">2027</asp:ListItem>
                                                                <asp:ListItem Value="2028">2028</asp:ListItem>
                                                                <asp:ListItem Value="2029">2029</asp:ListItem>
                                                                <asp:ListItem Value="2030">2030</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </div>
                                                    </div>
                                                    <div class="col-sm-2">
                                                        <div class="form-group" style="margin-top: 25px;">
                                                            <asp:Button ID="PrintButton" runat="server" class="btn btn-info" Text="Print Report" OnClientClick="return PrintPayroll();" />
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>

                                            <div class="col-sm-12" id="hideReport" runat="server" visible="false">
                                                <div style="background-color: #000000; color: #FFFFFF; padding: 10px !important; font-size: 18px; font-weight: bold">
                                                    <asp:Label runat="server" ID="lblReportTitle"></asp:Label>
                                                </div>
                                                <div class="table-responsive">
                                                    <table class="table table-bordered" style="width: 100%">
                                                        <tr>
                                                            <td><b>S/N</b></td>
                                                            <td><b>Patient Name</b></td>
                                                            <td style="text-align: right"><b>Cash</b></td>
                                                            <td style="text-align: right"><b>POS</b></td>
                                                            <td style="text-align: right"><b>Transfer</b></td>
                                                            <td style="text-align: right"><b>Deposit</b></td>
                                                            <td style="text-align: right"><b>Cheque</b></td>
                                                            <td style="text-align: right"><b>Bank Teller</b></td>
                                                            <td style="text-align: right"><b>HMO</b></td>
                                                        </tr>
                                                        <asp:ListView ID="lvData" runat="server">
                                                            <ItemTemplate>
                                                                <tr>
                                                                    <td>
                                                                        <%#Container.DataItemIndex+1%>
                                                                    </td>
                                                                    <td>
                                                                        <asp:Label runat="server" ID="lblPatientName" Text='<%#Eval("PatientName")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:HiddenField runat="server" ID="hfBillPayId" Value='<%#Eval("BillPayId")%>' />
                                                                        <asp:HiddenField runat="server" ID="hfPayMode" Value='<%#Eval("ModeOfPayment")%>' />
                                                                        <asp:HiddenField runat="server" ID="hfAmount" Value='<%#Eval("AmountPaid")%>' />
                                                                        <asp:Label runat="server" ID="lblCashAmt" Text='<%#Eval("CashAmount")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:Label runat="server" ID="lblPOSAmt" Text='<%#Eval("POSAmount")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:Label runat="server" ID="lblTransferAmt" Text='<%#Eval("TransferAmount")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:Label runat="server" ID="lblDeposit" Text='<%#Eval("DepositAmount")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:Label runat="server" ID="lblCheque" Text='<%#Eval("ChequeAmount")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:Label runat="server" ID="lblBankTeller" Text='<%#Eval("BankTellerAmount")%>'></asp:Label>
                                                                    </td>
                                                                    <td style="text-align: right">
                                                                        <asp:Label runat="server" ID="lblHMO" Text='<%#Eval("HMOAmount")%>'></asp:Label>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                        </asp:ListView>

                                                        <tr>
                                                            <td colspan="2" style="text-align: right; color: #0d60b1; font-weight: bold">
                                                                <b style="color: #F00F00">TOTAL INCOME:&nbsp;&nbsp;</b>
                                                                <asp:Label runat="server" ID="lblOverallTot" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotCash" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotPOS" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotTransfer" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotDeposit" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotCheque" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotBankTeller" Font-Bold="true"></asp:Label>
                                                            </td>
                                                            <td style="text-align: right">
                                                                <asp:Label runat="server" ID="lblTotHMO" Font-Bold="true"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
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
    document.getElementById("app7").nextElementSibling.style.display = "block";
</script>
