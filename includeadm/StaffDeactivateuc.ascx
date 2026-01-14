<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StaffDeactivateuc.ascx.cs" Inherits="admin_StaffDeactivatex" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetDeactivatedStaff") %>',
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
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>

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

    #TrackOrders {
        margin-top: 20px;
    }

        #TrackOrders h2 {
            margin-bottom: 15px;
            font-size: 22px;
            font-weight: 600;
        }

    .TakeAction {
        background-color: #21A1C6;
        padding: 5px;
    }

        .TakeAction span {
            font-weight: 400;
            font-size: 18px;
            color: #fff;
            margin: 2px 8px 2px 8px;
        }

    .statusbtn {
        background-color: #eee;
        width: 80px;
        color: #21A1C6;
        font-size: 14px;
        border: 1px solid #21A1C6;
        opacity: 1;
    }

        .statusbtn:hover {
            opacity: 0.8;
        }

    .text-danger {
        font-size: 14px;
        background-color: #f00;
        padding: 5px;
    }
    /* Base for label styling */
    [type="checkbox"]:not(:checked),
    [type="checkbox"]:checked {
        position: absolute;
        left: 9px;
    }

    [type="checkbox"]:not(:checked),
    [type="checkbox"]:checked {
        position: relative;
        padding-left: 1.95em;
        cursor: pointer;
    }

        /* checkbox aspect */
        [type="checkbox"]:not(:checked):before,
        [type="checkbox"]:checked:before {
            content: '';
            position: absolute;
            left: 0;
            top: 0;
            width: 1.25em;
            height: 1.25em;
            border: 2px solid #ccc;
            background: #fff;
            border-radius: 4px;
            box-shadow: inset 0 1px 3px rgba(0,0,0,.1);
        }
        /* checked mark aspect */
        [type="checkbox"]:not(:checked):after,
        [type="checkbox"]:checked:after {
            content: '\2713\0020';
            position: absolute;
            top: .15em;
            left: .22em;
            font-size: 1.3em;
            line-height: 0.8;
            color: #09ad7e;
            transition: all .2s;
            font-family: 'Lucida Sans Unicode', 'Arial Unicode MS', Arial;
        }
        /* checked mark aspect changes */
        [type="checkbox"]:not(:checked):after {
            opacity: 0;
            transform: scale(0);
        }

        [type="checkbox"]:checked:after {
            opacity: 1;
            transform: scale(1);
        }

    .StatusDropDownList {
        margin-bottom: 30px;
        margin-top: 10px;
    }

    .note_msg {
        font-size: 18px;
        font-family: "Open Sans", sans-serif;
        margin: 10px 0px 30px 0px;
    }
</style>


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">De-Activate Staff</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Records</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">Search Staff Details</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                </p>
                <div class="grid-view table-responsive" id="item-grid1" style="width: 100%; height: auto;">
                    <div class="panel-body">
                        <div class="col-sm-12">
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Enter Staff Name</label>
                                            <asp:TextBox ID="txtSearch" runat="server" data-required="true"
                                                class="form-control" />
                                            <asp:HiddenField ID="hfStaffId" runat="server" />
                                        </div>
                                    </div>
                                </div>
                                <div class="clearfix"></div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <asp:Button ID="ProcessButton" runat="server" CausesValidation="false"
                                            class="btn btn-success" OnClick="Submit" Text="Search" Visible="True" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="col-sm-12" id="xxx" runat="server">
            <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">STAFF PROFILES</h4>
                </div>

                <div>
                    <asp:Label ID="AdminLbl" runat="server"></asp:Label>
                    <asp:Label ID="AsstTeacherLbl" runat="server"></asp:Label>
                </div>

                <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto">
                    <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                        <tr class="altRow bg-dark text-white">
                            <td><b>No</b> </td>
                            <td><b>Select</b> </td>
                            <td><b>Current Status</b> </td>
                            <td><b>Category</b> </td>
                            <td><b>Staff No.</b> </td>
                            <td><b>First Name</b> </td>
                            <td><b>Last Name</b> </td>
                            <td><b>Role</b></td>
                            <td><b>Action</b> </td>
                        </tr>
                        <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                            <ItemTemplate>
                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                    <td>
                                        <%#Container.DataItemIndex+1%>
                                    </td>
                                    <td>
                                        <input id="StatuChk" type="checkbox" runat="server">
                                        &nbsp;&nbsp;&nbsp;
                                    
                                    </td>
                                    <td>
                                        <asp:Label ID="Staffstatusid" runat="server" Text='<%#Eval("StaffStatus")%>'></asp:Label></td>
                                    <td>
                                        <%#Eval("description")%></td>
                                    <td>
                                        <%#Eval("ICNO")%></td>
                                    <td>
                                        <%#Eval("FirstName")%></td>
                                    <td>
                                        <%#Eval("LastName")%></td>
                                    <td>
                                        <%#Eval("RoleDesc")%></td>
                                    <td>
                                        <%--//==== Here we have used CommandName property to distinguish which button is 
                        clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                        <asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("StaffID") %>' CommandName="Edt" ImageUrl="/img/icons/edit.png" ToolTip="Edit staff record." />
                                        <%--<asp:ImageButton ID="imgBtnEditt" runat="server" CommandArgument='<%#Eval("passid") %>' CommandName="Edtt" ImageUrl="/images/edit.png" ToolTip="Edit parent record." />--%>
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <EmptyDataTemplate>
                                No data
                            </EmptyDataTemplate>
                        </asp:ListView>
                        <tr class="altRow">
                            <td colspan="10">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="200">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-info" NextPreviousButtonCssClass="btn btn-dark" />
                        </Fields>
                    </asp:DataPager>
                            </td>
                        </tr>
                    </table>
                </div>

                <div class="TakeAction" id="TakeAction" runat="server">
                    <span>Action: 
            <asp:RadioButtonList ID="StatusRadioButtonList" runat="server" RepeatLayout="Flow" RepeatDirection="Horizontal">
                <asp:ListItem Value="Active" style="margin-left: 5px; margin-right: 5px"> Activate User </asp:ListItem>
                <asp:ListItem Value="Non-Active" style="margin-left: 5px; margin-right: 5px"> De-Activate User </asp:ListItem>
            </asp:RadioButtonList>
                    </span>
                    <asp:RequiredFieldValidator runat="server" ControlToValidate="StatusRadioButtonList"
                        CssClass="text-danger" ErrorMessage="You must select one staff status" SetFocusOnError="true" />
                    <asp:Button ID="StatusBtn" runat="server" Text="Save" CssClass="statusbtn" OnClick="StatusBtn_Click" />
                </div>
                        </div></div></div>
            </div></div></div>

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
    document.getElementById("app4").classList.add("active");
</script>
