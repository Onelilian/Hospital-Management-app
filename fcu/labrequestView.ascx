<%@ Control Language="C#" AutoEventWireup="true" CodeFile="labrequestView.ascx.cs" Inherits="scu_labrequestView" %>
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
    /*
    .altRow {
        background-color: #EFEFEF;
    }*/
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
            minLength: 3
        });
    });
</script>
<p style="color: #FF0000; text-align: center">
    <asp:Label ID="MessageLabel" runat="server"></asp:Label>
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
            <div class="col-12" runat="server" id="WaitingListId">
                <div class="card">
                    <div style="text-align: center">
                        <asp:Label ID="Label1" ForeColor="Red" runat="server"></asp:Label>
                    </div>
                    <div class="card-body">
                        <h4 class="card-title">LAB TEST PATIENT(S) WAITING FOR DOCTOR</h4>
                        <%-- <asp:HiddenField ID="HiddenField4" runat="server" />--%>
                        <div class="table-responsive" runat="server" id="grid1">
                            <table id="tblEmpDetailsx" class="table table-striped table-bordered display" style="width: 100%">
                                <thead>
                                    <tr class="altRow">
                                        <td><b>No.</b> </td>
                                        <td><b>Name</b> </td>
                                        <td><b>Patient ID</b> </td>
                                        <td><b>Patient Category</b> </td>
                                        <td><b>Doctor's Name</b> </td>
                                        <td><b>Visit Date</b> </td>
                                        <td><b>Visit Time</b> </td>
                                        <td><b>Status</b> </td>
                                        <td style="width: 200px;" runat="server" visible="false"><b>Action</b></td>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:ListView ID="GridWaitingPat" runat="server" OnItemCommand="GridWaitingPat_ItemCommand">
                                        <ItemTemplate>
                                            <tr class='<%# Convert.ToBoolean(Container.DataItemIndex % 2) ? "altRow" : "normalRow" %>'>
                                                <td>
                                                    <%#Container.DataItemIndex+1%>
                                                </td>
                                                <td style="color: blue; white-space: nowrap;">
                                                    <%#Eval("Name")%>
                                                </td>
                                                <td>
                                                    <%#Eval("PatientId")%>
                                                </td>
                                                <td>
                                                    <%#Eval("PatientCat")%>
                                                </td>
                                                <td>
                                                    <%#Eval("DoctorName")%> 
                                                </td>
                                                <td>
                                                    <%#Eval("WaitingDate")%>
                                                </td>
                                                <td runat="server" style="color: blue; white-space: nowrap;">
                                                    <%#Eval("WaitingTime")%>
                                                </td>
                                                <td style="color: red; font-weight: bold; white-space: nowrap;">
                                                    <%#Eval("Status")%>
                                                </td>
                                                <td style="width: 200px;" runat="server" visible="false">
                                                    <asp:LinkButton ID="LinkButton1" runat="server" ForeColor="Blue" Font-Bold="true"
                                                        CommandArgument='<%# Bind("PatientInWaitID")%>' Text="See Patient" CommandName="Edt"></asp:LinkButton>

                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <EmptyDataTemplate>
                                            No data
                                        </EmptyDataTemplate>
                                    </asp:ListView>
                                </tbody>
                            </table>
                            <asp:HiddenField ID="HiddenField5" runat="server" />
                            <asp:HiddenField ID="HiddenFieldWaitId" runat="server" />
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
