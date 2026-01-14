<%@ Control Language="C#" AutoEventWireup="true" CodeFile="TestGridRowAdd.ascx.cs" Inherits="includeadm_TestGridRowAdd" %>


<div class="page-wrapper">
    <div class="page-breadcrumb">
        <div class="row">
            <div class="col-7 align-self-center">
                <h4 class="page-title text-truncate text-dark font-weight-medium mb-1">WAITING PATIENT(S)</h4>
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
    <div class="container-fluid" runat="server" id="WaitingListId" visible="false">
        <div class="row">
            <div class="col-12">
                <div class="card">
                    <div class="card-body">
                        <div class="panel-heading">
                            <h4 class="panel-title"><b>WAITING PATIENT(S)</b></h4>
                        </div>
                        <div class="panel-body">
                            <div class="col-sm-12">
                                <div class="panel-body">
                                    <div id="grid3WaitingPat" runat="server" class="grid-view table-responsive" style="height: auto;" width="100">
                                        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" OnRowDataBound="GridView1_RowDataBound" class="table table-striped table-bordered" Style="width: 100%"
                                            OnRowCommand="GridView1_RowCommand" DataKeyNames="RowNumber">
                                            <Columns>
                                                <asp:BoundField DataField="RowNumber" HeaderText="Row Number" Visible="false" />

                                                <asp:TemplateField HeaderText="Select" ItemStyle-HorizontalAlign="Center" ItemStyle-VerticalAlign="Middle">
                                                    <ItemTemplate>
                                                        <asp:CheckBox runat="server" ID="chkSelect"
                                                            ToolTip="Select To Delete This Row" />
                                                        <asp:Label runat="server" ID="lblId" Text='<%# Bind("Id") %>'
                                                            Visible="false"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="First Entry">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblFirstEntry" Visible="false" Text='<%# Eval("FirstEntry") %>'></asp:Label>
                                                        <asp:DropDownList ID="ddlFirstEntry" runat="server" ClientIDMode="Static" CssClass="ddlFirstEntry">
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Second Entry">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblSecondEntry" Visible="false" Text='<%# Eval("SecondEntry") %>'></asp:Label>
                                                        <asp:DropDownList ID="ddlSecondEntry" runat="server" ClientIDMode="Static" CssClass="ddlSecondEntry">
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="First Text Box">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblFirstTextBox" Visible="false"></asp:Label>
                                                        <asp:TextBox ID="txtFirstTextBox" runat="server" Text='<%# Eval("FirstTextBox") %>'
                                                            CssClass="txtFirstTextBox"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Second Text Box">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lblSecondTextBox" Visible="false"></asp:Label>
                                                        <asp:TextBox ID="txtFSecondTextBox" runat="server" Text='<%# Eval("SecondTextBox") %>'
                                                            CssClass="txtSecondTextBox"></asp:TextBox>
                                                    </ItemTemplate>
                                                </asp:TemplateField>

                                                <asp:TemplateField HeaderText="Second Text Box">
                                                    <ItemTemplate>
                                                        <asp:Button ID="btnSubmit" runat="server" Text="Button" />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>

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
