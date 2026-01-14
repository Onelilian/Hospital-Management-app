<%@ Control Language="C#" AutoEventWireup="true" CodeFile="paymentadd.ascx.cs" Inherits="includeadm_paymentadd" %>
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

    /*.altRow {
        background-color: #EFEFEF;
    }*/
</style>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Medical Bills</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">HMO</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid" runat="server" id="patientBillDiv" visible="false">
        <asp:HiddenField ID="hfUniqueIdentifier" runat="server" />
        <div class="row" runat="server" id="hideDetails" visible="false">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">HMO Patient&#39;s Visitation Records</h4>
                        </div>
                        <div id="Div1" class="grid-view table-responsive" style="height: auto;" width="100" runat="server">
                            <div style="width: 98%; font-family: Arial; font-size: small">
                                <asp:Repeater ID="Repeater1" runat="server">
                                    <ItemTemplate>
                                        <div class="btn btn-primary" style="color: white; font-weight: bolder; width: 99%; text-align: left;">
                                            <span><%#Container.ItemIndex+1%>. </span>&nbsp;<label style="color: white; font-weight: bolder;">PATIENT'S NAME: &nbsp; </label>
                                            <asp:LinkButton ID="lblPatient" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" CommandArgument='<%#Eval("PatientId")%>' Text='<%#
          DataBinder.Eval(Container.DataItem,"Name") %>'
                                                Enabled="false"></asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;| &nbsp;&nbsp;&nbsp;&nbsp;VISIT DATE: 
                                                <asp:LinkButton ID="LinkButton1" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("VisitDate") %>' Enabled="false"></asp:LinkButton>
                                            &nbsp;&nbsp;&nbsp;&nbsp;| &nbsp;&nbsp;&nbsp;&nbsp;HMO TREATMENT CODE: 
                                                <asp:LinkButton ID="LinkButton2" Font-Underline="false" runat="server" Font-Bold="true" ForeColor="White" Text='<%#Eval("HMOTreatmentCode") %>' Enabled="false"></asp:LinkButton>
                                            <asp:HiddenField ID="PatientVisitRecordIdx" runat="server" Value='<%#Eval("PatientVisitRecordId")%>' />
                                        </div>
                                        <br />
                                        <div class="col-sm-12">
                                            <div class="panel-heading">
                                                <h4 class="panel-title">PATIENT'S CURRENT TREATMENT HISTORY </h4>
                                            </div>
                                            <div class="col-sm-12" runat="server" id="ComplaintHisDiv" visible="false">
                                                <asp:DataList ID="dlComplaintPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" RepeatColumns="2" CellSpacing="3" RepeatLayout="Table">
                                                    <ItemTemplate>
                                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                            <tr>
                                                                <th colspan="3">
                                                                    <b><%# Eval("PatientVisitDesc") %></b>
                                                                </th>
                                                            </tr>
                                                            <tr>
                                                                <td>Patient Complaint(s) :
                                                                </td>
                                                                <td><%# Eval("Complaints") %>, &nbsp; <%# Eval("ComplainsDescSecond") %> </td>
                                                                <td><%# Eval("DiagnosisNote") %>  </td>
                                                            </tr>


                                                        </table>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </div>
                                            <div class="col-sm-12" runat="server" id="TreatmentHisDiv" visible="false">
                                                <asp:DataList ID="dlTreatmentPatientHistory" Width="100%" runat="server" CssClass="grid-view table-responsive" RepeatColumns="2" CellSpacing="3" RepeatLayout="Table">
                                                    <ItemTemplate>
                                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                            <tr>
                                                                <th colspan="3">
                                                                    <b><%# Eval("PatientVisitDesc") %></b>
                                                                </th>
                                                            </tr>
                                                            <tr>
                                                                <td>Treatment(s) :
                                                                </td>
                                                                <td>
                                                                    <%# Eval("TreatmentDesc")%>
                                                                </td>
                                                                <td>
                                                                    <%# Eval("TreatmentDescrSecond")%>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </ItemTemplate>
                                                </asp:DataList>
                                            </div>
                                        </div>
                                        <br />
                                        <div class="col-sm-12" runat="server" id="LabHisDiv" visible="false">
                                            <table id="tblEmpDetailsxx" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow">
                                                    <td colspan="5"><b>
                                                        <label id="titleLaboratory" runat="server">Patient's Laboratory Test Record(s)</label></b></td>
                                                </tr>
                                                <tr class="altRow">
                                                    <td><b>No.</b></td>
                                                    <td><b>Patient Visitation</b></td>
                                                    <td><b>Laboratory Specimen</b></td>
                                                    <td><b>Lab Test</b></td>
                                                    <td><b>Test Result</b></td>
                                                </tr>
                                                <asp:ListView ID="dlLabPatientHistory" runat="server">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td><%#Container.DataItemIndex+1%></td>
                                                            <td>
                                                                <%#Eval("PatientVisitDesc")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("LaboratorySpecimen")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("Labtestname")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("Testresult")%>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>
                                                </asp:ListView>
                                            </table>
                                        </div>
                                        <div class="col-sm-12" runat="server" id="PrescriptionHisDiv" visible="false">
                                            <table id="tblEmpDetailsxxc" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow">
                                                    <td colspan="4"><b>
                                                        <label id="titlePrescription" runat="server">Patient's Prescription Record(s)</label></b></td>
                                                </tr>
                                                <tr class="altRow">
                                                    <td><b>No.</b></td>
                                                    <td><b>Patient Visitation</b></td>
                                                    <td><b>Drug Name</b></td>
                                                    <td><b>Prescription</b></td>
                                                </tr>
                                                <asp:ListView ID="dlPrescriptionPatientHistory" runat="server">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td><%#Container.DataItemIndex+1%></td>
                                                            <td>
                                                                <%#Eval("PatientVisitDesc")%>
                                                            </td>

                                                            <td>
                                                                <%#Eval("DrusDescription")%>
                                                            </td>
                                                            <td>
                                                                <%#Eval("Prescription")%>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>
                                                </asp:ListView>
                                            </table>
                                        </div>

                                    </ItemTemplate>
                                </asp:Repeater>
                                <br />
                                <br />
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
                            <h4 class="panel-title">Comfirm HMO Patient&#39;s Payment</h4>
                        </div>

                        <p style="color: #FF0000; text-align: center">
                            <br />
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>

                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <label>Patient's Name</label>
                                                <asp:DropDownList ID="ddlpn" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlpn_SelectedIndexChanged" class="form-control"></asp:DropDownList>
                                                <asp:Button ID="Button1" runat="server" Visible="false" Text="Search" CausesValidation="false" OnClick="SearchButton_Click" />
                                            </div>
                                        </div>
                                        <div class="col-md-4" runat="server" visible="false" id="hideScheme">
                                            <div class="form-group">
                                                <label>Scheme/HMO Name </label>
                                                &nbsp;
                                    <asp:DropDownList ID="ddlSchemeName" runat="server" class="form-control"></asp:DropDownList>

                                            </div>
                                        </div>

                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Patient ID</label>
                                                <asp:TextBox ID="txtPatientID" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>

                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Date of Birth</label>
                                                <asp:TextBox ID="txtDOB" class="form-control" runat="server" AutoComplete="off" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Age</label>
                                                <asp:TextBox ID="txtAge" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <div class="form-group">
                                                <label>Gender</label>
                                                <asp:TextBox ID="txtGender" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-6" runat="server" visible="false" id="hideVisit">
                                            <div class="form-group">
                                                <label>Visitation Description</label>
                                                <asp:DropDownList ID="ddlsc" runat="server" OnSelectedIndexChanged="SearchButton_Click" AutoPostBack="true" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div runat="server" id="grid1" visible="false">
                                        <div class="row">
                                            <div class="col-sm-12">
                                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%;">
                                                    <tr class="altRow">
                                                        <td><b>No</b></td>
                                                        <td><b>Patient Name</b></td>
                                                        <td><b>Billing Type</b></td>
                                                        <td><b>Description</b></td>
                                                        <td><b>Amount</b></td>
                                                        <td><b>Total</b></td>
                                                        <td><b>Bill Date</b></td>
                                                        <td><b>HMO Billing Status (Click to Update)</b></td>
                                                    </tr>
                                                    <asp:ListView ID="ListViewData" runat="server">
                                                        <ItemTemplate>
                                                            <tr class="<%#Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>">
                                                                <td><%#Container.DataItemIndex+1 %></td>
                                                                <td>
                                                                    <asp:Label ID="lblName" runat="server" Text='<%#Eval("Name") %>'></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblBillingType" runat="server" Text='<%#Eval("BillingType") %>'></asp:Label>
                                                                    <asp:HiddenField ID="BillingTypeId" Value='<%#Eval("BillingTypeId") %>' runat="server" />
                                                                    <asp:HiddenField ID="BillStateDetailsId" Value='<%#Eval("PatientBillStateDetailsId") %>' runat="server" />
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblAmount" runat="server" Text='<%#Eval("Amount") %>'></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblTotal" runat="server" Text='<%#Eval("Total") %>'></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblBillDate" runat="server" Text='<%#Eval("BillDate") %>'></asp:Label></td>
                                                                <td style="white-space: nowrap">
                                                                    <asp:RadioButtonList runat="server" ToolTip="Click to Update Status" Width="100%" AutoPostBack="false" OnSelectedIndexChanged="rdbtnStat_SelectedIndexChanged" class="rdbtn" ID="rdbtnStat" RepeatDirection="Horizontal">
                                                                        <asp:ListItem Value="HMO Uncleared">&nbsp;<span style="color:red"><b>&nbsp;Unconfirmed</b></span>&nbsp;</asp:ListItem>
                                                                        <asp:ListItem Value="HMO Cleared">&nbsp;<span style="color:green"><b>&nbsp;Confirmed</b></span>&nbsp;</asp:ListItem>
                                                                    </asp:RadioButtonList>
                                                                </td>
                                                        </ItemTemplate>
                                                        <EmptyDataTemplate>
                                                            No data
                                                        </EmptyDataTemplate>

                                                    </asp:ListView>


                                                </table>
                                            </div>
                                        </div>
                                        <div class="row" runat="server" id="HideTotal" visible="false">

                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>HMO Treatment Code</label>
                                                    <asp:TextBox ID="txtTreatmentCode" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-md-6">
                                                <div class="form-group">
                                                    <label>Total Amount</label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="TotalAmttxt" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="TotalAmttxt" class="form-control" runat="server" AutoComplete="Off"></asp:TextBox>

                                                </div>
                                            </div>


                                        </div>


                                        <div class="clearfix"></div>
                                        <div runat="server" id="HideSubmit" visible="false">
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" class="btn btn-info" Text="Update HMO Status" OnClick="SubmitButton_Click1" />
                                        </div>


                                    </div>
                                    <%-- ends of grid1 --%>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div style="text-align: center; background-color: #FFF; font-size: 16px; padding: 10%; margin-left: 13px; margin-right: 13px" runat="server" id="hideNoRecord" visible="false">
        <p>No HMO Patient's Billing Record Found!</p>
    </div>
</div>

<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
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
