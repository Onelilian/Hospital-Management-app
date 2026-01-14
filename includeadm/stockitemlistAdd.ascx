<%@ Control Language="C#" AutoEventWireup="true" CodeFile="stockitemlistAdd.ascx.cs" Inherits="scu_stockitemlistAdd" %>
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


    .Calendar .ajax__calendar_container {
        background-color: #DEF1F4;
        border: solid 1px #77D5F7;
        width: 250px;
    }

    .Calendar .ajax__calendar_body {
        width: 200px;
        height: 180px; /* modified */
        position: relative;
        background-color: #DEF1F4;
        border: solid 1px #77D5F7;
    }

    .Calendar .ajax__calendar_day {
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 11px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        border: solid 1px #E0E0E0;
        text-transform: uppercase;
        margin: 1px;
        width: 25px !important;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 25px; /* added */
    }

    .Calendar .ajax__calendar_year {
        border: solid 1px #E0E0E0;
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 10px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        vertical-align: middle;
        margin: 1px;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 40px; /* added */
    }

    .Calendar .ajax__calendar_month {
        border: solid 1px #E0E0E0;
        font-family: Tahoma, Calibri, sans-serif;
        font-size: 10px;
        text-align: center;
        font-weight: bold;
        text-shadow: 0px 0px 2px #D3D3D3;
        text-align: center !important;
        vertical-align: middle;
        margin: 1px;
        color: #004080;
        padding-top: 3px;
        background-color: white;
        height: 40px; /* added */
    }
</style>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Item</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Patient Records</li>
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
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Add New Stock Items</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                Staff Name
                                <asp:DropDownList ID="ddlDoct" runat="server" class="form-control"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                Date
                               <asp:TextBox ID="txtdate" runat="server" AutoComplete="Off" Class="form-control" TextMode="Date"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtdate" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <%--<ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                            Format="yyyy-MM-dd" PopupButtonID="txtdate" CssClass="Calendar"
                                            TargetControlID="txtdate">
                                        </ajaxToolkit:CalendarExtender>--%>
                                            </div>
                                        </div>
                                    </div>


                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Number of Items</label>
                                                <asp:DropDownList ID="ddlclothcat" runat="server" class="form-control">
                                                    <asp:ListItem Value="">Select Number of Items</asp:ListItem>
                                                    <asp:ListItem>1</asp:ListItem>
                                                    <asp:ListItem>2</asp:ListItem>
                                                    <asp:ListItem>3</asp:ListItem>
                                                    <asp:ListItem>4</asp:ListItem>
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

                <div id="cloth" runat="server" visible="false">
                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div class="card-body">
                                    <div class="panel-body">
                                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow bg-dark text-white">
                                                    <td><b>S/N</b> </td>
                                                    <td><b>Item Name</b> </td>
                                                    <td><b>Supplier</b> </td>
                                                    <td><b>Invoice No.</b> </td>
                                                    <td><b>Hospital Price</b> </td>
                                                    <td><b>Size</b> </td>
                                                    <td><b>Pack Size</b> </td>
                                                    <td><b>Qty</b> </td>
                                                    <td><b>Supplier Cost</b> </td>
                                                    <td><b>Unit of Measurement</b> </td>
                                                </tr>
                                                <asp:ListView ID="gvRecord" runat="server" OnItemDataBound="gvClotheReceived_ItemDataBound" OnSelectedIndexChanged="gvRecord_SelectedIndexChanged">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                            <td>
                                                                <%#Container.DataItemIndex+1%>
                                                            </td>
                                                            <td>
                                                                <%-- <asp:Label ID="CustomerID"  Text='<%# Bind("CustomerID") %>' runat="server"></asp:Label>--%>
                                                                <asp:DropDownList ID="ddlitem" Height="40px" Width="120px" AutoPostBack="true" OnSelectedIndexChanged="gvRecord_SelectedIndexChanged" runat="server"></asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:DropDownList ID="ddlsuplier" Height="40px" Width="120px" runat="server"></asp:DropDownList>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtinvoice" runat="server" Height="40px" Width="50px" AutoComplete="Off"></asp:TextBox>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtHospPrice" runat="server" Height="40px" Width="80px" AutoComplete="Off"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="*" ControlToValidate="txtHospPrice" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtsize" runat="server" Height="40px" Width="50px" AutoComplete="Off"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*" ControlToValidate="txtsize" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtpacksize" runat="server" Height="40px" Width="50px" AutoComplete="Off"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="*" ControlToValidate="txtpacksize" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtqty" runat="server" Height="40px" Width="50px" AutoComplete="Off"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="*" ControlToValidate="txtqty" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="txtunitcost" runat="server" Height="40px" Width="50px" AutoComplete="Off"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="*" ControlToValidate="txtunitcost" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                            </td>
                                                            <td>
                                                                <asp:TextBox ID="ddlmeasure" runat="server" class="form-comtrol" AutoComplete="Off"></asp:TextBox>
                                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*" ControlToValidate="ddlmeasure" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                                <%--<asp:DropDownList ID="ddlmeasure" Height="40px" Width="120px"  runat="server">
                                                          <asp:ListItem Value="">Select Measure</asp:ListItem>
                                            <asp:ListItem>Kg</asp:ListItem>
                                            <asp:ListItem>Unit</asp:ListItem>
                                            <asp:ListItem>Gram</asp:ListItem>
                                                    </asp:DropDownList>--%>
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

                                <div class="col-sm-6">
                                    <asp:Button ID="SubmitButton" runat="server" Text="Submit" class="btn btn-info" OnClick="SubmitButton_Click" />
                                    &nbsp;&nbsp;&nbsp;<asp:Button ID="CancelButton" runat="server" Class="btn btn-dark" Text="Cancel" />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>

    </div>
</div>
<script src="/assets/libs/jquery/dist/jquery.min.js"></script>
<script type="text/javascript">
    $(document).ready(function () {
        $('#tblEmpDetails').DataTable();
    });
</script>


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
