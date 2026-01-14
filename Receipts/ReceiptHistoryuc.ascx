<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ReceiptHistoryuc.ascx.cs" Inherits="ReceiptHistoryuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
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

    #tblEmpDetailx {
        width: 100%;
        padding: 0px;
        margin: 0px;
        border-collapse: collapse;
    }

        #tblEmpDetailx td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    .altRow {
        background-color: #EFEFEF;
    }

    #tblEmpDetailxx {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        border-collapse: collapse;
    }

        #tblEmpDetailxx td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    /*.altRow {
        background-color: #EFEFEF;
    }*/

    /*To Add a Space Before RadioButton text*/
    input[type="radio"] {
        white-space: nowrap;
        color: blue;
        margin-right: 5px;
    }

        input[type="radio"]:Hover {
            white-space: nowrap;
        }

    @media print {
        .print-wrapper #admin-wrapper #sidebar {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .body {
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper #admin-wrapper #main, #admin-wrapper.collapse-sidebar #main {
            padding-left: 0;
            -webkit-print-color-adjust: exact;
        }

            .print-wrapper #admin-wrapper #main .top-bar-wrapper {
                display: none;
                -webkit-print-color-adjust: exact;
            }

        .print-wrapper .content {
            padding-top: 10px;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper #banner-wrapper {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .navigation {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .sub-main {
            display: none;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .print-me {
            display: block;
            -webkit-print-color-adjust: exact;
        }

        .print-wrapper .hide-me, .print .hide-me {
            display: none !important;
            -webkit-print-color-adjust: exact;
        }
    }
</style>

<script>
    $(function () {
        $('.print').click(function () {
            $("body").addClass("print-wrapper");
            window.print();
            $("body").removeClass("print-wrapper");
        });
    })
</script>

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
                $("[id$=hfStudentId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">View Receipt History</h4>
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
            <div class="col-sm-12 hide-me" style="width: 100%; height: auto;">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">PATIENTS&#39; PAYMENTS</h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Patient Name</label>
                                                <asp:TextBox ID="txtSearch" AutoPostBack="true" OnTextChanged="txtStudent_TextChanged" runat="server" class="form-control">
                                                </asp:TextBox>
                                                <asp:HiddenField ID="hfStudentId" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Visit Date</label>
                                                <asp:TextBox ID="txtStartDate" AutoPostBack="true" OnTextChanged="txtStartDate_TextChanged" TextMode="Date" runat="server" class="form-control">
                                                </asp:TextBox>
                                            </div>
                                        </div>
                                        <div style="text-align: right; height: 33px" runat="server" id="hideExportPrint" visible="false">
                                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label> </div>
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>&nbsp; </label>
                                                    <br />
                                                    <button class="print btn btn-info"><i class="fa fa-print"></i>&nbsp;Print Receipt History</button>
                                                </div>
                                            </div>
                                        </div>
                                   
                                </div>
                            </div>

                            <div style="text-align: center; font-size: 15px">
                                <asp:Label ID="Label1" runat="server" Style="color: #FF0000"></asp:Label>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-sm-12 print-me" style="width: 100%; height: auto;">
                <div class="card">
                    <div class="card-body">
                        <div class="panel panel-default" runat="server" id="Panel1" visible="false" style="overflow-x: auto; height: auto;">
                            <div class="panel-heading">
                                <h4 class="panel-title">PAYMENT HISTORY</h4>
                            </div>

                            <table id="tblEmpDetails" class="table table-striped table-bordered responsive" style="width: 100%; font-size: 12px !important">
                                <tr class="bg-dark text-white">
                                    <td>
                                        <b>No</b>
                                    </td>
                                    <td>
                                        <b>Print </b>
                                    </td>
                                    <td>
                                        <b>Patient Name</b>
                                    </td>
                                    <td>
                                        <b>Collected By</b>
                                    </td>
                                    <td style="text-align: right">
                                        <b>Total Fee</b>
                                    </td>
                                    <td style="text-align: right">
                                        <b>Amount Paid</b>
                                    </td>
                                    <td style="text-align: right">
                                        <b>Balance</b>
                                    </td>
                                    <td>
                                        <b>Payment Date</b>
                                    </td>
                                    <td>
                                        <b style="color: red">Payment Status</b>
                                    </td>
                                </tr>

                                <asp:ListView ID="GridView1" OnItemCommand="grdViewPayment_ItemCommand" runat="server" OnItemDataBound="ReceiptListView_ItemDataBound" OnPagePropertiesChanging="GridView1_PagePropertiesChanging">
                                    <ItemTemplate>
                                        <tr id="DataRowId" runat="server">
                                            <td>
                                                <%#Container.DataItemIndex+1%>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton2" runat="server" ForeColor="Goldenrod" Font-Bold="true"
                                                    CommandArgument='<%# Bind("BillPayId")%>' Text="Print" CommandName="Print"></asp:LinkButton>
                                                <asp:HiddenField ID="HiddenField1" Value='<%# Bind("PatientId")%>' runat="server" />
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="LinkButton1" runat="server" Enabled="false"
                                                    CommandArgument='<%# Bind("PatientId")%>' Text='<%# Eval("Name")%>' CommandName="Edit"></asp:LinkButton>
                                            </td>
                                            <td>
                                                <%#Eval("CreatedBy")%> 
                                            </td>
                                            <td style="text-align: right">
                                                <asp:HyperLink ID="HyperLink2" Font-Bold="true" Text='<%# Bind("TotalFee")%>' ForeColor="Blue" runat="server" ItemStyle-Width="60" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"></asp:HyperLink>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:HyperLink ID="HyperLink3" Font-Bold="true" Text='<%# Bind("AmountPaid")%>' ForeColor="Green" runat="server" ItemStyle-Width="60" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"></asp:HyperLink>
                                            </td>
                                            <td style="text-align: right">
                                                <asp:HyperLink ID="HyperLink1" Font-Bold="true" Text='<%# Bind("BalanceAmount")%>' ForeColor="Red" runat="server" ItemStyle-Width="60" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"></asp:HyperLink>
                                            </td>
                                            <td>
                                                <asp:Label runat="server" ID="PayDate" Text='<%#Eval("PaymentDate")%>' />
                                            </td>
                                            <td style="white-space: nowrap">
                                                <asp:Label runat="server" ID="payStatus" Text='<%#Eval("PaymentStatus")%>' />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:ListView>

                                <tr class="altRow hide-me">
                                    <td style="text-align: center" colspan="10">Go to page: &nbsp; &nbsp; 
                            <asp:DataPager ID="lvDataPager1" runat="server" PagedControlID="GridView1" PageSize="100">
                                <Fields>
                                    <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-info" />
                                </Fields>
                            </asp:DataPager>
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
<div style="text-align: center; background-color: #FFF; font-size: 16px; padding: 10%; margin-left: 13px; margin-right: 13px" runat="server" id="hideNoRecord" visible="false">
    <p>No Payment Record Found!</p>
</div>
</div>
</div>

<script type="text/javascript">
    function Confirm() {
        var confirm_value = document.createElement("INPUT");
        confirm_value.type = "hidden";
        confirm_value.name = "confirm_value";
        if (confirm("Are you sure you want to void this payment record? Click OK to Void otherwise click Cancel")) {
            confirm_value.value = "Yes";
        } else {
            confirm_value.value = "No";
        }
        document.forms[0].appendChild(confirm_value);
    }
</script>


<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app16").classList.add("active");
</script>
