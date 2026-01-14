using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class Reports_PatientFullReportHMO : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {
          

            try
            {
                
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        if (!IsPostBack)
                        {
                            StartDateTextBox.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
                            EndDateTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");

                            var sch = (from f in db.SchemePriceCategories
                                       join k in db.HMOs on f.SchemeName equals k.HMOName
                                       select new
                                       {
                                           f.SchemeName,
                                           k.HMOID
                                       });
                            if (sch.Count() > 0)
                            {
                                ddlSchemeName.DataSource = sch;
                                ddlSchemeName.DataTextField = "SchemeName";
                                ddlSchemeName.DataValueField = "HMOID";
                                ddlSchemeName.DataBind();
                                ddlSchemeName.Items.Add(new ListItem("All TPA/HMO", "1"));
                                ddlSchemeName.Items.Add(new ListItem("Select TPA/HMO", "0"));
                            }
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
                    //getData();
                }
                    }
                    else
                    {
                        Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='/Login';</script>");
                    }
                
            }
            catch (Exception s)
            {
                string Message = "Unable to load page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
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

    void getPatientHistoryModal()
    {

            Page.Title = txtSearch.Text + " CURRENT TREATMENT DETAILS - " + DateTime.Now.Date.ToString("yyyy-MM-dd");

            //if (!string.IsNullOrEmpty(hfStaffId.Value))
            //{
                DateTime currDate = DateTime.Now.Date;

                //FILTER BY CUSTOMER NAME, START AND END DATE
                if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
                {
                    DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                    DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                    var itm = (from i in db.PatientVisitRecords
                               join pr in db.PatientComplains on i.PatientId equals pr.PatientId
                               join pt in db.Patients on i.PatientId equals pt.PatientId
                               join h in db.PatientTPAHMOs on pt.PatientId equals h.PatientId
                               join j in db.SchemePriceCategories on pt.PatientSchemeId equals j.SchemePriceCategoryId
                               where pt.PatientId == h.PatientId 
                               && i.PatientId == pr.PatientId && i.PatientVisitRecordId == pr.PatientVisitRecordId
                               && h.HMOID == Convert.ToInt32(ddlSchemeName.SelectedValue)
                                && Convert.ToDateTime(i.VisitDate) >= Startdate
                                && (Convert.ToDateTime(i.VisitDate) <= EndDate)
                               //&& h.PatientId == Convert.ToInt32(hfStaffId.Value) 
                                && pt.PatientSchemeId > 0 && pt.PatientSchemeId == j.SchemePriceCategoryId
                               orderby i.PatientVisitRecordId ascending
                               select new
                               {
                                   i.PatientVisitRecordId,
                                   Name = getPatientName(i.PatientId),
                                   PatientScheme = j.SchemeName,
                                   i.PatientId,
                                   i.VisitDate,
                                 HMOTreatmentCode = i.HMOTreatmentCode,
                                   j.SchemeName,
                                   GenderAge = pt.Gender,
                                   DOB = pt.DOB
                               }).Distinct();
                    if (itm.Count() > 0)
                    {
                        Repeater1.DataSource = itm;
                        Repeater1.DataBind();

                        string pdob = string.Empty, gender = string.Empty;

                        foreach (RepeaterItem ri in Repeater1.Items)
                        {
                            LinkButton lblPatient = (LinkButton)ri.FindControl("lblPatient");
                            int id = Convert.ToInt32(lblPatient.CommandArgument);
                            HiddenField PatientVisitRecordIdx = (HiddenField)ri.FindControl("PatientVisitRecordIdx");
                            int pvId = Convert.ToInt32(PatientVisitRecordIdx.Value);
                            LinkButton LinkButton4 = (LinkButton)ri.FindControl("LinkButton4");
                            HiddenField hfDOB = (HiddenField)ri.FindControl("hfDOB");
                            gender = LinkButton4.Text;

                            pdob = hfDOB.Value;
                            string Patdob = CalculatePatientAge(pdob);
                            int PatAge = Convert.ToInt32(Patdob);

                            LinkButton4.Text = gender +  " - AGE: " + Convert.ToString(PatAge);

                            //DateTime edate = Convert.ToDateTime(LinkButton1.Text);
                            //HtmlGenericControl titleDiv = (HtmlGenericControl)ri.FindControl("titleDiv");

                            DataList dlComplaintPatientHistory = (DataList)ri.FindControl("dlComplaintPatientHistory");
                            HtmlGenericControl ComplaintHisDiv = (HtmlGenericControl)ri.FindControl("ComplaintHisDiv");

                            DataList dlTreatmentPatientHistory = (DataList)ri.FindControl("dlTreatmentPatientHistory");
                            HtmlGenericControl TreatmentHisDiv = (HtmlGenericControl)ri.FindControl("TreatmentHisDiv");


                            ListView dlLabPatientHistory = (ListView)ri.FindControl("dlLabPatientHistory");
                            HtmlGenericControl LabHisDiv = (HtmlGenericControl)ri.FindControl("LabHisDiv");
                            HtmlGenericControl titleLaboratory = (HtmlGenericControl)ri.FindControl("titleLaboratory");

                            ListView dlPrescriptionPatientHistory = (ListView)ri.FindControl("dlPrescriptionPatientHistory");
                            HtmlGenericControl PrescriptionHisDiv = (HtmlGenericControl)ri.FindControl("PrescriptionHisDiv");

                            try
                            {

                                var s = (from a in db.PatientComplains
                               join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                    //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b           
                                         // from ba in b.DefaultIfEmpty()
                                         where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                       && a.PatientVisitRecordId == pvId
                                         //&& (ba.Main_PatientVisitRecordId == pvId)
                                         orderby a.ComplainId descending
                                         select new
                                         {
                                             PatientName = getPatientName(a.PatientId),
                                             StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                             PatientVisitDesc = vs.Description.Replace("_", " ") + " - Seen by  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                             a.ComplainDate,
                                             Complaints = a.ComplainsDesc,
                                             a.ComplainsDescSecond,
                                             vs.VisitDate,
                                             a.CreatedDate,
                                             a.ComplainId,
                                             a.DiagnosisNote
                                         }).Distinct().ToList();
                                if (s.Count() > 0)
                                {
                                    dlComplaintPatientHistory.DataSource = s;
                                    dlComplaintPatientHistory.DataBind();
                                    ComplaintHisDiv.Visible = true;
                                }
                                else
                                {
                                    dlComplaintPatientHistory.DataSource = null;
                                    dlComplaintPatientHistory.DataBind();
                                    ComplaintHisDiv.Visible = false;
                                }
                            }
                            catch (Exception p)
                            {

                            }

                            try
                            {
                                var tm = (from a in db.Treatments
                                          join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                          //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                                          orderby a.TreatmentId descending
                                          //from ba in b.DefaultIfEmpty()
                                          where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                       && a.PatientVisitRecordId == pvId
                                          //&& (ba.Main_PatientVisitRecordId == pvId)
                                          select new
                                          {
                                              PatientName = getPatientName(a.PatientId),
                                              StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                              PatientVisitDesc = vs.Description.Replace("_", " ") + " - Seen by Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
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
                                           //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                                           orderby a.LabTestRequestId descending
                                           // from ba in b.DefaultIfEmpty()
                                           where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                        && a.PatientVisitRecordId == pvId
                                           //&& (ba.Main_PatientVisitRecordId == pvId)
                                           select new
                                           {
                                               PatientName = getPatientName(a.PatientId),
                                               StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                               PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                               TreatmentDesc = a.SpecimenDescr,
                                               Labtestname = a.LabCenterName,
                                               LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                                               a.RequestedDoctorId,
                                               Testresult = a.UploadUrl2,
                                               Doctor = getStaffName(a.RequestedDoctorId),
                                               vs.VisitDate,
                                               a.CreatedDate,
                                               a.LabTestRequestId,
                                               a.LabCenterName
                                           }).Distinct().ToList();
                                if (lab.Count() > 0)
                                {
                                    dlLabPatientHistory.DataSource = lab;
                                    dlLabPatientHistory.DataBind();
                                    LabHisDiv.Visible = true;
                                }
                                else
                                {
                                    dlLabPatientHistory.DataSource = null;
                                    dlLabPatientHistory.DataBind();
                                    LabHisDiv.Visible = false;
                                }
                            }
                            catch (Exception p)
                            {

                            }

                            try
                            {
                                var pc = (from a in db.Prescriptions
                                          join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                          //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                                          orderby a.PrescriptionId descending
                                          //from ba in b.DefaultIfEmpty()
                                          where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                      && a.PatientVisitRecordId == pvId
                                          //&& (ba.Main_PatientVisitRecordId == pvId)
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
                                              a.Price
                                          }).Distinct().ToList();
                                if (pc.Count() > 0)
                                {
                                    dlPrescriptionPatientHistory.DataSource = pc;
                                    dlPrescriptionPatientHistory.DataBind();
                                    PrescriptionHisDiv.Visible = true;
                                }
                                else
                                {
                                    dlPrescriptionPatientHistory.DataSource = null;
                                    dlPrescriptionPatientHistory.DataBind();
                                    PrescriptionHisDiv.Visible = false;
                                }
                            }
                            catch (Exception p)
                            {

                            }


                        }
                    }
                }
           // }
                    

    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
            DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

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
            if (ddlSchemeName.SelectedItem.Text != "Select TPA/HMO")
                {            
            var p = (from i in db.PatientBillStatementDetails
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     join mk in db.PatientVisitRecords on i.PatientId equals mk.PatientId
                     join h in db.PatientTPAHMOs on pt.PatientId equals h.PatientId
                     join j in db.SchemePriceCategories on pt.PatientSchemeId equals j.SchemePriceCategoryId
                     where pt.PatientId == h.PatientId && i.PatientId == pt.PatientId
                        && h.HMOID == Convert.ToInt32(ddlSchemeName.SelectedValue) 
                         //i.PatientId == Convert.ToInt32(hfStaffId.Value) &&
                        && Convert.ToDateTime(i.BillDate).Date >= Startdate
                        && (Convert.ToDateTime(i.BillDate).Date <= EndDate)
                        && pt.PatientSchemeId > 0 && pt.PatientSchemeId == j.SchemePriceCategoryId
                     //from a in b.DefaultIfEmpty()
                     select new
                     {
                         Name = getPatientName(i.Patient.PatientId),
                         PatientScheme = j.SchemeName,
                         //PatientTypes = getPatientType(pt.PatientId),
                         PatientVisitRecord = i.PatientVisitRecord.Description,
                         Description = i.Description,
                         i.BillingTypeId,
                         AmountPaid =  i.NetAmount,
                         i.PaymentStatus,
                         i.Quantity,
                         TotalAmount = i.Amount,
                         i.PaymentMode,
                       CreatedDate =  i.BillDate.Replace("/", "-")

                     }).Distinct();
            if (p.Count() > 0)
            {
                PatientPatmentGridView.DataSource = p;
                PatientPatmentGridView.DataBind();

                decimal sum = 0;
                for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                {
                    if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[4].Text))
                        sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[4].Text);
                }
                PatientPatmentGridView.Columns[4].FooterText = string.Format("{0:c}", sum);

                PatientPatmentGridView.DataBind();
                PrintReport.Visible = true;

                titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;

                getPatientHistoryModal();
            }
            else
            {
                string Message = "No payment record found for " + ddlSchemeName.SelectedItem.Text + "!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
                }
            else if (ddlSchemeName.SelectedValue != "1" && ddlSchemeName.SelectedValue == "0")
            {

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId // into b
                         where Convert.ToDateTime(i.CreatedDate) >= Startdate 
                        && (Convert.ToDateTime(i.CreatedDate) <= EndDate)
                         && pt.PatientSchemeId == Convert.ToInt32(ddlSchemeName.SelectedValue)
                         //from a in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(i.Patient.PatientId),
                             PatientScheme = j.SchemeName,
                             //PatientTypes = getPatientType(pt.PatientId),
                             Description = i.Description,
                            AmountPaid = i.NetAmount,
                             TotalAmount = i.Amount,
                            ModeOfPayment =  i.PaymentMode,
                             i.PaymentStatus,
                             CreatedDate = i.CreatedDate.Replace("/", "-")

                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[4].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[4].Text);
                    }
                    PatientPatmentGridView.Columns[4].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridView.DataBind();
                    PrintReport.Visible = true;

                    titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;
                }
                else
                {
                    string Message = "No payment record found for " + ddlSchemeName.SelectedItem.Text + "!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
        }
        catch (Exception s)
        {
           
        }
    }

    protected void getData()
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
            DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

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

            var sch = (from f in db.SchemePriceCategories
                       join k in db.HMOs on f.SchemeName equals k.HMOName
                       select new
                       {
                           f.SchemeName,
                           k.HMOID
                       });
            if (sch.Count() > 0)
            {
                ddlSchemeName.DataSource = sch;
                ddlSchemeName.DataTextField = "SchemeName";
                ddlSchemeName.DataValueField = "HMOID";
                ddlSchemeName.DataBind();
                ddlSchemeName.Items.Add(new ListItem("All TPA/HMO", "1"));
                ddlSchemeName.Items.Add(new ListItem("Select TPA/HMO", "0"));
            }

            var p = (from i in db.BillingPayments
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId // into b
                     where //i.PatientId == Convert.ToInt32(hfStaffId.Value) &&
                      Convert.ToDateTime(i.CreatedDate) >= Startdate 
                     && (Convert.ToDateTime(i.CreatedDate) <= EndDate)
                     && j.SchemePriceCategoryId == Convert.ToInt32(ddlSchemeName.SelectedValue)
                     //from a in b.DefaultIfEmpty()
                     select new
                     {
                         Name = getPatientName(i.Patient.PatientId),
                         PatientScheme = j.SchemeName,
                        // PatientTypes = getPatientType(pt.PatientId),
                         Description = i.PatientVisitRecord.Description,
                         i.AmountPaid,
                         i.TotalAmount,
                         i.ModeOfPayment,
                         i.Balance,
                         i.CreatedDate

                     }).Distinct();
            if (p.Count() > 0)
            {
                PatientPatmentGridView.DataSource = p;
                PatientPatmentGridView.DataBind();

                decimal sum = 0;
                for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                {
                    if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[4].Text))
                        sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[4].Text);
                }
                PatientPatmentGridView.Columns[4].FooterText = string.Format("{0:c}", sum);

                PatientPatmentGridView.DataBind();
                PrintReport.Visible = true;
               
            }
            else
            {
                string Message = "No payment record found for " + ddlSchemeName.SelectedItem.Text + "!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception s)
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
        return sname.ToUpper();
    }

    protected string getPatientType(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.PatientTypes
                 join m in db.Patients on i.PatientTypeID equals m.PatientTypeId
                 where m.PatientId == id
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(p.TypeDescription))
        {
            sname = p.TypeDescription;
        }
        else
        {
            sname = "UNDEFINED";
        }
        return sname.ToUpper();
    }


    protected string getStaffName(int? id)
    {
        string sname = string.Empty;
        int? CatId = 0; string CatDes = null;

        var p = (from i in db.Staffs
                 where i.StaffID == id
                 select i).SingleOrDefault();
        if (p.StaffCatID != null)
        {
            var stc = (from k in db.StaffCategories
                       where k.StaffCategoryID == p.StaffCatID
                       select k).SingleOrDefault();
            CatId = p.StaffCatID;
            CatDes = stc.StaffCatDescr;
        }

        if (!string.IsNullOrEmpty(CatDes))
        {
            sname = CatDes + " " + p.FirstName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }
}