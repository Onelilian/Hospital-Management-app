<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientHistoryView.ascx.cs" Inherits="includeadm_PatientHistoryView" %>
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


<%--<div style="width: 45%; margin: auto; text-align: center">
                Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                <asp:HiddenField ID="hfStaffId" runat="server" />
                <br />
                <asp:Button ID="Button1" runat="server" OnClick="Submit" class="btn btn-success" Text="Search" />
            </div>--%>
<br />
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

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Treament History</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Report</li>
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
                    <div class="col-sm-12">
                        <div class="card-body">
                            <div class="row">
                                <p style="color: #FF0000; text-align: center">
                                    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
                                </p>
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
                                        <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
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
                <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto" width="100" visible="false">
                    <div class="card">
                        <div class="col-sm-12">
                            <div class="card-body">
                                <h4 class="card-title">PATIENT PAST HISTORY RECORD</h4>

                                <asp:HiddenField ID="hfContactId" runat="server" />
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow">
                                        <td><b>No</b></td>
                                        <td><b>Patient</b></td>
                                        <td><b>You take Alcohol?</b></td>
                                        <td><b>Are you Asthmatic?</b></td>
                                        <td><b>COPD</b></td>
                                        <td><b>Are you Epileptic?</b></td>
                                        <td><b>Any History of High or Low Blood pressure?</b></td>
                                        <td><b>Known Allergies?</b></td>
                                        <td><b>Had Any Operation/Surgery?</b></td>
                                        <td><b>Other Health Issues</b></td>
                                        <%-- <td><b>Past Hospital Admission(s)</b></td>--%>
                                        <td><b>Action</b></td>
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("ContactName")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Alcohol")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Asthma")%>
                                                </td>
                                                <td>
                                                    <%#Eval("COPD")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Epilepsy")%>
                                                </td>
                                                <td>
                                                    <%#Eval("HBP")%>
                                                </td>
                                                <td>
                                                    <%#Eval("KnownAlergy")%>
                                                </td>
                                                <td>
                                                    <%#Eval("OperationSurgery")%>
                                                </td>
                                                <td>
                                                    <%#Eval("Others")%>
                                                </td>
                                                <%--<td>
                                                <%#Eval("PastHospitalAdmission")%>
                                            </td>--%>
                                                <td>
                                                    <%--//==== Here we have used CommandName property to distinguish which button is 
                        clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                    <%--<asp:ImageButton ID="imgBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%#Bind("PatientPastMedicationId") %>' CommandName="Edt" ImageUrl="/image/edit.png" ToolTip="Edit record." />--%>

                                                    <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Staff Record" CausesValidation="false" CommandArgument='<%#Bind("PatientPastMedicationId") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>

                                                    <%--<asp:ImageButton ID="imgBtnDelete" runat="server" CommandArgument='<%#Eval("ContactId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." />--%>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                    <tr class="altRow">
                                        <td colspan="12">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
