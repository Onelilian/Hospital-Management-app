<%@ Control Language="C#" AutoEventWireup="true" CodeFile="ConsentFormAdd.ascx.cs" Inherits="InPatient_ConsentFormAdd" %>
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
                        <h4 class="card-title">Fill Patient Consent Form</h4>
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
                                                    <label>Patient Name</label>

                                                    <asp:DropDownList ID="ddlPatientNumber" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>

                                                </div>
                                            </div>

                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Consent Type</label>

                                                    <asp:DropDownList ID="ddlConsentType" runat="server" class="form-control">
                                                        <asp:ListItem>Select Consent Type</asp:ListItem>
                                                        <asp:ListItem>Written</asp:ListItem>
                                                        <asp:ListItem>Oral</asp:ListItem>
                                                        <asp:ListItem>Implied</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>
                                            <div class="col-sm-4">
                                                <div class="form-group">
                                                    <label>Doctor Name</label>

                                                    <asp:DropDownList ID="ddlDoctorName" runat="server" class="form-control" AutoComplete="Off"></asp:DropDownList>

                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Date Given</label>

                                                    <asp:TextBox ID="txtDateGive" runat="server" class="form-control" TextMode="Date"></asp:TextBox>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Relation Name</label>

                                                    <asp:TextBox ID="txtRelativeName" runat="server" class="form-control"></asp:TextBox>

                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Type of Relation</label>

                                                    <asp:DropDownList ID="ddlRelationType" runat="server" class="form-control" TextMode="Date">
                                                        <asp:ListItem>Select Relationship Type</asp:ListItem>
                                                        <asp:ListItem>Brother</asp:ListItem>
                                                        <asp:ListItem>Sister</asp:ListItem>
                                                        <asp:ListItem>Spouse</asp:ListItem>
                                                        <asp:ListItem>Friend</asp:ListItem>
                                                        <asp:ListItem>Enemy</asp:ListItem>
                                                        <asp:ListItem>NotRelated</asp:ListItem>
                                                        <asp:ListItem>Father</asp:ListItem>
                                                        <asp:ListItem>Mother</asp:ListItem>
                                                    </asp:DropDownList>

                                                </div>
                                            </div>

                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Relative Signature</label>
                                                    <asp:FileUpload ID="FileUpload1" runat="server" class="form-control" />


                                                </div>
                                            </div>
                                        </div>

                                        <div class="row">
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Relative Note</label>
                                                    <asp:TextBox ID="txtRelativeNote" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>


                                                </div>
                                            </div>
                                            <div class="col-sm-6">
                                                <div class="form-group">
                                                    <label>Consent Approval</label>

                                                    <asp:DropDownList ID="ddlApproval" runat="server" class="form-control" TextMode="Date">
                                                        <asp:ListItem>Select Approval</asp:ListItem>
                                                        <asp:ListItem>Yes</asp:ListItem>
                                                        <asp:ListItem>No</asp:ListItem>

                                                    </asp:DropDownList>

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

                <div class="container-fluid">
                    <div class="row">
                        <div class="col-12">
                            <div class="card">
                                <div style="text-align: center">
                                    <asp:Label ID="Label2" ForeColor="Red" runat="server"></asp:Label>
                                </div>
                                <div class="card-body">
                                    <h4 class="card-title">Patients Under Admission Records</h4>
                                    <div class="table-responsive" runat="server" id="grid1">
                                        <table class="table table-striped table-bordered display" style="width: 100%">
                                            <thead>
                                                <tr class="altRow">
                                                    <td><b>No</b></td>
                                                    <td><b>Patient  Name</b> </td>
                                                    <td><b>Doctor  Name</b> </td>
                                                    <td><b>Date Admitted</b> </td>
                                                    <td><b>Doctor's Comment</b> </td>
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
                                                            <td><%#Eval("PatientID")%></td>
                                                            <td><%#Eval("DoctorID")%></td>

                                                            <td><%#Eval("DateAdmitted")%></td>
                                                            <td><%#Eval("CommentsAdded")%></td>
                                                            <td>
                                                                <%--//==== Here we have used CommandName property to distinguish which button is 
                                                      clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                                <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Staff Record" CommandArgument='<%#Eval("AdmissionID")%>' ForeColor="#808080" runat="server">
        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
<la>Edit Record</la>
                                                                </asp:LinkButton>&nbsp;&nbsp;&nbsp;

    <asp:LinkButton ID="imgBtnDelete" CommandName="Del" Visible="false" ToolTip="Delete Staff Record" OnClientClick="javascript:return confirm('Are you sure to delete this record?')" CommandArgument='<%#Eval("AdmissionID")%>' ForeColor="#808080" runat="server">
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
                                                <td colspan="6">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="ListViewData" PageSize="20">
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
