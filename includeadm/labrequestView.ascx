<%@ Control Language="C#" AutoEventWireup="true" CodeFile="labrequestView.ascx.cs" Inherits="scu_labrequestView" %>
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

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">List of Lab-Test Requests</h4>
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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="MessageLabel" runat="server"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row" id="WaitingListId" runat="server" visible="false">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><b>PATIENT(S) WAITING FOR LAB TEST</b></h4>
                        </div>
                        <div class="panel-body">
                            <div class="table-responsive">
                                <div id="grid3WaitingPat" runat="server" class="grid-view table-responsive">
                                    <asp:HiddenField ID="HiddenField4" runat="server" />
                                    <table id="tblEmpDetailsx" class="table table-striped table-bordered">
                                        <tr class="altRow bg-dark text-white">
                                            <td><b>No.</b> </td>
                                            <td><b>Name</b> </td>
                                            <td><b>Room No.</b> </td>
                                            <td><b>UHID No.</b> </td>
                                            <td><b>Patient ID</b> </td>
                                            <td><b>Ward</b> </td>
                                            <td><b>Patient Category</b> </td>
                                            <td><b>Doctor's Name</b> </td>
                                            <td><b>Visit Date</b> </td>
                                            <td><b>Visit Time</b> </td>
                                            <%--<td><b>Status</b> </td>--%>
                                            <td><b>Age</b> </td>
                                            <td><b>Patient Type</b> </td>
                                            <td style="width: 200px;"><b>Action</b></td>
                                        </tr>
                                        <asp:ListView ID="GridWaitingPat" runat="server" OnItemCommand="GridWaitingPat_ItemCommand">
                                            <ItemTemplate>
                                                <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                    <td>
                                                        <%#Container.DataItemIndex+1%>
                                                    </td>
                                                    <td style="color: blue; white-space: nowrap;">
                                                        <%#Eval("Name")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("RoomNo")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("UHIDNo")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("PatientId")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("Ward")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("PatientCat")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("DoctorName")%> 
                                                    </td>
                                                    <td>
                                                        <%#Eval("WaitingDate")%>
                                                    </td>
                                                    <td runat="server" style="color: blue; white-space: nowrap;">
                                                        <%#Eval("WaitingTime")%>
                                                    </td>
                                                    <%--<td style="color: red; font-weight: bold; white-space: nowrap;">
                                                <%#Eval("Status")%>
                                            </td>--%>
                                                    <td>
                                                        <%#Eval("Age")%>
                                                    </td>
                                                    <td>
                                                        <%#Eval("PatientType")%>
                                                    </td>
                                                    <td style="width: 200px;">
                                                        <asp:LinkButton ID="LinkButton1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                            CommandArgument='<%# Bind("PatientInWaitID")%>' Text="See Patient" CommandName="Edt"></asp:LinkButton>

                                                    </td>
                                                </tr>
                                            </ItemTemplate>
                                            <EmptyDataTemplate>
                                                No data
                                            </EmptyDataTemplate>
                                        </asp:ListView>
                                    </table>
                                    <asp:HiddenField ID="HiddenField5" runat="server" />
                                    <asp:HiddenField ID="HiddenFieldWaitId" runat="server" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>



        <%--<div style="width: 45%; margin: auto; text-align: center">
            Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
            <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
            <asp:HiddenField ID="hfStaffId" runat="server" />
            <br />
            <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-success" Text="Search" />
        </div>
        <br />--%>
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="col-sm-12">
                            <div class="panel-body">
                                <div class="row">
                                    <div class="col-sm-10">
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
                                    <div class="col-sm-3">
                                        <div class="form-group">
                                            <label>Patient Category</label>
                                            <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <label>Date of Birth</label>
                                            <asp:TextBox ID="txtDOB" class="form-control" runat="server" ReadOnly="true" BackColor="White"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <label>Age</label>
                                            <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true" BackColor="White"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-sm-2">
                                        <div class="form-group">
                                            <label>Gender</label>
                                            <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true" BackColor="White"></asp:TextBox>
                                        </div>
                                    </div>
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
                    <div class="card-body">
                        <div class="panel-heading">
                            <div class="panel-heading">
                                <h4 class="panel-title">Laboratory Test Request Record</h4>
                            </div>
                            <div id="grid1" runat="server" class="grid-view table-responsive" width="100">
                                <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow bg-dark text-white">
                                        <td><b>No</b> </td>
                                        <td><b>Patient</b> </td>
                                        <td><b>Requested Doctor</b> </td>
                                        <td><b>Requested Date</b> </td>
                                        <td><b>Lab Specimen</b> </td>
                                        <td><b>Lab Test Name</b> </td>
                                        <td><b>Payment Status</b> </td>
                                        <%--<td><b>Lab Scientist Name</b> </td>
                                        <td><b>Lab Scientist Remark</b> </td>--%>
                                        <td><b>Result Date</b> </td>
                                        <td><b>Action</b></td>
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td style="font-weight: bold; white-space: nowrap;">
                                                    <%#Eval("PatName")%>
                                                </td>
                                                <td>
                                                    <%#Eval("reqDoc")%>
                                                </td>
                                                <td>
                                                    <%#Eval("RequestDate")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Doc")%>
                                                </td>
                                                <td>
                                                    <%#Eval("LaboratoryName1")%>
                                                </td>

                                                <td style="color: red; font-weight: bold; white-space: nowrap;">
                                                    <%#Eval("PaymentStatus")%>
                                                </td>

                                                <%--   <td>
                                                    <%#Eval("LabTechnicianName")%>
                                                </td>   
                                                 <td>
                                                    <%#Eval("LabTechnicianRemark")%>
                                                </td> --%>
                                                <td>
                                                    <%#Eval("ResultOutDate")%>
                                                </td>

                                                <td style="white-space: nowrap">
                                                    <%--<asp:ImageButton ID="imgBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%#Bind("newReqId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>
                                                    <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Bind("newReqId") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>
                                                    &nbsp;&nbsp;
                                                     <asp:LinkButton runat="server" ID="LinkButton2" CommandName="view" Enabled="true" CommandArgument='<%#Eval("newReqId")%>' Text="View Result"></asp:LinkButton>
                                                    &nbsp;&nbsp;

                                                    <asp:ImageButton ID="imgBtnDelete" runat="server" CausesValidation="false" Enabled="false" CommandArgument='<%#Eval("LabTestRequestId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                    <tr class="altRow">
                                        <td colspan="15">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app3").classList.add("active");
    document.getElementById("app3").nextElementSibling.style.display = "block";
</script>
