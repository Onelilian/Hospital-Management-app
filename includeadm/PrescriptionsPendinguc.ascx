<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PrescriptionsPendinguc.ascx.cs" Inherits="PrescriptionsPending" %>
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
                    url: '<%=ResolveUrl("~/About.aspx/GetPatientPrescription") %>',
                    data: "{'prefix': '" + request.term + "'}",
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
    <asp:TextBox ID="txtSearch" class="form-control" runat="server"  Width="100%"></asp:TextBox>
     <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" 
        ValidationExpression="[a-zA-Z0-9 ]*$" SetFocusOnError="true" EnableClientScript="true" ErrorMessage="Only alphabets or numbers required" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>   
     <asp:HiddenField ID="hfStaffId" runat="server" />
  <br />
    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-success" Text="Search" />
</div>
<br />--%>
<div runat="server" id="HidePanel" visible="false">
    <div class="page-wrapper">
        <div class="page-breadcrumb">
            <div class="row">
                <div class="col-7 align-self-center">
                    <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">PENDING PRESCRIPTIONS</h4>
                    <div class="d-flex align-items-center">
                        <nav aria-label="breadcrumb">
                            <ol class="breadcrumb m-0 p-0">
                                <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                                <li class="breadcrumb-item text-muted active" aria-current="page">Pharmacy</li>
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
                                                <asp:Button ID="Button1" runat="server" CausesValidation="true" OnClick="Submit" class="btn btn-primary" Text="Search" />
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Patient Category</label>
                                                <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
                                            <div class="form-group">
                                                <label>Date of Birth</label>
                                                <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-3">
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
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="card panel-default">
                                <div class="card-body">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">PENDING PRESCRIPTIONS</h4>
                                    </div>
                                    <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                        <table id="tblEmpDetails" class="table table-bordered" style="width: 100%; font-size: 13px !important">
                                            <tr class="altRow bg-dark text-white">
                                                <td><b>No.</b> </td>
                                                <td><b>Patient</b></td>
                                                <td><b>Drug(s)</b></td>
                                                <td><b>Dosage</b></td>
                                                <td><b>Qty</b></td>
                                                <td><b>UnitPrice&nbsp;&nbsp&nbsp</b></td>
                                                <td><b>TotalPrice&nbsp&nbsp&nbsp</b></td>
                                                <td><b>Status</b></td>
                                                <%--<td><b>Prescribed by</b></td>--%>
                                                <td><b>Doctors Remark</b></td>
                                                <%--<td><b>Pharmacist Remark</b></td>--%>
                                                <td><b>Prescription Date</b> </td>
                                                <td><b>Action</b></td>
                                            </tr>
                                            <asp:ListView ID="LVData" runat="server" OnItemCommand="LVData_ItemCommand" OnPagePropertiesChanging="LVData_PagePropertiesChanging">
                                                <ItemTemplate>
                                                    <tr class="<%# Convert.ToBoolean(Container.DataItemIndex %2) ?"altRow" :"normalRow" %>">
                                                        <td>
                                                            <%#Container.DataItemIndex+1 %>
                                                        </td>
                                                        <td><%#Eval("Pname")%></td>
                                                        <td><%#Eval("DrugDescription")%></td>
                                                        <td><%#Eval("Drugs")%></td>
                                                        <td><%#Eval("Quantity")%></td>
                                                        <td>
                                                            <asp:Label runat="server" ForeColor="Blue" Font-Bold="true" Text='<%#Eval("Price")%>'></asp:Label></td>
                                                        <td>
                                                            <asp:Label runat="server" ForeColor="Red" Font-Bold="true" Text='<%#Eval("Total")%>'></asp:Label></td>

                                                        <td><%#Eval("PaymentStatus")%></td>
                                                        <%--<td><%#Eval("Sname")%></td>--%>
                                                        <td><%#Eval("DoctorRemark")%></td>
                                                        <%--<td><%#Eval("PharmacistRemark")%></td>--%>
                                                        <td><%#Eval("PrescriptionDate")%></td>
                                                        <td style="white-space: nowrap">
                                                            <asp:HiddenField ID="hfPrescriptionId" runat="server" Value='<%#Bind("PrescriptionId") %>' />
                                                            <asp:LinkButton ID="LinkButton1" CausesValidation="false" runat="server" CommandArgument='<%#Bind("PatientVisitRecordId") %>' Font-Bold="true" ForeColor="Red" Font-Underline="true" CommandName="Edtt" Text="Process Bill" ToolTip="Click to process patient billing" />
                                                            &nbsp; &nbsp;
                                                    <asp:LinkButton ID="imgBtnEdit" CausesValidation="false" runat="server" CommandArgument='<%#Bind("PatientVisitRecordId") %>' Font-Bold="true" ForeColor="Blue" Font-Underline="true" CommandName="Edt" Text="Dispense" ToolTip="Click to Dispense." />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>
                                            <tr class="altRow">
                                                <td colspan="13">Go to page: &nbsp; &nbsp;
                                            <asp:DataPager ID="DataPager1" runat="server" PagedControlID="LVData" PageSize="100">
                                                <Fields>
                                                    <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-info" NextPreviousButtonCssClass="btn btn-dark" />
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

<div style="text-align: center; background-color: #FFF; font-size: 16px; padding: 10%; margin-left: 13px; margin-right: 13px" runat="server" id="hideNoRecord" visible="false">
    <p>No Prescription Record Found!</p>
</div>

<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app9").classList.add("active");
    document.getElementById("app9").nextElementSibling.style.display = "block";
</script>
