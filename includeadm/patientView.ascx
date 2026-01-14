<%@ Control Language="C#" AutoEventWireup="true" CodeFile="patientView.ascx.cs" Inherits="includeadm_patientView" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Register New Patient</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Management</li>
                        </ol>
                    </nav>
                </div>
            </div>

            <p style="color: #FF0000; text-align: center">
                <asp:Label ID="MessageLabel" runat="server"></asp:Label>
            </p>

            <%-- <div style="width: 45%; margin: auto; text-align: center">
                Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                <asp:HiddenField ID="hfStaffId" runat="server" />
                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                    ValidationExpression="[a-zA-Z0-9 ]*$" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
                <br />
                <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-success" Text="Search" />
            </div>
            <br />--%>

            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="form-body">
                                    <div style="text-align: center">
                                        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                                    </div>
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


                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-12">
                                <div class="card">
                                    <div style="text-align: center">
                                        <asp:Label ID="Label2" ForeColor="Red" runat="server"></asp:Label>
                                    </div>
                                    <div class="card-body">
                                        <h4 class="card-title">PATIENT RECORDS</h4>
                                        <div class="table-responsive">
                                            <table class="table table-striped table-bordered display" style="width: 100%">
                                                <thead>
                                                    <tr class="altRow">
                                                        <td><b>No</b> </td>
                                                        <td><b>Photo</b> </td>
                                                        <td><b>Patient</b> </td>
                                                        <td><b>Gender</b> </td>
                                                        <td><b>Phone Number</b> </td>
                                                        <td><b>Blood Group</b> </td>
                                                        <td><b>GenoType</b> </td>
                                                        <td><b>Reference Card Number</b> </td>
                                                        <td><b>Registered Date</b> </td>
                                                        <td><b>Action</b> </td>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                                        <ItemTemplate>
                                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                                <td>
                                                                    <%#Container.DataItemIndex+1%>
                                                                </td>
                                                                <td>
                                                                    <asp:Image ID="PatientPix" ImageUrl='<%# Bind("Photo")%>' Width="30px" Height="30px" runat="server" ImageAlign="Middle" /></td>
                                                                <td>
                                                                    <%#Eval("Name")%>
                                                                </td>

                                                                <td>
                                                                    <%#Eval("Gender")%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("Phone")%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("BloodGroup")%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("GenoType")%>
                                                                </td>
                                                                <td>
                                                                    <%#Eval("ReferenceCardNumber")%>
                                                                </td>

                                                                <td>
                                                                    <%#Eval("CreatedDate")%>
                                                                </td>
                                                                <td>
                                                                    <asp:ImageButton ID="imgBtnEdit" runat="server" CommandArgument='<%#Bind("PatientId") %>' CommandName="Edt" ImageUrl="../image/edit.png" CausesValidation="false" ToolTip="Edit a record." />
                                                                    <asp:ImageButton ID="imgBtnDelete" Enabled="false" runat="server" CommandArgument='<%#Eval("PatientId") %>' CommandName="Del" ImageUrl="../image/delete1.png" CausesValidation="false" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." />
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
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-success" NumericButtonCssClass="btn btn-warning" NextPreviousButtonCssClass="btn btn-warning" />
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
    </div>
</div>

<%--<script type="text/javascript">

	var list = document.getElementsByTagName("li")
	for (var i = 0; i < list.length; i++) {
		if (list[i].classList.contains('active')) {
			list[i].classList.remove("active");
		}
	}
	document.getElementById("app3").classList.add("active");
	document.getElementById("app3").nextElementSibling.style.display = "block";

</script>--%>