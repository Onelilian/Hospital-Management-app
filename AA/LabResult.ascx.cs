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

            if (ReqDate != null)
            {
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
                var ta = (from i in db.LabTestRequests
                          join pt in db.Patients on i.PatientId equals pt.PatientId
                          where i.PatientId == Pid 
                          && i.RequestDate == ReqDate
                          && i.PatientVisitRecordId == PidVId
                          select i).Take(1).SingleOrDefault();

                lblDate.Text = ta.RequestDate;
                lblName.Text = ta.Patient.FirstName + " " + ta.Patient.LastName; // Patient's Name
                
                string Diagnosis = string.Empty, FilmComment = string.Empty;


                var t = (from k in db.LabTestRequests
                         join pt in db.Patients on k.PatientId equals pt.PatientId
                         join d in db.LaboratoryNames on k.LaboratoryNameId equals d.LaboratoryNameId
                         where k.PatientId == Pid
                         && k.RequestDate == ReqDate
                         && k.PatientVisitRecordId == PidVId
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
                    int count = 0;
                    foreach (var ka in t)
                    {
                        count = count + 1;
                        Diagnosis = Diagnosis + count+ ": " + ka.LaboratoryName1 + "<br/>";
                        FilmComment = FilmComment + ka.LaboratoryName1 + ": " + ka.LabTechnicianRemark + "<br/>";

                        var sub = (from u in db.LabTestRequestDetails
                                   join m in db.LaboratoryNameSubDetails on u.LaboratoryNameSubDetailID equals m.LaboratoryNameSubDetailID
                                 where u.LabTestRequestId == ka.LabTestRequestId
                                 select new 
                                 {
                                 u.ResultValue,
                                 u.PatientId,
                                 m.LaboratoryNameSubDetail1,
                                 m.LaboratoryNameSubDetailID,
                                 u.TestResult
                                 
                                 }).Distinct().ToList();
                        foreach (var k in sub)
                        {
                            string LabTestName = k.LaboratoryNameSubDetail1.ToUpper();

                            if (LabTestName.Contains("HAEMOGLOBIN"))
                                txtHaemoglobin.Text = k.ResultValue;// used to strore result..
                            if (LabTestName.Contains("HAEMATOCRIT"))
                                txtHaematocrit.Text = k.ResultValue;
                            if (LabTestName.Contains("WBC COUNT"))
                                txtWBC.Text = k.ResultValue;
                            if (LabTestName.Contains("NEUTROPHILS"))
                                txtNeutrophils.Text = k.ResultValue;
                            if (LabTestName.Contains("LYMPHOTCYTES"))
                                txtLymphocytes.Text = k.ResultValue;
                            if (LabTestName.Contains("MID"))
                                txtMID.Text = k.ResultValue;
                            if (LabTestName.Contains("RBC COUNT"))
                                txtRBCCount.Text = k.ResultValue;
                            if (LabTestName.Contains("PLATELET COUNT"))
                                txtPlatelet.Text = k.ResultValue;
                            if (LabTestName.Contains("MCH"))
                                txtMCH.Text = k.ResultValue;
                            if (LabTestName.Contains("MCHC"))
                                txtMCHC.Text = k.ResultValue;
                            if (LabTestName.Contains("ESR"))
                                txtESR.Text = k.ResultValue;
                            if (LabTestName.Contains("RETICS COUNT"))
                                txtReticsCount.Text = k.ResultValue;
                            if (LabTestName.Contains("CSF Protein"))
                                txtCSFProtein.Text = k.ResultValue;
                            if (LabTestName.Contains("CSF"))
                                txtCSF.Text = k.ResultValue;
                            if (LabTestName.Contains("C-REACTIVE PROTEIN"))
                                txtCReactiveProtein.Text = k.ResultValue;
                            if (LabTestName.Contains("HB GENOTYPE"))
                                txtHBGenotype.Text = k.ResultValue;
                            if (LabTestName.Contains("BLOOD GROUP"))
                                txtBloodGroup.Text = k.ResultValue;
                            if (LabTestName.Contains("MICROFILARIA"))
                                txtMicroFilia.Text = k.ResultValue;
                            if (LabTestName.Contains("VDRL"))
                                txtVDRL.Text = k.ResultValue;
                            if (LabTestName.Contains("TB"))
                                txtTB.Text = k.ResultValue;
                            if (LabTestName.Contains("HCV"))
                                txtHCV.Text = k.ResultValue;
                            if (LabTestName.Contains("URINE TEST"))
                                txtPregnancyBlood.Text = k.ResultValue;
                            if (LabTestName.Contains("PRGNANCY BLOOD"))
                                txtPregnancyBlood.Text = k.ResultValue;
                            if (LabTestName.Contains("HIV"))
                                txtHIV12Screening.Text = k.ResultValue;
                            if (LabTestName.Contains("HBSAG"))
                                txtHbsAgScreening.Text = k.ResultValue;
                            if (LabTestName.Contains("BLEEDING TIME"))
                                txtBleedingTime.Text = k.ResultValue;
                            if (LabTestName.Contains("CLOTHING TIME"))
                                txtClothingTime.Text = k.ResultValue;
                            if (LabTestName.Contains("PROTHROMBIN TIME"))
                                txtProthrombinTime.Text = k.ResultValue;
                            if (LabTestName.Contains("PTTK"))
                                txtPTTK.Text = k.ResultValue;
                            if (LabTestName.Contains("H-PYLORIC"))
                                txtHPyloric.Text = k.ResultValue;
                            if (LabTestName.Contains("INDIRECT COMB"))
                                txtIndirectComb.Text = k.ResultValue;
                            if (LabTestName.Contains("DIRECT COMB"))
                                txtDirectComb.Text = k.ResultValue;
                            if (LabTestName.Contains("RHEUMATOID FACTOR"))
                                txtRheumatoidFactor.Text = k.ResultValue;
                            if (LabTestName.Contains("HBAIC"))
                                txtHBAIC.Text = k.ResultValue;
                            if (LabTestName.Contains("MP"))
                                txtMP.Text = k.ResultValue;

                            if (LabTestName.Contains("BICARBONATE"))
                            {
                                txtBicarbonate.Text = k.ResultValue;
                            }

                            if (LabTestName.Contains("POTASSIUM"))
                            {
                               txtPotassium.Text = k.ResultValue;
                            }

                            if (LabTestName.Contains("SODIUM"))
                            {
                                txtSodium.Text = k.ResultValue;
                            }

                            if (LabTestName.Contains("CHLORIDE"))
                            {
                                txtChloride.Text = k.ResultValue;
                            }

                            if (LabTestName.Contains("CREATININE"))
                            {
                                txtCreatinine.Text = k.ResultValue;
                            }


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
                    }

                    lblDiagnosis.Text = Diagnosis.TrimEnd();
                    txtFilmComment.Text = FilmComment.TrimEnd();

                }
                else
                {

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