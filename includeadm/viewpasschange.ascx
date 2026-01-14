<%@ Control Language="C#" AutoEventWireup="true" CodeFile="viewpasschange.ascx.cs" Inherits="Config_viewpasschange" %>

<style type="text/css">
    #tblEmpDetails {
        width: 100%;
        border: 2px;
        border-color: black;
        padding: 4px;
        margin: 5px 5px 5px 5px;
        border-collapse: collapse;
    }

        #tblEmpDetails td {
            padding: 5px;
        }

    .normalRow {
        background-color: #FFFFFF;
    }

    .altRow {
        background-color: #F0F8FF;
    }
</style>

<script src="/js/jquery-1.10.0.min.js" type="text/javascript"></script>
<script src="/js/jquery-ui.min.js" type="text/javascript"></script>
<link href="/css/jqueryui.css" rel="Stylesheet" type="text/css" />

<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">Password Reset Details</h4>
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

    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="MessageLabel" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body" runat="server" id="grid1">
                        <h4 class="card-title">Password Reset Details</h4>
                        <div class="table-responsive">
                            <table class="table table-striped table-bordered display" style="width: 100%">
                                <thead class="bg-primary">
                                    <tr class="altRow bg-dark">
                                        <td><b>Staff Name</b></td>
                                        <%--<td><b>Password Change Reason</b></td>
                                                <td><b>Admin Comment</b></td>--%>
                                        <td><b>Change Date</b></td>
                                        <td><b>Changed By</b></td>

                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView ID="GridView1" runat="server">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 4) ? "altRow" : "normalRow" %>'>
                                                <td><%#Eval("StaffName")%></td>
                                                <%--  <td><%#Eval("PassChangeReason") %></td>
                                                        <td><%#Eval("HRcomment") %></td>--%>
                                                <td><%#Eval("ChangeDate") %></td>
                                                <td><%#Eval("CreatedBy") %></td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                </tbody>
                            </table>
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";

</script>
