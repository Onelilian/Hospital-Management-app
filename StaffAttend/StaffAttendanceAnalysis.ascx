<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StaffAttendanceAnalysis.ascx.cs" Inherits="include_StaffAttendanceAnalysis" %>


<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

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
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetStaff") %>',
                    data: "{ 'prefx': '" + request.term + "'}",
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
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 1
        });
    });
</script>

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 1px solid black;
        padding: 0px;
        margin: 0px;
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

    #tblEmpDetails {
        width: 100%;
    }
</style>

<div class="content">
    <div class="row">
        <div class="col-sm-12" style="width: 100%; height: auto; margin-top: 1px;">
            <div class="panel panel-default" style="width: 100%; height: auto;">
                <div class="panel-heading">
                    <h4 class="panel-title">Search Staff Attendance Analysis</h4>
                </div>
                <div class="panel-body">
                    <div class="col-sm-12">

                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Enter Name</label>
                                        <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" />
                                        </div>
                                    </div>
                                </div>
                                 <div class="row">
                                         <div class="col-sm-6">
                                    <div class="form-group">
                                        <asp:Button ID="Button1" Text="Search" runat="server" CssClass="btn btn-info" OnClick="Submit" />
                                        <asp:HiddenField ID="hfStaffId" runat="server" />
                                    </div>

                                </div>
                            </div>
                        </div>
                    </div>
                </div>


            </div>
        </div>
        <br />

        <div class="col-sm-12" style="width: 100%; height: auto;">
            <div class="panel panel-default" style="width: 100%; height: auto;">
                <div class="panel-heading">
                    <h4 class="panel-title">STAFF&#39;S ATTENDANCE FILTER</h4>
                </div>

                <div class="panel-body">
                    <div class="col-sm-12">

                        <div class="panel-body">

                            <div class="row">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Attendance Date</label>
                                        <asp:TextBox runat="server" class="form-control" data-required="true" ID="Datetxt"
                                            TextMode="date" OnTextChanged="Datetxt_TextChanged" AutoPostBack="True"></asp:TextBox>

                                    </div>

                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Attendance Day</label>
                                        <asp:TextBox runat="server" class="form-control" data-required="true" ID="Daytxt"> </asp:TextBox>

                                    </div>


                                </div>


                            </div>
                        </div>
                    </div>

                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>

                    <br />

                </div>

            </div>





        </div>

        <div class="col-sm-12" style="width: 100%; height: auto;" id="grid1" runat="server" visible="false">
            <div class="panel panel-default" style="width: 100%; height: auto;">
                <div class="panel-heading">
                    <h4 class="panel-title">Staff Attendance Analysis List</h4>
                </div>
                <div class="grid-view table-responsive" style="height: auto; overflow: scroll;">
                    <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                        <tr class="altRow">
                            <td>
                                <b>No</b>
                            </td>
                            <td>
                                <b>Staff Name</b>
                            </td>
                            <td>
                                <b>Attendance Date</b>
                            </td>
                            <td>
                                <b>Day</b>
                            </td>
                            <td>
                                <b>Time In</b>
                            </td>
                            <td>
                                <b>Time Out</b>
                            </td>
                            <td>
                                <b>Attendance Status</b>
                            </td>

                            <td>
                                <b>Comment</b>
                            </td>
                            <td>
                                <b>Action</b>
                            </td>
                        </tr>
                        <asp:ListView ID="StaffAttendanceGridView" OnItemCommand="StaffAttendanceGridView_ItemCommand" runat="server"
                            OnPagePropertiesChanging="studentGridViewProfile_PagePropertiesChanging">
                            <ItemTemplate>

                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                    <td>
                                        <%#Container.DataItemIndex+1%>
                                    </td>
                                    <td>
                                        <%#Eval("StaffName")%>
                                    </td>
                                    <td>
                                        <%#Eval("AttendanceDate")%>
                                    </td>
                                    <td>
                                        <%#Eval("AttendanceDay")%>
                                    </td>
                                    <td>
                                        <%#Eval("TimeIn")%>
                                    </td>
                                    <td>
                                        <%#Eval("TimeOut")%>
                                    </td>
                                    <td>
                                        <asp:Label ID="lblStatus" runat="server" Text='<%# (Convert.ToInt32(Eval("AttendanceStatus")) > 0) ? "Present" : "Absent"   %>'></asp:Label>
                                    </td>
                                    <td>
                                        <%#Eval("Comment")%>
                                    </td>
                                    <td>
                                        <asp:ImageButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit a record." CommandArgument='<%#Bind("StaffAttendanceId") %>' runat="server" ImageUrl="/image/edit.png" />
                                        <asp:ImageButton ToolTip="Delete a record." OnClientClick="javascript:return confirm('Are you sure to delete record?')" ID="imgBtnDelete" CommandName="Del" CommandArgument='<%#Eval("StaffAttendanceId") %>' runat="server" ImageUrl="/image/delete1.png"></asp:ImageButton>


                                    </td>
                                </tr>

                            </ItemTemplate>
                            <EmptyDataTemplate>
                                No data
                            </EmptyDataTemplate>

                        </asp:ListView>
                        <tr class="altRow">
                            <td style="text-align: center;" colspan="10">Go to page: &nbsp; &nbsp; 
                                <asp:DataPager ID="DataPager1" runat="server" PagedControlID="StaffAttendanceGridView" PageSize="20">
                                    <Fields>
                                        <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />

                                    </Fields>
                                </asp:DataPager>
                    </table>
                    <asp:HiddenField ID="HiddenField1" runat="server" />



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

<script type="text/javascript">

    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app3").classList.add("active");
</script>



