<%@ Control Language="C#" AutoEventWireup="true" CodeFile="Labtestupdate.ascx.cs" Inherits="scu_Labtestupdatexx" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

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

<p style="color: #FF0000; text-align: center">
    <asp:Label ID="Label1" runat="server"></asp:Label>
</p>

<div style="width: 45%; margin: auto; text-align: center" id="editpre" runat="server">
    Search by Patient's Number or Name
    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server"
        ValidationExpression="[a-zA-Z0-9 ]*$" ErrorMessage="Only alphabets or numbers are allowed" ForeColor="Red" ControlToValidate="txtSearch"></asp:RegularExpressionValidator>
    <asp:HiddenField ID="hfStaffId" runat="server" />
    <br />
    <asp:Button ID="Button1" runat="server" CausesValidation="false" OnClick="Submit" class="btn btn-success" Text="Search" />
</div>
<br />

<div class="content" id="presV" runat="server">
    <div class="row">
        <div class="col-sm-12" id="editpre2" runat="server">
            <div class="panel-body">
                <div class="col-sm-12">
                    <div class="panel-body">
                        <div class="row">
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label>Name of Patient</label>
                                    <asp:TextBox ID="txtname" class="form-control" runat="server" ReadOnly="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label>Date of Birth</label>
                                    <asp:TextBox ID="txtAge" class="form-control" runat="server" AutoComplete="off" ReadOnly="true"></asp:TextBox>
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

        <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">ADD/UPDATE LABORATORY TEST RECORD</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>

                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Name</label>
                                        <asp:DropDownList ID="ddlPatientId" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Category</label>
                                        <asp:DropDownList ID="ddlPatientCat" class="form-control" runat="server" Enabled="false"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient Type</label>
                                        <asp:DropDownList ID="ddlPatientType" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Lab Specimen</label>
                                        <asp:DropDownList ID="ddlspecimen" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>


                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Lab Category</label>
                                        <asp:DropDownList ID="ddllabcat" runat="server" class="form-control" OnSelectedIndexChanged="ddllabcat_SelectedIndexChanged"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Lab/Test Name</label>
                                        <asp:DropDownList ID="ddllabname" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Laboratory Test Fee</label>
                                        <asp:TextBox ID="txtInvFee" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-4" runat="server" id="payid" visible="false">
                                    <div class="form-group">
                                        <label>Payment Status</label>
                                        <asp:Label ID="lblPaystatus" runat="server" ForeColor="#ff0000" Font-Bold="true" class="form-control" AutoComplete="Off"></asp:Label>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Lab Scientist Name</label>
                                        <asp:DropDownList ID="ddlLabTechName" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>

                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Patient File Number</label>
                                        <asp:TextBox ID="txtPatFileNo" runat="server" class="form-control" AutoComplete="Off" ReadOnly="true" BackColor="White"></asp:TextBox>
                                    </div>
                                </div>
                            </div>

                            <div class="row">
                                <div class="col-sm-12" runat="server" visible="false">
                                    <div class="form-group">
                                        <label>Lab Test Result</label>
                                        <asp:TextBox ID="txtTestResult" runat="server" class="form-control" TextMode="MultiLine" AutoComplete="Off" placeholder="Optional"></asp:TextBox>

                                    </div>
                                </div>

                                <div class="col-sm-12" runat="server" visible="true">
                                    <div class="form-group">
                                        <label>Lab Scientist Remark</label>
                                        <asp:TextBox ID="txtLabTechRemark" runat="server" class="form-control" TextMode="MultiLine" Height="150px" AutoComplete="Off"></asp:TextBox>
                                    </div>
                                </div>

                                <div class="col-sm-6" runat="server" visible="false">
                                    <div class="form-group">
                                        <label>Result Document Upload? Image/pdf files only </label>
                                        <asp:FileUpload ID="Image5" runat="server" class="form-control" />
                                    </div>
                                </div>
                                <div class="col-sm-4">
                                    <div class="form-group">
                                        <label>Result Out Date </label>
                                        <asp:TextBox ID="txtresultoutdate" runat="server" AutoComplete="Off" class="form-control"></asp:TextBox>
                                        <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server"
                                            Format="yyyy-MM-dd" PopupButtonID="txtresultoutdate" CssClass="Calendar"
                                            TargetControlID="txtresultoutdate">
                                        </ajaxToolkit:CalendarExtender>

                                    </div>
                                </div>

                            </div>
                        </div>


                        <div class="col-sm-12" id="cloth" runat="server" visible="false">
                            <div class="panel panel-default">
                                <div class="panel-body">
                                    <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow-x: scroll; width: 100%;">
                                        <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                        <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                            <tr class="altRow">
                                            <tr class="altRow">
                                                <td><b>No.</b> </td>
                                                <td><b>Lab Sub Detail</b> </td>
                                                <td><b>Lab Center Name</b> </td>
                                                <td><b>Reference Values</b> </td>
                                                <td><b style="color: red;">Test Result Value</b> </td>
                                                <td><b>Description </b></td>

                                            </tr>
                                            <asp:ListView ID="gvPrescription" runat="server" OnItemDataBound="gvPrescription_ItemDataBound">
                                                <ItemTemplate>
                                                    <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                        <td>
                                                            <%#Container.DataItemIndex+1%>
                                                            <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("LabTestRequestDetailId") %>'></asp:HiddenField>
                                                        </td>
                                                        <td>
                                                            <%#Eval("LaboratoryNameSubDetail1")%>
                                                        </td>


                                                        <td>
                                                            <asp:DropDownList ID="ddllabcenter" Height="40px" Width="150px" runat="server">
                                                                <asp:ListItem Value="">Select Center</asp:ListItem>
                                                                <asp:ListItem>Hospital Lab</asp:ListItem>
                                                                <asp:ListItem>Outside Lab</asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>

                                                        <td>
                                                            <div style="width: 200px;">
                                                                <table style="text-align: center; width: 100%;">
                                                                    <tr>
                                                                        <td>
                                                                            <label runat="server" id="MaleNR">M: 60 - 80</label>
                                                                        </td>
                                                                        <td></td>
                                                                        <td>
                                                                            <label runat="server" id="FemaleNR">F: 70 - 90 </label>
                                                                        </td>

                                                                    </tr>

                                                                    <tr>
                                                                        <td style="border-bottom: thin;">
                                                                            <label runat="server" id="ChildNR">C: 120 - 130</label></td>
                                                                        <td></td>
                                                                        <td style="border-bottom: thin;">
                                                                            <label runat="server" id="BabyNR">B: 50 - 60</label></td>
                                                                    </tr>
                                                                </table>


                                                            </div>
                                                        </td>

                                                        <td>
                                                            <asp:TextBox ID="txtResultVal" runat="server" Style="width: 200px" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
                                                        </td>

                                                        <td>
                                                            <asp:TextBox ID="txtResult" runat="server" Style="width: 200px" class="form-control" TextMode="MultiLine" AutoComplete="Off"></asp:TextBox>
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
                        <div class="row">
                            <div class="col-sm-6">
                                <div class="clearfix"></div>
                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="false" class="btn btn-info" Text="Edit" OnClick="SubmitButton_Click" Width="63px" />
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
    document.getElementById("app3").classList.add("active");
    document.getElementById("app3").nextElementSibling.style.display = "block";

</script>

