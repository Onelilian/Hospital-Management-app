using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class sideMenu_menu : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, edate, staffCat;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie loginCookie = Request.Cookies["UserInfo"];
        if (loginCookie != null)
        {
            int rid = Convert.ToInt32(loginCookie.Values["RoleId"]);
            string username = loginCookie.Values["EmployeeNumber"];
            string staffCat = loginCookie.Values["StaffCatDescr"];
            staffCat = loginCookie.Values["StaffCatDescr"];
            staffID = loginCookie.Values["StaffId"];
            StaffCatID = Convert.ToInt32(loginCookie.Values["StaffCatID"]);
            if (username != null )
            {
                
                if (rid > 2 ) 
                {
                    adminUl.Visible = false;
                    //addstafcatli.Visible = false;
                    viewstafcatli.Visible = false;
                    addstaffli.Visible = false;
                    viewstaffli.Visible = false;
                    ClearanceAddli.Visible = false;
                    Clearanceviewli.Visible = false;

                    PatientCatId.Visible = false;
                    PaymentReceipt.Visible = false;

                    if (rid == 5 || rid == 7 || rid == 8 || StaffCatID == 5) // Accountant,Billing Officer,Cash Point
                    {
                        HMOBilling.Visible = true;
                        HMOstaff.Visible = true;
                        PaymentBillId.Visible = true;
                    }


                }
                else if (rid <= 2) // Admin
                {
                    adminUl.Visible = false;
                    //addstafcatli.Visible = true;
                    viewstafcatli.Visible = true;
                    addstaffli.Visible = true;
                    viewstaffli.Visible = true;
                    ClearanceAddli.Visible = true;
                    //Clearanceviewli.Visible = false; 
                    MedDirPageId.Visible = true;

                    LaboratoryMenu.Visible = false;
                    PharmacyMenu.Visible = false;

                    PatientCatId.Visible = true;
                    PatientCatVId.Visible = true;
                    PaymentReceipt.Visible = true;
                    ReportId.Visible = true;

                    hrPayment.Visible = true;
                    hrReport.Visible = true;
                    hradmin.Visible = true;

                    if (rid == 1 || StaffCatID == 7) // Admin
                    {
                        HMOBilling.Visible = true;
                        HMOstaff.Visible = true;
                        PaymentBillId.Visible = true;
                        adminUl.Visible = true;
                        PaymentReceipt.Visible = true;
                        MedDirPageId.Visible = true;

                        // Lab Scientist
                        LaboratoryMenu.Visible = true;
                        labrequestid.Visible = true;
                        hrLab.Visible = true;

                        // Pharmacist
                        PharmacyMenu.Visible = true;
                        MedicalServicesMenu.Visible = true;
                        prescriptionid.Visible = true;
                        hrPharm.Visible = true;
                        consultHide.Visible = true;

                        // Nurse
                        ServicechargeAddId.Visible = true;
                        reqid.Visible = true;

                        fluidtypeid.Visible = true;
                        fluidtakeid.Visible = true;
                        nursetreatmentid.Visible = true;
                        nursetreatmentvid.Visible = true;
                        hrMedicalService.Visible = true;

                    }
                }

                if (StaffCatID != 1) // Doctor
                    {
                    labrequestid.Visible = false;
                   
                    }
                else if(StaffCatID == 1)
                {
                    AddVitaltHide.Visible = false;
                    AddPatienttHide.Visible = false;
                    consultHide.Visible = false;
                    nursetreatmentid.Visible = false;
                    ServicechargeAddId.Visible = false;
                }

                if (StaffCatID == 4) // Lab Scientist
                {
                    labrequestid.Visible = false;
                    LaboratoryMenu.Visible = true;
                    hrLab.Visible = true;
                    ReportId.Visible = true;
                    hrReport.Visible = true;

                    consultHide.Visible = false;
                    AddVitaltHide.Visible = false;
                    AddPatienttHide.Visible = false;
                    nursetreatmentid.Visible = false;

                    ServicechargeAddId.Visible = false;


                }

                if (StaffCatID == 3) // Pharmacist
                {
                    PharmacyMenu.Visible = true;
                    MedicalServicesMenu.Visible = true;
                    prescriptionid.Visible = true;
                    prescriptionid.Visible = true;
                    ReportId.Visible = true;
                    hrReport.Visible = true;

                    hrPharm.Visible = true;
                    consultHide.Visible = false;
                    AddVitaltHide.Visible = false;
                    AddPatienttHide.Visible = false;
                    nursetreatmentid.Visible = false;
                    ServicechargeAddId.Visible = false;

                }

                if (StaffCatID == 2) // Nurse
                {
                    PharmacyMenu.Visible = false;
                    MedicalServicesMenu.Visible = true;
                    ServicechargeAddId.Visible = true;
                    reqid.Visible = true;
                    prescriptionid.Visible = false;
                    prescriptionid.Visible = false;

                    fluidtypeid.Visible = true;
                    fluidtakeid.Visible = true;
                    nursetreatmentid.Visible = true;
                    nursetreatmentvid.Visible = true;
                    ReportId.Visible = true;
                    hrReport.Visible = true;

                    hrMedicalService.Visible = true;
                    consultHide.Visible = false;
                }
                

             
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('You are not allowed to view this page, Please login with valid credentials to proceed otherwise contact the administrator..');window.location='/Login';</script>");
            }
        }
    }
}