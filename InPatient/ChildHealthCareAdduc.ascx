<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ChildHealthCareAdduc.ascx.cs" Inherits="InPatient_ChildHealthCareAdduc" %>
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
<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css"
    rel="Stylesheet" type="text/css" />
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
            minLength: 1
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
                        <h4 class="card-title">Fill Child Health Care Form</h4>
                        <div class="form-body">
                            <p style="color: #FF0000; text-align: center">
                                <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                            </p>
                            <div class="panel-body">
                                <div class="col-sm-12">
                                    <div class="panel-body">
                                        <div class="row">
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Child's Name</label>
                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Required" ControlToValidate="txtSearch" SetFocusOnError="true" Display="Dynamic" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                    <asp:TextBox ID="txtSearch" class="form-control" runat="server" Width="100%"></asp:TextBox>
                                                    <asp:HiddenField ID="hfStaffId" runat="server" />

                                                </div>
                                            </div>

                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Staff Name</label>

                                                    <asp:DropDownList ID="ddlStaffName" runat="server" class="form-control">
                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Vacination Name</label>

                                                    <asp:DropDownList ID="ddlVacination" runat="server" class="form-control" AutoComplete="Off" AutoPostBack="true" OnSelectedIndexChanged="ddlVacination_SelectedIndexChanged"></asp:DropDownList>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Vacination Date</label>

                                                    <asp:TextBox ID="txtVacinationDate" runat="server" class="form-control" TextMode="Date"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Next Vacination Date</label>

                                                    <asp:TextBox ID="txtVacinationDateNext" runat="server" class="form-control" TextMode="Date">
                                            
                                                    </asp:TextBox>

                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Vacination Amount</label>
                                                    <asp:TextBox ID="txtVacinationAmount" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>PHC Facility</label>
                                                    <asp:TextBox ID="txtPHCFacility" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Local Goverment</label>

                                                    <asp:DropDownList ID="ddlLocalGovernment" runat="server" class="form-control">
                                                        <asp:ListItem>Select Local Government</asp:ListItem>
                                                        <asp:ListItem>Ikeja</asp:ListItem>
                                                        <asp:ListItem>Ogba</asp:ListItem>
                                                        <asp:ListItem>Berger</asp:ListItem>
                                                        <asp:ListItem>Others</asp:ListItem>

                                                    </asp:DropDownList>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>State</label>
                                                    <asp:DropDownList ID="ddlState" runat="server" class="form-control">
                                                        <asp:ListItem>Select State</asp:ListItem>
                                                        <asp:ListItem>Lagos</asp:ListItem>
                                                        <asp:ListItem>Enugu</asp:ListItem>
                                                        <asp:ListItem>Ogun</asp:ListItem>
                                                        <asp:ListItem>Ebonyi</asp:ListItem>
                                                        <asp:ListItem>River</asp:ListItem>
                                                        <asp:ListItem>Cross-River</asp:ListItem>
                                                        <asp:ListItem>Imo</asp:ListItem>
                                                        <asp:ListItem>Anambra</asp:ListItem>
                                                    </asp:DropDownList>


                                                </div>
                                            </div>
                                        </div>


                                    </div>
                                    <div class="row">
                                        <div class="col-sm-6">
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
