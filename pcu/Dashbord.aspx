<%@ Page Title="" Language="C#" MasterPageFile="~/Pat.master" AutoEventWireup="true" CodeFile="Dashbord.aspx.cs" Inherits="admin_MyAccount" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
 <script src="~/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="~/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"    rel="Stylesheet" type="text/css" />

    <!-- Bootstrap 3.3.4 -->
 <link href="Content/bootstrap.css" rel="stylesheet" type="text/css"/>

    <style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        margin: 5px 5px 5px 5px;
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    .altRow {
        background-color: #F0F8FF;
    }
</style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">    
    <div class="content">
    <div class="row">
         <!-- Small boxes (Stat box) -->
         <!-- Small boxes (Stat box) -->
           <div class="row">
                <div class="col-lg-4">
                      <div class="small-box bg" style="background-color:#ff3377" >
                        <div class="panel-body" style="font-size:large; text-align:center;">                                                              
                                    <h2 class="no-margin" style="font-size:30px; font-weight:bold; color:white; margin-left:0px;">
                                        <asp:Label ID="txtVisit" runat="server"></asp:Label></h2>                                                         
                     <h4> No. of Visits</h4>                                                        
             </div>
                    </div>
                </div>  
                <div class="col-lg-4">
                    <div class="small-box" style="background-color:#ffc733">
                        <div class="panel-body" style="font-size:large; text-align:center;">                            
                                    <h2 class="no-margin" style="font-size:30px; font-weight:bold; color:white; margin-left:0px;">
                               <asp:Label ID="txtLab" runat="server"></asp:Label></h2>                                                
                     <h4>No. Lab Test</h4>                               
             </div>
                    </div>
                </div>  
               <div class="col-lg-4" >
                    <div class="box-shadow bg-yellow" style="background-color:#3fff33">
                        <div class="panel-body" style="font-size:large; text-align:center;">                            
                                    <h2 class="no-margin" style="font-size:30px; font-weight:bold; color:white; margin-left:0px;">
                                <asp:Label ID="txtBill" runat="server"></asp:Label></h2>                                                      
                     <h4> Total Billing</h4>                            
             </div>
                    </div>
                </div>                                                         
          </div><!-- /.row -->             
       <%--   end of indicators--%>
    <h3 class="heading">
    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
    </h3>
        <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">All Patient Billing Report</h4>
                </div>                
               
                  <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: scroll;">                   
                    <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                        <tr class="altRow">   
                            <td><b>Patient</b> </td>                                               
                            <td><b>Description</b> </td> 
                            <td><b>Billing Type</b> </td>  
                            <td><b>Amount</b> </td>     
                            <td><b>Bill Date</b> </td>                                                                                                                                                                                                                                                      
                        </tr>
                        <asp:ListView ID="gridCart" runat="server" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                            <ItemTemplate>
                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>                                                                                                  
                                    <td>
                                        <%#Eval("Name")%></td>
                                    <td>
                                        <%#Eval("Description")%></td>
                                     <td><%#Eval("BillingType")%></td> 
                                                                       
                                    <td><%#Eval("Amount")%></td> 
                                    <td>
                                        <%#Eval("BillDate")%></td>     
                                                                                                                                                                 
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                No data
                            </EmptyDataTemplate>
                        </asp:ListView>
                        <%--<tr class="altRow">
                            <td colspan="6">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="gridCart" PageSize="20">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-success" NumericButtonCssClass="btn btn-warning" NextPreviousButtonCssClass="btn btn-warning" />
                        </Fields>
                    </asp:DataPager>
                            </td>
                        </tr>--%>
                    </table>
                </div>
                </div>
            </div>
        </div>
        </div>
<script type="text/javascript">
    $(document).ready(function () {

        $('#tblEmpDetails').DataTable();
    });
</script>
</asp:Content>

