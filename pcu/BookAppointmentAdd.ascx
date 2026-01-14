<%@ Control Language="C#" AutoEventWireup="true" CodeFile="BookAppointmentAdd.ascx.cs" Inherits="includeadm_BookAppointmentAdd" %>
<div class="content">
    <div class="row">
          <div class="col-sm-12">
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h4 class="panel-title">Add Booking Appointment</h4>
                </div>
                <p style="color: #FF0000; text-align: center">
                    <asp:Label ID="MessageLabel" runat="server" Style="color: #FF0000"></asp:Label>
                </p>

                <div class="panel-body">
                    <div class="col-sm-12">
                        <div class="panel-body">
                            <div class="row">
                                  <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Patient's Name</label>
                                        <asp:DropDownList ID="ddlcn" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div> 
                                  <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Staff</label>
                                        <asp:DropDownList ID="ddlstaff" runat="server" class="form-control"></asp:DropDownList>
                                    </div>
                                </div>                                                             
                                </div>
                             <div class="row">
                                  <div class="col-sm-6">
                                    <div class="form-group">
                                       <label>Description</label>
                                        <asp:TextBox ID="txtDesc" runat="server" class="form-control" AutoCompleteType="Disabled"></asp:TextBox>
                                    </div>
                                </div> 
                                  <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Appointment Date</label>
                                        <asp:TextBox ID="txtAppD" runat="server" class="form-control" AutoCompleteType="Disabled"></asp:TextBox>                                        
                                    </div>
                                </div>                                                            
                             </div>
                            <div class="row">
                                 <div class="col-sm-6">
                                     <div class="form-group">
                                        <label>Appointment Time</label>
                                        <asp:TextBox ID="txtappT" runat="server" TextMode="Time" class="form-control" AutoCompleteType="Disabled"></asp:TextBox>
                                    </div>
                                </div>  
                                  <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Reschedule Appointment</label>
                                        <asp:TextBox ID="txtRapp" runat="server" class="form-control" AutoCompleteType="Disabled" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div>                                                                                          
                            </div>
                            <div class="row">
                                  <div class="col-sm-6">
                                    <div class="form-group">
                                        <label>Reschedule Appointment Date</label>
                                        <asp:TextBox ID="txtRAppD" runat="server" class="form-control" TextMode="MultiLine"></asp:TextBox>
                                    </div>
                                </div> 
                            </div>
                              <div class="row">
                                <div class="col-sm-6">
                                    <div class="clearfix"></div>
                                    <asp:Button ID="SubmitButton" runat="server" class="btn btn-info" Text="Submit" />
                                </div>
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
    document.getElementById("app2").classList.add("active");
    document.getElementById("app2").nextElementSibling.style.display = "block";

</script>
    </div>
</div>