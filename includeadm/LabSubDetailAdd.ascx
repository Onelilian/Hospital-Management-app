<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabSubDetailAdd.ascx.cs" Inherits="includeadm_LabSubDetailAdd" %>


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Laboratory Investigation </h4>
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
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Add Laboratory Investigation</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>

                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Laboratory Category </label>
                                            <asp:DropDownList ID="ddlLC" runat="server" class="form-control"></asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="form-group">
                                            <label>Laboratory Investigation (Name)</label><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtLabN" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                            <asp:TextBox ID="txtLabN" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtLabN" ErrorMessage="Allowed special characters are , . / and - only" ValidationExpression="[A-Za-z 0-9 ,./-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                        </div>
                                    </div>

                                    <div class="col-sm-4">
                                        <div class="form-group">
                                            <label>Investigation Fee</label>
                                            <asp:TextBox ID="txtInvFee" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row" runat="server" visible="false">
                                    <div class="col-sm-6">

                                        <asp:Button ID="ContinueButton" runat="server" class="btn btn-info" Text="Continue" OnClick="ContinueButton_Click" />
                                    </div>
                                </div>

                                <div class="row">
                                    <div class="col-sm-12" id="LabDiv" runat="server" visible="false">

                                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100%">
                                            <asp:HiddenField ID="hfSelectedRecord" runat="server" />
                                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                                <tr class="altRow bg-dark text-white">
                                                    <td><b>S/N</b> </td>
                                                    <td style="width: 200px;"><b>Sub Category Name</b> </td>
                                                    <td><b>Male Ref. Values </b></td>
                                                    <td><b>Female Ref. Values </b></td>
                                                    <td><b>Child Ref. Values </b></td>
                                                    <td><b>Baby Ref. Values </b></td>
                                                    <td runat="server" visible="false"><b>Investigation Fee </b></td>
                                                </tr>
                                                <asp:ListView ID="gvRecord" runat="server" OnItemDataBound="gvRecord_ItemDataBound">
                                                    <ItemTemplate>
                                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                            <td>
                                                                <%#Container.DataItemIndex+1%>

                                                                <asp:HiddenField ID="RowId" runat="server" Value='<%# Eval("RowId") %>'></asp:HiddenField>
                                                            </td>

                                                            <td style="width: 200px;">
                                                                <asp:TextBox ID="txtSubcat" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                            </td>
                                                            </td>
                                                 <td>
                                                     <asp:TextBox ID="txtMaleNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                 </td>

                                                            <td>
                                                                <asp:TextBox ID="txtFemaleNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                            </td>

                                                            <td>
                                                                <asp:TextBox ID="txtChildNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                            </td>

                                                            <td>
                                                                <asp:TextBox ID="txtBabyNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                            </td>

                                                            <td runat="server" visible="false">
                                                                <asp:TextBox ID="txtInvFee" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                            </td>

                                                        </tr>
                                                    </ItemTemplate>
                                                    <EmptyDataTemplate>
                                                        No data
                                                    </EmptyDataTemplate>
                                                </asp:ListView>
                                                <tr runat="server" id="hideRow" visible="false">
                                                    <td colspan="7" style="text-align: right;">
                                                        <asp:Button ID="ButtonAdd" CssClass="btn btn-success" OnClick="ButtonAdd_Click" CausesValidation="false" runat="server" Text="Add New Row" /></td>
                                                </tr>
                                            </table>
                                        </div>
                                    </div>
                                </div>


                                <div class="row">
                                    <div class="col-sm-6">
                                        <div class="clearfix"></div>
                                        <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                        &nbsp;<asp:Button ID="CancelButton" runat="server"
                                            OnClientClick="return confirm('Are you sure you want to cancel this record?');" Class="btn btn-dark" Text="Cancel" OnClick="CancelButton_Click" />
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