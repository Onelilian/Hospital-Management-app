using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
public partial class include_LabResult : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["Pid"] != null)
                {
                    int Pid = Convert.ToInt32((string)Page.Request["Pid"]);
                    string ReqDate = (string)this.Page.Request["Reqdate"];
                    int PidVId = Convert.ToInt32((string)this.Page.Request["PatVId"]);

                    var n = from a in db.Patients
                            where a.PatientId == Pid
                            select new
                            {
                                Name = getPatientName(a.PatientId),
                                a.PatientId
                            };
                    if (n.Count() > 0)
                    {
                        ddlPatient.DataSource = n;
                        ddlPatient.DataTextField = "Name";
                        ddlPatient.DataValueField = "PatientId";
                        ddlPatient.DataBind();
                        ddlPatient.Items.Insert(0, "Select Patient");

                        ddlPatient.SelectedValue = Convert.ToString(Pid);
                    }

                    getModal(ReqDate, PidVId, Pid);

                }
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void getModal(string ReqDate, int PidVId, int Pid)
    {
        try
        {
            hideOtherResultBox.Visible = false;
            hideWIDALResult.Visible = false;

            var org = (from i in db.tblApplications
                       orderby i.ApplicationId descending
                       select i).Take(1).SingleOrDefault();

            if (org != null)
            {
                lblAppName.InnerText = org.ApplicationName.ToUpper();
                lblAddress.InnerText = org.Address;
                lblEmailWebsite.InnerText = "Website URL: " + org.WebsiteURL + ". Email Address: " + org.EmailAddress;
                lblTelephone.InnerText = org.Telephone;
            }
            if (ReqDate != null)
            {

                var ta = (from i in db.LabTestRequests
                          join pt in db.Patients on i.PatientId equals pt.PatientId
                          where i.PatientId == Pid
                          && i.RequestDate == ReqDate
                          && i.PatientVisitRecordId == PidVId
                          select i).Take(1).SingleOrDefault();

                lblDate.Text = ta.RequestDate;
                lblName.Text = ta.Patient.FirstName + " " + ta.Patient.LastName; // Patient's Name
                lblVisitationId.Text = PidVId.ToString();

                string Diagnosis = string.Empty, FilmComment = string.Empty;

                var t = (from k in db.LabTestRequests
                         join pt in db.Patients on k.PatientId equals pt.PatientId
                         join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                         where k.PatientId == Pid
                         && k.RequestDate == ReqDate
                         && k.PatientVisitRecordId == PidVId
                         && (k.LaboratoryNameId != 1003 && k.LaboratoryNameId != 1009 && k.LaboratoryNameId != 1027 && k.LaboratoryNameId != 1018 && k.LaboratoryNameId != 1002 && k.LaboratoryNameId != 1064)
                         select new
                         {
                             Name = getPatientName(k.Patient.PatientId),
                             k.LabCenterName,
                             k.LabSpecimenId,
                             k.LabTechnicianName,
                             k.LabTestRequestId,
                             k.SpecimenDescr,
                             k.ResultOutDate,
                             k.LaboratoryNameId,
                             k.LabTechnicianRemark,
                             k.Doc,
                             k.UploadUrl1,
                             k.UploadUrl2,
                             k.RequestedDoctorId,
                             d.LaboratoryName1,
                             k.LaboratorySpecimen.LaboratorySpecimenDesc

                         }).ToList();
                if (t.Count() > 0)
                {
                    lstTestRecord.DataSource = t;
                    lstTestRecord.DataBind();
                    hideOtherResultBox.Visible = true;

                    int count = 0;
                    foreach (var ka in t)
                    {
                        count = count + 1;

                        if (count < t.Count())
                        {
                            Diagnosis = Diagnosis + ka.LaboratoryName1 + ", ";
                        }
                        else
                        {
                            if (t.Count() > 1)
                                Diagnosis = Diagnosis + " AND " + ka.LaboratoryName1;
                            else
                                Diagnosis = Diagnosis + ka.LaboratoryName1;
                        }

                        string LabTestName = ka.LaboratoryName1.ToUpper();

                        var dob = (from b in db.Patients where b.PatientId == Pid select b).SingleOrDefault();

                        if (dob != null)
                        {
                            string dateb = dob.DOB;
                            string PatAge = CalculatePatientAge(dateb);
                            lblAge.Text = PatAge;

                            if (dob.Gender == "F")
                                lblSex.Text = "Female";
                            else
                                lblSex.Text = "Male";

                            lblFileNumber.Text = dob.ReferenceCardNumber;
                        }

                        DateTime edate = Convert.ToDateTime(ka.ResultOutDate);
                        lblDate.Text = string.Format("{0:D}", edate);

                        //Get Doctor's name
                        var doc = (from u in db.Staffs where u.StaffID == Convert.ToInt32(ka.RequestedDoctorId) select u).SingleOrDefault();
                        if (doc != null)
                        {
                            lblDoc.Text = doc.FirstName + " " + doc.LastName;
                        }
                    }

                    lblDiagnosis.Text = Diagnosis.TrimEnd();
                }

                //Check for WIDAL Result. I don't expect WIDAL Record for this patient visitation to be more than 1
                var tWidal = (from k in db.LabTestRequests
                              join pt in db.Patients on k.PatientId equals pt.PatientId
                              join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                              where k.PatientId == Pid
                              && k.RequestDate == ReqDate
                              && k.PatientVisitRecordId == PidVId
                              && k.LaboratoryNameId == 1003//WIDAL Record(s).
                              select k).ToList().Take(1).SingleOrDefault();

                if (tWidal != null)
                {
                    hideWIDALResult.Visible = true;

                    lblSalTyphiDORes.Text = tWidal.SalTyphiDORes;
                    lblSalTyphiDHRes.Text = tWidal.SalTyphiDHRes;

                    lblSalParatyphiAORes.Text = tWidal.SalParatyphiAORes;
                    lblSalParatyphiAHRes.Text = tWidal.SalParatyphiAHRes;

                    lblSalParatyphiBORes.Text = tWidal.SalParatyphiBORes;
                    lblSalParatyphiBHRes.Text = tWidal.SalParatyphiBHRes;

                    lblSalParatyphiCORes.Text = tWidal.SalParatyphiCORes;
                    lblSalParatyphiCHRes.Text = tWidal.SalParatyphiCHRes;

                    if (!string.IsNullOrEmpty(tWidal.Culture))
                    {
                        hideWidalCulture.Visible = true;
                        lblWidalCulture.InnerHtml = tWidal.Culture;
                    }
                }

                //Check for Seminalysis Result.
                var othLabResSem = (from i in db.tblLabTestOtherResults
                                    join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                                    where i.PatientId == Pid
                              && k.RequestDate == ReqDate
                              && k.PatientVisitRecordId == PidVId
                                    && (i.LaboratoryNameId == 1009 || i.LaboratoryNameId == 1064)
                                    && (k.LaboratoryNameId == 1009 || i.LaboratoryNameId == 1064)
                                    select i).ToList();

                if (othLabResSem.Count() > 0)
                {
                    hideSemenAnalysisResult.Visible = true;

                    foreach (var rec in othLabResSem)
                    {
                        if (rec.SubTestName == "Time Produced")
                            txtTimeProduced.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Time Examined")
                            txtTimeExamined.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Volume")
                            txtVolume.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Color")
                            txtColor.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Liquification")
                            txtLiquification.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Viscosity")
                            txtViscosity.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Active")
                            txtActive.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Sluggish")
                            txtSluggish.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Non-Motile")
                            txtNonMotile.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "WBC")
                            txtWBC.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Yeast Cells")
                            txtYeastCells.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Morphology")
                            txtMorphology.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Number")
                            txtNumber.Text = rec.SubTestValue;
                    }

                    //Check for Culture.
                    var semCul = (from k in db.LabTestRequests
                                  join pt in db.Patients on k.PatientId equals pt.PatientId
                                  join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                                  where k.PatientId == Pid
                                  && k.RequestDate == ReqDate
                                  && k.PatientVisitRecordId == PidVId
                                  && (k.LaboratoryNameId == 1009 || k.LaboratoryNameId == 1064)
                                  select k).ToList().SingleOrDefault();
                    if (semCul != null)
                    {
                        if (!string.IsNullOrEmpty(semCul.Culture))
                        {
                            hideSemCulture.Visible = true;
                            lblSemAnalysisCulture.InnerHtml = semCul.Culture;
                        }
                    }
                }


                var othLabRes = (from i in db.tblLabTestOtherResults
                                 join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                                 where i.PatientId == Pid
                           && k.RequestDate == ReqDate
                           && k.PatientVisitRecordId == PidVId
                                 && i.LaboratoryNameId == 1027
                                 && k.LaboratoryNameId == 1027
                                 select i).ToList();

                if (othLabRes.Count() > 0)
                {
                    hideLFTResult.Visible = true;

                    foreach (var rec in othLabRes)
                    {
                        if (rec.SubTestName == "SGOT")
                            txtSGOT.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "SGPT")
                            txtSGPT.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Total Billirubin")
                            txtTotalBillirubin.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Direct Billirubin")
                            txtDirectBillirubin.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Alkaline Phosphate")
                            txtAlkalinePhosphate.Text = rec.SubTestValue;
                    }

                    //Check for LFT Culture.
                    var lftCul = (from k in db.LabTestRequests
                                  join pt in db.Patients on k.PatientId equals pt.PatientId
                                  join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                                  where k.PatientId == Pid
                                  && k.RequestDate == ReqDate
                                  && k.PatientVisitRecordId == PidVId
                                  && k.LaboratoryNameId == 1027
                                  select k).ToList().SingleOrDefault();
                    if (lftCul != null)
                    {
                        if (!string.IsNullOrEmpty(lftCul.Culture))
                        {
                            hideLFTCulture.Visible = true;
                            lblLFTCulture.InnerHtml = lftCul.Culture;
                        }
                    }
                }

                var othLabResSER = (from i in db.tblLabTestOtherResults
                                    join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                                    where i.PatientId == Pid
                              && k.RequestDate == ReqDate
                              && k.PatientVisitRecordId == PidVId
                                    && i.LaboratoryNameId == 1018
                                    && k.LaboratoryNameId == 1018
                                    select i).ToList();

                if (othLabResSER.Count() > 0)
                {
                    hideSERUrea.Visible = true;

                    foreach (var rec in othLabResSER)
                    {
                        if (rec.SubTestName == "Electrolyte")
                            txtElectrolyte.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Urea")
                            txtUrea.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Creatinine")
                            txtCreatinine.Text = rec.SubTestValue;
                    }

                    //Check for SER Urea Culture.
                    var serUrCul = (from k in db.LabTestRequests
                                  join pt in db.Patients on k.PatientId equals pt.PatientId
                                  join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                                  where k.PatientId == Pid
                                  && k.RequestDate == ReqDate
                                  && k.PatientVisitRecordId == PidVId
                                  && k.LaboratoryNameId == 1018
                                  select k).ToList().SingleOrDefault();
                    if (serUrCul != null)
                    {
                        if (!string.IsNullOrEmpty(serUrCul.Culture))
                        {
                            hideSERUreaCulture.Visible = true;
                            lblSERUreaCulture.InnerHtml = serUrCul.Culture;
                        }
                    }
                }

                var othLabResFBC = (from i in db.tblLabTestOtherResults
                                    join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                                    where i.PatientId == Pid
                              && k.RequestDate == ReqDate
                              && k.PatientVisitRecordId == PidVId
                                    && i.LaboratoryNameId == 1002
                                    && k.LaboratoryNameId == 1002
                                    select i).ToList();

                if (othLabResFBC.Count() > 0)
                {
                    hideFBCResult.Visible = true;

                    foreach (var rec in othLabResFBC)
                    {
                        if (rec.SubTestName == "PCV")
                            txtFBCPCV.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "HB")
                            txtFBCHB.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "WBC (T)")
                            txtWBCT.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Neutrophil")
                            txtNeutrophil.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Lymphocyte")
                            txtLymphocyte.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Eosinophil")
                            txtEosinophil.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Monocytes")
                            txtMonocytes.Text = rec.SubTestValue;
                        else if (rec.SubTestName == "Basophils")
                            txtBasophils.Text = rec.SubTestValue;
                    }

                    //Check for FBC Culture.
                    var fbcCul = (from k in db.LabTestRequests
                                    join pt in db.Patients on k.PatientId equals pt.PatientId
                                    join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                                    where k.PatientId == Pid
                                    && k.RequestDate == ReqDate
                                    && k.PatientVisitRecordId == PidVId
                                    && k.LaboratoryNameId == 1002
                                  select k).ToList().SingleOrDefault();
                    if (fbcCul != null)
                    {
                        if (!string.IsNullOrEmpty(fbcCul.Culture))
                        {
                            hideFBCCulture.Visible = true;
                            lblFBCCulture.InnerHtml = fbcCul.Culture;
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            string Message = "Unable to contact database, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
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


    private string CalculatePatientAge(string DOBx)
    {
        DateTime Dob = Convert.ToDateTime(DOBx);

        DateTime Now = DateTime.Now;
        int Years = new DateTime(DateTime.Now.Subtract(Dob).Ticks).Year - 1;
        DateTime PastYearDate = Dob.AddYears(Years);
        int Months = 0;
        string Age = string.Empty;
        for (int i = 1; i <= 12; i++)
        {
            if (PastYearDate.AddMonths(i) == Now)
            {
                Months = i;
                break;
            }
            else if (PastYearDate.AddMonths(i) >= Now)
            {
                Months = i - 1;
                break;
            }
        }
        int Days = Now.Subtract(PastYearDate.AddMonths(Months)).Days;
        Age = Years.ToString();

        return Age;
    }

}