<%@ Control Language="C#" AutoEventWireup="true" CodeFile="StockOnhandUpdateuc.ascx.cs" Inherits="includeadm_StockOnhandUpdateuc" %>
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
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1"> Update Stock at Hand</h4>
                <div class="d-flex align-items-center">
                    <nav aria-label="breadcrumb">
                        <ol class="breadcrumb m-0 p-0">
                            <li class="breadcrumb-item"><a href="index.html" class="text-muted">Home</a></li>
                            <li class="breadcrumb-item text-muted active" aria-current="page">Pharmacy</li>
                        </ol>
                    </nav>
                </div>
            </div>
        </div>
    </div>
    <p style="color: #FF0000; text-align: center">
        <asp:Label ID="MessageLabel" runat="server"></asp:Label>
    </p>
    <div class="container-fluid">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title">Stock Update</h4>
                        </div>
                        <div id="grid1" runat="server" class="grid-view table-responsive" style="height: auto; overflow: auto" width="100">
                            <table id="tblEmpDetails" class="table table-striped table-bordered" style="width: 100%">
                                <tr class="altRow bg-dark text-white">
                                    <td><b>No</b> </td>
                                    <td><b>Item Name</b> </td>
                                    <td><b>Qty At Hand</b> </td>
                                    <td><b>New Qty</b> </td>
                                    <td><b>New Qty on Hand</b></td>
                                </tr>
                                <asp:ListView ID="GridViewData" runat="server" OnItemCommand="GridViewData_ItemCommand">
                                    <ItemTemplate>
                                        <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                            <td>
                                                <%#Container.DataItemIndex+1%>
                                            </td>
                                            <td>
                                                <%#Eval("ItemName")%>
                                            </td>
                                            <td>
                                                <%#Eval("Qty")%>
                                            </td>
                                            <td>
                                                <asp:TextBox runat="server" ID="txtNewQty" class="form-control"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label runat="server" ID="lblNewQtyOnHand" ForeColor="Blue" Font-Bold="true"></asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:ListView>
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
    document.getElementById("app9").classList.add("active");
    document.getElementById("app9").nextElementSibling.style.display = "block";
</script>
