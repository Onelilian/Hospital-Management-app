<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MyAccount.ascx.cs" Inherits="include_MyAccount" %>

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

    .btn-info.rt {
        float: right;
    }

    .panel-title.lt {
        float: left;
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
    <div class="page-header" style="margin-bottom: 0px; margin-top: 0px;">
        <div class="breadcrumb-line" style="background-color: white; margin-left: 15px; margin-right: 15px; margin-bottom: 0px; margin-top: 0px;">
            <ul class="breadcrumb" style="background-color: white;">
                <li><a href="#">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<img src="/Image/home-icon.png" width="20" height="20" />
                    Home</a></li>
                <li><a href="#">Staff Management</a></li>
                <li class="active">
                &nbsp;My Profile
            </ul>

        </div>
    </div>
    <div class="container-fluid">
        <div class="col-12">
            <div class="card">
                <div style="text-align: center">
                    <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                </div>
                <div class="card-body">
                    <%-- <h4 class="card-title">STAFF CATEGORY RECORDS</h4>--%>
                    <div class="panel-body">
                        <div class="grid-view table-responsive" runat="server" style="height: auto; overflow: auto; width: 100%">
                            <div class="table-responsive">
                                <div class="row">
                                    <div class="col-sm-12" id="panel1" runat="server" visible="false">
                                        <div class="panel panel-default" runat="server" id="grid1" visible="true" style="width: 100%; height: auto;">


                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <asp:ListView ID="StaffGridViewProfile" OnItemCommand="StaffGridViewProfile_ItemCommand" runat="server"
                                                    OnPagePropertiesChanging="StaffGridViewProfile_PagePropertiesChanging">
                                                    <ItemTemplate>

                                                        <tbody>
                                                            <tr>

                                                                <td>
                                                                    <b>Staff Number</b>
                                                                </td>

                                                                <td>
                                                                    <asp:LinkButton ID="LinkButton1" runat="server"
                                                                        CommandArgument='<%# Bind("StaffID")%>' Text='<%# Eval("StaffNumber")%>' CommandName="Sel"></asp:LinkButton>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>First Name</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("FirstName")%>
                                                                </td>

                                                            </tr>

                                                            <tr>

                                                                <td>
                                                                    <b>Last Name</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("LastName")%>
                                                                </td>

                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Email</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("Email")%>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Address</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("Address")%>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Mobile Number</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("Mobile")%>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Gender</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("Gender")%>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Date of Birth</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("DOB")%>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Role</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("StaffRole")%>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td>
                                                                    <b>Staff Category</b>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("StaffCategory")%>
                                                                </td>


                                                            </tr>
                                                        </tbody>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        <tr>
                                                            <td>No data was returned.</td>
                                                        </tr>

                                                    </EmptyDataTemplate>
                                                </asp:ListView>

                                            </table>
                                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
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
<script>
    $(function () {
        $("#beginTextBox").datepicker({ dateFormat: "dd-mm-yyyy" });
    });
</script>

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
    document.getElementById("app1").classList.add("active");
    document.getElementById("app1").nextElementSibling.style.display = "block";

</script>
