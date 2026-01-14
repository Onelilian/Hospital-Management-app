<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StaffAttendancex.ascx.cs" Inherits="StaffAttendancex" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="AjaxToolkit" %>
<style type="text/css">
    #assets-data-table {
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

    /* .altRow {
        background-color: #EFEFEF;
    }*/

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

    /*.altRow {
        background-color: #EFEFEF;*/
    /*background-color:#C3F9FF;*/
    /*}*/

    #tblEmpDetailxx {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        /*margin: 5px 5px 5px 5px;*/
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
</style>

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
            <div class="container-fluid">
                <div class="row">
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="panel panel-default">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">DAILY ATTENDANCE REGISTER</h4>
                                    </div>
                                    <div class="form-body">
                                        <div class="panel-body">
                                            <div class="col-sm-12">
                                                <div class="panel-body">
                                                    <div class="row">
                                                        <div class="col-sm-6">
                                                            <div class="form-group">
                                                                <label>Attendance Date</label>
                                                                <asp:TextBox runat="server" class="form-control" data-required="true" AutoPostBack="true" ID="Datetxt"
                                                                    TextMode="date" OnTextChanged="Datetxt_TextChanged"></asp:TextBox>
                                                            </div>
                                                        </div>

                                                        <div class="col-sm-6">
                                                            <div class="form-group">
                                                                <label>Attendance Day</label>
                                                                <asp:TextBox runat="server" class="form-control" ReadOnly="true" BackColor="White" data-required="true" ID="Daytxt" AutoPostBack="true" OnTextChanged="Daytxt_TextChanged"> </asp:TextBox>
                                                            </div>
                                                        </div>

                                                    </div>
                                                </div>
                                            </div>
                                        </div>

                                        <div style="text-align: center">
                                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div style="text-align: center">
                                <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                            </div>
                            <div class="card-body">
                                <div class="col-sm-12" id="Div1" visible="false" runat="server">
                                    <h4 class="card-title">STAFF ATTENDANCE ENTRY</h4>
                                    <div class="table-responsive">
                                        <table id="assets-data-table" class="table table-striped table-bordered display" style="width: 100%">
                                            <thead>
                                                <tr class="altRow">
                                                    <td>
                                                        <b>No</b>
                                                    </td>
                                                    <td>
                                                        <b>Staff Name</b>
                                                    </td>

                                                    <td>
                                                        <b>Staff Number</b>
                                                    </td>

                                                    <td>
                                                        <b>Time Shift</b>
                                                    </td>

                                                    <td>
                                                        <b>Attendance Sign-In</b>
                                                    </td>
                                                    <td>
                                                        <b>Attendance Sign-Out</b>
                                                    </td>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:ListView ID="StaffGridView" OnItemCommand="StaffGridView_ItemCommand" runat="server">
                                                    <ItemTemplate>

                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td>
                                                                <%#Container.DataItemIndex+1%>
                                                            </td>
                                                            <td style="white-space: nowrap">
                                                                <asp:HiddenField ID="hfStaffAttendanceId" Value='<%#Eval("StaffAttendanceId") %>' runat="server" />
                                                                <asp:LinkButton ID="LinkButton1" runat="server" Enabled="false"
                                                                    CommandArgument='<%# Bind("ICNO")%>' Text='<%# Eval("StudentName")%>' CommandName="EditView"></asp:LinkButton>
                                                            </td>

                                                            <td>
                                                                <asp:TextBox ID="txtStudentNumber" ReadOnly="true" BackColor="White" runat="server" Text='<%# Eval("ICNO") %>' class="form-control"></asp:TextBox>

                                                            </td>


                                                            <td>
                                                                <asp:DropDownList ID="ddlTimeShift" runat="server" class="form-control" RepeatDirection="Horizontal" Style="color: #800000">
                                                                    <asp:ListItem>Select Shift</asp:ListItem>
                                                                    <asp:ListItem Value="1">Morning Shift</asp:ListItem>
                                                                    <asp:ListItem Value="2">Afternoon Shift</asp:ListItem>
                                                                    <asp:ListItem Value="3">Night Shift</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:HiddenField ID="HiddenField1" Value='<%#Eval("ICNO") %>' runat="server" />
                                                                <asp:RadioButtonList ID="ddlattendanceSignIn" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="ddlattendanceSignIn_SelectedIndexChanged">
                                                                    <asp:ListItem Selected="false" Value="1">&nbsp;&nbsp;&nbsp;Sign-In&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                                </asp:RadioButtonList>
                                                            </td>

                                                            <td>
                                                                <asp:RadioButtonList ID="ddlSignOut" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="ddlSignOut_SelectedIndexChanged">
                                                                    <asp:ListItem Selected="false" Value="1">&nbsp;&nbsp;&nbsp;Sign-Out&nbsp;&nbsp;&nbsp;</asp:ListItem>
                                                                </asp:RadioButtonList>

                                                            </td>

                                                        </tr>

                                                    </ItemTemplate>
                                                </asp:ListView>
                                                <asp:ListView ID="MissingAttendance" Visible="false" runat="server">
                                                    <ItemTemplate>

                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td>
                                                                <asp:Label ID="SeqNumber" runat="server" Text='<%# Eval("RowNumber")%>'></asp:Label>
                                                            </td>
                                                            <td style="white-space: nowrap">
                                                                <asp:HiddenField ID="hfStaffAttendanceId" Value='<%#Eval("StaffAttendanceId") %>' runat="server" />
                                                                <asp:LinkButton ID="LinkButton1" runat="server" Enabled="false"
                                                                    CommandArgument='<%# Bind("ICNO")%>' Text='<%# Eval("StudentName")%>' CommandName="EditView"></asp:LinkButton>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtStudentNumber" ReadOnly="true" BackColor="White" runat="server" Text='<%# Eval("ICNO") %>' class="form-control"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlTimeShift" runat="server" class="form-control" RepeatDirection="Horizontal" Style="color: #800000">
                                                                    <asp:ListItem>Select Shift</asp:ListItem>
                                                                    <asp:ListItem Value="1">Morning Shift</asp:ListItem>
                                                                    <asp:ListItem Value="2">Afternoon Shift</asp:ListItem>
                                                                    <asp:ListItem Value="3">Night Shift</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:HiddenField ID="HiddenField1" Value='<%#Eval("ICNO") %>' runat="server" />
                                                                <asp:RadioButtonList ID="ddlattendanceSignIn" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="ddlattendanceSignIn_SelectedIndexChanged">
                                                                    <asp:ListItem Selected="false" Value="1">&nbsp;&nbsp;&nbsp;Sign-In&nbsp;&nbsp;&nbsp;</asp:ListItem>

                                                                </asp:RadioButtonList>
                                                            </td>

                                                            <td>
                                                                <asp:RadioButtonList ID="ddlSignOut" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="ddlSignOut_SelectedIndexChanged">
                                                                    <asp:ListItem Selected="false" Value="1">&nbsp;&nbsp;&nbsp;Sign-Out&nbsp;&nbsp;&nbsp;</asp:ListItem>

                                                                </asp:RadioButtonList>

                                                            </td>

                                                        </tr>

                                                    </ItemTemplate>
                                                </asp:ListView>
                                            </tbody>
                                        </table>

                                    </div>
                                </div>

                                <div class="panel panel-default" runat="server" id="itemgrid2" visible="false" style="width: 100%; height: auto;">
                                    <div class="panel-body">
                                        <div class="col-sm-12">

                                            <div class="panel-body">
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
    $(document).ready(function () {

        $('#assets-data-table').DataTable();
    });
</script>

<script type="text/javascript">
    $(document).ready(function () {

        $('#assets-data-tablex').DataTable();
    });
</script>
<script type="text/javascript">
    $(document).ready(function () {

        $('#tblEmpDetailxx').DataTable();
    });
</script>

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app7").classList.add("active");
</script>
