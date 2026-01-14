<%@ Control Language="C#" AutoEventWireup="true" CodeFile="labrequesttest.ascx.cs" Inherits="scu_labrequesttest" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
<link href="../Content/sumoselect.css" rel="stylesheet" />
<script src="../Scripts/jquery.sumoselect.minLab.js"></script>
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
    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-success" Text="Search" />
</div>
<br />--%>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Patient Lab Test Request</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Laboratory</li>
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
        <div class="card">
            <div class="card-body">
                <div class="panel-heading">
                    <h4 class="panel-title">Add Patient Lab Test Request</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>
                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label>Patient Name</label>
                                        <asp:DropDownList ID="ddlpatient" class="form-control" runat="server"></asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Requesting Doctor</label>
                                        <asp:DropDownList ID="ddlDoct" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <%--       <div class="row" runat="server" visible="false">
                                 <div class="col-sm-6">
                                    <div class="form-group">
                                       <label>Specimen Required</label>     
                                        <br />                                                        
                                        <asp:ListBox ID="ddlspecimen" runat="server" SelectionMode="Multiple"></asp:ListBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="ddlspecimen" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>                                                           
                                    </div>
                                </div>                                                           
                            </div>                      

                             
                            <div class="row"  runat="server" visible="false">
                                 <div class="col-sm-6">
                                    <div class="form-group">
                                       <label>Other Specimen</label> 
                                         <asp:Textbox ID="txtSpec" runat="server" class="form-control" AutoComplete="Off"></asp:Textbox> 
                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtSpec" ErrorMessage="Allowed special characters are , () & / . and -" ValidationExpression="[A-Za-z 0-9 ,()&/.-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>  
                                        </div>
                                     </div>
                                </div>--%>

                            <div class="row">
                                <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Number of Lab Test</label>
                                        <asp:DropDownList ID="ddlclothcat" runat="server" class="form-control">
                                            <asp:ListItem Value="">Select Number of Labs</asp:ListItem>
                                            <asp:ListItem>1</asp:ListItem>
                                            <asp:ListItem>2</asp:ListItem>
                                            <asp:ListItem>3</asp:ListItem>
                                            <asp:ListItem Value="4">4</asp:ListItem>
                                            <asp:ListItem>5</asp:ListItem>
                                            <asp:ListItem>6</asp:ListItem>
                                            <asp:ListItem>7</asp:ListItem>
                                            <asp:ListItem>8</asp:ListItem>
                                            <asp:ListItem>9</asp:ListItem>
                                            <asp:ListItem>10</asp:ListItem>

                                        </asp:DropDownList>
                                    </div>

                                </div>
                            </div>

                            <div class="clearfix"></div>
                            <asp:Button ID="ContinueButton" runat="server" class="btn btn-info" Text="Continue" OnClick="ContinueButton_Click" />
                            <asp:Label ID="hideId" runat="server" Visible="False"></asp:Label>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="card">
            <div class="card-body">
                <div class="col-sm-12" id="cloth" runat="server" visible="false">
                    <div class="panel panel-default">
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto;" width="100">
                                        <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow bg-dark text-white">
                                                <td><b>S/N</b> </td>
                                                <td style="color: red"><b>Lab Specimen (required)</b> </td>
                                                <td><b>Other Specimen</b> </td>
                                                <td><b>Lab Category</b> </td>

                                                <td><b>Lab Name</b> </td>
                                                <td><b>Lab Center Name</b> </td>

                                            </tr>
                                            <asp:ListView ID="gvRecord" runat="server" OnItemDataBound="gvClotheReceived_ItemDataBound">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <asp:DropDownList ID="ddlspecimen" Height="40px" Width="150px" runat="server"></asp:DropDownList>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtSpec" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                        </td>
                                                        <td>
                                                            <%-- <asp:Label ID="CustomerID"  Text='<%# Bind("CustomerID") %>' runat="server"></asp:Label>--%>
                                                            <asp:DropDownList ID="ddllabcat" Height="40px" Width="150px" AutoPostBack="true" OnSelectedIndexChanged="gvRecord_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                        </td>

                                                        <td>
                                                            <asp:DropDownList ID="ddllabname" Height="40px" Width="150px" runat="server"></asp:DropDownList>
                                                        </td>


                                                        <td>
                                                            <asp:DropDownList ID="ddllabcenter" Height="40px" Width="150px" runat="server">
                                                                <asp:ListItem Value="">Select Center</asp:ListItem>
                                                                <asp:ListItem>Bells Clinic Lab</asp:ListItem>
                                                                <asp:ListItem>Outside Center</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                    </tr>
                                                </ItemTemplate>
                                                <EmptyDataTemplate>
                                                    No data
                                                </EmptyDataTemplate>
                                            </asp:ListView>

                                        </table>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:Button ID="SubmitButton" runat="server" Text="Submit" class="btn btn-info" OnClick="SubmitButton_Click" />
                    &nbsp;&nbsp;&nbsp;<asp:Button ID="CancelButton" runat="server" Class="btn btn-dark" Text="Cancel" />
                </div>
            </div>
        </div>
    </div>
</div>

<%--<script type="text/javascript">
    $(document).ready(function () {
        $(<%=ddlspecimen.ClientID%>).SumoSelect();
    });
    </script>--%>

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
