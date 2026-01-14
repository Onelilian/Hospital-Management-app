<%@ Control Language="C#" AutoEventWireup="true" CodeFile="PatientTypeAdd.ascx.cs" Inherits="includeadm_PatientTypeAdd" %>

<style>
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">ADD PATIENT TYPE</h4>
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
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="Label1" runat="server"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><span runat="server" id="process">ADD</span> PATIENT TYPE</h4>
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
                                                <label>Type Description</label>
                                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Required" ControlToValidate="txtTypeDesc" SetFocusOnError="true" EnableClientScript="true" ForeColor="Red"></asp:RequiredFieldValidator>
                                                <asp:TextBox ID="txtTypeDesc" runat="server" Class="form-control" AutoComplete="Off"></asp:TextBox>
                                                <%-- <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ForeColor="Red" ControlToValidate="txtTypeDesc" ErrorMessage="Enter numeric characters only" ValidationExpression="[A-Za-z 0-9]*$" SetFocusOnError="true" EnableClientScript="true"></asp:RegularExpressionValidator>--%>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="row">
                                        <div class="col-sm-4">
                                            <div class="form-group">
                                                <div class="clearfix"></div>
                                                <asp:Button ID="SubmitButton" runat="server" CausesValidation="true" OnClick="SubmitButton_Click" class="btn btn-info" Text="Submit" />
                                                &nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="CancelButton" runat="server" Text="Cancel" class="btn btn-dark" />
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

        <div runat="server" id="hidePatTypeList" visible="false">
            <div class="row">
                <div class="col-sm-12">
                    <div class="card">
                        <div class="card-body">
                            <div class="panel-heading">
                                <h4 class="panel-title">PATIENT TYPE LIST</h4>
                            </div>
                            <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                    <tr class="altRow bg-dark text-white">
                                        <td><b>No</b></td>
                                        <td><b>Type Description</b></td>
                                        <td><b>Action</b></td>
                                    </tr>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("TypeDescription")%>
                                                </td>
                                                <td>
                                                    <%--//==== Here we have used CommandName property to distinguish which button is 
                                                    clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                    <%--  <asp:ImageButton ID="imgBtnEdit" runat="server" CausesValidation="false" CommandArgument='<%#Bind("PatientTypeID") %>' CommandName="Edt" ImageUrl="../image/edit.png" ToolTip="Edit a record." />--%>
                                                    <asp:LinkButton ID="LinkButton1" CommandName="Edt" ToolTip="Edit Record" CommandArgument='<%#Bind("PatientTypeID") %>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit</la>
                                                    </asp:LinkButton>
                                                    <asp:ImageButton ID="imgBtnDelete" runat="server" CausesValidation="false" CommandArgument='<%#Eval("PatientTypeID") %>' CommandName="Del" ImageUrl="../image/delete1.png" OnClientClick="javascript:return confirm('Are you sure to delete record?')" ToolTip="Delete a record." Visible="false" />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                    <tr class="altRow">
                                        <td colspan="4">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="20">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-dark" NextPreviousButtonCssClass="btn btn-dark" />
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

<script type="text/javascript">
    var list = document.getElementsByTagName("li")
    for (var i = 0; i < list.length; i++) {
        if (list[i].classList.contains('active')) {
            list[i].classList.remove("active");
        }
    }
    document.getElementById("app4").classList.add("active");
    document.getElementById("app4").nextElementSibling.style.display = "block";
</script>
