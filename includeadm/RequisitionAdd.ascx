<%@ Control Language="C#" AutoEventWireup="true" CodeFile="RequisitionAdd.ascx.cs" Inherits="includeadm_RequisitionAdd" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Requisition Record</h4>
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
                            <h4 class="panel-title">Add Requisition Record</h4>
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
                                                <label>Date</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtDate" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtDate" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                                    Format="yyyy-MM-dd" PopupButtonID="txtDate" CssClass="Calendar"
                                                    TargetControlID="txtDate">
                                                </ajaxToolkit:CalendarExtender>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>From</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtFrom" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtFrom" runat="server" class="form-control" AutoCompleteType="Disabled"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>To</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtTo" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtTo" runat="server" class="form-control" AutoCompleteType="Disabled"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-sm-6">
                                            <div class="form-group">
                                                <label>Number of Items</label>
                                                <asp:DropDownList ID="ddlclothcat" class="form-control" runat="server">
                                                    <asp:ListItem Value="">Select No. of Items</asp:ListItem>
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
                                                    <asp:ListItem>11</asp:ListItem>
                                                    <asp:ListItem>12</asp:ListItem>
                                                    <asp:ListItem>13</asp:ListItem>
                                                    <asp:ListItem>14</asp:ListItem>
                                                    <asp:ListItem>15</asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <asp:Button ID="ContinueButton" runat="server" class="btn btn-info" Text="Continue" OnClick="ContinueButton_Click" />
                                    <asp:Label ID="hideId" runat="server" Visible="False"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-sm-12" id="cloth" runat="server" visible="false">
                        <div class="card panel-default">
                            <div class="card-body">
                                <div class="col-sm-12">
                                    <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100%">
                                        <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow bg-dark text-white">
                                                <td><b>S/N</b> </td>
                                                <td><b>Drug</b> </td>
                                                <td><b>Description</b> </td>
                                                <td><b>Quantity Required</b> </td>
                                                <td><b>Units(Kg)</b> </td>
                                                <td><b>Cost Price per Units</b></td>
                                            </tr>
                                            <asp:ListView ID="gvClotheReceived" runat="server" OnItemDataBound="gvClotheReceived_ItemDataBound">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                        </td>
                                                        <td>
                                                            <asp:HiddenField ID="ReqId" runat="server" Value='<%# Eval("ReqId") %>'></asp:HiddenField>
                                                            <asp:DropDownList ID="ddlDrug" OnSelectedIndexChanged="ddlDrug_SelectedIndexChanged" AutoPostBack="true" Class="form-control" runat="server">
                                                            </asp:DropDownList>
                                                            <asp:HiddenField ID="txtDrugid" runat="server" Value='<%# Eval("DrugIdd") %>' />
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtDescr" runat="server" Class="form-control" TextMode="MultiLine" Text='<%# Eval("Descrtxt") %>'>                                                                     
                                                            </asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ErrorMessage="*" ControlToValidate="txtDescr" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        </td>

                                                        <td>
                                                            <asp:TextBox ID="txtqty" runat="server" class="form-control" TextMode="Number" AutoCompleteType="Disabled" Text='<%# Eval("qtytxt") %>'>                                                                     
                                                            </asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ErrorMessage="*" ControlToValidate="txtqty" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        </td>

                                                        <td>
                                                            <asp:TextBox ID="txtUnit" runat="server" class="form-control" AutoCompleteType="Disabled" Text='<%# Eval("Unittxt") %>'>                                                                     
                                                            </asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ErrorMessage="*" ControlToValidate="txtUnit" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        </td>

                                                        <td>
                                                            <asp:TextBox ID="txtCost" runat="server" class="form-control" AutoCompleteType="Disabled" Text='<%# Eval("Costtxt") %>'>                                                                     
                                                            </asp:TextBox>
                                                            <asp:RequiredFieldValidator ID="RequiredFieldValidator8" runat="server" ErrorMessage="*" ControlToValidate="txtCost" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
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
                </div>

                <asp:Panel ID="panel1" runat="server">
                    <div class="row">
                        <div class="col-sm-12">
                            <div class="card panel-default">
                                <div class="card-body">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">Approval Panel</h4>
                                    </div>

                                    <div class="col-sm-12">
                                        <div class="panel-body">
                                            <div runat="server" id="ReqPanel">
                                                <asp:Label ID="HcaptionLabel0" runat="server" BackColor="#143C6D" Width="100%"
                                                    Style="color: #FFFFFF; font-weight: 700; font-size: large; text-align: left;"
                                                    Text="Requested By&#39;s Remarks"></asp:Label>
                                            </div>
                                            <br />
                                            <div class="row">
                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Requested By</label>
                                                        <asp:DropDownList ID="ddlreqby" runat="server" class="form-control">
                                                        </asp:DropDownList>
                                                        <div class="school_val_error" style="display: none"></div>
                                                    </div>
                                                </div>
                                                <%--  <div class="col-sm-2">
                                        <div class="form-group">
                                            <asp:Label ID="ReqLabel" class="req" runat="server" Text="Date"></asp:Label>
                                            <asp:TextBox ID="txtD" runat="server" data-required="true" class="form-control" AutoCompleteType="Disabled"/>
                                            <div class="school_val_error" style="display: none"></div>
                                              <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server"
                                            Format="yyyy-MM-dd" PopupButtonID="txtD" CssClass="Calendar"
                                            TargetControlID="txtD">
                                        </ajaxToolkit:CalendarExtender>
                                        </div>
                                      </div>--%>
                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Remark</label>
                                                        <asp:DropDownList ID="ddlreqRem" runat="server" class="form-control">
                                                            <asp:ListItem Value="Requested">Requested</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <div class="school_val_error" style="display: none"></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <br />
                                            <div id="HeadPanel" visible="false" runat="server">
                                                <asp:Label ID="HcaptionLabel" runat="server" BackColor="#143C6D" Width="100%"
                                                    Style="color: #FFFFFF; font-weight: 700; font-size: large"
                                                    Text="Approved By&#39;s Remark"></asp:Label>
                                            </div>
                                            <br />
                                            <div class="row" id="appro" runat="server" visible="false">
                                                <div class="col-sm-6">
                                                    <div class="form-group">
                                                        <label>Approved By</label>
                                                        <asp:DropDownList ID="ddlapprove" runat="server"
                                                            class="form-control">
                                                        </asp:DropDownList>
                                                        <div class="school_val_error" style="display: none"></div>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Date</label>
                                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ErrorMessage="Required" ControlToValidate="txtD" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                        <asp:TextBox ID="txtD" runat="server" data-required="true" class="form-control" AutoComplete="Off" />
                                                        <div class="school_val_error" style="display: none"></div>
                                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender2" runat="server"
                                                            Format="yyyy-MM-dd" PopupButtonID="txtD" CssClass="Calendar"
                                                            TargetControlID="txtD">
                                                        </ajaxToolkit:CalendarExtender>
                                                    </div>
                                                </div>
                                                <div class="col-sm-3">
                                                    <div class="form-group">
                                                        <label>Remark</label>
                                                        <asp:DropDownList ID="ddlRemarkApp" runat="server" class="form-control">
                                                            <asp:ListItem Value="Rejected">Rejected</asp:ListItem>
                                                            <asp:ListItem Value="Approved">Approved</asp:ListItem>
                                                        </asp:DropDownList>
                                                        <div class="school_val_error" style="display: none"></div>
                                                    </div>
                                                </div>
                                            </div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" Text="Submit" class="btn btn-info" OnClick="SubmitButton_Click" />
                                            &nbsp;<asp:Button ID="CancelButton" runat="server"
                                                OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>

                    <br />
                </asp:Panel>
            </div>
        </div>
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
    document.getElementById("app9").classList.add("active");
    document.getElementById("app9").nextElementSibling.style.display = "block";
</script>
