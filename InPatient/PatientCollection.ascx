<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientCollection.ascx.cs" Inherits="InPatient_PatientCollection" %>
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
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="Label1" runat="server"></asp:Label>
</p>
<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Register New Staff</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Staff Management</li>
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
                        <h4 class="card-title">Patient Item Collection</h4>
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

                                                    <asp:DropDownList ID="ddlPatientNumber" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>

                                                </div>
                                            </div>


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Doctor Name</label>

                                                    <asp:DropDownList ID="ddlDoctorName" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Date Collected</label>

                                                    <asp:TextBox ID="txtDateCollected" runat="server" class="form-control" TextMode="Date"></asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Items Type</label>

                                                    <asp:DropDownList ID="ddlItemType" runat="server" class="form-control">
                                                        <asp:ListItem>Select Type</asp:ListItem>
                                                        <asp:ListItem>Drugs</asp:ListItem>
                                                        <asp:ListItem>Syring</asp:ListItem>
                                                        <asp:ListItem>Blood</asp:ListItem>
                                                        <asp:ListItem>Other Items</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Item Name</label>

                                                    <asp:DropDownList ID="ddlItemName" runat="server" class="form-control" TextMode="MultiLine">
                                                    </asp:DropDownList>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Items Collected</label>
                                                    <asp:TextBox ID="txtItemCollected" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>


                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Item Used</label>

                                                    <asp:TextBox ID="txtItemUsed" runat="server" class="form-control" TextMode="MultiLine">
                                           
                                                    </asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Nurse Remarks</label>

                                                    <asp:TextBox ID="txtNurRemarks" runat="server" class="form-control" TextMode="MultiLine">
                                           
                                                    </asp:TextBox>

                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Doctor Remarks</label>

                                                    <asp:TextBox ID="txtDoRemarks" runat="server" class="form-control" TextMode="MultiLine">
                                           
                                                    </asp:TextBox>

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
