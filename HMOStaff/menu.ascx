<%@ Control Language="C#" AutoEventWireup="true" CodeFile="menu.ascx.cs" Inherits="sideMenu_menu" %>
<script type="text/javascript" src="/js/jquery1.6.2.min.js"></script>

<style>
body {
  margin:0;
  padding:0;
}

.sidebar {
  height: 100%;
  position: fixed;
  z-index: 1;
  top: 0;
  left: 0;
  background-color:#00051A;
  overflow-x: hidden;
  transition: 0.5s;
  padding-top: 60px;
}
.sidebar ul {
  list-style:none;
  margin:0;
  padding:0;
}
.sidebar ul li {
  background-color:inherit;
}
.sidebar ul li:hover {
  background-color:rgba(0,0,0,0.4)
}
.sidebar ul li a{
  padding: 8px 2px 8px 32px;
  text-decoration: none;
  font-size: 13px;
  color: #eee;
  display: block;
  transition: 0.3s;
}
.sidebar ul li a:hover {
  color: #f1f1f1;
}
.sidebar a.closebtn {
  padding: 8px 8px 8px 32px;
  text-decoration: none;
  font-size: 30px;
  color: #818181;
  display: inline-block;
  transition: 0.3s;
  font-weight:800;
}
.sidebar a:hover {
  color: #f1f1f1;
}

.sidebar .closebtn {
  position: absolute;
  top: 0;
  right: -5px;
  font-size: 36px;
  margin-left: 50px;
}

.openbtn {
  font-size: 20px;
  cursor: pointer;
  background-color: #111;
  color: white;
  padding: 10px 15px;
  border: none;
  position:absolute;
  left:0;
  top:0;
}

.openbtn:hover {
  background-color: #444;
}

#main {
  transition: margin-left .5s;
  padding: 16px;
  margin-left:300px;
}
.menu-items{
    margin-top:70px;
}

/* On smaller screens, where height is less than 450px, change the style of the sidenav (less padding and a smaller font size) */
@media screen and (max-height: 450px) {
  .sidebar {padding-top: 15px;}
  .sidebar a {font-size: 18px;}
}
.bars{
    width:30px;
    height:5px;
    margin-bottom:5px;
    background-color:#fff;
    border:none;
    display:block;
}    
.profile{
    height:auto;
    margin-left:5px;
    position:absolute;
    left:0;
    top:0;
    text-align:center;
}
.profile img{
    height:100px;
    width:100px;
    border-radius:50px 50px 50px 50px;
}
.profile h4{
    font-size:16px;
    font-weight:600;
    color:#fff;
    margin-bottom:0;
    padding-bottom:0;
    text-align:center;
    margin-bottom:12px;
    text-transform:uppercase;
    line-height:25px;
    font-family:Arial;
}
.profile h5{
    font-size:14px;
    font-weight:600;
    color:#fff;
    display:inline-block;
}
.profile h5 span{
    height:15px;
    width:15px;
    border-radius:10px 10px 10px 10px;
    background-color:#09980F;
    display:inline-block;
    margin-right:3px;
}
hr{
    border:1px solid #5E659E;
    margin-bottom:10px;
}

.dropdown-container {
  display: none;
  background-color: #262626;
  padding-left: 8px;
}
.active {
  background-color: #601E29;
  color: #fff;
  font-weight:700;
}
.dropdown-container li:hover {
  background-color:rgba(0,0,0,0.4)
}
.icon{
    color:#fff;
    float:right;
    margin-right:15px;
}
.icon:before {
    content: "\002B";
    font-family: "Arial";
    font-size: 15px;
    font-weight:200;
}
.dropdown-btn.active > .icon:before {
     content: "\2212";
}
ul li a span {
        /*word-break:break-word;*/
        font-size: 12px;
    }

</style>

<div id="mySidebar" class="sidebar">
  <a href="javascript:void(0)" class="closebtn" onclick="closeNav()"> <span><i class="fas fa-bars"></i></span> </a>
    <div class="profile">
        <h4 id="H1" runat="server">HILTON - HOSPITAL<br /> MGT SYSTEM</h4>
        <h5><span class="online"></span> Online</h5>
    </div>
    <div class="menu-items">
        <hr /> 
        <ul>
          <li class="a_overview">
              <a href="#" class="dropdown-btn"  id="app0">
                <i class="fas fa-home"></i><span>&nbsp;&nbsp;DASHBOARD</span><i class="icon"></i> 
            </a> 
            
              <ul class="dropdown-container">  
                   <li id="dashboardid" runat="server" class="li-1"><a href="/bcu/dashboard.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Dashboard</a></li>
                 <li id="MedDirPageId" visible="false" runat="server" class="li-2"><a href="/bcu/MedicalDirectorP.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Doctor - Patient Page</a></li>
                   </ul>         
        </li>           
    </ul><hr />      
        <ul>
        <li class="a_overview">
            <a href="#" class="dropdown-btn"  id="app1">
                <i class="fas fa-group"></i><span>&nbsp;&nbsp;STAFF MANAGEMENT</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container">
                 <%--<li id="addstafcatli"  runat="server" class="li-1"><a href="/bcu/StaffcatAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Staff Category</a></li>--%>
                <li id="viewstafcatli" runat="server" class="li-2"><a href="/bcu/staffcategoryView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Staff Categories</a></li>
                 <li id="addstaffli" runat="server" class="li-3"><a href="/bcu/StaffAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Staff</a></li>
               <li id="MyprofileId" runat="server" class="li-3"><a href="/bcu/MyAccount.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;My Staff Profile</a></li>
                 <li id="viewstaffli" runat="server" class="li-4"><a href="/bcu/StaffView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Staff Records</a></li>
                <li class="li-16"><a href="/bcu/changepwd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Change Password</a></li>
            </ul>
        </li>  
    </ul><hr />
    <ul>
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id="app2">
                <i class="fas fa-user-plus"></i><span>&nbsp;&nbsp;PATIENT MANAGEMENT</span><i class="icon"></i>
            </a> 
            <ul class="dropdown-container">
                 <li runat="server" visible="false" id="PatientCatId" class="li-5"><a href="/bcu/PatientCategoryAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Category</a></li>
                <li runat="server" visible="false" id="PatientCatVId" class="li-6"><a href="/bcu/PatientCategoryView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Patient Categories</a></li>

                 <li class="li-7" runat="server" id="AddPatienttHide"><a href="/bcu/AddPatient.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient</a></li>
                <li class="li-8"><a href="/bcu/PatientView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Patient Records</a></li>
                 <li runat="server" id="consultHide" class="li-9"><a href="/bcu/PatientVisitationReasonAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Consultation</a></li>
                <li class="li-8" runat="server" id="AddVitaltHide"><a href="/bcu/PatientVistRecordAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Vitals</a></li>
                <li class="li-9"><a href="/bcu/PatientVistRecordView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Vitals Records</a></li>
                <li id="AddVaccineHide" runat="server" class="li-20"><a href="/bcu/PatientVaccinationRecord.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Vaccination</a></li>
                <li class="li-9"><a href="/bcu/PatientVaccinationsView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Patient Vaccinations</a></li>
                 <li class="li-9"><a href="/bcu/PatientHistoryView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Patient History</a></li>                 
                                 
                  <li runat="server" visible="false" class="li-9"><a href="/bcu/PatientExaminationPage.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Examination Page</a></li>
                 <li class="li-7" runat="server" visible="false"><a href="/bcu/AddPatientParent.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Parent</a></li>
                <li class="li-8" runat="server" visible="false"><a href="/bcu/PatientParentView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Patient Parent Records</a></li>
                 <li class="li-5"><a href="/bcu/BookAppointmentadd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Book Appointment</a></li>
                <li class="li-6"><a href="/bcu/BookAppointView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Book Appointments</a></li>
                <li id="ClearanceAddli" runat="server" visible="false" class="li-9"><a href="/bcu/ClearanceAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Clearance</a></li>
                <li id="Clearanceviewli" runat="server"  visible="false" class="li-9"><a href="/bcu/ClearanceView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Patient Clearance</a></li>
            </ul>
        </li>
    </ul>

        <hr />
        <ul runat="server" id="HMOstaff" visible="false">
        <li class="a_overview">
            <a href="#" class="dropdown-btn" id="app23">
                <i class="fas fa-user-plus"></i><span>&nbsp;&nbsp;HMO PATIENT MGT</span><i class="icon"></i>
            </a> 
            <ul class="dropdown-container">
                <li class="li-7"><a href="/HMOStaff/HMoPatientVisitationRecord.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Consultation Bill</a></li>
                <li class="li-8"><a href="/HMOStaff/PaymentBill.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Medical Bills</a></li>
               
            </ul>
        </li>
  </ul>
        <ul runat="server" id="HMOBilling" visible="false">
        <li class="a_overview">
            <a href="#" class="dropdown-btn" id="app22">
                <i class="fas fa-credit-card"></i><span>&nbsp;&nbsp;HMO BILLING MGT</span><i class="icon"></i>
            </a> 
            <ul class="dropdown-container">
                <li class="li-19"><a href="/HMOStaff/PatientListReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Patient List Report Record</a></li>

                 <li class="li-19"><a href="/HMOStaff/PatientBillStatementDetailsReportHMO.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Patient Bill
                     Statement - HMO</a></li>
                <li class="li-19"><a href="/HMOStaff/PatientPaymentReportAHMO.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Patient Payment Report - HMO</a></li>
               
            </ul>
        </li>
    </ul>

   

        <ul>
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id="app8">
                <i class="fa fa-stethoscope"></i><span>&nbsp; &nbsp;&nbsp;PATIENT TREATMENT</span><i class="icon"></i>
            </a> 
            <ul class="dropdown-container">                
                <li class="li-7"><a href="/bcu/AddPatientComplain.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Complaint</a></li>
                <li class="li-8"><a href="/bcu/PatientComplainView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Complaint Records</a></li>
                
                <li id="nursetreatmentid" runat="server" class="li-20"><a href="/bcu/AddNurseTreatment.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Nurse Treatment</a></li>

                <li id="nursetreatmentvid" runat="server" class="li-21"><a href="/bcu/NurseTreatmentView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Nurse Treatment Record</a></li>
                <li runat="server" visible="false" id="ServicechargeAddId" class="li-7"><a href="/bcu/AddPatientServiceCharge.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Patient Service Charge</a></li>
                <li class="li-8"><a href="/bcu/PatientServiceChargeView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Service Charge Rec.</a></li>

                 <li id="treatmentid" runat="server" class="li-20"><a href="/bcu/treatmentadd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Treatment</a></li>
                <li id="treatmentvid" runat="server" class="li-21"><a href="/bcu/TreatmentView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Treatment Record</a></li>

                 <li class="li-14"><a href="/bcu/VaccineAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Vaccine Name</a></li>
                 

            </ul>
        </li>
    </ul>
        <hr runat="server" id="hrMedicalService" visible="false" />

        <ul runat="server" id="MedicalServicesMenu" visible="false">
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id ="app6">
                <i class="fas fa-medkit"></i><span>&nbsp;&nbsp;MEDICAL SERVICES</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container" >
                 <li id="fluidtypeid" runat="server" class="li-20"><a href="/bcu/FluidTypeAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Fluid Type</a></li>
                <li id="fluidtypevid" runat="server" class="li-21"><a href="/bcu/FluidTypeView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Fluid Type Record</a></li>
                 <li id="fluidtakeid" runat="server" class="li-18"><a href="/bcu/FluidIntakeChartAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Fluid InTake</a></li>
                <li id="fluidtakevid" runat="server" class="li-19"><a href="/bcu/FluidIntakeChartView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Fluid InTake
                    Record</a></li>  
                 <li id="observationid" runat="server" class="li-19"><a href="/bcu/VSObservationAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add VSObservation</a></li>   
                <li id="observationvid" runat="server" class="li-19"><a href="/bcu/VSObservationView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View VSObservation Record</a></li> 
                     
                 
                                                        
            </ul>
        </li>
    </ul>

        <hr runat="server" id="hrLab" visible="false" />

        <ul runat="server" id="LaboratoryMenu" visible="false">
         <li class="a_overview" >
            <a href="#" class="dropdown-btn" id="app3">
                <i class="fas fa-flask"></i><span>&nbsp;&nbsp;&nbsp;LABORATORY</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container" >
                 <li id="labCategoryid" runat="server" class="li-10"><a href="/bcu/LabCategory.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Lab Category</a></li>
                <li id="labCategoryVid" runat="server" class="li-11"><a href="/bcu/labCategoryView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Lab Categories</a></li>
                 <li id="labInvestigationid" runat="server" class="li-12"><a href="/bcu/LabSubDetailAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Lab Investigation</a></li>
                <li id="labInvestigationVid" runat="server" class="li-13"><a href="/bcu/LabView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Lab Investigation Rec.</a></li>
                 <li id="labSpecimenid" runat="server" class="li-14"><a href="/bcu/LabSpecimenAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Lab Specimen</a></li>
                <li id="labSpecimenVid" runat="server" class="li-15"><a href="/bcu/LabSpecimenView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Lab Specimen Records</a></li>
                  <li id="labrequestid" runat="server" class="li-13"><a href="/bcu/labrequesttest.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Lab Request</a></li>
                <li class="li-13"><a href="/bcu/LabtestRequestView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Lab Request Records</a></li>
            </ul>
        </li>
    </ul>
        <hr runat="server" id="hrPharm" visible="false" />

     <ul runat="server" id="PharmacyMenu" visible="false">
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id ="app9">
                <i class="fas fa-pills"></i><span>&nbsp;&nbsp;PHARMACY</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container" >
                <li id="prescriptionid" runat="server" class="li-20"><a href="/bcu/PrescriptionAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Prescription</a></li>
                <li id="prescriptionvid" runat="server" class="li-21"><a href="/bcu/PrescriptionView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Prescription Record</a></li>
                 <li class="li-20"><a href="/bcu/DrugsAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Drug</a></li>
                <li class="li-21"><a href="/bcu/DrugsView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Drug Record</a></li>
                 <li class="li-18"><a href="/bcu/ItemAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Item</a></li>               
                <li class="li-19"><a href="/bcu/ItemView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Items Record</a></li> 
                 <li class="li-20"><a href="/bcu/StockItemListAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Stock Item</a></li>
                <li class="li-21"><a href="/bcu/StockOnHandV.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Stock Items</a></li>
                 <li id="reqid" runat="server" class="li-20"><a href="/bcu/RequisitionAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Requisition</a></li>
                <li class="li-21"><a href="/bcu/RequisitionView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Requisition Record</a></li>
            </ul>
        </li>
    </ul>
        <hr runat="server" id="hrPayment" visible="false" />

             <ul runat="server" visible="false" id="PaymentReceipt">
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id ="app7">
                <i class="fas fa-credit-card"></i><span>&nbsp;&nbsp;PAYMENT & RECEIPTS</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container"  >
              <li runat="server" id ="BillStatemId" visible="true" class="li-8"><a href="/bcu/PatientBillStatementDetailsView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Billing Statement Rec.</a></li>
               <li runat="server" id ="PaymentBillId" visible="false" class="li-18"><a href="/bcu/PaymentBill.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Payment Collection
                     &nbsp;&nbsp;&nbsp;&nbsp; </a></li>
                <li class="li-19"><a href="/bcu/PaymentView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Payment Collections
                    &nbsp;&nbsp;&nbsp;&nbsp; </a></li>

                  <li class="li-19"><a href="/Receipts/ReceiptHistory.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Receipt History
                    &nbsp;&nbsp;&nbsp;&nbsp; </a></li>

                 <li runat="server" id ="PaymentConsultId" visible="true" class="li-18"><a href="/Receipts/ConsultationReceipt.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Print Consultation Receipt
                     &nbsp;&nbsp;&nbsp;&nbsp; </a></li>
                <li runat="server" id ="PaymentReceiptId" visible="true" class="li-19"><a href="/Receipts/Receipt.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Print Other Payments Receipt
                    &nbsp;&nbsp;&nbsp;&nbsp; </a></li>
            </ul>
        </li>
    </ul>

        <hr runat="server" id="hrReport" visible="false" />
    
   
        <ul id="ReportId" runat="server" visible="false">
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id ="app13">
                <i class="fas fa-chart-bar"></i><span>&nbsp;&nbsp; REPORTS</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container">
                 <li class="li-18"><a href="/AA/PatientTreamentHistory.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Treament History </a></li>
                <li class="li-18"><a href="/AA/PatientBillStatementDetailsReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Patient Bill Statement </a></li>
                <li class="li-19"><a href="/AA/PatientBillStatementDetailsReportHMO.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Patient Bill Statement - HMO</a></li>
                 <li class="li-20"><a href="/AA/PatientFullReportHMO.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp; Detailed Bill Statement - HMO</a></li>                

                <li class="li-21"><a href="/AA/PatientPaymentReportA.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Payment Report</a></li>
                <li class="li-22"><a href="/AA/PatientPaymentReportAHMO.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Payment Report - HMO</a></li>
                <li class="li-24"><a href="/AA/ConsultancyFeeReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Consultation Fee Report</a></li>
                <li class="li-25"><a href="/AA/PatientRegistrationFeeReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Registration Fee Report</a></li>
                  <li class="li-26"><a href="/AA/BillingPaymentonDrugsReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Drugs Payment Report</a></li>
                 <li class="li-27"><a href="/AA/BillingPaymentonLabTestReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Lab Test Payment Report</a></li>
                <li class="li-24"><a href="/AA/VaccinationFeeReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Vaccination Fee Report</a></li>

                 <li class="li-23"><a href="/AA/PatientVisitationReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient Visitation Report</a></li>

                 <li class="li-23"><a href="/AA/PatientListReport.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Patient List Report</a></li>
                
            </ul>
        </li>
    </ul>

        <hr runat="server" id="hradmin" visible="false" />

    <ul id="adminUl" runat="server">
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id ="app4">
                <i class="fas fa-desktop"></i><span>&nbsp;&nbsp;ADMINISTRATION</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container">
                <li class="li-14"><a href="/bcu/HMOAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add HMO</a></li>
                <li class="li-15"><a href="/bcu/HMOView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View HMO(s) Record</a></li>
                  <li class="li-21"><a href="/bcu/SchemeCatAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add/View Scheme</a></li>
                <li class="li-14"><a href="/bcu/SupplierAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Supplier</a></li>
                <li class="li-15"><a href="/bcu/SupplierView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Supplier(s) Record</a></li>               
                 <li class="li-14"><a href="/bcu/AddWard.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Ward</a></li>
                <li class="li-15"><a href="/bcu/ViewWard.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Ward Record</a></li>
                 <li class="li-16"><a href="/bcu/pschange.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Reset User Password</a></li>
               <%-- <li class="li-17"><a href="/bcu/WorkHourView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;All Working Hour(s)</a></li>--%>
                 <li class="li-21"><a href="/bcu/ConsultationFeeAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Consultation Fee</a></li>
                 <li class="li-21"><a href="/bcu/ConsultationFeesView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Consultation Fees</a></li>
                  <li class="li-21"><a href="/bcu/ServiceChargeListAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Service charge List</a></li>
              
                 <li class="li-14"><a href="/bcu/ServiceChargeListView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Service charge List</a></li>
                <li class="li-14"><a href="/bcu/AuditTrailRecords.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Audit Trail</a></li>
            </ul>
        </li>
    </ul>

     <ul>
         <li class="a_overview">
            <a href="#" class="dropdown-btn" id ="app">
                <i class="fas fa-ambulance"></i><span>&nbsp;&nbsp;EMERGENCY CONTACT</span><i class="icon"></i> 
            </a> 
            <ul class="dropdown-container">
                 <li class="li-21"><a href="/bcu/EmergencyContactAdd.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;Add Emergency Contact</a></li>
                <li class="li-21"><a href="/bcu/EmergencyContactView.aspx"><i class="fa fa-circle-o"></i>&nbsp;&nbsp;View Emergency Contacts</a></li>                
            </ul>
        </li>
    </ul>
    </div>
</div>

<div id="main">
  <button class="openbtn" onclick="openNav()">
        <i class="bars"></i>
        <i class="bars"></i>
        <i class="bars"></i>
  </button>  
</div>

<script>
    function openNav() {
        document.getElementById("mySidebar").style.width = "250px";
        document.getElementById("main").style.marginLeft = "250px";
        document.getElementById("Mastercontent").style.marginLeft = "300px";
        document.querySelector(".searchBar").style.marginLeft = "280px";
    }

    function closeNav() {
        document.getElementById("mySidebar").style.width = "0";
        document.getElementById("main").style.marginLeft = "0";
        document.getElementById("Mastercontent").style.marginLeft = "30px";
        document.querySelector(".searchBar").style.marginLeft = "80px";
    }

    var dropdown = document.getElementsByClassName("dropdown-btn");
    var list = document.getElementsByClassName("dropdown-container");
    var listItem = list.children;
    var i, j;

    for (i = 0; i < dropdown.length; i++) {
        dropdown[i].addEventListener("click", function () {
            this.classList.toggle("active");
            var dropdownContent = this.nextElementSibling;
            if (dropdownContent.style.display === "block") {
                dropdownContent.style.display = "none";
                dropdownContent.style.transition = "5s";
            } else {
                
                dropdownContent.style.display = "block";
                dropdownContent.style.transition = "5s";
            }
        });
    }

    for (j = 0; j < listItem.length; j++) {
        listItem[j].addEventListener("click", function () {
            this.classList.add("activeli");
        });
    }
</script>
   