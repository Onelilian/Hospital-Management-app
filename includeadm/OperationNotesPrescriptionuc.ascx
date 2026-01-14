<%@ Control Language="C#" AutoEventWireup="true" CodeFile="OperationNotesPrescriptionuc.ascx.cs" Inherits="OperationNotesPrescriptionuc" %>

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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Operation Notes Prescription</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Medical Services</li>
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
                            <h4 class="panel-title"><b>OPERATION & POST-OPERATION TREATMENT SHEET</b></h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Patient Name or File Number</label>
                                            <asp:TextBox ID="txtSearch" runat="server" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged" class="form-control"></asp:TextBox>
                                            <asp:HiddenField runat="server" ID="hfPatientId" />
                                        </div>
                                    </div>
                                    <div class="col-sm-3 form-group">
                                        <label>Operation/Procedure</label>
                                        <asp:DropDownList ID="ddlProcedure" Class="form-control" runat="server"></asp:DropDownList>
                                    </div>

                                    <div class="col-sm-3 form-group">
                                        <label>Notes Type</label>
                                        <asp:DropDownList ID="ddlNoteType" runat="server" class="form-control" Style="color: #800000">
                                            <asp:ListItem>Select Type</asp:ListItem>
                                            <asp:ListItem Value="Operation">Operation</asp:ListItem>
                                            <asp:ListItem Value="Operation Day">Operation Day</asp:ListItem>
                                            <asp:ListItem Value="Post Operation">Post Operation</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>


                                    <div style="text-align: center">
                                        <asp:Label runat="server" ID="MessageLabel" ForeColor="Red"></asp:Label>
                                    </div>
                                </div>
                            </div>

                            <div class="col-sm-12" runat="server" id="hideGrid" visible="false">
                                <div class="table-responsive">
                                    <table id="tblListOfPatientRecords" class="table table-bordered" style="width: 100%">

                                        <tr>
                                            <td colspan="3" style="text-align: center;">
                                                <b>TREATMENT SHEET</b>
                                            </td>
                                        </tr>

                                        <tr>
                                            <td>
                                                <b>Date</b>
                                            </td>
                                            <td style="white-space: nowrap">
                                                <b>Notes and Prescriptions</b>
                                            </td>
                                            <td style="white-space: nowrap">
                                                <b>Remark</b>
                                            </td>
                                        </tr>

                                        <asp:ListView ID="grdPatientOperationRecords" OnItemDataBound="gvPatientOperation_ItemDataBound" runat="server" Visible="false">
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <asp:HiddenField runat="server" ID="OperationNotesId" Value='<%# Eval("OperationNotesId")%>' />

                                                        <asp:TextBox ID="OperationDate" TextMode="Date" runat="server" class="form-control" Text='<%# Eval("OperationDate")%>'>
                                                        </asp:TextBox>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox runat="server" ID="NotesAndPrescriptions" TextMode="MultiLine" Text='<%# Eval("NotesAndPrescriptions")%>' CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox runat="server" ID="OperationRemark" TextMode="MultiLine" Text='<%# Eval("OperationRemark")%>' CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                    </td>

                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>
                                        <asp:ListView ID="gvPatientOperation" runat="server" OnItemCreated="gvPatientOperation_ItemCreated">
                                            <ItemTemplate>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="OperationDate" TextMode="Date" runat="server" class="form-control">
                                                        </asp:TextBox>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox runat="server" ID="NotesAndPrescriptions" TextMode="MultiLine" class="form-control" AutoComplete="off"></asp:TextBox>
                                                    </td>

                                                    <td>
                                                        <asp:TextBox runat="server" ID="OperationRemark" TextMode="MultiLine" CssClass="form-control" AutoComplete="off"></asp:TextBox>
                                                    </td>

                                                </tr>
                                            </ItemTemplate>
                                        </asp:ListView>

                                        <tr>
                                            <td colspan="3" style="text-align: right">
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
    document.getElementById("app18").classList.add("active");
</script>
