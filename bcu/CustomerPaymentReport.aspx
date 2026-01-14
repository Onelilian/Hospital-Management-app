<%@ Page Title="" Language="C#" MasterPageFile="~/adm.master" AutoEventWireup="true" CodeFile="CustomerPaymentReport.aspx.cs" Inherits="Report_CustomerPaymentReport" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajax" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <script type="text/javascript" src="https://www.google.com/jsapi"></script>

    <script type="text/javascript">
        function PrintPayroll() {
            var panel = document.getElementById("<%#PanelReport.ClientID %>");
            var printWindow = window.open('', '', 'height=700,width=1000');
            printWindow.document.write('<html><head><title>Retail Business Unit Daily Sales Report for One Month</title>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 1000);
            return false;
        }
    </script>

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
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="page-wrapper">
        <div class="page-breadcrumb">
            <div class="row">
                <div class="col-7 align-self-center">
                    <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PAYMENT REPORT</h4>
                    <div class="d-flex align-items-center">
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb m-0 p-0">
                                <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                                <li class="breadcrumb-item text-muted active" aria-current="page">Administration</li>
                            </ol>
                        </nav>
                    </div>
                </div>
            </div>
        </div>
        <div class="container-fluid mt-2">
            <div class="row">
                <div class="col-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="row">
                                <div class="col-sm-12">
                                    <p style="text-align: center">
                                        <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label></p>
                                    <div style="text-align: right; height: 33px; width: 100%">
                                        <a class="arrow" href="javascript:history.back()"><< Go Back...</a>

                                        <asp:ImageButton ID="btnExportXcel" runat="server" ImageUrl="~/Image/Excel_BIFF.png"
                                            AlternateText="Biff" Height="30px" Width="40px" OnClick="btnExportXcel_Click" />
                                        <asp:ImageButton ID="PrintPayrollButton" runat="server" ImageUrl="~/Image/Print_48x48.png"
                                            AlternateText="Print" Height="30px" Width="40px" OnClick="PrintPayrollButton_Click" OnClientClick="return PrintPayroll();" />

                                    </div>

                                    <div id="PanelDate" runat="server" class="grid-view table-responsive">
                                        <table style="border-left: thin none #FFFFFF; border-right: thin none #FFFFFF; border-top: thin solid #FFFFFF; border-bottom: thin solid #FFFFFF; padding: 0px; background-color: #E8EDF1;">
                                        </table>
                                    </div>

                                    <div runat="server" id="PanelReport" class="grid-view table-responsive" style="height: auto; width: auto;">
                                        <div runat="server" id="grid2" class="panel panel-default">
                                            <div class="panel-heading">
                                                <h4 style="font-weight: bolder;" class="panel-title">PAYMENT REPORT</h4>

                                            </div>
                                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto">
                                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                    <tr class="altRow bg-dark text-white">
                                                        <td><b>No</b> </td>
                                                        <td><b>Patient Name</b> </td>
                                                        <td><b>Payment Description</b> </td>
                                                        <td><b>Total Amount</b> </td>
                                                        <td><b>Amount Paid</b> </td>
                                                        <td><b>Balance</b> </td>
                                                        <td><b>Payment Mode</b> </td>
                                                        <td><b>Collected By</b> </td>
                                                        <td><b>Payment Date</b> </td>
                                                    </tr>
                                                    <asp:ListView ID="GridViewData" runat="server">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%#Container.DataItemIndex+1%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("PatientName")%></td>
                                                                <td>
                                                                    <%#Eval("Description")%></td>
                                                                <td>
                                                                    <asp:Label runat="server" ForeColor="Red" Font-Bold="true" Text='<%#Eval("TotalAmount")%>'></asp:Label>

                                                                <td>
                                                                    <asp:Label runat="server" ForeColor="Blue" Font-Bold="true" Text='<%#Eval("AmountPaid")%>'></asp:Label>
                                                                <td>
                                                                    <asp:Label runat="server" ForeColor="Blue" Font-Bold="true" Text='<%#Eval("Balance")%>'></asp:Label>

                                                                <td><%#Eval("ModeOfPayment")%> </td>

                                                                <td>
                                                                    <%#Eval("CreatedBy")%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("CreatedDate")%>
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>
                                                    </asp:ListView>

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
    <script src="/assets/libs/jquery/dist/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {

            $('#tblEmpDetails').DataTable();
        });
    </script> 
</asp:Content>

