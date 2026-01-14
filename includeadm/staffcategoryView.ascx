<%@ Control Language="C#" AutoEventWireup="true" CodeFile="staffcategoryView.ascx.cs" Inherits="includeadm_staffcategoryView" %>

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
            <div class="col-5 align-self-center">
                <div class="customize-input float-right">
                    <asp:DropDownList runat="server" class="custom-select custom-select-set form-control bg-white border-0 custom-shadow custom-radius" ID="ddlOptions" AutoPostBack="true" OnSelectedIndexChanged="ddlOptions_SelectedIndexChanged">
                        <asp:ListItem>Select Option</asp:ListItem>
                        <asp:ListItem>Add Staff Category</asp:ListItem>
                        <asp:ListItem>Create New Staff</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
        </div>
    </div>

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body">
                        <h4 class="card-title">STAFF CATEGORY RECORDS</h4>
                        <div class="table-responsive">
                            <table class="table table-striped table-bordered display" style="width: 100%">
                                <thead>
                                    <tr>
                                        <th>S/No.</th>
                                        <th>Description</th>
                                        <th>Action</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand" OnPagePropertiesChanging="GridViewData_PagePropertiesChanging">
                                        <ItemTemplate>
                                            <tr>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td>
                                                    <%#Eval("StaffCatDescr")%>
                                                </td>
                                                <td style="white-space: nowrap">
                                                    <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Staff Category" CommandArgument='<%#Eval("StaffCategoryID")%>' ForeColor="#808080" runat="server">
                                                        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
                                                <la>Edit Record</la>
                                                    </asp:LinkButton>&nbsp;&nbsp;&nbsp;

                                                    <asp:LinkButton ID="imgBtnDelete" Visible="false" CommandName="Del" ToolTip="Delete Staff Category" OnClientClick="javascript:return confirm('Are you sure to delete this record?')" CommandArgument='<%#Eval("StaffCategoryID")%>' ForeColor="#808080" runat="server">
                                                        <i style="color: red" class="fa fa-trash"></i>&nbsp;
                                                <la>Delete Record</la>
                                                    </asp:LinkButton>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:ListView>
                                    <tr class="altRow">
                                        <td colspan="12">Go to page: &nbsp; &nbsp;
                    <asp:DataPager ID="DataPager1" runat="server" PagedControlID="GridViewData" PageSize="100">
                        <Fields>
                            <asp:NumericPagerField ButtonType="Button" CurrentPageLabelCssClass="btn btn-info" NumericButtonCssClass="btn btn-info" NextPreviousButtonCssClass="btn btn-dark" />
                        </Fields>
                    </asp:DataPager>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";

</script>
