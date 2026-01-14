<%@ Control Language="C#" AutoEventWireup="true" CodeFile="LabAdd.ascx.cs" Inherits="includeadm_LabNameAdd" %>


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Laboratory Investigation</h4>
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
                            <h4 class="panel-title"><span runat="server" id="spanAddEdit">ADD</span> LABORATORY INVESTIGATION</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="row">
                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label>Laboratory Category </label>
                                    <asp:DropDownList ID="ddlLC" runat="server" class="form-control"></asp:DropDownList>
                                </div>
                            </div>

                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label>Laboratory Investigation </label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtLabN" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtLabN" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtLabN" ErrorMessage="Allowed special characters are , . / and - only" ValidationExpression="[A-Za-z 0-9 ,./-]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                </div>
                            </div>

                            <div class="col-sm-4">
                                <div class="form-group">
                                    <label>Investigation Fee </label>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ErrorMessage="Required" ControlToValidate="txtInvFee" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                    <asp:TextBox ID="txtInvFee" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ForeColor="Red" ControlToValidate="txtInvFee" ErrorMessage="Special charcters allowed is . only" ValidationExpression="[0-9.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                </div>
                            </div>
                        </div>

                        <%-- <div class="row">
                             <div class="col-sm-4">
                                <div class="form-group"> 
                                   <label> Normal Range (Male) </label>
                                    <asp:TextBox ID="txtMaleNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group"> 
                                   <label> Normal Range (Female) </label>
                                    <asp:TextBox ID="txtFemaleNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-sm-4">
                                <div class="form-group"> 
                                   <label> Normal Range (Child) </label>
                                    <asp:TextBox ID="txtChildNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                             <div class="col-sm-4">
                                <div class="form-group"> 
                                   <label> Normal Range (Baby) </label>
                                    <asp:TextBox ID="txtBabyNR" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                </div>
                            </div>
                         </div>--%>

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
