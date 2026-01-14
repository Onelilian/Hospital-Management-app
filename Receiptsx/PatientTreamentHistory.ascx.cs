using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientTreamentHistory : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId, patid;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Error encountered while loading page.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var s = from a in db.PatientComplains
                    join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId

                    join m in db.Treatments on a.PatientVisitRecordId equals m.PatientVisitRecordId into b
                    join k in db.LabTestRequests on a.PatientVisitRecordId equals k.PatientVisitRecordId into c
                    join p in db.Prescriptions on a.PatientVisitRecordId equals p.PatientVisitRecordId into d
                    
                    //where a.PatientId == 
                    orderby a.ComplainId descending
                    from ba in b.DefaultIfEmpty()
                    from ca in c.DefaultIfEmpty()
                    from da in d.DefaultIfEmpty()
                    select new
                    {
                        PatientName = getPatientName(a.Patient.PatientId),
                        StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                        PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                        a.ComplainDate,
                        Complaints = a.ComplainsDesc,
                        a.ComplainsDescSecond,
                        TreatmentDesc = ba.TreatmentDescr,
                        ba.TreatmentDescrSecond,
                        Labtestname = ca.LaboratoryNameId,
                        LaboratorySpecimen = ca.LaboratorySpecimen.LaboratorySpecimenDesc,
                        ca.RequestedDoctorId,
                        Testresult = ca.UploadUrl2,
                        Prescription = da.Drugs,
                        DrugsName =  da.Drug.DrugDescription,
                       // Doctor = getStaffName(da.PrescribedBy),
                        vs.VisitDate,
                        a.CreatedDate,
                        a.ComplainId,
                        
                    };
            if (s.Count() > 0)
            {
                dlPatientHistory.DataSource = s;
                dlPatientHistory.DataBind();
            }
            else
            {
                string Message = "No patient complain record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");

                dlPatientHistory.DataSource = null;
                dlPatientHistory.DataBind();
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(p.MidleName))
        {
            sname = p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else if (!string.IsNullOrEmpty(p.Title))
        {
            sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

    protected string getStaffName(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Staffs
                 join u in db.Prescriptions on i.StaffID equals u.PrescribedBy
                 where u.PrescribedBy == id
                 select i).SingleOrDefault();
         if (p != null)
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

   
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var y = from i in db.PatientPastHistories
                    join p in db.Patients on i.PatientId equals p.PatientId
                    where i.PatientId == StaffID
                    select new
                    {
                        ContactName = getPatientName(p.PatientId),
                        i.PatientPastMedicationId,
                        i.PastHospitalAdmission,
                        i.Alcohol,
                        i.Asthma,
                        i.COPD,
                        i.Epilepsy,
                        i.HBP,
                        i.KnownAlergy,
                        i.OperationSurgery,
                        i.Others
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
                pastmedicalhistoryid.Visible = true;
            }
            else
            {
                string Message = "No patient past medical history found.";
                MessageLabel.Text = Message;
                MessageLabel.Visible = true;
                pastmedicalhistoryid.Visible = false;
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }

           var s = (from a in db.PatientComplains
                    join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                    join m in db.Treatments on a.PatientVisitRecordId equals m.PatientVisitRecordId into b
                    join k in db.LabTestRequests on a.PatientVisitRecordId equals k.PatientVisitRecordId into c
                    join p in db.Prescriptions on a.PatientVisitRecordId equals p.PatientVisitRecordId into d
                    where a.PatientId == StaffID
                    orderby a.ComplainId descending
                    from ba in b.DefaultIfEmpty()
                    from ca in c.DefaultIfEmpty()
                    from da in d.DefaultIfEmpty()
                    select new
                    {
                        PatientName = getPatientName(a.Patient.PatientId),
                        StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                        PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                        a.ComplainDate,
                        Complaints = a.ComplainsDesc,
                        TreatmentDesc = ba.TreatmentDescr,
                        Labtestname = ca.LaboratoryNameId,
                        LaboratorySpecimen = ca.LaboratorySpecimen.LaboratorySpecimenDesc,
                        ca.RequestedDoctorId,
                        Testresult = ca.UploadUrl2,
                        Prescription = da.Drugs,
                        DrugsName =  da.Drug.DrugDescription,
                       // Doctor = getStaffName(da.PrescribedBy),
                        vs.VisitDate,
                        a.CreatedDate,
                        a.ComplainId
                    }).Distinct();
            if (s.Count() > 0)
            {
                dlPatientHistory.DataSource = s;
                dlPatientHistory.DataBind();

                var q = (from sa in db.Patients
                         where sa.PatientId == StaffID
                         select sa).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                string Message = "No patient treatment history records found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                dlPatientHistory.DataSource = null;
                dlPatientHistory.DataBind();
            }

                
               
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}