<%@ Control Language="C#" AutoEventWireup="true" CodeFile="SearchPatient.ascx.cs" Inherits="includeadm_SearchStaff" %>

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

<style type="text/css">
	#tblEmpDetails {
		width: 100%;
		border: 2px;
		border-color: black;
		padding: 4px;
		border-collapse: collapse;
	}

		#tblEmpDetails td {
			padding: 5px;
		}


	.big {
		font-size: 30px !important;
		text-align: center;
	}

	.card-title {
		margin: 0 !important
	}

	.text-lg {
		font-size: 25px !important;
	}

	.text-sm {
		font-size: 13px !important;
	}
</style>
<div class="page-wrapper">
	<div class="page-breadcrumb">
		<div class="container-fluid mt-2">
			<div class="row">

				<div class="col-lg-4 col-sm-12">
					<div class="card bg-white">
						<div class="card-body">
							<div class="text-center">
								<i class="fa fa-user text-primary big mb-2"></i>
								<h4 class="card-title">Total Patient</h4>
								<div class="d-inline-block mt-0 pt-0">
									<a href="#" title="Click to View Patient">
										<h3 class="text-primary" id="totPatient" runat="server">0</h3>
									</a>
								</div>
							</div>
						</div>
					</div>
				</div>
				<div class="col-lg-4 col-sm-12">
					<div class="card bg-white">
						<div class="card-body">
							<div class="text-center">
								<i class="fa fa-stethoscope text-primary big mb-2"></i>
								<h4 class="card-title">Daily Doc. Patient List</h4>
								<div class="d-inline-block">
									<a href="#" title="Click to View Patient today">
										<h3 class="text-primary" id="DailyDocPatient" runat="server">0</h3>
									</a>
								</div>
							</div>
						</div>
					</div>
				</div>
				<div class="col-lg-4 col-sm-12">
					<div class="card bg-white">
						<div class="card-body">
							<div class="text-center">
								<i class="fa fa-bed text-primary big mb-2"></i>
								<h4 class="card-title">Admitted Patients</h4>
								<div class="d-inline-block">
									<a href="#" title="Click to View Patient today">
										<h3 class="text-primary" id="AdmittedPatient" runat="server">0</h3>
									</a>
								</div>
							</div>
						</div>
					</div>
				</div>

				<%-- Quick Links Navigation --%>
				<div class="col-sm-12">
					<div class="card">
						<div style="background: #5f76e8; padding: 10px !important; margin: 0 !important; color: #FFFFFF !important">
							<h4 class="card-title text-white mb-2 mx-4">QUICK NAVIGATION LINKS</h4>
						</div>
						<div class="card-body">
							<div class="row mt-2 pt-2">
								<div class="col-sm-4 text-center mb-2">
									<a href="/bcu/AddPatient">
										<div class="form-group">
											<i class="fa fa-user-plus text-primary text-lg"></i>
											<h5 class="text-danger"><b>Register New Patient</b></h5>
											<label class="text-sm">Click here to create a new patient profile in the hospital database.</label>
										</div>
									</a>
								</div>

								<div class="col-sm-4 text-center mb-2">
									<a href="/bcu/PatientVisitationReasonAdd">
										<div class="form-group">
											<i class="fa fa-edit text-primary text-lg"></i>
											<h5 class="text-danger"><b>Add Patient Consultation</b></h5>
											<label class="text-sm">Click here to book a consultation session on behalf of the patient with a doctor.</label>
										</div>
									</a>
								</div>

								<div class="col-sm-4 text-center mb-2">
									<a href="/bcu/PatientVistRecordAdd">
										<div class="form-group">
											<i class="fa fa-thermometer-half text-primary text-lg"></i>
											<h5 class="text-danger"><b>Add Patient Vitals</b></h5>
											<label class="text-sm">Click here to record patient vitals, i.e temperature, bp, weight, height, etc.</label>
										</div>
									</a>
								</div>

								<div class="col-sm-4 text-center mb-2">
									<a href="/bcu/PrescriptionsPending">
										<div class="form-group">
											<i class="fa fa-pills text-primary text-lg"></i>
											<h5 class="text-danger"><b>Pending Prescriptions</b></h5>
											<label class="text-sm">Click here to view the list of pending prescriptions and generate bills.</label>
										</div>
									</a>
								</div>

								<div class="col-sm-4 text-center mb-2">
									<a href="/bcu/LabtestRequestView">
										<div class="form-group">
											<i class="fa fa-flask text-primary text-lg"></i>
											<h5 class="text-danger"><b>Laboratory Tests</b></h5>
											<label class="text-sm">Click here to view patients undergoing laboratory tests and record results.</label>
										</div>
									</a>
								</div>

								<div class="col-sm-4 text-center mb-2">
									<a href="/bcu/PaymentBill">
										<div class="form-group">
											<i class="fa fa-credit-card text-primary text-lg"></i>
											<h5 class="text-danger"><b>Payments & Receipts</b></h5>
											<label class="text-sm">Click here to collect patients payment and generate receipts.</label>
										</div>
									</a>
								</div>
							</div>
						</div>
					</div>
				</div>

				<div class="col-sm-12" id="gridpat" runat="server" visible="false">
					<div class="card">
						<div style="background: #5f76e8; padding: 10px !important; margin: 0 !important; color: #FFFFFF !important">
							<h4 class="card-title text-white mb-2 mx-4">TODAY'S PATIENT VISITATION RECORDS</h4>
						</div>
						<div style="text-align: center">
							<asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
						</div>
						<div class="card-body">
							<div class="grid-view table-responsive">
								<asp:HiddenField ID="hfSelectedRecord" runat="server" />
								<table id="tblEmpDetails" class="table table-striped" style="width: 100%">
									<tr>
										<td><b>No.</b></td>
										<td><b>Patient</b></td>
										<td><b>Reference No.</b></td>
										<td><b>Visit Time</b></td>
										<td><b>Action</b></td>
									</tr>
									<asp:ListView ID="patVisitRecord" runat="server" OnItemCommand="GridViewData_ItemCommand">
										<ItemTemplate>
											<tr>
												<td>
													<%#Container.DataItemIndex+1%>
												</td>
												<td>
													<%#Eval("PatientName")%>
												</td>
												<td>
													<%#Eval("ReferenceCardNumber")%>
												</td>
												<td>
													<%#Eval("VisitationTime")%>
												</td>
												<td style="white-space: nowrap">
													<asp:LinkButton ID="imgBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%#Bind("PatientVisitRecordId") %>' CommandName="Vitals"><i class="fa fa-thermometer-half text-warning"></i>&nbsp;<mike class="text-dark">View Vitals</mike></asp:LinkButton>
												</td>
											</tr>
										</ItemTemplate>
									</asp:ListView>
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
	document.getElementById("app0").classList.add("active");
	document.getElementById("app0").nextElementSibling.style.display = "block";
</script>
