<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ChildDeliveryAdd.ascx.cs" Inherits="InPatient_ChildDeliveryAdd" %>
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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <h4 class="card-title">Fill Patient Child Delivery Form</h4>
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
                                                    <label>Staff Name</label>

                                                    <asp:DropDownList ID="ddlStaffName" runat="server" class="form-control">
                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Doctor's Name</label>

                                                    <asp:DropDownList ID="ddlDocName" runat="server" class="form-control">
                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Duration First Stage</label>

                                                    <asp:TextBox ID="txtDurationFirstStage" runat="server" class="form-control" AutoComplete="Off"></asp:TextBox>

                                                </div>
                                            </div>

                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Duration Second Stage</label>

                                                    <asp:TextBox ID="txtSecondStage" runat="server" class="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Laceration</label>

                                                    <asp:TextBox ID="txtLaceration" runat="server" class="form-control">
                                            
                                                    </asp:TextBox>

                                                </div>
                                            </div>

                                        </div>

                                        <div class="row">


                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Epistomy</label>
                                                    <asp:TextBox ID="txtEpistomy" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Sucture</label>
                                                    <asp:TextBox ID="txtSucture" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Note</label>

                                                    <asp:TextBox ID="txtNote" runat="server" class="form-control">
                                           
                                                    </asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Duration Third Stage</label>
                                                    <asp:TextBox ID="txtThirdStage" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Method of Delivery</label>

                                                    <asp:DropDownList ID="ddlMethodDeliverty" runat="server" class="form-control">
                                                        <asp:ListItem>Select Method</asp:ListItem>
                                                        <asp:ListItem>Normal</asp:ListItem>
                                                        <asp:ListItem>Surgery</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Examination Of Placement</label>
                                                    <asp:TextBox ID="txtExaminationOfPlacement" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Blood Loss</label>
                                                    <asp:TextBox ID="txtBloodLoss" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Drugs Used</label>
                                                    <asp:DropDownList ID="ddDrugUsed" runat="server" class="form-control"></asp:DropDownList>


                                                </div>
                                            </div>


                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Infant  Gender</label>
                                                    <asp:DropDownList ID="ddlGender" runat="server" class="form-control">
                                                        <asp:ListItem>Select Gender</asp:ListItem>
                                                        <asp:ListItem>Male</asp:ListItem>
                                                        <asp:ListItem>Female</asp:ListItem>
                                                        <asp:ListItem>Both</asp:ListItem>
                                                        <asp:ListItem>Other</asp:ListItem>
                                                    </asp:DropDownList>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Child Weigh</label>

                                                    <asp:TextBox ID="txtChildWeight" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>



                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Infant  Length</label>
                                                    <asp:TextBox ID="txtChildLength" runat="server" class="form-control">
                                            
                                                    </asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>SCH</label>

                                                    <asp:TextBox ID="txtSCH" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>



                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>H C</label>
                                                    <asp:TextBox ID="txtHC" runat="server" class="form-control">
                                            
                                                    </asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>CRL</label>

                                                    <asp:TextBox ID="txtCRL" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>



                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>APGAR Min</label>
                                                    <asp:TextBox ID="txtAPGARMin" runat="server" class="form-control">
                                            
                                                    </asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Resuscitation</label>

                                                    <asp:TextBox ID="txtResuscitation" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>



                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Deformity </label>
                                                    <asp:TextBox ID="txtDeformity" runat="server" class="form-control">
                                            
                                                    </asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Comments</label>

                                                    <asp:TextBox ID="txtComment" runat="server" class="form-control"></asp:TextBox>


                                                </div>
                                            </div>



                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Date Delivered </label>
                                                    <asp:TextBox ID="txtDateDelivered" runat="server" class="form-control" TextMode="Date">
                                            
                                                    </asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Time Delivered</label>

                                                    <asp:TextBox ID="txtTimeDelivered" runat="server" class="form-control" TextMode="DateTime"></asp:TextBox>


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
