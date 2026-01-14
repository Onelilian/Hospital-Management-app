<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BookAppointViewuc.ascx.cs" Inherits="includeadm_BookAppointView" %>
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
</style>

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
                $("[id$=hfStaffId]").val(i.item.val);
            },
            minLength: 3
        });
    });
</script>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Staff Category</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="/Dashboard.aspx" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Management</li>
                        </ol>
                    </nav>
                </div>
            </div>
            <p style="color: #FF0000; text-align: center">
                <asp:Label ID="MessageLabel" runat="server"></asp:Label>
            </p>
            <%--  <div style="width: 45%; margin: auto; text-align: center">
                Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                <asp:HiddenField ID="hfStaffId" runat="server" />
                <br />
                <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
            </div>
            <br />--%>
            <div class="container-fluid">
                <div class="row">
                    <div class="col-sm-12">
                        <div class="card mt-2">
                            <div class="card-body">
                                <div class="form-body">
                                    <div style="text-align: center">
                                        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-10">
                                            <div class="form-body">
                                                <label>Patient Name</label>
                                                <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                                <asp:HiddenField ID="hfStaffId" runat="server" />
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-body">
                                                <label>&nbsp; </label>
                                                <br />
                                                <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Date of Birth</label>
                                                <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Gender</label>
                                                <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="col-sm-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="panel-heading">
                                    <h4 class="panel-title">Booked Appointment Record</h4>
                                </div>
                                <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100" visible="false">
                                    <asp:HiddenField ID="hfFluidId" runat="server" />
                                    <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                        <tr class="altRow bg-dark text-white">
                                            <td><b>No.</b></td>
                                            <td><b>Patient</b></td>
                                            <td><b>Description</b></td>
                                            <td><b>Appointment Date</b></td>
                                            <td><b>Appointment Time</b></td>
                                            <td><b>Reschedule Appointment?</b></td>
                                            <td><b>Reschedule Appointment Date</b> </td>
                                            <td><b>Staff</b> </td>
                                            <td><b>Action</b> </td>
                                        </tr>
                                        <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                            <ItemTemplate>
                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                    <td>
                                                        <%#Container.DataItemIndex+1%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("PatientName") %>
                                                    </td>
                                                    <td>
                                                        <%#Eval("Description")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("AppointmentDate")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("AppointmentTime")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("RescheduleAppointment") %>
                                                    </td>
                                                    <td>
                                                        <%#Eval("RescheduleAppointmentDate") %>
                                                    </td>
                                                    <td>
                                                        <%#Eval("staff") %>
                                                    </td>
                                                    <td>
                                                        <%--//==== Here we have used CommandName property to distinguish which button is 
                        clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                        <asp:ImageButton ID="imgBtnEdit" CausesValidation="false" runat="server" CommandArgument='<%#Bind("BookAppointmentId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." Visible="false"/>

                                                        <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Staff Record" CommandArgument='<%#Eval("BookAppointmentId")%>' ForeColor="#808080" runat="server"> <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit record</la>
                                                        </asp:LinkButton>

                                                        <asp:ImageButton ID="imgBtnDelete" CausesValidation="false" runat="server" CommandArgument='<%#Eval("BookAppointmentId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                            <EmptyDataTemplate>
                                                No data
                                            </EmptyDataTemplate>
                                        </asp:ListView>
                                        <tr class="altRow">
                                            <td colspan="10">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="20">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
            </div>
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";
</script>
