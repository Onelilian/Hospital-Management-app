<%@ Control Language="C#" AutoEventWireup="true" CodeFile="paymentview.ascx.cs" Inherits="includeadm_paymentview" %>


<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script> 
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="stylesheet" type="text/css" />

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



 <script type="text/javascript">
     function ChangeCalendarView(sender, args) {
         sender._switchMode("Days", true);
     }
</script>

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
    function PrintPayroll() {
        var panel = document.getElementById("<%=PrintReport.ClientID %>");
        var printWindow = window.open('', '', 'height=700,width=1000');
        printWindow.document.write('<html><head><title>PATIENT LABORATORY RESULT</title>');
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

    
<<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">View Payment collections</h4>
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
    <p class="hide-me" style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                    <h4 class="panel-title">SEARCH PAYMENT RECORDS BY DATES</h4>
                </div> 
                    <div class="row" >                                                 
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label>Start Date </label>&nbsp;<asp:TextBox ID="StartDateTextBox" runat="server" AutoComplete="off" class="form-control" TextMode="Date" ></asp:TextBox>
         <%--<AjaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" PopupPosition="TopRight" CssClass="Calendar"
                                    Format="yyyy-MM-dd" PopupButtonID="StartDateTextBox" TargetControlID="StartDateTextBox"></AjaxToolkit:CalendarExtender>--%>
                                    </div>
                                </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                   <label>End Date</label>
                                     <asp:TextBox ID="EndDateTextBox" runat="server" class="form-control" AutoComplete="off" TextMode="Date" ></asp:TextBox>
         <%--<AjaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server"  PopupPosition="TopRight" CssClass="Calendar"
                     Format="yyyy-MM-dd" PopupButtonID="EndDateTextBox" TargetControlID="EndDateTextBox"></AjaxToolkit:CalendarExtender>--%>
                                    </div>
                                </div>
                                    
                                    </div>

                             <div class="row">
                                                 <div class="col-sm-6">      
                            <div class="clearfix"></div>
                            <asp:Button ID="SubmitButton" runat="server" OnClick="Submit"   class="btn btn-info"     Text="Search"   />
            
                            &nbsp;&nbsp;&nbsp;&nbsp;
                                                     <asp:Button ID="Button1" runat="server" class="btn btn-info" Text="Print Report"  OnClientClick="return PrintPayroll();"  />
                                                     </div>
                                                                   
                                          </div> 
             <br />     
                                </div>
                                </div>
                                </div>
                                </div>
                              
           
         
            <div class="row">
            <div class="col-12" id="PrintReport" runat="server">
                <div class="card">
                    <div class="card-body">
                <div class="panel-heading">
                    <h4 runat="server" id="title" class="panel-title">PATIENT PAYMENT RECORDS</h4>
                </div> 
                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="bg-dark text-white">
                                        <td><b>No</b> </td>                                        
                                        <td><b>Patient Name</b> </td> 
                                         <td><b>Description</b> </td>
                                        <td><b>Total Amount</b> </td> 
                                         <td><b>Amount Paid</b> </td>    
                                        <%--<td><b>Balance</b> </td> --%> 
                                        <td><b>Mode of Payment</b> </td>  
                                         <td><b>Payment Date</b> </td> 
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("Name")%>
                                                </td>
                                                 <td>
                                                    <%#Eval("Description")%>
                                                </td> 
                                                <td>
                                      <asp:HyperLink ID="HyperLink2" Text='<%# Bind("TotalAmount")%>' ForeColor="Blue" runat="server" ItemStyle-Width="60" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"></asp:HyperLink>
                                                </td> 
                                                <td>
                                                    <asp:HyperLink ID="HyperLink3" Text='<%# Bind("AmountPaid")%>' ForeColor="Green" runat="server" ItemStyle-Width="60" DataFormatString="{0:n0}" ItemStyle-HorizontalAlign="Right"></asp:HyperLink>
                                                </td>                                               
                                        <%--        <td style="text-align:left">
                                    <asp:LinkButton ID="LinkButton2" runat="server" ForeColor="Red" Font-Bold="true" Enabled="false"
                                        CommandArgument='<%# Bind("BillPayId")%>' Text='<%# Bind("Balance")%>' CommandName="display"></asp:LinkButton>
                                </td>--%>
                                                 <td>
                                                    <%#Eval("ModeOfPayment")%>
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
                                    <tr class="altRow hide-me">
                                        <td colspan="10">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                          <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-info" NextPreviousButtonCssClass="btn btn-dark" />
                        </Fields>
                    </asp:DataPager>
                                        </td>
                                    </tr>
                                </table>
                                <asp:HiddenField ID="HiddenField1" runat="server" />
                            </div>
                        </div>
        </div>
        </div>
        </div>

<div style="text-align:center; background-color:#FFF; font-size:16px; padding:10%; margin-left:13px; margin-right:13px" runat="server" id="hideNoRecord" visible="false">
    <p>No Payment Record Found!</p>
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
    document.getElementById("app7").nextElementSibling.style.display = "block";

</script>
