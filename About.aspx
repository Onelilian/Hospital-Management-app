<%@ Page Title="About" Language="C#" AutoEventWireup="true" CodeFile="About.aspx.cs" Inherits="About" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
	<title>FEMISH HOSPITAL APP</title>
	<link href="/assets/extra-libs/c3/c3.min.css" rel="stylesheet" />
	<link href="/assets/libs/chartist/dist/chartist.min.css" rel="stylesheet" />
	<link href="/assets/extra-libs/jvector/jquery-jvectormap-2.0.2.css" rel="stylesheet" />
	<link href="/dist/css/style.min.css" rel="stylesheet" />

	<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
	<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
	<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />
</head>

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

<body>
	<form id="form1" runat="server">
		<div>

			<h2><%: Title %>.</h2>
			<h3>Your application description page.</h3>
			<p>Use this area to provide additional information.</p>

			<div class="row">
				<div class="col-md-6">
					<div class="form-group">
						<label>Staff Name </label>
						<asp:TextBox ID="txtSearch" class="form-control" AutoComplete="Off" runat="server"></asp:TextBox>
						<asp:HiddenField ID="hfStaffId" runat="server" />
					</div>
				</div>
			</div>
		</div>

		<%--<script src="/assets/libs/jquery/dist/jquery.min.js"></script>--%>
		<script src="/assets/libs/popper.js/dist/umd/popper.min.js"></script>
		<script src="/assets/libs/bootstrap/dist/js/bootstrap.min.js"></script>
		<script src="/dist/js/app-style-switcher.js"></script>
		<script src="/dist/js/feather.min.js"></script>
		<script src="/assets/libs/perfect-scrollbar/dist/perfect-scrollbar.jquery.min.js"></script>
		<script src="/dist/js/sidebarmenu.js"></script>
		<script src="/dist/js/custom.min.js"></script>
		<script src="/assets/extra-libs/c3/d3.min.js"></script>
		<script src="/assets/extra-libs/c3/c3.min.js"></script>
		<script src="/assets/libs/chartist/dist/chartist.min.js"></script>
		<script src="/assets/libs/chartist-plugin-tooltips/dist/chartist-plugin-tooltip.min.js"></script>
		<script src="/assets/extra-libs/jvector/jquery-jvectormap-2.0.2.min.js"></script>
		<script src="/assets/extra-libs/jvector/jquery-jvectormap-world-mill-en.js"></script>
		<%-- <script src="/dist/js/pages/dashboards/dashboard1.min.js"></script>--%>
	</form>
</body>
</html>
