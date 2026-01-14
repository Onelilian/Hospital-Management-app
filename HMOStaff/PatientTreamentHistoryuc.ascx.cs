using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class includeadm_PatientTreamentHistoryuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId, patid, edate;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    TextBox1.BackColor = System.Drawing.Color.White;
                    TextBox2.BackColor = System.Drawing.Color.White;
                    TextBox3.BackColor = System.Drawing.Color.White;
                    // getData();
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

    void getPatientHistoryModal(int? id, int? pvId)
    {

        try
        {
            var pvs = (from a in db.PatientVisitRecords                   
                     orderby a.PatientVisitRecordId descending
                     where a.PatientId == id 
                     select new
                     {
                         PatientName = getPatientName(a.PatientId),
                         PatientVisitDesc = a.Description,
                         a.VisitDate,
                         a.CreatedDate,
                         a.PatientVisitRecordId,
                         a.PatientId

                     }).Distinct().ToList();
            if (pvs.Count() > 0)
            {
                Repeater1.DataSource = pvs;
                Repeater1.DataBind();
                PatientHisDiv.Visible = true;
                HideMedicalDetails.Visible = true;

                foreach (RepeaterItem ri in Repeater1.Items)
                {
                    HiddenField hidePatientVisitationId = (HiddenField)ri.FindControl("hidePatientVisitationId");
                    LinkButton lblPatientVisitDesc = (LinkButton)ri.FindControl("lblPatientVisitDesc");

                    HtmlGenericControl ComplaintHisDiv = (HtmlGenericControl)ri.FindControl("ComplaintHisDiv");
                    HtmlGenericControl TreatmentHisDiv = (HtmlGenericControl)ri.FindControl("TreatmentHisDiv");
                    HtmlGenericControl LabHisDiv = (HtmlGenericControl)ri.FindControl("LabHisDiv");
                    HtmlGenericControl PrescriptionHisDiv = (HtmlGenericControl)ri.FindControl("PrescriptionHisDiv");

                    DataList dlComplaintPatientHistory = (DataList)ri.FindControl("dlComplaintPatientHistory");
                    DataList dlTreatmentPatientHistory = (DataList)ri.FindControl("dlTreatmentPatientHistory");
                    ListView dlLabPatientHistory = (ListView)ri.FindControl("dlLabPatientHistory");
                    ListView dlPrescriptionPatientHistory = (ListView)ri.FindControl("dlPrescriptionPatientHistory");


                    pvId = Convert.ToInt32(hidePatientVisitationId.Value);
                    string VisitDesc = lblPatientVisitDesc.Text;
                    lblPatientVisitDesc.Text = VisitDesc.Replace("_", "-");


                    try
                    {

                     var s = (from a in db.PatientComplains
                     join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId            
                     where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                     && a.PatientVisitRecordId == pvId
                     orderby a.ComplainId descending
                     select new
                     {
                         PatientName = getPatientName(a.PatientId),
                         StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                         PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                         a.ComplainDate,
                         Complaints = a.ComplainsDesc,
                         a.ComplainsDescSecond,
                         a.DiagnosisNote,
                         vs.VisitDate,
                         a.CreatedDate,
                         a.ComplainId,

                     }).Distinct().ToList();
                        if (s.Count() > 0)
                        {
                            dlComplaintPatientHistory.DataSource = s;
                            dlComplaintPatientHistory.DataBind();
                            ComplaintHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;

                        }
                        else
                        {
                            dlComplaintPatientHistory.DataSource = null;
                            dlComplaintPatientHistory.DataBind();
                            ComplaintHisDiv.Visible = false;
                        }

                        var pc = (from a in db.Prescriptions
                                  join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                  join pay in db.PatientBillStatementDetails on a.DrugId equals pay.ID into pa
                                  orderby a.PrescriptionId descending
                                  from pp in pa.DefaultIfEmpty()
                                  where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                    && a.PatientVisitRecordId == pvId
                                    && a.DrugId == pp.ID && pp.BillingTypeId == 102
                                  select new
                                  {
                                      PatientName = getPatientName(a.PatientId),
                                      StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                      PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                      a.PrescriptionId,
                                      a.PrescribedBy,
                                      a.NoOfPrescription,
                                      a.PrescriptionDate,
                                      Prescription = a.Drugs,
                                      DrusDescription = a.Drug.DrugDescription,
                                      Doctor = getStaffName(a.PrescribedBy),
                                      vs.VisitDate,
                                      a.CreatedDate,
                                      pp.PaymentStatus
                                  }).Distinct().ToList();
                        if (pc.Count() > 0)
                        {
                            dlPrescriptionPatientHistory.DataSource = pc;
                            dlPrescriptionPatientHistory.DataBind();
                            PrescriptionHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;

                            StringBuilder sb = new StringBuilder();
                            sb.Append(@"<script language='javascript'>");
                            sb.Append(@"$('#popupx').modal('show');");
                            sb.Append(@"</script>");
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);
                        }
                        else
                        {
                            var pac = (from a in db.Prescriptions
                                       join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                       where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                       && a.PatientVisitRecordId == pvId
                                       orderby a.PrescriptionId descending                                       
                                       select new
                                       {
                                           PatientName = getPatientName(a.PatientId),
                                           StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                           PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                           a.PrescriptionId,
                                           a.PrescribedBy,
                                           a.NoOfPrescription,
                                           a.PrescriptionDate,
                                           Prescription = a.Drugs,
                                           DrusDescription = a.Drug.DrugDescription,
                                           Doctor = getStaffName(a.PrescribedBy),
                                           vs.VisitDate,
                                           a.CreatedDate,
                                           PaymentStatus = "Payment not found!"
                                       }).Distinct().ToList();
                            if (pac.Count() > 0)
                            {
                                dlPrescriptionPatientHistory.DataSource = pac;
                                dlPrescriptionPatientHistory.DataBind();
                                PrescriptionHisDiv.Visible = true;
                                HideMedicalDetails.Visible = true;
                            }
                            else
                            {
                                dlPrescriptionPatientHistory.DataSource = null;
                                dlPrescriptionPatientHistory.DataBind();
                                PrescriptionHisDiv.Visible = false;
                            }
                        }

                    }
                    catch (Exception p)
                    {

                    }

                    try
                    {
                        var tm = (from a in db.Treatments
                                  join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                  where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                  && a.PatientVisitRecordId == pvId
                                  orderby a.TreatmentId descending                                  
                                  select new
                                  {
                                      PatientName = getPatientName(a.PatientId),
                                      StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                      PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                      TreatmentDesc = a.TreatmentDescr,
                                      a.TreatmentDescrSecond,
                                      Doctor = getStaffName(a.TreatedBy),
                                      vs.VisitDate,
                                      a.CreatedDate,
                                      a.TreatmentId,

                                  }).Distinct().ToList();
                        if (tm.Count() > 0)
                        {
                            dlTreatmentPatientHistory.DataSource = tm;
                            dlTreatmentPatientHistory.DataBind();
                            TreatmentHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;
                        }
                        else
                        {
                            dlTreatmentPatientHistory.DataSource = null;
                            dlTreatmentPatientHistory.DataBind();
                            TreatmentHisDiv.Visible = false;
                        }

                    }
                    catch (Exception p)
                    {

                    }

                    try
                    {
                        var lab = (from a in db.LabTestRequests
                                   join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                   join pay in db.PatientBillStatementDetails on a.LaboratoryNameId equals pay.ID 
                                   join f in db.LaboratoryNames on a.LaboratoryNameId equals f.LaboratoryNameId
                                   where a.PatientVisitRecordId == vs.PatientVisitRecordId
                                       && a.PatientId == id  && a.PatientVisitRecordId == pvId
                                       && a.LaboratoryNameId == pay.ID && pay.BillingTypeId == 100
                                       && a.PatientVisitRecordId == pay.PatientVisitRecordId
                                   orderby a.LabTestRequestId descending
                                
                                   select new
                                   {
                                       PatientName = getPatientName(a.PatientId),
                                       StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                       PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                       TreatmentDesc = a.SpecimenDescr,
                                       Labtestname = a.LaboratoryNameId,
                                       LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                                       a.RequestedDoctorId,
                                       Testresult = a.UploadUrl2,
                                       Doctor = getStaffName(a.RequestedDoctorId),
                                       vs.VisitDate,
                                       a.CreatedDate,
                                       a.LabTestRequestId,
                                       pay.PaymentStatus
                                   }).Distinct().ToList();
                        if (lab.Count() > 0)
                        {
                            dlLabPatientHistory.DataSource = lab;
                            dlLabPatientHistory.DataBind();
                            LabHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;
                        }
                        else
                        {
                            var laba = (from a in db.LabTestRequests
                                        join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId                                       
                                        where a.PatientVisitRecordId == vs.PatientVisitRecordId
                                            && a.PatientId == id && a.PatientVisitRecordId == pvId
                                        orderby a.LabTestRequestId descending
                                        select new
                                        {
                                            PatientName = getPatientName(a.PatientId),
                                            StaffName = getStaffName(a.RequestedDoctorId),
                                            PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + getStaffName(a.RequestedDoctorId),
                                            TreatmentDesc = a.SpecimenDescr,
                                            Labtestname = a.LaboratoryNameId,
                                            LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                                            a.RequestedDoctorId,
                                            Testresult = a.UploadUrl2,
                                            Doctor = getStaffName(a.RequestedDoctorId),
                                            vs.VisitDate,
                                            a.CreatedDate,
                                            a.LabTestRequestId,
                                            PaymentStatus = "Payment not found!"
                                        }).Distinct().ToList();
                            if (laba.Count() > 0)
                            {
                                dlLabPatientHistory.DataSource = laba;
                                dlLabPatientHistory.DataBind();
                                LabHisDiv.Visible = true;
                                HideMedicalDetails.Visible = true;
                            }
                            else
                            {
                                dlLabPatientHistory.DataSource = null;
                                dlLabPatientHistory.DataBind();
                                LabHisDiv.Visible = false;
                            }
                        }
                    }
                    catch (Exception p)
                    {

                    }


                }
            }
            else
            {
               Repeater1.DataSource = null;
               Repeater1.DataBind();
               PatientHisDiv.Visible = false;
            }

        }
        catch (Exception p)
        {

        }


    }

    protected string getPatientName(int? id)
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
                 where i.StaffID == id
                 select i).Take(1).SingleOrDefault();
         if (p != null)
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }
    protected string getStaffNameS(string id)
    {
        string sname = string.Empty;
        int sid = Convert.ToInt32(id);

        var p = (from i in db.Staffs
                 where i.StaffID == sid
                 select i).Take(1).SingleOrDefault();
        if (p != null)
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

   
    protected void Submit(object sender, EventArgs e)
    {
        
            string StaffName = Request.Form[txtSearchDate.UniqueID];
            int PatientID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            edate = DateTime.Now.ToString("yyyy-MM-dd");
            if (!string.IsNullOrEmpty(txtSearchDate.Text))
                edate = txtSearchDate.Text;


            var pvs = (from s in db.PatientVisitRecords
                       where s.PatientId == PatientID 
                       //&& s.VisitDate == edate
                       select new
                       {
                           s.Description,
                           s.PatientId,
                           s.PatientVisitRecordId
                       }).Take(1).SingleOrDefault();
            if (pvs != null)
            {
                int PatId = Convert.ToInt32(pvs.PatientId);
                int PatVid = Convert.ToInt32(pvs.PatientVisitRecordId);

                getPatientHistoryModal(PatId, PatVid);
            }


        try
        {
            var y = from i in db.PatientPastHistories
                    join p in db.Patients on i.PatientId equals p.PatientId
                    where i.PatientId == PatientID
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

        }
        catch (Exception p)
        {

        }
                
               
       
    }
}