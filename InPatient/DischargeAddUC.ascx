<%@ Control Language="C#" AutoEventWireup="true" CodeFile="DischargeAddUC.ascx.cs" Inherits="InPatient_DischargeAddUC" %>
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

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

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

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Staff Category</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="/Dashboard.aspx" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Staff Management</li>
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
                        <h4 class="card-title">Fill Patient Discharge Form</h4>
                        <div class="form-body">
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Patient Name</label>
                                                    <asp:TextBox ID="txtSearch" class="form-control" runat="server" AutoPostBack="true" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
                                                    <asp:HiddenField ID="hfStaffId" runat="server" />
                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Doctor Name</label>
                                                    <asp:DropDownList ID="ddlDoctorName" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row" runat="server" visible="false" id="hideDischargeSec">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Date Discharged</label>
                                                    <asp:TextBox ID="txtDateGive" runat="server" class="form-control" TextMode="Date"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Number of Days</label>
                                                    <asp:TextBox ID="txtNumberOfDays" runat="server" class="form-control" TextMode="Number"></asp:TextBox>
                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Discharge Type</label>
                                                    <asp:DropDownList ID="ddlConsentType" runat="server" class="form-control">
                                                        <asp:ListItem>Select Discharge Type</asp:ListItem>
                                                        <asp:ListItem>Referral</asp:ListItem>
                                                        <asp:ListItem>Normal</asp:ListItem>
                                                        <asp:ListItem>Dead</asp:ListItem>
                                                        <asp:ListItem>Impossible Case</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Ward Room Number</label>
                                                    <asp:DropDownList ID="ddlRoomNumber" runat="server" class="form-control"></asp:DropDownList>
                                                </div>
                                            </div>

                                            <div class="col-sm-12">
                                                <div class="form-group">
                                                    <label>Comment By the Doctor</label>
                                                    <asp:TextBox ID="txtCommentDoctor" runat="server" class="form-control" TextMode="MultiLine">
                                                    </asp:TextBox>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="clearfix"></div>
                                                <asp:Button ID="SubmitButton" runat="server" Visible="false" CausesValidation="true" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="container-fluid">
                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div style="text-align: center">
                                    <asp:Label ID="Label2" ForeColor="Red" runat="server"></asp:Label>
                                </div>
                                <div class="card-body">
                                    <h4 class="card-title">Patients Discharge Records</h4>
                                    <div class="table-responsive" runat="server" id="grid1">
                                        <table class="table table-striped table-bordered display" style="width: 100%">
                                            <thead>
                                                <tr class="altRow">
                                                    <td><b>No</b></td>
                                                    <td><b>Patient  Name</b> </td>
                                                    <td><b>Doctor  Name</b> </td>
                                                    <td><b>Date Discharged</b> </td>
                                                    <td><b>Type of Discharge</b></td>
                                                    <td><b>Room Number</b></td>
                                                    <td><b>Action</b></td>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                <asp:ListView ID="ListViewData" runat="server" OnItemCommand="ListViewData_ItemCommand" OnPagePropertiesChanging="ListViewData_PagePropertiesChanging">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                            <td>
                                                                <%#Container.DataItemIndex+1%>
                                                            </td>
                                                            <td><%#Eval("PatientId")%></td>
                                                            <td><%#Eval("DoctorID")%></td>

                                                            <td><%#Eval("DateDischarged")%></td>
                                                            <td><%#Eval("TypeOfDischarge")%></td>
                                                            <td><%#Eval("WardRoomID")%></td>
                                                            <td>
                                                                <%--//==== Here we have used CommandName property to distinguish which button is 
                                                      clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                                <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Staff Record" CommandArgument='<%#Eval("Dischargeid")%>' ForeColor="#808080" runat="server">
        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
<la>Edit Record</la>
                                                                </asp:LinkButton>&nbsp;&nbsp;&nbsp;

    <asp:LinkButton ID="imgBtnDelete" CommandName="Del" Visible="false" ToolTip="Delete Staff Record" OnClientClick="javascript:return confirm('Are you sure to delete this record?')" CommandArgument='<%#Eval("Dischargeid")%>' ForeColor="#808080" runat="server">
        <i style="color: red" class="fa fa-trash"></i>&nbsp;
<la>Delete Record</la>
    </asp:LinkButton>
                                                            </td>

                                                        </tr>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>

                                                </asp:ListView>
                                            </tbody>
                                            <tr class="altRow">
                                                <td colspan="8">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="50">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-primary" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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
