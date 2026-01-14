<%@ Control Language="C#" AutoEventWireup="true" CodeFile="OperationsViewuc.ascx.cs" Inherits="OperationsViewuc" %>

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

    .altRow {
        background-color: #EFEFEF;
    }

    #tblEmpDetailx {
        width: 100%;
        border: 1px solid black;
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
        /*background-color:#C3F9FF;*/
    }
</style>


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">View Operations Report</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Medical Services</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-sm-12" id="grid1" runat="server" visible="false">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
            <div class="panel panel-default" style="width: 100%; height: auto">
                <div class="panel-heading">
                    <h4 class="panel-title">Patient Operations Records </h4>
                </div>

                <div class="grid-view table-responsive">
                    <table id="tblEmpDetails" class="table table-striped table-bordered" >
                        <tr class="altRow bg-dark text-white">
                            <td>
                                <b>No</b>
                            </td>
                            <td>
                                <b>Patient's Name</b>
                            </td>
                            <td>
                                <b>Procedure Name</b>
                            </td>
                              <td>
                                <b>Operation Date</b>
                            </td>
                             <td>
                                <b>Action</b>
                            </td> 
                        </tr>
                        <asp:ListView ID="gvStaffEndofShiftReport" OnItemCommand="gvStaffEndofShiftReport_ItemCommand" runat="server">
                            <ItemTemplate>
                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                    <td>
                                        <%#Container.DataItemIndex+1%>
                                    </td>
                                    <td style="white-space: nowrap">
                                        <%#Eval("PatientName")%>
                                    </td>
                                    <td style="white-space: nowrap">
                                        <%#Eval("ProcedureName")%>
                                    </td>
                                     <td style="white-space: nowrap">
                                        <%#Eval("ProceedureDate")%>
                                    </td>
                                     <td>
                                        <asp:LinkButton ID="LinkButton2" runat="server" 
                                            CommandArgument='<%# Bind("PatientProcedureID")%>' CommandName="Notes"><i style="color:orange;" class="fa fa-eye"></i>&nbsp;Notes/Prescriptions</asp:LinkButton>
                                         &nbsp;&nbsp;
                                         <asp:LinkButton ID="LinkButton1" runat="server" 
                                            CommandArgument='<%# Bind("PatientProcedureID")%>' CommandName="Treatment"><i style="color:red;" class="fa fa-eye"></i>&nbsp;Input Output Treat</asp:LinkButton>
                                    </td>
                                </tr>
                            </ItemTemplate>
                        </asp:ListView>
                    </table>
                </div></div></div></div></div></div>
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

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app7b").classList.add("active");
</script>
