<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TimeSettingViewuc.ascx.cs" Inherits="StaffAttend_TimeSettingViewuc" %>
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
            <p style="color: #FF0000; text-align: center">
                <asp:Label ID="lblMessage" runat="server" Style="color: #FF0000"></asp:Label>
            </p>
            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-body">
                                <div class="panel panel-default">
                                    <div class="panel-heading">
                                        <h4 class="panel-title">Time Setting Records</h4>
                                    </div>
                                    <div class="form-body">
                                        <div style="text-align: center">
                                            <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                                        </div>
                                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto;" width="100%">
                                            <div class="table-responsive">
                                                <table id="tblEmpDetails" class="table table-striped table-bordered display" style="width: 100%">
                                                    <thead>
                                                        <tr>
                                                            <td><b>No</b></td>
                                                            <td><b>TimeShift</b></td>
                                                            <td><b>Time</b></td>
                                                            <td><b>ClosingTime</b></td>
                                                            <td><b>GracePeriod</b></td>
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
                                                                    <td><%#Eval("TimeShift")%></td>
                                                                    <td><%#Eval("Time")%></td>
                                                                    <td><%#Eval("ClosingTime")%></td>
                                                                    <td><%#Eval("GracePeriod")%></td>

                                                                    <td>
                                                                        <%--//==== Here we have used CommandName property to distinguish which button is 
                                     clicked and we have passed our primary key to CommandArgument property. ====//--%>
                                                                        <asp:LinkButton ID="imgBtnEdit" CommandName="Edt" ToolTip="Edit Staff Record" CommandArgument='<%#Eval("TimeSettingId")%>' ForeColor="#808080" runat="server">
        <i style="color: orange" class="fa fa-edit"></i>&nbsp;
<la>Edit Record</la>
                                                                        </asp:LinkButton>&nbsp;&nbsp;&nbsp;

    <asp:LinkButton ID="imgBtnDelete" CommandName="Del" Visible="false" ToolTip="Delete Staff Record" OnClientClick="javascript:return confirm('Are you sure to delete this record?')" CommandArgument='<%#Eval("TimeSettingId")%>' ForeColor="#808080" runat="server">
        <i style="color: red" class="fa fa-trash"></i>&nbsp;
<la>Delete Record</la>
    </asp:LinkButton>>
                                                                    </td>
                                                                </tr>
                                                            </ItemTemplate>
                                                            <EmptyDataTemplate>
                                                                No data
                                                            </EmptyDataTemplate>
                                                        </asp:ListView>
                                                    </tbody>
                                                    <tr class="altRow">
                                                        <td colspan="9">Go to page: &nbsp; &nbsp;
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
