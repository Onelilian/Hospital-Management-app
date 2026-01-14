<%@ Control Language="C#" AutoEventWireup="true" CodeFile="staffcategoryAdd.ascx.cs" Inherits="includeadm_staffcategoryAdd" %>
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="Label1" runat="server" Style="color: #FF0000"></asp:Label>
</p>
<div id="staffCatV" runat="server">
    <div class="page-wrapper">
        <div class="page-breadcrumb">
            <div class="row">
                <div class="col-7 align-self-center">
                    <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Add Staff Category Record</h4>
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
                            <div class="panel panel-default">
                                <div class="panel-heading">
                                    <h4 class="panel-title" runat="server" id="lbl_title">Add Staff Category Record</h4>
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
                                                        <label>Staff Category Description</label>
                                                        <asp:TextBox ID="txtStaffCat" runat="server" AutoComplete="Off" Class="form-control"></asp:TextBox>
                                                        <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtStaffCat" ErrorMessage="Allowed Special Characters are - / & ' only" ValidationExpression="[A-Za-z -&/']*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="clearfix"></div>
                                            <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" Text="Submit" Class="btn btn-info" />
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
    document.getElementById("app1").classList.add("active");
    document.getElementById("app1").nextElementSibling.style.display = "block";
</script>
