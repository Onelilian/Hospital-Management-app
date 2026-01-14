<%@ Control Language="C#" AutoEventWireup="true" CodeFile="NurseTreatmentSheetuc.ascx.cs" Inherits="includeadm_NurseTreatmentSheetuc" %>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<style type="text/css">
	.sub-heading {
		position: relative;
		background-color: #E5F8F6;
		padding: 8px 5px;
	}

		.sub-heading h2 {
			font-size: 14px;
			font-weight: 600;
		}

	.panel-close {
		position: absolute;
		top: 5px;
		right: 20px;
	}

	.auto-style1 {
		color: #FF0000;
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
				$("[id$=hfPatientId]").val(i.item.val);
			},
			minLength: 3
		});
	});
</script>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">NURSE TREATMENT SHEET (DRUG CHART)</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Nurse Treatment</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
			<h4 class="panel-title"><b>NURSE TREATMENT SHEET (DRUG CHART)</b></h4>
		</div>
		<div class="panel-body">
			<div class="col-sm-12">
				<div class="row" runat="server" visible="false" id="hidePrevTreatmentComment">
					<div class="col-sm-12">
						<h4 class="text-danger"><b>LAST 20 DAYS NURSE TREATMENT FOR <span runat="server" id="lblPatientName"></span></b></h4>
						<div class="table-responsive">
							<table class="table table-bordered" style="width: 100%">
								<tr>
									<td>
										<b>Date</b>
									</td>
									<td>
										<b>Time</b>
									</td>
									<td style="white-space: nowrap">
										<b>Treatment Type</b>
									</td>
									<td style="white-space: nowrap">
										<b>Treatment Given</b>
									</td>
									<td style="white-space: nowrap">
										<b>Dose</b>
									</td>
									<td style="white-space: nowrap">
										<b>Route</b>
									</td>
								</tr>
								<asp:ListView ID="lvSameAdmssnPrevTreatmentComment" runat="server">
									<ItemTemplate>
										<tr>
											<td style="white-space: nowrap">
												<asp:HiddenField runat="server" ID="TreatmentSheetId" Value='<%# Eval("TreatmentSheetId")%>' />
												<b><%#Eval("TreatmentDate")%></b>
											</td>
											<td style="white-space: nowrap">
												<b><%#Eval("TreatmentTime")%></b>
											</td>
											<td style="white-space: nowrap"><b><%#Eval("TreatmentType")%></b></td>
											<td><%#Eval("TreatmentName")%></td>
											<td><%#Eval("Dosage")%></td>
											<td><%#Eval("TreatmentRoute")%></td>
										</tr>
									</ItemTemplate>
								</asp:ListView>
							</table>
						</div>
					</div>
				</div>

				<div class="row">
					<div class="col-sm-6">
						<div class="form-group">
							<label>Treatment Date</label>
							<asp:TextBox ID="txtTreatmentDate" runat="server" class="form-control" TextMode="Date" AutoComplete="off"></asp:TextBox>
						</div>
					</div>
					<div class="col-sm-6">
						<div class="form-group">
							<label>Patient Name or File Number</label>
							<asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" class="form-control"></asp:TextBox>
							<asp:HiddenField runat="server" ID="hfPatientId" />
						</div>
					</div>
					<div style="text-align: center">
						<asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>
					</div>
				</div>
			</div>

			<div class="col-sm-12" runat="server" id="hideGrid" visible="false">
				<div class="table-responsive">
					<table id="tblListOfStudents" class="table table-bordered" style="width: 100%">
						<tr>
							<td>
								<b>Time</b>
							</td>
							<td style="white-space: nowrap">
								<b>Treatment Type</b>
							</td>
							<td style="white-space: nowrap">
								<b>Treatment Given</b>
							</td>
							<td style="white-space: nowrap">
								<b>Dose</b>
							</td>
							<td style="white-space: nowrap">
								<b>Route</b>
							</td>
						</tr>

						<asp:ListView ID="grdSiblingRecords" OnItemDataBound="gvStudentSigblings_ItemDataBound" runat="server" Visible="false">
							<ItemTemplate>
								<tr>
									<td>
										<asp:HiddenField runat="server" ID="TreatmentSheetId" Value='<%# Eval("TreatmentSheetId")%>' />
										<asp:TextBox ID="TreatmentTime" TextMode="Time" runat="server" class="form-control" Text='<%# Eval("TreatmentTime")%>'>
										</asp:TextBox>
									</td>
									<td>
										<asp:DropDownList ID="ddlTreatmentType" runat="server" class="form-control">
											<asp:ListItem>Select Treatment Type</asp:ListItem>
											<asp:ListItem>Injection</asp:ListItem>
											<asp:ListItem>Syrup</asp:ListItem>
											<asp:ListItem>Tablet</asp:ListItem>
										</asp:DropDownList>
									</td>
									<td>
										<asp:TextBox runat="server" ID="TreatmentName" Text='<%# Eval("TreatmentName")%>' CssClass="form-control" AutoComplete="off"></asp:TextBox>
									</td>
									<td>
										<asp:TextBox runat="server" ID="Dosage" Text='<%# Eval("Dosage")%>' CssClass="form-control" AutoComplete="off"></asp:TextBox>
									</td>
									<td>
										<asp:TextBox runat="server" ID="TreatmentRoute" Text='<%# Eval("TreatmentRoute")%>' CssClass="form-control" AutoComplete="off"></asp:TextBox>
									</td>
								</tr>
							</ItemTemplate>
						</asp:ListView>
						<asp:ListView ID="gvStudentSigblings" runat="server" OnItemCreated="gvStudentSigblings_ItemCreated">
							<ItemTemplate>
								<tr>
									<td>
										<asp:TextBox ID="TreatmentTime" TextMode="Time" runat="server" class="form-control">
										</asp:TextBox>
									</td>
									<td>
										<asp:DropDownList ID="ddlTreatmentType" runat="server" class="form-control">
											<asp:ListItem>Select Treatment Type</asp:ListItem>
											<asp:ListItem>Infusion</asp:ListItem>
											<asp:ListItem>Injection</asp:ListItem>
											<asp:ListItem>Syrup</asp:ListItem>
											<asp:ListItem>Tablet</asp:ListItem>
										</asp:DropDownList>
									</td>
									<td>
										<asp:TextBox runat="server" ID="TreatmentName" CssClass="form-control" AutoComplete="off"></asp:TextBox>
									</td>
									<td>
										<asp:TextBox runat="server" ID="Dosage" CssClass="form-control" AutoComplete="off"></asp:TextBox>
									</td>
									<td>
										<asp:TextBox runat="server" ID="TreatmentRoute" CssClass="form-control" AutoComplete="off"></asp:TextBox>
									</td>
								</tr>
							</ItemTemplate>
						</asp:ListView>

						<tr>
							<td colspan="6" style="text-align: right">
								<button id="ButtonAdd" class="btn btn-info fa fa-plus" onserverclick="ButtonAdd_Click" causesvalidation="false" runat="server">&nbsp;Add more&nbsp;</button>
							</td>
						</tr>
					</table>
				</div>
				<div class="col-sm-6 form-group">
					<asp:Button ID="SubmitButton" runat="server" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />
				</div>
			</div>
		</div>
	</div>
</div>
</div></div></div></div>
<script type="text/javascript">

	var list = document.getElementsByTagName("li")
	for (var i = 0; i < list.length; i++) {
		if (list[i].classList.contains('active')) {
			list[i].classList.remove("active");
		}
	}
	document.getElementById("app18").classList.add("active");
</script>
