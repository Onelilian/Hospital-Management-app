<%@ Control Language="C#" AutoEventWireup="true" CodeFile="labCategory.ascx.cs" Inherits="includeadm_labCategory" %>

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Laboratory Category</h4>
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
                            <h4 class="panel-title">Add Laboratory Category</h4>
                        </div>
                        <p style="color: #FF0000; text-align: center">
                            <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                        </p>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div class="row">
                                        <div class="col-sm-10">
                                            <div class="form-group">
                                                <label>Lab Category Description</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtLabCatDesc" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtLabCatDesc" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ForeColor="Red" ControlToValidate="txtLabCatDesc" ErrorMessage="Allowed special characters are , / () & ' and . " ValidationExpression="[A-Za-z 0-9 ,()&/'.]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                            </div>
                                        </div>
                                        <div class="col-sm-2">
                                            <label>&nbsp; </label>
											<br />
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" class="btn btn-info" Text="Submit" OnClick="SubmitButton_Click" />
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