<%@ Page Language="C#" AutoEventWireup="true" CodeFile="PrintConsultationReceipt.aspx.cs" Inherits="WPADM_PrintReceipt" %>

<%@ Register src="~/Receiptsx/PrintConsultationReceipt.ascx" TagPrefix="uc1" TagName="PrintConsultationReceipt" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">   
	<title>Payment Receipt</title>
    <!-- Bootstrap core CSS     -->
        <!-- Bootstrap core CSS     -->
    <link href="assets/css/bootstrap.min.css" rel="stylesheet" />

    <!-- Animation library for notifications   -->
    <link href="assets/css/animate.min.css" rel="stylesheet"/>

    <!--  Light Bootstrap Table core CSS    -->
    <link href="assets/css/light-bootstrap-dashboard.css?v=1.4.0" rel="stylesheet"/>

    <!--  CSS for Demo Purpose, don't include it in your project     -->
    <link href="assets/css/demo.css" rel="stylesheet" />

    <!--     Fonts and icons     -->
    <link href="http://maxcdn.bootstrapcdn.com/font-awesome/4.2.0/css/font-awesome.min.css" rel="stylesheet"/>
    <link href='http://fonts.googleapis.com/css?family=Roboto:400,700,300' rel='stylesheet' type='text/css'/>
   
    <link href="/assets/css/pe-icon-7-stroke.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <uc1:PrintConsultationReceipt runat="server" id="PrintConsultationReceipt" />
    </div>
    </form>
</body>
</html>
