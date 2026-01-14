<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientVistRecordView.ascx.cs" Inherits="includeadm_PatientVistRecordView" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<p style="color: #FF0000; text-align: center">
    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
</p>

<script type="text/javascript">
    $(function () {
        $("[id$=txtSearch]").autocomplete({
            source: function (request, response) {
                $.ajax({
                    url: '<%=ResolveUrl("~/About.aspx/GetPatientVisit") %>',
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Patient Vitals</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Management</li>
                        </ol>
                    </nav>
                </div>
            </div>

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
                                                <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-body">
                                                <label>Date of Birth</label>
                                                <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-4">
                                            <div class="form-body">
                                                <label>Gender</label>
                                                <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-sm-12">
                                <div class="card">
                                    <div style="text-align: center">
                                        <asp:Label ID="Label2" ForeColor="Red" runat="server"></asp:Label>
                                    </div>
                                    <div class="card-body">
                                        <h4 class="card-title">Patient Visitation Records</h4>
                                        <div class="table-responsive" runat="server" id="grid1">
                                            <table class="table table-striped table-bordered display">
                                                <thead>
                                                    <tr class="altRow">
                                                        <td><b>No</b></td>
                                                        <td><b>Patient</b> </td>
                                                        <td><b>Patient Blood Pressure</b> </td>
                                                        <td><b>Patient Temprature</b> </td>
                                                        <%--<td><b>Patient Weight</b> </td>--%>
                                                        <%--<td><b>Patient Height</b> </td>--%>
                                                        <%--<td><b>Pulse Rate</b> </td>--%>
                                                        <%--<td><b>Respiratory Rate</b> </td>--%>
                                                        <td><b>Visit Date</b> </td>
                                                        <td><b>Visit Time</b> </td>
                                                        <%--<td><b>Description</b> </td>--%>
                                                        <td><b>Action</b></td>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand" OnPagePropertiesChanging="ListViewData_PagePropertiesChanging">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%#Container.DataItemIndex+1%>
                                                                </td>
                                                                <td><%#Eval("PatientId")%></td>
                                                                <td><%#Eval("PatientBp")%></td>
                                                                <td><%#Eval("PatientTemp")%></td>
                                                                <%--<td><%#Eval("PatientWeight")%></td>--%>
                                                                <%--<td><%#Eval("PatientHeight")%></td>--%>
                                                                <%--<td><%#Eval("PulseRate")%></td>--%>
                                                                <%--<td><%#Eval("RespiratoryRate")%></td>--%>
                                                                <td style="white-space:nowrap"><%#Eval("VisitDate")%></td>
                                                                <td><%#Eval("VisitationTime")%></td>
                                                                <%--<td><%#Eval("Description")%></td>--%>
                                                                <td style="white-space:nowrap">
                                                                    <%--//==== Here we have used CommandName property to distinguish which button is 
                                                      clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                                    <%-- <asp:ImageButton ID="imgBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%#Bind("VistRecordId") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>
                                                                    <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Bind("VistRecordId") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit</la>
                                                                    </asp:LinkButton>

                                                                    <asp:ImageButton ID="imgBtnDelete" runat="server" Enabled="false" CausesValidation="false" CommandArgument='<%#Eval("VistRecordId") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>

                                                    </asp:ListView>
                                                </tbody>
                                                <tr class="altRow">
                                                    <td colspan="13">Go to page: &nbsp; &nbsp;
                                            <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="100">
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
