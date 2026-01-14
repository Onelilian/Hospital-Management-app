using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PrescriptionAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, edate, staffCat;
    private int StaffCatID, NewDrugId, OldDrugId, count;
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];
            staffCat = CookieValue.Values["StaffCatDescr"];
            staffID = CookieValue.Values["StaffId"];
            StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);
            if (!IsPostBack)
            {
                getdata();
                txtAge.BackColor = System.Drawing.Color.White;
                txtGender.BackColor = System.Drawing.Color.White;
                txtDOB.BackColor = System.Drawing.Color.White;
                ddlPatientCat.BackColor = System.Drawing.Color.White;
                ddlPatientCat.Enabled = false;
                ddlPatientCat.CssClass = "form-control";

                if (Page.Request["id"] != null)
                {
                    getData();
                   

                   
                }

                if (Page.Request["prid"] != null)
                {
                    getEditData();
                }

                editpre.Visible = true;
                editpre2.Visible = true;
                ddldeliveredby.Visible = false;
                lblprescribed.Visible = false;
                lblremark.Visible = false;
                txtPharmRemark.Visible = false;
                if (SubmitButton.Text == "Edit")
                {
                    editpre.Visible = true;
                    editpre2.Visible = true;
                    ddldeliveredby.Visible = true;
                    lblprescribed.Visible = true;
                    lblremark.Visible = true;
                    txtPharmRemark.Visible = true;
                }
            }
        }
        else
        {
            Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
        }
        //}
        //catch (Exception s)
        //{
        //    string Message = "Server error. You will be redirected to view prescription page.";
        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
        //}
    }
    protected void getdata()
    {
        //try
        //{
        var pr = from i in db.Staffs // Doctors only
                 where i.StaffCatID == 1
                 select new
                 {
                     name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                     i.StaffID
                 };
        if (pr.Count() > 0)
        {
            ddlStaff.DataSource = pr;
            ddlStaff.DataTextField = "name";
            ddlStaff.DataValueField = "StaffID";
            ddlStaff.DataBind();
        }

        var fm = from i in db.Staffs
                 where i.StaffCatID == 3 // Pharmacist only
                 select new
                 {
                     name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                     i.StaffID
                 };
        if (fm.Count() > 0)
        {
            ddldeliveredby.DataSource = fm;
            ddldeliveredby.DataTextField = "name";
            ddldeliveredby.DataValueField = "StaffID";
            ddldeliveredby.DataBind();
        }

        //}
        //catch(Exception ex)
        //{
        //    //
        //}
    }
    //Dosage description
    protected string getDrugPreId()
    {
        Random p = new Random();
        int id = p.Next(1, 800);
        string str = id.ToString("D4");
        string year = DateTime.Now.ToString("yy");
        string day = DateTime.Now.ToString("dd");
        string month = DateTime.Now.ToString("MM");
        string sid = year + day + month + str;//passes all the code to SID that makes a one time pass code for parents
        return sid;
    }
    //For edit
    protected void getData()
    {
        if (Page.Request["id"] != null)
        {
            id = (string)this.Page.Request["id"];
            int? pId = Convert.ToInt32(id);
            ReadOnly();
            SubmitButton.Text = "Edit";
            ContinueButton.Visible = false;
            SubmitButton.CausesValidation = false;
            cloth.Visible = true;


            var c = from i in db.Prescriptions
                    where i.PatientVisitRecordId == pId
                    select new
                    {
                        ddlDrug = i.Drug.DrugDescription,
                        dosagetxt = i.Drugs,
                        DrugIdd = i.DrugId,
                        quantity = i.Quantity,
                        Price = i.Price,
                        Total = i.Total,
                        PresDetailId = i.PrescriptionId,
                        i.PatientVisitRecordId,
                        PaymentStatus = i.PaymentStatus
                    };
            if (c.Count() > 0)
            {
                gvPrescription.DataSource = c;
                gvPrescription.DataBind();

                decimal totalpayable = 0, total = 0;

                for (int u = 0; u <= gvPrescription.Items.Count - 1; u++)
                {
                    HiddenField txtDrugid = (HiddenField)gvPrescription.Items[u].FindControl("txtDrugid");
                    TextBox txtSearchDrug = (TextBox)gvPrescription.Items[u].FindControl("txtSearchDrug");

                    HiddenField drugtxt = (gvPrescription.Items[u].FindControl("txtDrugid") as HiddenField);
                    HiddenField RowId = (gvPrescription.Items[u].FindControl("RowId") as HiddenField);
                    TextBox txtDosage = (gvPrescription.Items[u].FindControl("txtDosage") as TextBox);
                    TextBox txtQuantity = (gvPrescription.Items[u].FindControl("txtQuantity") as TextBox);

                    Label lblTotal = (gvPrescription.Items[u].FindControl("lblTotal") as Label);
                    TextBox txtUPrice = (gvPrescription.Items[u].FindControl("txtUPrice") as TextBox);
                    Label lblPaystatus = (Label)gvPrescription.Items[u].FindControl("lblPaystatus");

                    int did = Convert.ToInt32(drugtxt.Value);
                    int rowidx = Convert.ToInt32(RowId.Value);

                    var pd = (from i in db.Prescriptions
                              where i.PrescriptionId == rowidx
                              select i).SingleOrDefault();
                    if (pd != null)
                    {
                        txtDosage.Text = pd.Drugs;
                        //ddlDrugs.SelectedValue = pd.DrugId.ToString();
                        txtSearchDrug.Text = pd.Drug.DrugDescription;
                        txtQuantity.Text = Convert.ToString(pd.Quantity);
                        lblTotal.Text = Convert.ToString(pd.Total);
                        txtUPrice.Text = Convert.ToString(pd.Price);
                        lblPaystatus.Text = pd.PaymentStatus;

                        total = total + Convert.ToDecimal(lblTotal.Text);


                        var pat = from aa in db.PatientTypes
                                  where aa.PatientTypeID == Convert.ToInt32(pd.Patient.PatientTypeId)
                                  select new
                                  {
                                      Name = aa.TypeDescription,
                                      aa.PatientTypeID
                                  };
                        if (pat.Count() > 0)
                        {
                            ddlPatientType.DataSource = pat;
                            ddlPatientType.DataTextField = "Name";
                            ddlPatientType.DataValueField = "PatientTypeID";
                            ddlPatientType.DataBind();
                        }

                        var cat = from j in db.PatientCategories
                                  where j.PatientCatId == Convert.ToInt32(pd.Patient.PatientCategoryId)
                                  select new
                                  {
                                      j.Description,
                                      j.PatientCatId
                                  };
                        if (cat.Count() > 0)
                        {
                            ddlPatientCat.DataSource = cat;
                            ddlPatientCat.DataTextField = "Description";
                            ddlPatientCat.DataValueField = "PatientCatId";
                            ddlPatientCat.DataBind();

                            ddlPatientCat.Enabled = false;
                            ddlPatientCat.CssClass = "form-control";
                            ddlPatientCat.BackColor = Color.White;
                        }
                        else
                        {
                            ddlPatientCat.Enabled = false;
                            ddlPatientCat.CssClass = "form-control";
                            ddlPatientCat.BackColor = Color.White;
                        }

                        ddlNumD.SelectedValue = Convert.ToString(pd.NoOfPrescription);
                        txtPresDate.Text = pd.PrescriptionDate;
                        txtPharmRemark.Text = pd.PharmacistRemark;
                        ddlstatus.SelectedValue = pd.WFStatus;
                        txtDoctorsRemark.Text = pd.DoctorRemark;


                        int PatId = Convert.ToInt32(pd.PatientId);
                        int PatVid = Convert.ToInt32(pd.PatientVisitRecordId);
                        getPatientHistoryModal(PatId, PatVid);

                        try
                        {
                            //Bind data to upper text boxes
                            var p = (from i in db.Prescriptions
                                     join m in db.Patients on i.PatientId equals m.PatientId
                                     where i.PrescriptionId == pd.PrescriptionId
                                     select new
                                     {
                                         i.PrescriptionId,
                                         i.PatientVisitRecordId,
                                         i.PatientId,
                                         m.Gender,
                                         m.DOB,
                                         Name = m.FirstName.ToUpper() + " " + m.LastName.ToUpper(),
                                         m.PatientCategoryId,
                                         m.SchemePriceCategory.SchemePriceCategoryId,
                                         m.PatientSchemeId
                                     }).SingleOrDefault();
                            if (p != null)
                            {
                               // txtname.Text = p.Name;
                                if (p.Gender == "M")
                                {
                                    txtGender.Text = "MALE";
                                }
                                else if (p.Gender == "F")
                                {
                                    txtGender.Text = "FEMALE";
                                }

                                if (!string.IsNullOrEmpty(p.DOB))
                                {
                                    txtDOB.Text = p.DOB;

                                    DateTime Birthdate = Convert.ToDateTime(p.DOB).Date;
                                    DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                                    //To get the number of days between two dates.
                                    DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                                    DateTime TodaysDate = Currentdate;
                                    int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                                    int NoDays = (daysDiff / 365);
                                    txtAge.Text = Convert.ToString(NoDays);
                                }


                                if (p.SchemePriceCategoryId > 0)
                                {
                                    var sch = (from f in db.SchemePriceCategories
                                               join k in db.HMOs on f.SchemeName equals k.HMOName
                                               where f.SchemePriceCategoryId == p.SchemePriceCategoryId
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

                                        hideScheme.Visible = true;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }


                        var pa = from s in db.Patients
                                 where s.PatientId == pd.PatientId
                                 select new
                                 {
                                     Name = s.FirstName + " " + s.LastName,
                                     s.ReferenceCardNumber,
                                     s.PatientId
                                 };
                        if (pa.Count() > 0)
                        {
                            ddlpatient.DataSource = pa;
                            ddlpatient.DataTextField = "Name";
                            ddlpatient.DataValueField = "PatientId";
                            ddlpatient.DataBind();
                        }
                        ddldeliveredby.SelectedValue = Convert.ToString(pd.PharmacistId);
                        ddlStaff.SelectedValue = Convert.ToString(pd.PrescribedBy);


                        if (pd.PaymentStatus == "Paid")
                        {
                            lblPaystatus.ForeColor = System.Drawing.Color.Green;
                            txtQuantity.Enabled = false;
                            txtQuantity.CssClass = "form-control";
                            txtQuantity.BackColor = System.Drawing.Color.White;

                            txtUPrice.Enabled = false;
                            txtUPrice.CssClass = "form-control";
                            txtUPrice.BackColor = System.Drawing.Color.White;

                            if (!string.IsNullOrEmpty(txtDosage.Text))
                            {
                                txtDosage.Enabled = false;
                                txtDosage.CssClass = "form-control";
                                txtDosage.BackColor = System.Drawing.Color.White;
                            }
                            else
                            {
                                txtDosage.Enabled = true;
                                txtDosage.CssClass = "form-control";
                                txtDosage.BackColor = System.Drawing.Color.White;
                            }

                            if (!string.IsNullOrEmpty(txtSearchDrug.Text))
                            {
                                txtSearchDrug.Enabled = false;
                                txtSearchDrug.CssClass = "form-control";
                                txtSearchDrug.BackColor = System.Drawing.Color.White;
                            }
                            else
                            {
                                txtSearchDrug.Enabled = true;
                                txtSearchDrug.CssClass = "form-control";
                                txtSearchDrug.BackColor = System.Drawing.Color.White;
                            }

                        }
                        else
                        {
                            txtQuantity.Enabled = true;
                            txtQuantity.CssClass = "form-control";
                            txtQuantity.BackColor = System.Drawing.Color.White;

                            txtSearchDrug.Enabled = true;
                            txtSearchDrug.CssClass = "form-control";
                            txtSearchDrug.BackColor = System.Drawing.Color.White;

                            txtDosage.Enabled = true;
                            txtDosage.CssClass = "form-control";
                            txtDosage.BackColor = System.Drawing.Color.White;
                        }
                    }

                }

                //get total payable
                totalpayable = total;
                lblTotalPayable.Text = string.Format("{0:N}", totalpayable);


            }


        }
        else
        {

            ddlPatientCat.Enabled = false;
            ddlPatientCat.CssClass = "form-control";
            ddlPatientCat.BackColor = Color.White;

            hideId.Text = getDrugPreId();

            if (StaffCatID == 1)
            {
                ddlStaff.SelectedValue = staffID;
                ddlStaff.Enabled = false;
                ddlStaff.CssClass = "form-control";
                ddlStaff.BackColor = System.Drawing.Color.White;
            }
            if (StaffCatID == 3)
            {
                ddldeliveredby.SelectedValue = staffID;
                ddldeliveredby.Enabled = false;
                ddldeliveredby.CssClass = "form-control";
                ddldeliveredby.BackColor = System.Drawing.Color.White;
            }
        }
    }  //end of edit

    protected string getPatientName(int id)
    {
        string sname = string.Empty, hmoname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
        if (p != null)
        {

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

            var hmo = (from k in db.HMOs
                       join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                       where h.PatientId == id && k.HMOID == k.HMOID
                       select k).SingleOrDefault();
            if (hmo != null)
            {
                hmoname = "-" + hmo.HMOName;
            }
        }
        return sname.ToUpper() + "-" + p.ReferenceCardNumber + hmoname;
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

    void getPatientHistoryModal(int? id, int? pvId)
    {

        try
        {
            var s = (from a in db.PatientComplains
                     join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                     //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b                    
                     orderby a.ComplainId descending
                     // from ba in b.DefaultIfEmpty()
                     where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                  && a.PatientVisitRecordId == pvId
                  && a.ComplainDate == edate
                     //&& (ba.Main_PatientVisitRecordId == pvId)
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
        }
        catch (Exception p)
        {

        }

        try
        {

            var pc = (from a in db.Prescriptions
                      join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                      join pay in db.PatientBillStatementDetails on a.PrescriptionId equals pay.ID into pa
                      //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                      orderby a.PrescriptionId descending
                      //from ba in b.DefaultIfEmpty()
                      from pp in pa.DefaultIfEmpty()
                      where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                  && a.PatientVisitRecordId == pvId
                  && a.PrescriptionId == pp.ID && pp.BillingTypeId == 102
                  && a.PrescriptionDate == edate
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
                           //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                           orderby a.PrescriptionId descending
                           //from ba in b.DefaultIfEmpty()
                           where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                           && a.PatientVisitRecordId == pvId
                           && a.PrescriptionDate == edate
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
                      && a.CreatedDate == edate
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
                       join c in db.LaboratoryNames on a.LaboratoryNameId equals c.LaboratoryNameId
                       join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                       join pay in db.PatientBillStatementDetails on a.LaboratoryNameId equals pay.ID
                       where a.PatientVisitRecordId == vs.PatientVisitRecordId
                           && a.PatientId == id && a.PatientVisitRecordId == pvId
                           && a.LaboratoryNameId == pay.ID && pay.BillingTypeId == 100
                           && a.PatientVisitRecordId == pay.PatientVisitRecordId
                           && a.RequestDate == edate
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
                            join c in db.LaboratoryNames on a.LaboratoryNameId equals c.LaboratoryNameId
                            where a.PatientVisitRecordId == vs.PatientVisitRecordId
                                && a.PatientId == id && a.PatientVisitRecordId == pvId
                                && a.RequestDate == edate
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

    protected void getEditData()
    {
        try
        {
            if (Page.Request["prid"] != null)
            {
                id = (string)this.Page.Request["prid"];
                int? prId = Convert.ToInt32(id);

                ReadOnly();
                SubmitButton.Text = "Edit";
                ContinueButton.Visible = false;
                SubmitButton.CausesValidation = false;
                cloth.Visible = true;

                var o = (from i in db.Treatments
                         where i.PatientVisitRecordId == prId
                         select i).SingleOrDefault();

                if (o != null)
                {
                    txtTreatmentDesc.Text = o.TreatmentDescr;

                    var comp = (from a in db.PatientComplains
                                where a.PatientVisitRecordId == prId
                                select a).SingleOrDefault();
                    if (comp != null)
                    {
                        txtdynogsis.Text = comp.DiagnosisNote;
                    }
                }

                var c = from i in db.Prescriptions
                        where i.PatientVisitRecordId == prId
                        select new
                        {
                            ddlDrug = i.Drug.DrugDescription,
                            dosagetxt = i.Drugs,
                            DrugIdd = i.DrugId,
                            quantity = i.Quantity,
                            Price = i.Price,
                            Total = i.Total,
                            PresDetailId = i.PrescriptionId,
                            i.PatientVisitRecordId,
                            PaymentStatus = i.PaymentStatus
                        };
                if (c.Count() > 0)
                {
                    gvPrescription.DataSource = c;
                    gvPrescription.DataBind();

                    decimal totalpayable = 0, total = 0;

                    for (int u = 0; u <= gvPrescription.Items.Count - 1; u++)
                    {
                        HiddenField txtDrugid = (HiddenField)gvPrescription.Items[u].FindControl("txtDrugid");
                        TextBox txtSearchDrug = (TextBox)gvPrescription.Items[u].FindControl("txtSearchDrug");

                        HiddenField drugtxt = (gvPrescription.Items[u].FindControl("txtDrugid") as HiddenField);
                        HiddenField RowId = (gvPrescription.Items[u].FindControl("RowId") as HiddenField);
                        TextBox txtDosage = (gvPrescription.Items[u].FindControl("txtDosage") as TextBox);
                        TextBox txtQuantity = (gvPrescription.Items[u].FindControl("txtQuantity") as TextBox);

                        Label lblTotal = (gvPrescription.Items[u].FindControl("lblTotal") as Label);
                        TextBox txtUPrice = (gvPrescription.Items[u].FindControl("txtUPrice") as TextBox);
                        Label lblPaystatus = (Label)gvPrescription.Items[u].FindControl("lblPaystatus");

                        int did = Convert.ToInt32(drugtxt.Value);
                        int rowidx = Convert.ToInt32(RowId.Value);

                        var pd = (from i in db.Prescriptions
                                  where i.PrescriptionId == rowidx
                                  select i).SingleOrDefault();
                        if (pd != null)
                        {
                            txtDosage.Text = pd.Drugs;
                            //ddlDrugs.SelectedValue = pd.DrugId.ToString();
                            txtSearchDrug.Text = pd.Drug.DrugDescription;
                            txtQuantity.Text = Convert.ToString(pd.Quantity);
                            lblTotal.Text = Convert.ToString(pd.Total);
                            txtUPrice.Text = Convert.ToString(pd.Price);
                            lblPaystatus.Text = pd.PaymentStatus;

                            total = total + Convert.ToDecimal(pd.Total);

                            var pat = from aa in db.PatientTypes
                                      where aa.PatientTypeID == Convert.ToInt32(pd.Patient.PatientTypeId)
                                      select new
                                      {
                                          Name = aa.TypeDescription,
                                          aa.PatientTypeID
                                      };
                            if (pat.Count() > 0)
                            {
                                ddlPatientType.DataSource = pat;
                                ddlPatientType.DataTextField = "Name";
                                ddlPatientType.DataValueField = "PatientTypeID";
                                ddlPatientType.DataBind();
                            }

                            var cat = from j in db.PatientCategories
                                      where j.PatientCatId == Convert.ToInt32(pd.Patient.PatientCategoryId)
                                      select new
                                      {
                                          j.Description,
                                          j.PatientCatId
                                      };
                            if (cat.Count() > 0)
                            {
                                ddlPatientCat.DataSource = cat;
                                ddlPatientCat.DataTextField = "Description";
                                ddlPatientCat.DataValueField = "PatientCatId";
                                ddlPatientCat.DataBind();

                                ddlPatientCat.Enabled = false;
                                ddlPatientCat.CssClass = "form-control";
                                ddlPatientCat.BackColor = Color.White;
                            }
                            else
                            {
                                ddlPatientCat.Enabled = false;
                                ddlPatientCat.CssClass = "form-control";
                                ddlPatientCat.BackColor = Color.White;
                            }

                            ddlNumD.SelectedValue = Convert.ToString(pd.NoOfPrescription);
                            txtPresDate.Text = pd.PrescriptionDate;
                            txtPharmRemark.Text = pd.PharmacistRemark;
                            ddlstatus.SelectedValue = pd.WFStatus;
                            txtDoctorsRemark.Text = pd.DoctorRemark;


                            int PatId = Convert.ToInt32(pd.PatientId);
                            int PatVid = Convert.ToInt32(pd.PatientVisitRecordId);
                            getPatientHistoryModal(PatId, PatVid);

                            try
                            {
                                //Bind data to upper text boxes
                                var p = (from i in db.Prescriptions
                                         join m in db.Patients on i.PatientId equals m.PatientId
                                         where i.PrescriptionId == pd.PrescriptionId
                                         select new
                                         {
                                             i.PrescriptionId,
                                             i.PatientVisitRecordId,
                                             i.PatientId,
                                             m.Gender,
                                             m.DOB,
                                             Name = m.FirstName.ToUpper() + " " + m.LastName.ToUpper(),
                                             m.PatientCategoryId,
                                             m.SchemePriceCategory.SchemePriceCategoryId,
                                             m.PatientSchemeId
                                         }).SingleOrDefault();
                                if (p != null)
                                {
                                   // txtname.Text = p.Name;
                                    if (p.Gender == "M")
                                    {
                                        txtGender.Text = "MALE";
                                    }
                                    else if (p.Gender == "F")
                                    {
                                        txtGender.Text = "FEMALE";
                                    }

                                    if (!string.IsNullOrEmpty(p.DOB))
                                    {
                                        txtDOB.Text = p.DOB;

                                        DateTime Birthdate = Convert.ToDateTime(p.DOB).Date;
                                        DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                                        //To get the number of days between two dates.
                                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                                        DateTime TodaysDate = Currentdate;
                                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                                        int NoDays = (daysDiff / 365);
                                        txtAge.Text = Convert.ToString(NoDays);
                                    }


                                    if (p.SchemePriceCategoryId > 0)
                                    {
                                        var sch = (from f in db.SchemePriceCategories
                                                   join k in db.HMOs on f.SchemeName equals k.HMOName
                                                   where f.SchemePriceCategoryId == p.SchemePriceCategoryId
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

                                            hideScheme.Visible = true;
                                        }
                                    }
                                }
                            }
                            catch (Exception ex)
                            {

                            }


                            var pa = from s in db.Patients
                                     where s.PatientId == pd.PatientId
                                     select new
                                     {
                                         Name = s.FirstName + " " + s.LastName,
                                         s.ReferenceCardNumber,
                                         s.PatientId
                                     };
                            if (pa.Count() > 0)
                            {
                                ddlpatient.DataSource = pa;
                                ddlpatient.DataTextField = "Name";
                                ddlpatient.DataValueField = "PatientId";
                                ddlpatient.DataBind();
                            }
                            ddldeliveredby.SelectedValue = Convert.ToString(pd.PharmacistId);
                            ddlStaff.SelectedValue = Convert.ToString(pd.PrescribedBy);


                            if (pd.PaymentStatus == "Paid")
                            {
                                lblPaystatus.ForeColor = System.Drawing.Color.Green;
                                txtQuantity.Enabled = false;
                                txtQuantity.CssClass = "form-control";
                                txtQuantity.BackColor = System.Drawing.Color.White;

                                txtUPrice.Enabled = false;
                                txtUPrice.CssClass = "form-control";
                                txtUPrice.BackColor = System.Drawing.Color.White;

                                if (!string.IsNullOrEmpty(txtDosage.Text))
                                {
                                    txtDosage.Enabled = false;
                                    txtDosage.CssClass = "form-control";
                                    txtDosage.BackColor = System.Drawing.Color.White;
                                }
                                else
                                {
                                    txtDosage.Enabled = true;
                                    txtDosage.CssClass = "form-control";
                                    txtDosage.BackColor = System.Drawing.Color.White;
                                }

                                if (!string.IsNullOrEmpty(txtSearchDrug.Text))
                                {
                                    txtSearchDrug.Enabled = false;
                                    txtSearchDrug.CssClass = "form-control";
                                    txtSearchDrug.BackColor = System.Drawing.Color.White;
                                }
                                else
                                {
                                    txtSearchDrug.Enabled = true;
                                    txtSearchDrug.CssClass = "form-control";
                                    txtSearchDrug.BackColor = System.Drawing.Color.White;
                                }

                            }
                            else
                            {
                                txtQuantity.Enabled = true;
                                txtQuantity.CssClass = "form-control";
                                txtQuantity.BackColor = System.Drawing.Color.White;

                                txtSearchDrug.Enabled = true;
                                txtSearchDrug.CssClass = "form-control";
                                txtSearchDrug.BackColor = System.Drawing.Color.White;

                                txtDosage.Enabled = true;
                                txtDosage.CssClass = "form-control";
                                txtDosage.BackColor = System.Drawing.Color.White;
                            }
                        }

                    }

                    //get total payable
                    totalpayable = total;
                    lblTotalPayable.Text = string.Format("{0:N}", totalpayable);
                }


            }
            else
            {

                ddlPatientCat.Enabled = false;
                ddlPatientCat.CssClass = "form-control";
                ddlPatientCat.BackColor = Color.White;

                hideId.Text = getDrugPreId();

                if (StaffCatID == 1)
                {
                    ddlStaff.SelectedValue = staffID;
                    ddlStaff.Enabled = false;
                    ddlStaff.CssClass = "form-control";
                    ddlStaff.BackColor = System.Drawing.Color.White;
                }
                if (StaffCatID == 3)
                {
                    ddldeliveredby.SelectedValue = staffID;
                    ddldeliveredby.Enabled = false;
                    ddldeliveredby.CssClass = "form-control";
                    ddldeliveredby.BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }  //end of edit
    protected void ContinueButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (ddlNumD.SelectedItem.Text != "Select Number of Drugs" && ddlpatient.SelectedValue != "" && txtPresDate.Text != "" && txtDoctorsRemark.Text != "")
            {
                MessageLabel.Text = "";
                cloth.Visible = true;
                GenerateRows(Convert.ToInt32(ddlNumD.SelectedValue));
            }
            else if (ddlpatient.SelectedValue != "" && ddlNumD.SelectedItem.Text == "Select Number of Drugs" && txtPresDate.Text != "" && txtDoctorsRemark.Text != "")
            {
                MessageLabel.Text = "Select Number Drugs.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
            else if (ddlpatient.SelectedValue == "" && ddlNumD.SelectedItem.Text != "Select Number of Drugs" && txtPresDate.Text != "" && txtDoctorsRemark.Text != "")
            {
                MessageLabel.Text = "";
                Label1.Text = "Search for patient.";
                string Message = Label1.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
            if (txtPresDate.Text == "")
            {
                MessageLabel.Text = "Pick a Date.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
            if (txtDoctorsRemark.Text == "")
            {
                MessageLabel.Text = "Write doctor remark.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
        }
    }
    void GenerateRows(int intRowCout)
    {
        try
        {
            DataRow workRow;
            DataTable workTable = new DataTable();

            workTable.Columns.Add("txtSearchDrug", typeof(System.String));
            workTable.Columns.Add("txtDrugid", typeof(System.String));

            workTable.Columns.Add("DrugIdd", typeof(System.String));
            workTable.Columns.Add("dosagetxt", typeof(System.String));
            workTable.Columns.Add("PresDetailId", typeof(System.String));
            workTable.Columns.Add("quantity", typeof(System.String));
            workTable.Columns.Add("Price", typeof(System.String));
            workTable.Columns.Add("Total", typeof(System.String));
            workTable.Columns.Add("PaymentStatus", typeof(System.String));
            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["txtSearchDrug"] = string.Empty;
                workRow["txtDrugid"] = string.Empty;

                workRow["DrugIdd"] = string.Empty;
                workRow["dosagetxt"] = string.Empty;
                workRow["PresDetailId"] = string.Empty;
                workRow["quantity"] = string.Empty;
                workRow["Price"] = string.Empty;
                workRow["Total"] = string.Empty;
                workRow["PaymentStatus"] = string.Empty;
                workTable.Rows.Add(workRow);
            }
            gvPrescription.DataSource = workTable;
            gvPrescription.DataBind();
        }
        catch (Exception a)
        {
            MessageLabel.Text = "Rows could not be generated!";
            MessageLabel.Focus();
        }
    }
    protected void gvPrescription_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {
            var s = from k in db.Drugs
                    orderby k.DrugDescription ascending
                    select new
                    {
                        DrugDescription = k.DrugDescription.ToUpper(),
                        k.DrugId
                    };

            if (s.Count() > 0)
            {
                DropDownList ddldrug = (e.Item.FindControl("ddlDrug") as DropDownList);
                ddldrug.DataSource = s;
                ddldrug.DataTextField = "DrugDescription";
                ddldrug.DataValueField = "DrugId";
                ddldrug.DataBind();
                ddldrug.Items.Insert(0, new ListItem("Please select"));
            }
        }
        catch (Exception s)
        {
            //
        }
    }
    //setting visiting record
    protected string getvisitRec()
    {
        string visitRec = "";
        var st = (from w in db.Patients
                  where w.PatientId.ToString() == ddlpatient.SelectedValue
                  select w).SingleOrDefault();
        if (st != null)
        {
            string date1 = DateTime.Now.ToString("yyyy-MM-dd");
            visitRec = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;
        }
        return visitRec;
    }

    protected decimal GetHMOSchemeTotal(int PatId, decimal amt)
    {
        decimal percent = 0, totalprice = 0, Additionalprice = 0;
        var pp = (from b in db.SchemePriceCategories
                  join ku in db.Patients on b.SchemePriceCategoryId equals ku.PatientSchemeId
                  where b.SchemePriceCategoryId == ku.PatientSchemeId && ku.PatientId == PatId
                  select b).SingleOrDefault();
        if (pp != null)
        {
            percent = Convert.ToInt32(pp.SchemePricePercent);

            Additionalprice = ((amt / 100) * percent);
            totalprice = (amt + Additionalprice);
        }

        return totalprice;
    }
    protected void InsertData(int drugid, string dosage, int qty, decimal tot, decimal price)
    {
        try
        {
            if (Convert.ToInt32(StaffCatID) == 1)
            {
                if (SubmitButton.Text == "Submit")
                {
                    try
                    {
                        HttpCookie CookieValue = Request.Cookies["UserInfo"];
                        edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                        if (CookieValue != null)
                        {
                            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                            sname = CookieValue.Values["sname"];
                            RoleDesc = CookieValue.Values["Rolename"];
                            RoleId = CookieValue.Values["RoleId"];

                            Prescription pr = new Prescription();
                            pr.PatientId = Convert.ToInt32(ddlpatient.SelectedValue);
                            pr.DoctorRemark = txtDoctorsRemark.Text;
                            pr.PharmacistRemark = txtPharmRemark.Text;
                            pr.PrescriptionDate = DateTime.Now.ToString("yyyy-MM-dd");
                            pr.PrescribedBy = Convert.ToInt32(ddlStaff.SelectedValue);
                            pr.Quantity = Convert.ToInt32(qty);
                            pr.DrugId = drugid;
                            pr.Total = Convert.ToDecimal(tot);
                            pr.Price = Convert.ToDecimal(price);

                            pr.CreatedBy = EmployeeNumber;
                            pr.CreatedDate = edate;
                            pr.DrugPrescriptionId = Convert.ToInt32(hideId.Text);
                            pr.NoOfPrescription = Convert.ToInt32(ddlNumD.SelectedValue);
                            pr.WFStatus = ddlstatus.SelectedValue;
                            pr.Drugs = dosage;
                            pr.PaymentStatus = "Billed";

                            //Compare if the visting record matches with the getVisitrecord function
                            var t = (from w in db.PatientVisitRecords
                                     where w.Description == getvisitRec()
                                     && w.PatientId == Convert.ToInt32(ddlpatient.SelectedValue)
                                     select w).SingleOrDefault();
                            if (t != null)
                            {
                                pr.PatientVisitRecordId = t.PatientVisitRecordId;
                            }
                            db.Prescriptions.InsertOnSubmit(pr);
                            db.SubmitChanges();

                            string id = pr.PrescriptionId.ToString();

                            //go and insert into patientbillstatement table
                            PatientBillStatementDetail d = new PatientBillStatementDetail();

                            if (ddlPatientCat.SelectedValue == "3")
                            {
                                if (pr.Patient.PatientSchemeId > 0)
                                {
                                    decimal amt = Convert.ToDecimal(pr.Total);
                                    int PId = Convert.ToInt32(pr.PatientId);
                                    d.Amount = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                }
                            }
                            else
                            {
                                d.Amount = pr.Total;
                            }

                            d.BillDate = pr.CreatedDate;
                            d.BillingTypeId = 102;
                            d.Description = Convert.ToString(pr.Drug.DrugDescription);
                            d.ID = Convert.ToInt32(id);
                            d.PatientVisitRecordId = pr.PatientVisitRecordId;
                            d.PatientId = pr.PatientId;
                            d.CreatedBy = EmployeeNumber;
                            d.PaymentStatus = "Billed";
                            d.CreatedDate = edate;

                            var pbill = (from m in db.PatientBillStatementDetails
                                         where m.BillDate == d.BillDate
                                             && m.BillingTypeId == d.BillingTypeId
                                             && m.PatientId == d.PatientId
                                             && m.PatientVisitRecordId == d.PatientVisitRecordId
                                             && m.ID == d.ID
                                         select m).SingleOrDefault();
                            if (pbill == null)
                            {
                                db.PatientBillStatementDetails.InsertOnSubmit(d);
                                db.SubmitChanges();
                            }
                            else
                            {
                                try
                                {
                                    if (ddlPatientCat.SelectedValue == "3")
                                    {
                                        if (pr.Patient.PatientSchemeId > 0)
                                        {
                                            decimal amt = Convert.ToDecimal(pr.Total);
                                            int PId = Convert.ToInt32(pr.PatientId);
                                            pbill.Amount = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                        }
                                    }
                                    else
                                    {
                                        pbill.Amount = pr.Total;
                                    }

                                    pbill.ModifiedBy = EmployeeNumber;
                                    pbill.PaymentStatus = "Billed";
                                    pbill.ModifiedDate = edate;

                                    db.SubmitChanges();
                                }
                                catch (Exception xe)
                                {

                                }
                            }

                            try
                            {
                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, Price, Quantity, Total, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                                newvalue = pr.PrescriptionId.ToString() + ", " + pr.PrescriptionDate + ", " + pr.DrugPrescriptionId.ToString() + ", " + pr.PatientVisitRecordId.ToString() + ", " + pr.DrugId.ToString() + ", " + pr.NoOfPrescription.ToString() + ", " + pr.Drugs + ", " + pr.Price.ToString() + ", " + pr.Quantity.ToString() + ", " + pr.Total.ToString() + ", " + pr.DoctorRemark + ", " + pr.PrescribedBy.ToString() + ", " + pr.PharmacistRemark + ", " + pr.PatientId.ToString() + ", " + pr.WFStatus + ", " + pr.PharmacistId.ToString() + ", " + pr.Collecteddate;
                                u.insertAtrail("Prescription", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            }
                            catch (Exception ex)
                            {

                            }
                            //end
                            //end

                        }
                    }
                    catch (Exception s)
                    {
                        MessageLabel.Text = "Unable to save prescription record, please try again.";
                        MessageLabel.Focus();
                    }

                }
                else
                {
                    presV.Visible = false;
                    Label1.Text = "You are not allowed to perform this action. Only Doctors can initiate this..";
                    Page.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            //
        }
    }
    protected void EditData(int drugid, string dosage, int did1, int qty, decimal tot, decimal price)
    {
        try
        {


            if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                //NoReadOnly();

                txtPharmRemark.ReadOnly = false;
                txtPharmRemark.CssClass = "form-control";
                txtPharmRemark.BackColor = Color.White;

                ddlstatus.Enabled = true;
            }
            else if (SubmitButton.Text == "Save")
            {
                if (Page.Request["id"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = (string)this.Page.Request["id"];
                        var p = (from i in db.Prescriptions
                                 where i.PrescriptionId == did1
                                 select i).SingleOrDefault();

                        var au = (from i in db.Prescriptions
                                  where i.PrescriptionId == did1
                                  select i).SingleOrDefault();

                        string PrescriptionId = au.PrescriptionId.ToString();
                        string PrescriptionDate = au.PrescriptionDate;
                        string DrugPrescriptionId = au.DrugPrescriptionId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string DrugId = au.DrugId.ToString();
                        string NoOfPrescription = au.NoOfPrescription.ToString();
                        string Drugs = au.Drugs;
                        string Price = au.Price.ToString();
                        string Quantity = au.Quantity.ToString();
                        string Total = au.Total.ToString();
                        string DoctorRemark = au.DoctorRemark;
                        string PrescribedBy = au.PrescribedBy.ToString();
                        string PharmacistRemark = au.PharmacistRemark;
                        string PatientId = au.PatientId.ToString();
                        string WFStatus = au.WFStatus;
                        string PharmacistId = au.PharmacistId.ToString();
                        string CollectedDate = au.Collecteddate;

                        var pd = (from i in db.PatientBillStatementDetails
                                  where i.ID == did1
                                  && i.PatientVisitRecordId == p.PatientVisitRecordId
                                  && i.BillingTypeId == 102
                                  select i).SingleOrDefault();

                        p.DrugId = drugid;
                        p.Drugs = dosage;
                        p.Quantity = qty;
                        p.Price = price;
                        p.Total = tot;

                        if (pd != null)
                        {
                            if (pd.PaymentStatus == "Paid")
                            {
                                p.PharmacistId = Convert.ToInt32(ddldeliveredby.SelectedValue);
                                p.ModifiedBy = EmployeeNumber;
                                p.ModifiedDate = edate;
                                p.WFStatus = ddlstatus.SelectedValue;
                            }
                        }

                        p.PharmacistRemark = txtPharmRemark.Text;

                        db.SubmitChanges();
                        count += 1;

                        try
                        {
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, Price, Quantity, Total, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                            newvalue = p.PrescriptionId.ToString() + ", " + p.PrescriptionDate + ", " + p.DrugPrescriptionId.ToString() + ", " + p.PatientVisitRecordId.ToString() + ", " + p.DrugId.ToString() + ", " + p.NoOfPrescription.ToString() + ", " + p.Drugs + ", " + p.Price.ToString() + ", " + p.Quantity.ToString() + ", " + p.Total.ToString() + ", " + p.DoctorRemark + ", " + p.PrescribedBy.ToString() + ", " + p.PharmacistRemark + ", " + p.PatientId.ToString() + ", " + p.WFStatus + ", " + p.PharmacistId.ToString() + ", " + p.Collecteddate;
                            oldvalue = PrescriptionId + ", " + PrescriptionDate + ", " + DrugPrescriptionId + ", " + PatientVisitRecordId + ", " + DrugId + ", " + NoOfPrescription + ", " + Drugs + ", " + Price + ", " + Quantity + ", " + Total + ", " + DoctorRemark + ", " + PrescribedBy + ", " + PharmacistRemark + ", " + PatientId + ", " + WFStatus + ", " + PharmacistId + ", " + CollectedDate;
                            u.insertAtrail("Prescription", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here
                        }
                        catch (Exception ex)
                        {

                        }


                        //end

                    }

                }
                else if (Page.Request["prid"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = (string)this.Page.Request["prid"];
                        int prId = Convert.ToInt32(id);

                        var p = (from i in db.Prescriptions
                                 where i.PrescriptionId == did1 && i.PatientVisitRecordId == prId
                                 select i).SingleOrDefault();

                        var au = (from i in db.Prescriptions
                                  where i.PrescriptionId == did1 && i.PatientVisitRecordId == prId
                                  select i).SingleOrDefault();

                        string PrescriptionId = au.PrescriptionId.ToString();
                        string PrescriptionDate = au.PrescriptionDate;
                        string DrugPrescriptionId = au.DrugPrescriptionId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string DrugId = au.DrugId.ToString();
                        string NoOfPrescription = au.NoOfPrescription.ToString();
                        string Drugs = au.Drugs;
                        string Price = au.Price.ToString();
                        string Quantity = au.Quantity.ToString();
                        string Total = au.Total.ToString();
                        string DoctorRemark = au.DoctorRemark;
                        string PrescribedBy = au.PrescribedBy.ToString();
                        string PharmacistRemark = au.PharmacistRemark;
                        string PatientId = au.PatientId.ToString();
                        string WFStatus = au.WFStatus;
                        string PharmacistId = au.PharmacistId.ToString();
                        string CollectedDate = au.Collecteddate;

                        p.DrugId = drugid;
                        p.Drugs = dosage;
                        p.Quantity = qty;
                        p.Price = price;
                        p.Total = tot;

                        p.PharmacistId = Convert.ToInt32(ddldeliveredby.SelectedValue);
                        if (!string.IsNullOrEmpty(txtPharmRemark.Text))
                            p.PharmacistRemark = txtPharmRemark.Text;
                        p.ModifiedBy = EmployeeNumber;
                        p.ModifiedDate = edate;
                        p.WFStatus = ddlstatus.SelectedValue;

                        db.SubmitChanges();

                        try
                        {
                            var pd = (from i in db.PatientBillStatementDetails
                                      where i.ID == did1
                                      && i.PatientVisitRecordId == p.PatientVisitRecordId
                                      && i.BillingTypeId == 102
                                      select i).SingleOrDefault();
                            if (pd != null)
                            {
                                if (pd.Amount > p.Total || pd.Amount < p.Total)
                                {
                                    //Update Amount with Prescription Total
                                    pd.Amount = p.Total;
                                }
                                pd.BillDate = edate;
                                pd.Description = Convert.ToString(p.Drug.DrugDescription);
                                pd.ModifiedBy = EmployeeNumber;
                                pd.ModifiedDate = edate;

                                if (pd.PaymentStatus != "Paid")
                                {
                                    pd.PaymentStatus = "Billed";
                                }

                                db.SubmitChanges();

                                if (p.PaymentStatus != "Paid")
                                {
                                    p.PaymentStatus = "Billed";
                                    db.SubmitChanges();
                                }

                                count += 1;

                            }
                            else
                            {
                                //go and insert into patientbillstatement table
                                PatientBillStatementDetail d = new PatientBillStatementDetail();

                                if (ddlPatientCat.SelectedValue == "3")
                                {
                                    if (p.Patient.PatientSchemeId > 0)
                                    {
                                        decimal amt = Convert.ToDecimal(p.Total);
                                        int PId = Convert.ToInt32(p.PatientId);
                                        d.Amount = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                    }
                                }
                                else
                                {
                                    d.Amount = p.Total;
                                }

                                d.BillDate = p.CreatedDate;
                                d.BillingTypeId = 102;
                                d.Description = Convert.ToString(p.Drug.DrugDescription);
                                d.ID = Convert.ToInt32(did1);
                                d.PatientVisitRecordId = p.PatientVisitRecordId;
                                d.PatientId = p.PatientId;
                                d.CreatedBy = EmployeeNumber;
                                d.CreatedDate = edate;
                                d.PaymentStatus = "Billed";

                                var pbill = (from m in db.PatientBillStatementDetails
                                             where m.BillDate == d.BillDate
                                                 && m.BillingTypeId == d.BillingTypeId
                                                 && m.PatientId == d.PatientId
                                                 && m.PatientVisitRecordId == d.PatientVisitRecordId
                                                 && m.ID == d.ID
                                             select m).SingleOrDefault();
                                if (pbill == null)
                                {
                                    db.PatientBillStatementDetails.InsertOnSubmit(d);
                                    db.SubmitChanges();

                                    if (p.PaymentStatus != "Paid")
                                    {
                                        p.PaymentStatus = "Billed";
                                        db.SubmitChanges();
                                    }
                                    count += 1;
                                }
                                else
                                {
                                    try
                                    {
                                        if (ddlPatientCat.SelectedValue == "3")
                                        {
                                            if (p.Patient.PatientSchemeId > 0)
                                            {
                                                decimal amt = Convert.ToDecimal(p.Total);
                                                int PId = Convert.ToInt32(p.PatientId);
                                                pbill.Amount = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                            }
                                        }
                                        else
                                        {
                                            pbill.Amount = p.Total;
                                        }

                                        pbill.ModifiedBy = EmployeeNumber;
                                        if (pbill.PaymentStatus != "Paid")
                                        {
                                            pbill.PaymentStatus = "Billed";
                                        }
                                        pbill.ModifiedDate = edate;

                                        db.SubmitChanges();

                                        if (p.PaymentStatus != "Paid")
                                        {
                                            p.PaymentStatus = "Billed";
                                            db.SubmitChanges();
                                        }
                                        count += 1;
                                    }
                                    catch (Exception xe)
                                    {

                                    }
                                }
                            }


                            try
                            {
                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, Price, Quantity, Total, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                                newvalue = p.PrescriptionId.ToString() + ", " + p.PrescriptionDate + ", " + p.DrugPrescriptionId.ToString() + ", " + p.PatientVisitRecordId.ToString() + ", " + p.DrugId.ToString() + ", " + p.NoOfPrescription.ToString() + ", " + p.Drugs + ", " + p.Price.ToString() + ", " + p.Quantity.ToString() + ", " + p.Total.ToString() + ", " + p.DoctorRemark + ", " + p.PrescribedBy.ToString() + ", " + p.PharmacistRemark + ", " + p.PatientId.ToString() + ", " + p.WFStatus + ", " + p.PharmacistId.ToString() + ", " + p.Collecteddate;
                                oldvalue = PrescriptionId + ", " + PrescriptionDate + ", " + DrugPrescriptionId + ", " + PatientVisitRecordId + ", " + DrugId + ", " + NoOfPrescription + ", " + Drugs + ", " + Price + ", " + Quantity + ", " + Total + ", " + DoctorRemark + ", " + PrescribedBy + ", " + PharmacistRemark + ", " + PatientId + ", " + WFStatus + ", " + PharmacistId + ", " + CollectedDate;
                                u.insertAtrail("Prescription", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here
                            }
                            catch (Exception ex)
                            {

                            }

                        }
                        catch (Exception ex)
                        {
                        }
                        //end

                    }

                }
                {

                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to update prescription record, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            if (Convert.ToInt32(StaffCatID) == 1)
            {
                try
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        foreach (ListViewItem gv in gvPrescription.Items)
                        {
                            int drugid = 0;
                            HiddenField txtDrugid = (HiddenField)gv.FindControl("txtDrugid");
                            TextBox txtSearchDrug = (TextBox)gv.FindControl("txtSearchDrug");

                            // DropDownList ddldrug = (DropDownList)gv.FindControl("ddlDrug");
                            TextBox txtQuantity = (TextBox)gv.FindControl("txtQuantity");
                            //drugid = Convert.ToInt32(ddldrug.SelectedValue);

                            //DropDownList ddlstatus = (DropDownList)gv.FindControl("ddlstatus");
                            //string stat = "";
                            //stat = ddlstatus.SelectedValue;
                            string drugdesc = txtSearchDrug.Text;
                            int qty = Convert.ToInt32(txtQuantity.Text);
                            TextBox txtDosage = (TextBox)gv.FindControl("txtDosage");
                            TextBox txtUPrice = (TextBox)gv.FindControl("txtUPrice");
                            Label lblTotal = (Label)gv.FindControl("lblTotal");
                            Label lblPaystatus = (Label)gv.FindControl("lblPaystatus");
                            string dosage = "";
                            decimal tot = 0, price = 0;
                            if (txtQuantity.Text == "")
                            {
                                qty = 0;
                            }
                            if (!string.IsNullOrEmpty(lblTotal.Text))
                            {
                                tot = Convert.ToDecimal(lblTotal.Text);
                            }
                            if (!string.IsNullOrEmpty(txtUPrice.Text))
                            {
                                price = Convert.ToDecimal(txtUPrice.Text);
                            }

                            if (txtDosage.Text == "")
                            {
                                MessageLabel.Text = "key in Dosage.";
                                string mssg = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                            }
                            else
                            {
                                dosage = txtDosage.Text;
                            }

                            InsertData(drugid, dosage, qty, tot, price);

                            //Update the Quantity on Hand in the StockOnHands table
                            var item = (from m in db.Items where m.ItemName == drugdesc && m.ItemType == "Drug" select m).SingleOrDefault();
                            if (item != null)
                            {
                                var pr = (from i in db.Prescriptions
                                          where i.DrugId == drugid //&& i.PrescriptionId == did1
                                          select i).SingleOrDefault();

                                var ha = (from i in db.StockOnHands
                                          where i.ItemId == item.ItemNameId
                                          select i).SingleOrDefault();
                                if (pr != null)
                                {
                                    if (ha != null)
                                    {
                                        //Subtract the qty demanded from the QtyOnHand and update the QtyOnHand in the StockOnHands table
                                        int qtyRem = (Convert.ToInt32(ha.QtyOnHand) - qty);
                                        if (qtyRem > 0)
                                        {
                                            ha.QtyOnHand = qtyRem;
                                        }
                                        else
                                        {
                                            ha.QtyOnHand = 0;
                                        }
                                        db.SubmitChanges();
                                    }
                                }
                            }


                        }
                        if (count > 0)
                        {
                            MessageLabel.Text = "Prescription record has been updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
                        }
                    }
                }
                catch (Exception s)
                {
                    MessageLabel.Text = "Unable to save prescription record, please try again.";
                    MessageLabel.Focus();
                }
            }
            else
            {
                MessageLabel.Text = "Prescription process can only be initiated by a doctor.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            //NoReadOnly();
            txtPharmRemark.ReadOnly = false;
            txtPharmRemark.CssClass = "form-control";
            txtPharmRemark.BackColor = Color.White;

            ddlstatus.Enabled = true;

            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                count = 0;

                foreach (ListViewItem gv in gvPrescription.Items)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        HiddenField Iddetail = (gv.FindControl("RowId") as HiddenField);
                        int did1 = Convert.ToInt32(Iddetail.Value);

                        //HiddenField Iddetail2 = (gv.FindControl("RowId2") as HiddenField);
                        //int did2 = Convert.ToInt32(Iddetail2.Value);

                        int drugid = 0;
                        HiddenField txtDrugid = (HiddenField)gv.FindControl("txtDrugid");
                        TextBox txtSearchDrug = (TextBox)gv.FindControl("txtSearchDrug");

                        // DropDownList ddldrug = (DropDownList)gv.FindControl("ddlDrug");
                        TextBox txtDosage = (TextBox)gv.FindControl("txtDosage");
                        TextBox txtQuantity = (TextBox)gv.FindControl("txtQuantity");
                        TextBox txtUPrice = (TextBox)gv.FindControl("txtUPrice");
                        Label lblTotal = (Label)gv.FindControl("lblTotal");
                        Label lblPaystatus = (Label)gv.FindControl("lblPaystatus");

                        string drugdesc = txtSearchDrug.Text;
                        int qty = Convert.ToInt32(txtQuantity.Text);
                        drugid = Convert.ToInt32(txtDrugid.Value);
                        string dosage = "";
                        decimal tot = 0, price = 0;
                        if (txtQuantity.Text == "")
                        {
                            qty = 0;
                        }
                        if (!string.IsNullOrEmpty(lblTotal.Text))
                        {
                            tot = Convert.ToDecimal(lblTotal.Text);
                        }
                        if (!string.IsNullOrEmpty(txtUPrice.Text))
                        {
                            price = Convert.ToDecimal(txtUPrice.Text);
                        }

                        if (txtQuantity.Text == "")
                        {
                            qty = 0;
                        }

                        if (txtDosage.Text == "")
                        {
                            MessageLabel.Text = "key in Dosage.";
                            string mssg = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                        }
                        else
                        {
                            dosage = txtDosage.Text;
                        }

                        EditData(drugid, dosage, did1, qty, tot, price);

                        //Update the Quantity on Hand in the StockOnHands table
                        var item = (from m in db.Items where m.ItemName == drugdesc && m.ItemType == "Drug" select m).SingleOrDefault();
                        if (item != null)
                        {
                            var pr = (from i in db.Prescriptions
                                      where i.DrugId == drugid && i.PrescriptionId == did1
                                      select i).SingleOrDefault();

                            var ha = (from i in db.StockOnHands
                                      where i.ItemId == item.ItemNameId
                                      select i).SingleOrDefault();
                            if (pr != null)
                            {
                                if (ha != null)
                                {
                                    //Subtract the qty demanded from the QtyOnHand and update the QtyOnHand in the StockOnHands table
                                    int qtyRem = (Convert.ToInt32(ha.QtyOnHand) - qty);
                                    if (qtyRem > 0)
                                    {
                                        ha.QtyOnHand = qtyRem;
                                    }
                                    else
                                    {
                                        ha.QtyOnHand = 0;
                                    }
                                    db.SubmitChanges();
                                }
                            }
                        }

                        if (count > 0)
                        {
                            MessageLabel.Text = "Prescription record has been updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update prescription record.";
                MessageLabel.Focus();
            }

        }
    }
    protected void ReadOnly()
    {
        ddlPatientCat.Enabled = false;
        ddlPatientCat.CssClass = "form-control";
        ddlPatientCat.BackColor = Color.White;

        ddlPatientType.Enabled = false;
        ddlPatientType.CssClass = "form-control";
        ddlPatientType.BackColor = Color.White;

        txtDoctorsRemark.ReadOnly = true;
        txtDoctorsRemark.CssClass = "form-control";
        txtDoctorsRemark.BackColor = Color.White;

        txtPharmRemark.ReadOnly = true;
        txtPharmRemark.CssClass = "form-control";
        txtPharmRemark.BackColor = Color.White;

        txtPresDate.ReadOnly = true;
        txtPresDate.CssClass = "form-control";
        txtPresDate.BackColor = Color.White;

        CalendarExtender1.Enabled = false;

        ddlpatient.Enabled = false;
        ddlpatient.CssClass = "form-control";
        ddlpatient.BackColor = Color.White;

        ddlStaff.Enabled = false;
        ddlStaff.CssClass = "form-control";
        ddlStaff.BackColor = Color.White;

        ddlstatus.Enabled = false;
        ddlstatus.CssClass = "form-control";
        ddlstatus.BackColor = Color.White;

        ddlNumD.Enabled = false;
        ddlNumD.CssClass = "form-control";
        ddlNumD.BackColor = Color.White;

        ddldeliveredby.Enabled = false;
        ddldeliveredby.CssClass = "form-control";
        ddldeliveredby.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtPharmRemark.ReadOnly = false;
        ddlNumD.Enabled = true;
        ddlstatus.Enabled = true;
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            var c = from s in db.Patients
                    where s.PatientId == Convert.ToInt32(hfStaffId.Value)
                    select new
                    {
                        Name = s.FirstName.ToUpper() + " " + s.LastName.ToUpper(),
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlpatient.DataSource = c;
                ddlpatient.DataTextField = "Name";
                ddlpatient.DataValueField = "PatientId";
                ddlpatient.DataBind();

                Label1.Text = "";

                //Bind to upper textboxes
                var q = (from s in db.Patients
                         where s.PatientId == Convert.ToInt32(hfStaffId.Value)
                         select s).SingleOrDefault();

                if (q != null)
                {
                    //txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }


                    if (!string.IsNullOrEmpty(q.DOB))
                    {
                        txtDOB.Text = q.DOB;

                        DateTime Birthdate = Convert.ToDateTime(q.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }

                    var cat = from j in db.PatientCategories
                              where j.PatientCatId == Convert.ToInt32(q.PatientCategoryId)
                              select new
                              {
                                  j.Description,
                                  j.PatientCatId
                              };
                    if (cat.Count() > 0)
                    {
                        ddlPatientCat.DataSource = cat;
                        ddlPatientCat.DataTextField = "Description";
                        ddlPatientCat.DataValueField = "PatientCatId";
                        ddlPatientCat.DataBind();

                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = Color.White;
                    }
                    else
                    {
                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = Color.White;
                    }

                    try
                    {
                        if (q.SchemePriceCategory.SchemePriceCategoryId != null && q.SchemePriceCategory.SchemePriceCategoryId > 0)
                        {
                            var sch = (from f in db.SchemePriceCategories
                                       join k in db.HMOs on f.SchemeName equals k.HMOName
                                       where f.SchemePriceCategoryId == q.SchemePriceCategory.SchemePriceCategoryId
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

                                hideScheme.Visible = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            else
            {
                Label1.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }
    }
    protected void ddlDrug_SelectedIndexChanged(object sender, EventArgs e)
    {
        //foreach (ListViewItem gv in gvPrescription.Items)
        //{
        //HiddenField Iddetail = (gv.FindControl("RowId") as HiddenField);
        DropDownList ddldrug = (DropDownList)sender;
        ListViewItem gv = (ListViewItem)ddldrug.NamingContainer;
        //TextBox txtDosage = (TextBox)gv.FindControl("txtDosage");
        //TextBox txtQuantity = (TextBox)gv.FindControl("txtQuantity");

        HiddenField txtDrugid = (HiddenField)gv.FindControl("txtDrugid");
        TextBox txtSearchDrug = (TextBox)gv.FindControl("txtSearchDrug");

        int drugid = Convert.ToInt32(ddldrug.SelectedValue);
        NewDrugId = Convert.ToInt32(ddldrug.SelectedValue);
        string drugdesc = ddldrug.SelectedItem.Text;

        var item = (from m in db.Items where m.ItemName == drugdesc && m.ItemType == "Drug" select m).SingleOrDefault();
        if (item != null)
        {
            var ha = (from i in db.StockOnHands
                      where i.ItemId == item.ItemNameId
                      select i).SingleOrDefault();
            if (ha != null)
            {
                if (ha.QtyOnHand > 0)
                {

                    string Message = "";
                    Message = drugdesc + " has " + ha.QtyOnHand + " in quantity remaining.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
        }

        //}
    }
    protected void txtQuantity_TextChanged(object sender, EventArgs e)
    {
        decimal totalpayable = 0, total = 0;

        var setting = (from k in db.tblSettings
                       select k).Take(1).ToList().SingleOrDefault();

        TextBox txtQuantity = (TextBox)sender;
        ListViewItem row = (ListViewItem)txtQuantity.NamingContainer;
        TextBox txtDosage = (TextBox)row.FindControl("txtDosage");
        Label lblTotal = (Label)row.FindControl("lblTotal");

        HiddenField txtDrugid = (HiddenField)row.FindControl("txtDrugid");
        TextBox txtSearchDrug = (TextBox)row.FindControl("txtSearchDrug");

        //DropDownList ddldrug = (DropDownList)row.FindControl("ddldrug");
        TextBox txtUPrice = (TextBox)row.FindControl("txtUPrice");

        int qty = Convert.ToInt32(txtQuantity.Text);
        int drugid = Convert.ToInt32(txtDrugid.Value);
        string drugdesc = txtSearchDrug.Text;

        var item = (from m in db.Items where m.ItemName == drugdesc && m.ItemType == "Drug" select m).SingleOrDefault();
        if (item != null)
        {
            var ha = (from i in db.StockOnHands
                      where i.ItemId == item.ItemNameId
                      select i).SingleOrDefault();
            if (ha != null)
            {
                if (qty > ha.QtyOnHand)
                {
                    string Message = "";
                    Message = drugdesc + " has " + ha.QtyOnHand + " in quantity remaining.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    txtQuantity.Text = Convert.ToString(ha.QtyOnHand);
                    Page.SetFocus(txtQuantity);
                }
            }
        }

        var dr = (from v in db.Drugs where v.DrugId == drugid select v).SingleOrDefault();
        var pr = (from m in db.Patients where m.PatientId == Convert.ToInt32(ddlpatient.SelectedValue) select m).SingleOrDefault();

        decimal uPrice = 0, tot = 0, price;

        if (!string.IsNullOrEmpty(txtQuantity.Text) && !string.IsNullOrEmpty(txtUPrice.Text))
        {
            qty = Convert.ToInt32(txtQuantity.Text);
            uPrice = Convert.ToDecimal(txtUPrice.Text);
            if (ddlPatientCat.SelectedValue == "3")
            {
                int PId = Convert.ToInt32(pr.PatientId);
                if (pr.PatientSchemeId > 0)
                {
                    price = Convert.ToDecimal(dr.HospPrice);
                    uPrice = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));

                    tot = qty * uPrice;
                    lblTotal.Text = Convert.ToString(tot);
                    txtUPrice.Text = Convert.ToString(uPrice);

                }
            }
            else
            {
                price = Convert.ToDecimal(dr.HospPrice);
                uPrice = Convert.ToDecimal(price);

                tot = qty * uPrice;
                lblTotal.Text = Convert.ToString(tot);
                txtUPrice.Text = Convert.ToString(uPrice);

            }
        }

        foreach (ListViewItem gv in gvPrescription.Items)
        {
            Label lblTotalx = (Label)gv.FindControl("lblTotal");
            if (!string.IsNullOrEmpty(lblTotalx.Text))
            {
                total = total + Convert.ToDecimal(lblTotalx.Text);
            }

        }
        //get total payable
        totalpayable = total;
        lblTotalPayable.Text = string.Format("{0:N}", totalpayable);

        if (setting.PaymentPattern == "After Service")
        {
            //if (totalpayable > setting.DrugMaxAmount)
            //{
                //ddlstatus.Enabled = false;
                //ddlstatus.CssClass = "form-control";
                //ddlstatus.BackColor = System.Drawing.Color.White;

                //SubmitButton.Enabled = false;
                //SubmitButton.CssClass = "btn btn-info";
                //MessageLabel.Text = "Total dispensed amount cannot be more than maximum amount allowed: " + string.Format("{0:N}", totalpayable);
               // MessageLabel.Focus();
           // }
        }
    }
    protected void txtUPrice_TextChanged(object sender, EventArgs e)
    {
        decimal totalpayable = 0, total = 0;
        TextBox txtUPrice = (TextBox)sender;
        ListViewItem row = (ListViewItem)txtUPrice.NamingContainer;
        Label lblTotal = (Label)row.FindControl("lblTotal");
        TextBox txtQuantity = (TextBox)row.FindControl("txtQuantity");
        //DropDownList ddldrug = (DropDownList)row.FindControl("ddldrug");

        HiddenField txtDrugid = (HiddenField)row.FindControl("txtDrugid");
        TextBox txtSearchDrug = (TextBox)row.FindControl("txtSearchDrug");

        if (!string.IsNullOrEmpty(txtQuantity.Text))
        {
            int qty = Convert.ToInt32(txtQuantity.Text);
            int drugid = Convert.ToInt32(txtDrugid.Value);

            var dr = (from v in db.Drugs where v.DrugId == drugid select v).SingleOrDefault();

            var pr = (from m in db.Patients where m.PatientId == Convert.ToInt32(ddlpatient.SelectedValue) select m).SingleOrDefault();

            decimal uPrice = 0, tot = 0, price;

            if (!string.IsNullOrEmpty(txtQuantity.Text) && !string.IsNullOrEmpty(txtUPrice.Text))
            {
                qty = Convert.ToInt32(txtQuantity.Text);
                uPrice = Convert.ToDecimal(txtUPrice.Text);

                if (ddlPatientCat.SelectedValue == "3")
                {
                    int PId = Convert.ToInt32(pr.PatientId);
                    if (pr.PatientSchemeId > 0)
                    {
                        //price = Convert.ToDecimal(dr.HospPrice);
                        price = Convert.ToDecimal(uPrice);
                        uPrice = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));

                        tot = qty * uPrice;
                        lblTotal.Text = Convert.ToString(tot);
                        txtUPrice.Text = Convert.ToString(uPrice);

                    }
                }
                else
                {
                    //price = Convert.ToDecimal(dr.HospPrice);
                    price = Convert.ToDecimal(uPrice);
                    uPrice = Convert.ToDecimal(price);

                    tot = qty * uPrice;
                    lblTotal.Text = Convert.ToString(tot);
                    txtUPrice.Text = Convert.ToString(uPrice);
                }

            }
        }
        else
        {
            MessageLabel.Text = "Quantity is required. Please type the quantity before modifying the price.";
            txtQuantity.Focus();
            Page.SetFocus(txtQuantity);
        }

        foreach (ListViewItem gv in gvPrescription.Items)
        {
            Label lblTotalx = (Label)gv.FindControl("lblTotal");
            if (!string.IsNullOrEmpty(lblTotalx.Text))
            {
                total = total + Convert.ToDecimal(lblTotalx.Text);
            }

        }
        //get total payable
        totalpayable = total;
        lblTotalPayable.Text = string.Format("{0:N}", totalpayable);
    }
    protected void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        decimal totalpayable = 0, total = 0;
        var setting = (from k in db.tblSettings
                       select k).Take(1).ToList().SingleOrDefault();

        foreach (ListViewItem gv in gvPrescription.Items)
        {
            Label lblTotalx = (Label)gv.FindControl("lblTotal");
            if (!string.IsNullOrEmpty(lblTotalx.Text))
            {
                total = total + Convert.ToDecimal(lblTotalx.Text);
            }

        }

        if (setting.PaymentPattern == "After Service")
        {
            //get total payable
            totalpayable = total;
            //if (totalpayable > setting.DrugMaxAmount)
            //{
            //    ddlstatus.Enabled = false;
            //    ddlstatus.CssClass = "form-control";
            //    ddlstatus.BackColor = System.Drawing.Color.White;

            //    SubmitButton.Enabled = false;
            //    SubmitButton.CssClass = "btn btn-info";
            //    MessageLabel.Text = "Total dispensed amount cannot be more than maximum amount allowed: " + string.Format("{0:N}", totalpayable);
            //    MessageLabel.Focus();
            //}
            //else
            //{
            ddlstatus.Enabled = true;
                SubmitButton.Enabled = true;
                MessageLabel.Text = "Total dispensed amount payable is: " + string.Format("{0:N}", totalpayable);

            //}
        }
    }
}