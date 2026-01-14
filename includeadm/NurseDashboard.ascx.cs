using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_NurseDashboard : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, visitId, VisitId, Patid, edate;
    private int PatId;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];
                   
                   
                    loadingDropData();
                    getData();
                    getdesc();
                    insertPatientWait();

                    //Get Patient Waiting List
                    getWaitingListData();

                    //Get Patient on Admission List
                    getPatientsOnAdmission();

                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    txtname.BackColor = System.Drawing.Color.White;
                    txtDOB.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error, please try again later.";
            MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        try
        {
            txtUHIDNo.BackColor = System.Drawing.Color.White;

            var doc = (from i in db.Staffs
                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                       where i.StaffCatID == 1
                       select new
                       {
                           i.StaffID,
                           DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                       });

            if(doc.Count() > 0)
            {
                ddlDoctor.DataSource = doc;
                ddlDoctor.DataTextField = "DoctorName";
                ddlDoctor.DataValueField = "StaffID";
                ddlDoctor.DataBind();
            }


            var doca = (from i in db.Staffs
                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                       where i.StaffCatID == 1
                       select new
                       {
                           i.StaffID,
                           DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                       });

            if (doca.Count() > 0)
            {
                ddlDoctorName.DataSource = doca;
                ddlDoctorName.DataTextField = "DoctorName";
                ddlDoctorName.DataValueField = "StaffID";
                ddlDoctorName.DataBind();
            }

             var pCat = (from k in db.PatientCategories
                                select new
                                {
                                    k.PatientCatId,
                                    k.Description

                                });
                    if (pCat.Count() > 0)
                    {
                        ddlPatientCat.DataSource = pCat;
                        ddlPatientCat.DataTextField = "Description";
                        ddlPatientCat.DataValueField = "PatientCatId";
                        ddlPatientCat.DataBind();

                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = Color.White;
                    }

            var pat = from a in db.PatientTypes
                      select new
                      {
                          Name = a.TypeDescription,
                          a.PatientTypeID
                      };
            if (pat.Count() > 0)
            {
                ddlPatientType.DataSource = pat;
                ddlPatientType.DataTextField = "Name";
                ddlPatientType.DataValueField = "PatientTypeID";
                ddlPatientType.DataBind();

            }

            if (this.Page.Request["Patid"] != null)
            {
                Patid = Page.Request["Patid"];

                var n = from a in db.Patients
                        where a.PatientId.ToString() == Patid
                        select new
                        {
                            Name = a.FirstName + " " + a.LastName,
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlPatientId.DataSource = n;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

               
                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(Patid)
                          select new
                          {
                              Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                              a.PatientId,
                              a.DOB,
                              a.Gender,
                              a.PatientTypeId,
                              a.PatientCategoryId,
                              a.INOUTPatient
                          }).SingleOrDefault();
                if (pt != null)
                {
                    if (!string.IsNullOrEmpty(pt.DOB))
                    {
                        txtDOB.Text = pt.DOB;

                        DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }

                    txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }

                    ddlPatientType.SelectedValue = Convert.ToString(pt.PatientTypeId);

                    if (!string.IsNullOrEmpty(pt.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                    }

                    var p = (from i in db.Patients
                             where i.PatientId == PatId
                             select i).SingleOrDefault();

                    if (p != null)
                    {
                        txtUHIDNo.Text = p.UHIDNo;
                    }
                
                }
            }

            if (this.Page.Request["id"] != null || PatId > 0)
            {
                id = Page.Request["id"];

                var n = from a in db.Patients
                        where a.PatientId.ToString() == id || a.PatientId == PatId
                        select new
                        {
                            Name = a.FirstName + " " + a.LastName,
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlPatientId.DataSource = n;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(id) || a.PatientId == PatId
                          select new
                          {
                              Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                              a.PatientId,
                              a.DOB,
                              a.Gender,
                              a.PatientTypeId,
                              a.PatientCategoryId,
                              a.UHIDNo,
                              a.INOUTPatient
                          }).SingleOrDefault();
                if (pt != null)
                {
                    if (!string.IsNullOrEmpty(pt.DOB))
                    {
                        txtDOB.Text = pt.DOB;

                        DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }

                    txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }

                    if (!string.IsNullOrEmpty(pt.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                    }

                     ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                        ddlPatientType.SelectedValue = Convert.ToString(pt.PatientTypeId);
                        txtUHIDNo.Text = pt.UHIDNo;
                    


                }
            }
            if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
            {
                PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                var c = (from s in db.PatientVisitRecords
                         where s.PatientId == PatId
                         && s.VisitDate == edate && (s.ConsultationPayStatus == "Paid" || s.ConsultationPayStatus == "Not Billable" || s.ConsultationPayStatus == "HMO Cleared")
                         orderby s.PatientVisitRecordId descending
                         select s).SingleOrDefault();
                if (c != null)
                {
                    VisitId = c.PatientVisitRecordId.ToString();
                }
            }
            if (this.Page.Request["visitId"] != null || !string.IsNullOrEmpty(VisitId))
            {
                visitId = this.Page.Request["visitId"];
                var n = from a in db.Patients
                        join w in db.PatientVisitRecords on a.PatientId equals w.PatientId
                        where w.PatientVisitRecordId.ToString() == visitId || w.PatientVisitRecordId.ToString() == VisitId
                        && (w.ConsultationPayStatus == "Paid" || w.ConsultationPayStatus == "Not Billable" || w.ConsultationPayStatus == "HMO Cleared")
                        select new
                        {
                            Name = a.FirstName + " " + a.LastName,
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlPatientId.DataSource = n;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                        where a.PatientId == Convert.ToInt32(visitId)
                        select new
                        {
                            Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                            a.PatientId,
                            a.DOB,
                            a.Gender,
                            a.PatientCategoryId,
                            a.INOUTPatient
                        }).SingleOrDefault();
                if (pt != null)
                {
                    if (!string.IsNullOrEmpty(pt.DOB))
                    {
                        txtDOB.Text = pt.DOB;

                        DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }

                    if (pt.PatientCategoryId != null  && pt.PatientCategoryId == 3)
                    {
                        string hmoname = string.Empty;

                        var hmo = (from k in db.HMOs
                                   join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                                   where h.PatientId == PatId && k.HMOID == k.HMOID
                                   select k).SingleOrDefault();
                        if (hmo != null)
                        {
                            hmoname = hmo.HMOName;

                            txtname.Text = pt.Name + "-" + hmoname;
                        }
                    }
                    else
                    txtname.Text = pt.Name;

                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }

                    if (!string.IsNullOrEmpty(pt.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                    }
                }
            }

            var lm = from i in db.tblConsultations
                     select new
                     {
                         i.ConsultationID,
                         i.Description
                     };
            if (lm.Count() > 0)
            {
                ddlConsulationType.DataSource = lm;
                ddlConsulationType.DataTextField = "Description";
                ddlConsulationType.DataValueField = "ConsultationID";
                ddlConsulationType.DataBind();
                ddlConsulationType.Items.Insert(0, "Select Consultation-Type Billing");
            }


            if (this.Page.Request["visitId"] != null || !string.IsNullOrEmpty(VisitId))
            {
                visitId = this.Page.Request["visitId"];

                var o = (from a in db.PatientVisitRecords
                         where a.PatientVisitRecordId.ToString() == visitId || a.PatientVisitRecordId.ToString() == VisitId
                         && (a.ConsultationPayStatus == "Paid" || a.ConsultationPayStatus == "HMO Cleared" || a.ConsultationPayStatus == "Not Billable")
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtPatientBp.Text = o.PatientBP;
                    if(o.VisitTme == null)
                    {
                        txtVisitTime.Text = DateTime.Now.ToString("HH:mm:ss");
                    }
                    else
                    {
                        txtVisitTime.Text = o.VisitTme;
                    }
                    
                    txtPatientTem.Text = o.PatientTemperature;
                    txtVisitDate.Text = o.VisitDate;
                    txtPulseRate.Text = o.PulseRate;
                    txtRespRate.Text = o.RespiratoryRate;
                    txtPatientWeight.Text = o.PatientWeight;
                    txtDescription.Text = o.Description;
                    txtPatientHeight.Text = o.PatientHeight;
                    ddlPatientType.SelectedValue = Convert.ToString(o.Patient.PatientTypeId);
                    txtUHIDNo.Text = o.Patient.UHIDNo;
                    if (o.Patient.PatientCategoryId != null)
                    ddlPatientCat.SelectedValue = Convert.ToString(o.Patient.PatientCategoryId);

                    ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                    ddlConsultationVisitType.SelectedValue = Convert.ToString(o.ConsultationVisitType);
                    ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                    ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                    txtFrontdeskRemark.Text = o.FrontDeskRemark;

                    if (o.BillingIdUsed > 0)
                    {
                        DateTime VisitDate = DateTime.Now.Date;
                        DateTime CurrentDate = DateTime.Now.Date;
                        DateTime PrevExpiryDate = DateTime.Now;

                        var prev = (from a in db.PatientBillStatementDetails
                                    join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                    where a.PatientBillStateDetailsId == o.BillingIdUsed 
                                    && a.BillingTypeId == 101 && (a.PaymentStatus == "Paid" || a.PaymentStatus == "HMO Cleared")
                                    select new
                                    {
                                        a.PatientVisitRecordId,
                                        a.Amount,
                                        PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                        m.VisitDate

                                    }).SingleOrDefault();
                        if (prev != null)
                        {
                            txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                            HidePreviousPyament.Visible = true;

                            txtFamilyMember.Text = prev.PName;
                            HideFamilyMember.Visible = true;

                            try
                            {
                                VisitDate = Convert.ToDateTime(prev.VisitDate);
                                PrevExpiryDate = DateTime.Now.AddDays(-8);

                                int? Remainningdays = Convert.ToInt32((Convert.ToDateTime(VisitDate) - PrevExpiryDate).TotalDays);
                                if (Remainningdays > 0)
                                {
                                    txtRemainingDays.Text = Convert.ToString(Remainningdays) + " day(s) remaining";
                                    HideRemainingDays.Visible = true;

                                    HideLastVisit.Visible = true;
                                    txtLastVisit.Text = prev.VisitDate;
                                }
                            }
                            catch (Exception ex)
                            {
                                //
                            }
                        }
                    }

                    if (o.ConsultationPayStatus == "Paid" || o.ConsultationPayStatus == "HMO Cleared" || o.ConsultationPayStatus == "Not Billable")
                    {
                        lblStatus.Style.Add("color", "blue");
                    }
                    else if (o.ConsultationPayStatus == "Billed")
                    {
                        lblStatus.Style.Add("color", "red");
                    }
                    
                    ddlPayStatus.Enabled = false;
                    ddlPayStatus.CssClass = "form-control";
                    ddlPayStatus.BackColor = Color.White;

                    SubmitButton.Text = "Edit";

                    var pay = (from d in db.PatientBillStatementDetails
                                           where d.PatientId == o.PatientId
                                           && d.PatientVisitRecordId == o.PatientVisitRecordId
                                           && d.ID == Convert.ToInt32(o.ConsultationID)
                                           && d.Amount > 0
                                           && d.BillingTypeId == 101
                                           select d).Take(1).SingleOrDefault();
                    if (pay != null)
                    {
                        if (pay.PaymentStatus == "Paid" || pay.PaymentStatus == "HMO Cleared" || pay.PaymentStatus == "Not Billable")
                        {
                            SubmitButton.Text = "Edit";
                            ReadOnly();
                            SubmitButton.CausesValidation = false;

                            var fup = (from u in db.PatientVisitRecordFollowups
                                       where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                       && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                       orderby u.PatientVisitRecordFollowupId descending
                                       select u).ToList();
                            if (fup.Count() > 0)
                            {
                                if (fup.Count() == 1)
                                {
                                    var fup1 = (from u in db.PatientVisitRecordFollowups
                                               where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                               && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                               orderby u.PatientVisitRecordFollowupId descending
                                               select u).SingleOrDefault();
                                    if(fup1.PatientTemperature == null)
                                    SetInitialRow();
                                }

                                hidefollowupVitals.Visible = true;
                                getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);
                            }
                        }
                        else
                        {
                            MessageLabel.Text = "Our record shows that you have an outstanding consultation bill payment. Kindly make payment before vitals.";
                            MessageLabel.Visible = true;
                            SubmitButton.Enabled = false;
                        }
                    }
                    else
                    {
                        var fup = (from u in db.PatientVisitRecordFollowups
                                   where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                   && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                   orderby u.PatientVisitRecordFollowupId descending
                                   select u).ToList();
                        if (fup.Count() > 0)
                        {
                            if (fup.Count() == 1)
                            {
                                var fup1 = (from u in db.PatientVisitRecordFollowups
                                            where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                            && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                            orderby u.PatientVisitRecordFollowupId descending
                                            select u).SingleOrDefault();
                                if (fup1.PatientTemperature == null)
                                    SetInitialRow();
                            }

                            hidefollowupVitals.Visible = true;
                            getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);
                        }
                    }

                    patientPage.Visible = true;
                }

                //Bind data to upper textboxes for patient visit
                var pt = (from a in db.PatientVisitRecords
                          join p in db.Patients on a.PatientId equals p.PatientId
                          where a.PatientVisitRecordId.ToString() == visitId && (a.ConsultationPayStatus == "Paid" || a.ConsultationPayStatus == "Not Billable" || a.ConsultationPayStatus == "HMO Cleared")
                          && a.PatientId == p.PatientId
                          select new
                          {
                              Name = p.FirstName.ToUpper() + " " + p.LastName.ToUpper(),
                              a.PatientId,
                              p.DOB,
                              p.Gender,
                              p.PatientCategoryId,
                              p.INOUTPatient
                          }).SingleOrDefault();
                if (pt != null)
                {
                    if (!string.IsNullOrEmpty(pt.DOB))
                    {
                        txtDOB.Text = pt.DOB;

                        DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }

                    if (pt.PatientCategoryId != null && pt.PatientCategoryId == 3)
                    {
                        string hmoname = string.Empty;

                        var hmo = (from k in db.HMOs
                                   join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                                   where h.PatientId == PatId && k.HMOID == k.HMOID
                                   select k).SingleOrDefault();
                        if (hmo != null)
                        {
                            hmoname = hmo.HMOName;

                            txtname.Text = pt.Name + "-" + hmoname;
                        }
                    }
                    else
                    txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }

                    if (!string.IsNullOrEmpty(pt.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                    }
                }
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
        }
    }
    protected void getdesc()
    {
        try
        {
            var st = (from w in db.Patients
                      where w.PatientId.ToString() == ddlPatientId.SelectedValue
                      select w).SingleOrDefault();
            if (st != null)
            {
                string date1 = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                txtDescription.Text = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;
                txtDescription.ReadOnly = true;
                txtDescription.BackColor = Color.White;
                txtDescription.CssClass = "form-control";
            }
            else
            {
                txtDescription.Text = "";
            }
        }
        catch(Exception s)
        {
            //
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {

        if (SubmitButton.Text == "Submit")
        {
            try
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    PatientVisitRecord nt = new PatientVisitRecord();
                    nt.PatientBP = txtPatientBp.Text;
                    nt.VisitTme = txtVisitTime.Text;
                    nt.PatientTemperature = txtPatientTem.Text;
                    nt.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                    nt.PatientWeight = txtPatientWeight.Text;
                    nt.RespiratoryRate = txtRespRate.Text;
                    nt.PulseRate = txtPulseRate.Text;
                    nt.Description = txtDescription.Text;
                    nt.PatientHeight = txtPatientHeight.Text;
                    nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                    nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                    nt.DoctorStaffID = Convert.ToInt32(ddlDoctor.SelectedValue);

                    if (txtPatientBp.Text == string.Empty || txtPatientTem.Text == string.Empty || txtPatientWeight.Text == string.Empty ||
                        txtPatientHeight.Text == string.Empty || ddlPatientId.SelectedValue == string.Empty)
                    {
                        MessageLabel.Text = "Fill in the complete details";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                    else
                    {
                        var q = (from o in db.PatientVisitRecords
                                 where o.PatientId == nt.PatientId
                                 && o.VisitDate == nt.VisitDate
                                select o).SingleOrDefault();
                        if (q != null)
                        {
                            q.DoctorStaffID = Convert.ToInt32(ddlDoctor.SelectedValue);
                            q.PatientBP = txtPatientBp.Text;
                            q.VisitTme = txtVisitTime.Text;
                            q.PatientTemperature = txtPatientTem.Text;
                            if (string.IsNullOrEmpty(q.VisitDate))
                            {
                                q.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                            }
                            q.PatientWeight = txtPatientWeight.Text;
                            if (string.IsNullOrEmpty(q.Description))
                            {
                                q.Description = txtDescription.Text;
                            }
                            q.PatientHeight = txtPatientHeight.Text;
                            q.RespiratoryRate = txtRespRate.Text;
                            q.PulseRate = txtPulseRate.Text;
                            if (q.PatientId == null || q.PatientId == 0)
                            {
                                q.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                            }
                            q.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                            db.SubmitChanges();


                            PatientInWait pw = new PatientInWait();
                            pw.PatientID = q.PatientId;
                            pw.Status = "Waiting to see Doctor";
                            if (!string.IsNullOrEmpty(ddlPatientType.SelectedValue))
                            {
                                pw.FileCategory = ddlPatientType.SelectedItem.Text;
                            }
                            pw.DoctorName = ddlDoctor.SelectedItem.Text;
                            pw.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                            pw.DateAdmitted = q.VisitTme;//used DateAdmitted to store Time
                            pw.PatientVisitRecordId = q.PatientVisitRecordId;

                            var stat = (from i in db.PatientInWaits
                                        where i.PatientID == pw.PatientID //&& i.CreatedDate == pw.CreatedDate
                              && i.PatientVisitRecordId == pw.PatientVisitRecordId
                                        select i).SingleOrDefault();
                            if (stat == null)
                            {
                                db.PatientInWaits.InsertOnSubmit(pw);
                                db.SubmitChanges();
                            }
                            else
                            {
                                stat.Status = "Waiting to see Doctor";
                                if (!string.IsNullOrEmpty(ddlPatientType.SelectedValue))
                                {
                                    pw.FileCategory = ddlPatientType.SelectedItem.Text;
                                }
                                pw.DoctorName = ddlDoctor.SelectedItem.Text;
                                db.SubmitChanges();
                            }

                            MessageLabel.Visible = true;
                            SubmitButton.Text = "Edit";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            db.PatientVisitRecords.InsertOnSubmit(nt);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientVisitRecordId, PatientId, VisitDate, PatientWeight, PatientHeight, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                            newvalue = nt.PatientVisitRecordId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.VisitDate + ", " + nt.PatientWeight + ", " + nt.PatientHeight + ", " + nt.PulseRate + ", " + nt.RespiratoryRate + ", " + nt.PatientBP + ", " + nt.PatientTemperature + ", " + nt.Description + ", " + nt.StaffRemark;
                            u.insertAtrail("PatientVisitRecord", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            if (nt.PatientVisitRecordId > 0)
                            {

                                Patid = nt.PatientId.ToString();
                                MessageLabel.Text = ddlPatientId.SelectedItem.Text + " visiting record is saved.";
                                

                                var ka = (from h in db.Patients
                                          where h.PatientId == nt.PatientId
                                          select h).SingleOrDefault();
                                if (ka.PatientTypeId == 1)
                                {                                   

                                    MessageLabel.Visible = true;
                                    SubmitButton.Text = "Edit";
                                    MessageLabel.Focus();
                                }
                                else
                                {
                                    MessageLabel.Visible = true;
                                    SubmitButton.Text = "Edit";
                                    MessageLabel.Focus();
                                
                                }
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to save patient visit record, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            //try
            //{
                if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
                {
                    PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                    edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
                    var c = (from s in db.PatientVisitRecords
                             where s.PatientId == PatId
                             && s.VisitDate == edate
                             orderby s.PatientVisitRecordId descending
                             select s).SingleOrDefault();
                    if (c != null)
                    {
                        VisitId = c.PatientVisitRecordId.ToString();
                    }
                }

                if (this.Page.Request["visitId"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        visitId = (string)this.Page.Request["visitId"];

                        var nt = (from a in db.PatientVisitRecords
                                  where a.PatientVisitRecordId.ToString() == visitId || a.PatientVisitRecordId.ToString() == VisitId
                                  select a).SingleOrDefault();
                        var au = (from a in db.PatientVisitRecords
                                  where a.PatientVisitRecordId.ToString() == visitId || a.PatientVisitRecordId.ToString() == VisitId
                                  select a).SingleOrDefault();

                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string VisitDate = au.VisitDate;
                        string PatientWeight = au.PatientWeight;
                        string PatientHeight = au.PatientHeight;
                        string VisitTime = au.VisitTme;
                        string PulseRate = au.PulseRate;
                        string RespRate = au.RespiratoryRate;
                        string PatientBP = au.PatientBP;
                        string PatientTemperature = au.PatientTemperature;
                        string Description = au.Description;
                        string StaffRemark = au.StaffRemark;
                                                
                        nt.DoctorStaffID = Convert.ToInt32(ddlDoctor.SelectedValue);
                        nt.PatientBP = txtPatientBp.Text;
                        nt.VisitTme = txtVisitTime.Text;
                        nt.PatientTemperature = txtPatientTem.Text;
                        if (string.IsNullOrEmpty(nt.VisitDate))
                        {
                            nt.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                        }
                        nt.PatientWeight = txtPatientWeight.Text;
                        if (string.IsNullOrEmpty(nt.Description))
                        {
                            nt.Description = txtDescription.Text;
                        }
                        nt.PatientHeight = txtPatientHeight.Text;
                        nt.RespiratoryRate = txtRespRate.Text;
                        nt.PulseRate = txtPulseRate.Text;
                        if (nt.PatientId == null || nt.PatientId == 0)
                        {
                            nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                        }
                        nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();


                        PatientInWait pw = new PatientInWait();
                        pw.PatientID = nt.PatientId;
                        pw.Status = "Waiting to see Doctor";
                        if (!string.IsNullOrEmpty(ddlPatientType.SelectedValue))
                        {
                            pw.FileCategory = ddlPatientType.SelectedItem.Text;
                        }
                        pw.DoctorName = ddlDoctor.SelectedItem.Text;
                        pw.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        pw.DateAdmitted = nt.VisitTme;//used DateAdmitted to store Time
                        pw.PatientVisitRecordId = nt.PatientVisitRecordId;

                          var stat = (from i in db.PatientInWaits
                                      where i.PatientID == pw.PatientID //&& i.CreatedDate == pw.CreatedDate
                            && i.PatientVisitRecordId == pw.PatientVisitRecordId
                            select i).SingleOrDefault();
                          if (stat == null)
                          {
                              db.PatientInWaits.InsertOnSubmit(pw);
                              db.SubmitChanges();
                          }
                        else
                          {
                              stat.Status = "Waiting to see Doctor";
                              if (!string.IsNullOrEmpty(ddlPatientType.SelectedValue))
                              {
                                  pw.FileCategory = ddlPatientType.SelectedItem.Text;
                              }
                              pw.DoctorName = ddlDoctor.SelectedItem.Text;
                              db.SubmitChanges();
                          }

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientVisitRecordId, PatientId, VisitDate, PatientWeight, PatientHeight, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                        newvalue = nt.PatientVisitRecordId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.VisitDate + ", " + nt.PatientWeight + ", " + nt.PatientHeight + ", " + nt.PulseRate + ", " + nt.RespiratoryRate + ", " + nt.PatientBP + ", " + nt.PatientTemperature + ", " + nt.Description + ", " + nt.StaffRemark;
                        oldvalue = PatientVisitRecordId + ", " + PatientId + ", " + VisitDate + ", " + PatientWeight + ", " + PatientHeight + ", " + PulseRate + ", " + RespRate + ", " + VisitTime + ", " + PatientBP + ", " + PatientTemperature + ", " + Description + ", " + StaffRemark;
                        u.insertAtrail("PatientVisitRecord", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = ddlPatientId.SelectedItem.Text + " visiting record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordView.aspx';</script>");
                    }

                }
                else
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        visitId = (string)this.Page.Request["visitId"];

                        var nt = (from a in db.PatientVisitRecords
                                  where a.PatientVisitRecordId.ToString() == HiddenFieldWaitId.Value
                                  select a).SingleOrDefault();

                        var au = (from a in db.PatientVisitRecords
                                  where a.PatientVisitRecordId.ToString() == HiddenFieldWaitId.Value 
                                  select a).SingleOrDefault();

                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string VisitDate = au.VisitDate;
                        string PatientWeight = au.PatientWeight;
                        string PatientHeight = au.PatientHeight;
                        string VisitTime = au.VisitTme;
                        string PulseRate = au.PulseRate;
                        string RespRate = au.RespiratoryRate;
                        string PatientBP = au.PatientBP;
                        string PatientTemperature = au.PatientTemperature;
                        string Description = au.Description;
                        string StaffRemark = au.StaffRemark;

                        nt.PatientBP = txtPatientBp.Text;
                        nt.VisitTme = txtVisitTime.Text;
                        nt.PatientTemperature = txtPatientTem.Text;
                        if (string.IsNullOrEmpty(nt.VisitDate))
                        {
                            //nt.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                        }
                        nt.PatientWeight = txtPatientWeight.Text;
                        if (string.IsNullOrEmpty(nt.Description))
                        {
                            nt.Description = txtDescription.Text;
                        }
                        nt.PatientHeight = txtPatientHeight.Text;
                        nt.RespiratoryRate = txtRespRate.Text;
                        nt.PulseRate = txtPulseRate.Text;
                        if (nt.PatientId == 0)
                        {
                            nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                        }
                       // nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();


                        PatientInWait pw = new PatientInWait();
                        pw.PatientID = nt.PatientId;
                        pw.Status = "Waiting to see Doctor";
                        if (!string.IsNullOrEmpty(ddlPatientType.SelectedValue))
                        {
                            pw.FileCategory = ddlPatientType.SelectedItem.Text;
                        }
                        pw.DoctorName = ddlDoctor.SelectedItem.Text;
                        pw.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        pw.DateAdmitted = nt.VisitTme;//used DateAdmitted to store Time
                        pw.PatientVisitRecordId = nt.PatientVisitRecordId;

                        var stat = (from i in db.PatientInWaits
                                    where i.PatientID == PatId && i.CreatedDate == pw.CreatedDate
                                    && i.PatientVisitRecordId.ToString() == HiddenFieldWaitId.Value
                                    select i).SingleOrDefault();
                        if (stat == null)
                        {
                            db.PatientInWaits.InsertOnSubmit(pw);
                            db.SubmitChanges();
                        }
                        else
                        {
                            stat.Status = "Waiting to see Doctor";
                            if (!string.IsNullOrEmpty(ddlPatientType.SelectedValue))
                            {
                                stat.FileCategory = ddlPatientType.SelectedItem.Text;
                            }
                            stat.DoctorName = ddlDoctor.SelectedItem.Text;
                            db.SubmitChanges();
                        }

                        AddPatientVisitation(nt.PatientId, nt.PatientVisitRecordId);

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientVisitRecordId, PatientId, VisitDate, PatientWeight, PatientHeight, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                        newvalue = nt.PatientVisitRecordId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.VisitDate + ", " + nt.PatientWeight + ", " + nt.PatientHeight + ", " + nt.PulseRate + ", " + nt.RespiratoryRate + ", " + nt.PatientBP + ", " + nt.PatientTemperature + ", " + nt.Description + ", " + nt.StaffRemark;
                        oldvalue = PatientVisitRecordId + ", " + PatientId + ", " + VisitDate + ", " + PatientWeight + ", " + PatientHeight + ", " + PulseRate + ", " + RespRate + ", " + VisitTime + ", " + PatientBP + ", " + PatientTemperature + ", " + Description + ", " + StaffRemark;
                        u.insertAtrail("PatientVisitRecord", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = ddlPatientId.SelectedItem.Text + " visiting record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordView.aspx';</script>");
                    }
                }
            //}
            //catch (Exception t)
            //{
            //    MessageLabel.Text = "Unable to update patient visit record, please try again.";
            //    MessageLabel.Focus();
            //}
        }
    }
    protected void NoReadOnly()
    {
        txtPatientBp.ReadOnly = false;
        txtVisitTime.ReadOnly = false;
        txtPatientTem.ReadOnly = false;
        txtVisitDate.ReadOnly = false;
        txtPatientWeight.ReadOnly = false;
        txtDescription.ReadOnly = false;
        txtPatientHeight.ReadOnly = false;
        txtPulseRate.ReadOnly = false;
        txtRespRate.ReadOnly = false;
        ddlPatientId.Enabled = true;
    }
    protected void ReadOnly()
    {
        txtPatientBp.ReadOnly = true;
        txtPatientBp.BackColor = Color.White;

        txtPulseRate.ReadOnly = true;
        txtPulseRate.BackColor = Color.White;

        txtRespRate.ReadOnly = true;
        txtRespRate.BackColor = Color.White;

        txtVisitTime.ReadOnly = true;
        txtVisitTime.BackColor = Color.White;

        txtPatientTem.ReadOnly = true;
        txtPatientTem.BackColor = Color.White;

        txtVisitDate.ReadOnly = true;
        txtVisitDate.BackColor = Color.White;

        txtPatientWeight.ReadOnly = true;
        txtPatientWeight.BackColor = Color.White;

        txtDescription.ReadOnly = true;
        txtDescription.BackColor = Color.White;

        txtPatientHeight.ReadOnly = true;
        txtPatientHeight.BackColor = Color.White;

        ddlPatientId.Enabled = false;
        ddlPatientId.BackColor = Color.White;
        ddlPatientId.CssClass = "form-control";

        ddlPatientCat.Enabled = false;
        ddlPatientCat.CssClass = "form-control";
        ddlPatientCat.BackColor = Color.White;

        ddlConsulationType.Enabled = false;
        ddlConsulationType.CssClass = "form-control";
        ddlConsulationType.BackColor = Color.White;
    }

    protected void ddlPatientId_SelectedIndexChanged(object sender, EventArgs e)
    {
        getdesc();
        MessageLabel.Text = "";
    }

    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientVistRecordView");
        }
        catch(Exception ex)
        {
            string Message = "Page currently unavailable, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        //try
        //{
            string PatName = Request.Form[txtSearch.UniqueID];
             PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var c = from s in db.Patients
                    where s.PatientId == PatId
                    select new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientId.DataSource = c;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();

                //getdesc();
                getData();

                loadingDropData();

                MessageLabel.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == PatId
                         select s).SingleOrDefault();

                if (q != null)
                {
                    if (q.PatientCategoryId != null && q.PatientCategoryId == 3)
                    {
                        string hmoname = string.Empty;

                        var hmo = (from k in db.HMOs
                                   join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                                   where h.PatientId == PatId && k.HMOID == k.HMOID
                                   select k).SingleOrDefault();
                        if (hmo != null)
                        {
                            hmoname = hmo.HMOName;
                            txtname.Text = q.FirstName + " " + q.LastName + "-" + hmoname;
                        }
                    }
                    else
                    txtname.Text = q.FirstName + " " + q.LastName;

                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }

                    if (!string.IsNullOrEmpty(q.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = q.INOUTPatient;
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
                }
            }
            else
            {
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }

            getPatientVisitationRecords();

        DateTime AdmissionDate = Convert.ToDateTime(edate);
        getPatientAdmissionData(AdmissionDate, PatId);

        var vis = (from k in db.PatientVisitRecords
                           where k.VisitDate == Convert.ToDateTime(edate).ToString("yyyy-MM-dd")
                           && k.PatientId == PatId
                           select k).ToList().SingleOrDefault();
        if (vis != null)
        {
            int PatVid = Convert.ToInt32(vis.PatientVisitRecordId);

            TreatmentData(PatId, PatVid);

            getPatientHistoryModal(PatId, PatVid);
        }


        hfStaffId.Value = Convert.ToString(PatId);
        //}
        //catch (Exception)
        //{
        //    MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
        //    MessageLabel.Focus();
        //}
    }

    protected void getWaitingListData()
    {
        //try
        //{
        edate = DateTime.Now.ToString("yyyy-MM-dd");
        if (!string.IsNullOrEmpty(txtSearchDate.Text))
            edate = txtSearchDate.Text;

        var setting = (from k in db.tblSettings
                           select k).ToList().SingleOrDefault();
        if (setting.PaymentPattern == "Before Service")
        {

            var c = from s in db.PatientInWaits
                    join pt in db.Patients on s.PatientID equals pt.PatientId
                    join bil in db.PatientBillStatementDetails on s.PatientVisitRecordId equals bil.PatientVisitRecordId
                    join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                    from k in u.DefaultIfEmpty()
                    where s.CreatedDate.Replace("/", "-") == edate &&
                     (s.Status == "Waiting for Vitals" || s.Status == "Waiting for Admission")
                    && s.PatientVisitRecord.VisitDate.Replace("/", "-") == edate
                   && s.PatientVisitRecordId == bil.PatientVisitRecordId
                   && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared" || bil.PaymentStatus == "Not Billable")
                   && bil.BillingTypeId == 101
                    orderby s.PatientInWaitID ascending
                    select new
                    {
                        s.PatientInWaitID,
                        Name = pt.FirstName + " " + pt.LastName,
                        s.RoomNo,
                        pt.UHIDNo,
                        s.PatientID,
                        Ward = k.wardcategory.WardCategoryDesc,
                        PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                        s.PatientVisitRecord.Description,
                        s.DoctorName,
                        s.Mobile,
                        WaitingDate = edate,
                        WaitingTime = s.DateAdmitted,
                        s.Status,
                        Age = CalculateYourAge(pt.DOB),
                        PatientType = getPatTypeDesc(Convert.ToInt32(pt.PatientTypeId))
                    };
            if (c.Count() > 0)
            {
                GridWaitingPat.DataSource = c;
                GridWaitingPat.DataBind();
                Label1.Text = "";
                WaitingListId.Visible = true;

                foreach(ListViewItem itm in GridWaitingPat.Items)
                {
                    LinkButton LinkButton1 = (LinkButton)itm.FindControl("LinkButton1");

                    int PatVWId = Convert.ToInt32(LinkButton1.CommandArgument.ToString());
                    var stat = (from i in db.PatientInWaits
                                where i.PatientInWaitID == PatVWId && i.Status == "Waiting for Vitals"
                                select i).SingleOrDefault();
                    if (stat != null)
                    {
                        LinkButton1.Text = "Add Vitals";
                    }

                    var admit = (from i in db.PatientInWaits
                                 where i.PatientInWaitID == PatVWId && i.Status == "Waiting for Admission"
                                 select i).SingleOrDefault();
                    if (admit != null)
                    {
                        LinkButton1.Text = "Assign Ward Room";
                    }

                }
            }
            else
            {
                Label1.Text = "No waiting patient found!";
                Page.Focus();
            }
        }
        else if(setting.PaymentPattern == "After Service")
        {
            var c = from s in db.PatientInWaits
                    join pt in db.Patients on s.PatientID equals pt.PatientId
                    join bil in db.PatientBillStatementDetails on s.PatientVisitRecordId equals bil.PatientVisitRecordId
                    join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                    from k in u.DefaultIfEmpty()
                    where s.CreatedDate.Replace("/", "-") == edate &&
                    (s.Status == "Waiting for Vitals" || s.Status == "Waiting for Admission")
                    && s.PatientVisitRecord.VisitDate.Replace("/", "-") == edate
                   && s.PatientVisitRecordId == bil.PatientVisitRecordId
                   && (bil.PaymentStatus == "Billed" || bil.PaymentStatus == "Not Billable")
                   && bil.BillingTypeId == 101
                    orderby s.PatientInWaitID ascending
                    select new
                    {
                        s.PatientInWaitID,
                        Name = pt.FirstName + " " + pt.LastName,
                        s.RoomNo,
                        pt.UHIDNo,
                        s.PatientID,
                        Ward = k.wardcategory.WardCategoryDesc,
                        PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                        s.PatientVisitRecord.Description,
                        s.DoctorName,
                        s.Mobile,
                        WaitingDate = edate,
                        WaitingTime = s.DateAdmitted,
                        s.Status,
                        Age = CalculateYourAge(pt.DOB),
                        PatientType = getPatTypeDesc(Convert.ToInt32(pt.PatientTypeId))
                    };
            if (c.Count() > 0)
            {
                GridWaitingPat.DataSource = c;
                GridWaitingPat.DataBind();
                Label1.Text = "";
                WaitingListId.Visible = true;
            }
            else
            {
                Label1.Text = "No waiting patient found!";
                Page.Focus();
            }
        }

        
        
        //}
        //catch (Exception ex)
        //{

        //}
    }

    protected void getPatientsOnAdmission()
    {
        //try
        //{
            var c = from s in db.PatientInWaits
                    join pt in db.Patients on s.PatientID equals pt.PatientId
                    join adm in db.PatientAdmissions on s.PatientID equals adm.PatientId
                    join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                    from k in u.DefaultIfEmpty()
                    where (s.Status == "Admission Room Assigned" || adm.AdmissionStatus == "Waiting for Admission") 
                    && pt.INOUTPatient == "Inpatient"
                            && s.PatientVisitRecordId == s.PatientVisitRecordId
                    orderby s.PatientInWaitID ascending
                    select new
                    {
                        s.PatientInWaitID,
                        Name = pt.FirstName + " " + pt.LastName,
                        s.RoomNo,
                        s.PatientID,
                        Ward = k.wardcategory.WardCategoryDesc,
                        s.PatientVisitRecord.Description,
                        s.DoctorName,
                        s.Mobile,
                        WaitingDate = edate,
                        WaitingTime = s.DateAdmitted,
                        s.Status
                    };
            if (c.Count() > 0)
            {
                grdPatientAdmission.DataSource = c;
                grdPatientAdmission.DataBind();
                Label1.Text = "";
                hidePatientAdmission.Visible = true;

                foreach (ListViewItem itm in grdPatientAdmission.Items)
                {
                    LinkButton LinkButton1 = (LinkButton)itm.FindControl("LinkButton1");
                    int PatVWId = Convert.ToInt32(LinkButton1.CommandArgument.ToString());

                    var admit = (from i in db.PatientInWaits
                                 where i.PatientInWaitID == PatVWId 
                                 && i.Status == "Admission Room Assigned"
                                 select i).SingleOrDefault();
                    if (admit != null)
                    {
                        LinkButton1.Text = "View Admission History";
                    }
                }
            }
            else
            {
                Label1.Text = "No Patient on Admission found!";
                Page.Focus();
            }
    }
    protected string getCatDesc(int? patCat)
    {
        string catDesc = string.Empty;

        var cd = (from i in db.PatientCategories
                  where i.PatientCatId == patCat
                  select i).SingleOrDefault();
        if (cd != null)
        {
            catDesc = cd.Description;
        }
        return catDesc;
    }
    protected string getPatTypeDesc(int? id)
    {
        string desc;

        var p = (from i in db.PatientTypes
                 where i.PatientTypeID == id
                 select i).SingleOrDefault();

        desc = p.TypeDescription;

        return desc;
    }

    private string CalculateYourAge(string DOBx)
    {
        DateTime Dob = Convert.ToDateTime(DOBx);

        DateTime Now = DateTime.Now;
        int Years = new DateTime(DateTime.Now.Subtract(Dob).Ticks).Year - 1;
        DateTime PastYearDate = Dob.AddYears(Years);
        int Months = 0;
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
        string patAge = string.Empty;
        if (!string.IsNullOrEmpty(DOBx))
        {
            patAge = String.Format("{0}Yr(s), {1}Mon(s), {2}Day(s)",
           Years, Months, Days);
        }
        else
        {
            patAge = "DOB is undefined";
        }
        return patAge;
    }
   

    protected void GridWaitingPat_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Edt":

                // int patientID;          

                //LinkButton LinkButton = (LinkButton)e.Item.FindControl("LinkButton1");
                edate = DateTime.Now.ToString("yyyy-MM-dd");
                hfStaffId.Value = e.CommandArgument.ToString();

                int PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                var stat = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId && i.Status == "Waiting for Vitals" 
                            select i).SingleOrDefault();
                if (stat != null)
                {
                    hfStaffId.Value = stat.PatientID.ToString();
                    PatId = Convert.ToInt32(stat.PatientID);

                    HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);

                    LinkButton LinkButton1 = (LinkButton)e.Item.FindControl("LinkButton1");
                    LinkButton1.Text = "Add Vitals";

                   // stat.Status = "Waiting to see Doctor";
                    //db.SubmitChanges();

                    SubmitButton.Text = "Edit";
                    SubmitButton.CausesValidation = false;
                }

                var admit = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId 
                            && i.Status == "Waiting for Admission" 
                            select i).SingleOrDefault();
                if (admit != null)
                {
                    hfStaffId.Value = stat.PatientID.ToString();
                    PatId = Convert.ToInt32(stat.PatientID);

                    HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);
                   LinkButton LinkButton1 =  (LinkButton)e.Item.FindControl("LinkButton1");
                   LinkButton1.Text = "Assign Ward Room";

                   // stat.Status = "Admission Room Assigned";
                    //db.SubmitChanges();

                    SubmitButton.Text = "Edit";
                    SubmitButton.CausesValidation = false;
                }

                DateTime VisitDate = DateTime.Now.Date;
                DateTime CurrentDate = DateTime.Now.Date;
                DateTime PrevExpiryDate = DateTime.Now;

                try
                {
                    //Bind data to upper textboxes
                    var pt = (from a in db.Patients
                              where a.PatientId == PatId
                              select new
                              {
                                  Name = getPatientName(a.PatientId),
                                  a.PatientId,
                                  a.DOB,
                                  a.Gender,
                                  a.PatientCategoryId,
                                  a.UHIDNo,
                                  a.INOUTPatient
                              }).SingleOrDefault();
                    if (pt != null)
                    {
                        if (pt.Gender == "M")
                        {
                            txtGender.Text = "MALE";
                        }
                        else if (pt.Gender == "F")
                        {
                            txtGender.Text = "FEMALE";
                        }

                        if (!string.IsNullOrEmpty(pt.INOUTPatient))
                        {
                            ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                        }

                        if (!string.IsNullOrEmpty(pt.DOB))
                        {
                            txtDOB.Text = pt.DOB;

                            DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                            DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                            //To get the number of days between two dates.
                            DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                            DateTime TodaysDate = Currentdate;
                            int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                            int NoDays = (daysDiff / 365);
                            txtAge.Text = Convert.ToString(NoDays);
                        }

                        if (pt.PatientCategoryId > 0)
                        {
                            ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                        }

                        patientPage.Visible = true;

                        txtname.Text = pt.Name;

                        if(!string.IsNullOrEmpty(pt.UHIDNo))
                            txtUHIDNo.Text = pt.UHIDNo;
                        
                    }
                }
                catch (Exception)
                {
                    MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
                    MessageLabel.Focus();
                }

                try
                {
                    var pa = from a in db.Patients
                             where a.PatientId == PatId
                             select new
                             {
                                 Name = getPatientName(a.PatientId),
                                 a.PatientId
                             };
                    if (pa.Count() > 0)
                    {
                        ddlPatientId.DataSource = pa;
                        ddlPatientId.DataTextField = "Name";
                        ddlPatientId.DataValueField = "PatientId";
                        ddlPatientId.DataBind();

                        ddlPatientId.Enabled = false;
                        ddlPatientId.CssClass = "form-control";
                        ddlPatientId.BackColor = Color.White;
                    }

                }
                catch (Exception ex)
                {

                }


                try
                {                  

                        var o = (from a in db.PatientVisitRecords
                                 where a.PatientId == PatId && a.PatientVisitRecordId == stat.PatientVisitRecordId
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtPatientBp.Text = o.PatientBP;
                            txtVisitTime.Text = o.VisitTme;
                            txtPatientTem.Text = o.PatientTemperature;
                            txtVisitDate.Text = o.VisitDate;
                            txtPulseRate.Text = o.PulseRate;
                            txtRespRate.Text = o.RespiratoryRate;
                            txtPatientWeight.Text = o.PatientWeight;
                            txtDescription.Text = o.Description;
                            txtPatientHeight.Text = o.PatientHeight;

                            if (o.BillingIdUsed > 0)
                            {
                                var prev = (from a in db.PatientBillStatementDetails
                                            join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                            where a.PatientBillStateDetailsId == o.BillingIdUsed
                                            && a.BillingTypeId == 101 && (a.PaymentStatus == "Paid" || a.PaymentStatus == "HMO Cleared")
                                            select new
                                            {
                                                a.PatientVisitRecordId,
                                                a.Amount,
                                                PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                                m.VisitDate

                                            }).SingleOrDefault();
                                if (prev != null)
                                {
                                    txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                                    HidePreviousPyament.Visible = true;

                                    txtFamilyMember.Text = prev.PName;
                                    HideFamilyMember.Visible = true;

                                    try
                                    {
                                        VisitDate = Convert.ToDateTime(prev.VisitDate);
                                        PrevExpiryDate = DateTime.Now.AddDays(-8);

                                        int? Remainningdays = Convert.ToInt32((Convert.ToDateTime(VisitDate) - PrevExpiryDate).TotalDays);

                                        if (Remainningdays > 0)
                                        {
                                            txtRemainingDays.Text = Convert.ToString(Remainningdays) + " day(s) remaining";
                                            HideRemainingDays.Visible = true;

                                            HideLastVisit.Visible = true;
                                            txtLastVisit.Text = prev.VisitDate;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        //
                                    }
                                }
                            }

                            
                            var wl = (from ka in db.PatientInWaits
                                      where ka.PatientID == o.PatientId
                                      && ka.PatientVisitRecordId == o.PatientVisitRecordId
                                      select ka).SingleOrDefault();

                            var doc = (from i in db.Staffs
                                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                                       where i.StaffCatID == 1 && sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper() == wl.DoctorName
                                       select new
                                       {
                                           i.StaffID,
                                           DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                                       });

                            if (doc.Count() > 0)
                            {
                                ddlDoctor.DataSource = doc;
                                ddlDoctor.DataTextField = "DoctorName";
                                ddlDoctor.DataValueField = "StaffID";
                                ddlDoctor.DataBind();
                            }


                            var pat = from a in db.PatientTypes
                                      where a.PatientTypeID == Convert.ToInt32(o.Patient.PatientTypeId)
                                      select new
                                      {
                                          Name = a.TypeDescription,
                                          a.PatientTypeID
                                      };
                            if (pat.Count() > 0)
                            {
                                ddlPatientType.DataSource = pat;
                                ddlPatientType.DataTextField = "Name";
                                ddlPatientType.DataValueField = "PatientTypeID";
                                ddlPatientType.DataBind();
                            }

                            var lm = from i in db.tblConsultations
                                     select new
                                     {
                                         i.ConsultationID,
                                         i.Description
                                     };
                            if (lm.Count() > 0)
                            {
                                ddlConsulationType.DataSource = lm;
                                ddlConsulationType.DataTextField = "Description";
                                ddlConsulationType.DataValueField = "ConsultationID";
                                ddlConsulationType.DataBind();
                                ddlConsulationType.Items.Insert(0, "Select Consultation-Type Billing");
                            }

                            if (o.ConsultationPayStatus == "Paid" || o.ConsultationPayStatus == "HMO Cleared" || o.ConsultationPayStatus == "Not Billable")
                            {
                                lblStatus.Style.Add("color", "blue");
                                txtFrontdeskRemark.Text = o.FrontDeskRemark;
                            }
                            else
                            {
                                lblStatus.Style.Add("color", "red");
                                txtFrontdeskRemark.Text = "Billed. Yet to pay.";
                            }
                            ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                            ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                            ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;

                            ddlPayStatus.Enabled = false;
                            ddlPayStatus.CssClass = "form-control";
                            ddlPayStatus.BackColor = Color.White;

                            var fup = (from u in db.PatientVisitRecordFollowups
                                       where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                       && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                       orderby u.PatientVisitRecordFollowupId descending
                                       select u).ToList();
                            if (fup.Count() > 0)
                            {
                                if (fup.Count() == 1)
                                {
                                    var fup1 = (from u in db.PatientVisitRecordFollowups
                                                where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                                && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                                orderby u.PatientVisitRecordFollowupId descending
                                                select u).SingleOrDefault();
                                    if (fup1.PatientTemperature == null)
                                        SetInitialRow();
                                }

                                hidefollowupVitals.Visible = true;
                                getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);
                            }

                    }
                    else
                    {
                        //Patient Vitals/Visitation Section Starts Here
                        getdesc();
                    }
                }
                catch (Exception ex)
                {

                }
                break;

        }
    }


    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("PatientVisitRecordFollowupId", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPatientTem1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPatientBp1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPulseRate1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtRespRate1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtVisitTime1", typeof(string)));
        dr = dt.NewRow();

        dr["PatientVisitRecordFollowupId"] = string.Empty;
        dr["txtPatientTem1"] = string.Empty;
        dr["txtPatientBp1"] = string.Empty;
        dr["txtPulseRate1"] = string.Empty;
        dr["txtRespRate1"] = string.Empty;
        dr["txtVisitTime1"] = DateTime.Now.ToString("HH:mm:ss"); 

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        grdPatientRecords.DataSource = dt;
        grdPatientRecords.DataBind();

    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
            if (hidefollowupVitals.Visible == true)
            {
                AddNewRowToGrid();
            }
            else
            {
                hidefollowupVitals.Visible = true;
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void grdPatientRecords_ItemDataBound(object sender, ListViewItemEventArgs e)
    {

    }
    protected void grdPatientRecords_ItemCreated(object sender, ListViewItemEventArgs e)
    {
        //
    }

    private void AddNewRowToGrid()
    {
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                {
                    drCurrentRow = dtCurrentTable.NewRow();
                    HiddenField PatientVisitRecordFollowupId = (grdPatientRecords.Items[u].FindControl("PatientVisitRecordFollowupId") as HiddenField);
                    TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                    TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                    TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                    TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                    TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);

                    dtCurrentTable.Rows[u]["PatientVisitRecordFollowupId"] = PatientVisitRecordFollowupId.Value;
                    dtCurrentTable.Rows[u]["txtPatientTem1"] = txtPatientTem1.Text;
                    dtCurrentTable.Rows[u]["txtPatientBp1"] = txtPatientBp1.Text;
                    dtCurrentTable.Rows[u]["txtPulseRate1"] = txtPulseRate1.Text;
                    dtCurrentTable.Rows[u]["txtRespRate1"] = txtRespRate1.Text;
                    dtCurrentTable.Rows[u]["txtVisitTime1"] = txtVisitTime1.Text;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                grdPatientRecords.DataSource = dtCurrentTable;
                grdPatientRecords.DataBind();
            }
        }
        else
        {
            if (grdPatientRecords.Items.Count > 0)
            {
                DataTable dt = new DataTable();
                DataRow dr = null;

                for (int u = 0; u <= grdPatientRecords.Items.Count - 1; u++)
                {
                    dt.Columns.Add(new DataColumn("PatientVisitRecordFollowupId", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtPatientTem1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtPatientBp1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtPulseRate1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtRespRate1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtVisitTime1", typeof(string)));
                    dr = dt.NewRow();

                    HiddenField PatientVisitRecordFollowupId = (grdPatientRecords.Items[u].FindControl("PatientVisitRecordFollowupId") as HiddenField);
                    TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                    TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                    TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                    TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                    TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);

                    dr["PatientVisitRecordFollowupId"] = PatientVisitRecordFollowupId.Value;
                    dr["txtPatientTem1"] = txtPatientTem1.Text;
                    dr["txtPatientBp1"] = txtPatientBp1.Text;
                    dr["txtPulseRate1"] = txtPulseRate1.Text;
                    dr["txtRespRate1"] = txtRespRate1.Text;
                    dr["txtVisitTime1"] = txtVisitTime1.Text;

                }
                dt.Rows.Add(dr);
                ViewState["CurrentTable"] = dt;

                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;

                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                    {
                        drCurrentRow = dtCurrentTable.NewRow();
                        HiddenField PatientVisitRecordFollowupId = (grdPatientRecords.Items[u].FindControl("PatientVisitRecordFollowupId") as HiddenField);
                        TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                        TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                        TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                        TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                        TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);

                        dtCurrentTable.Rows[u]["PatientVisitRecordFollowupId"] = PatientVisitRecordFollowupId.Value;
                        dtCurrentTable.Rows[u]["txtPatientTem1"] = txtPatientTem1.Text;
                        dtCurrentTable.Rows[u]["txtPatientBp1"] = txtPatientBp1.Text;
                        dtCurrentTable.Rows[u]["txtPulseRate1"] = txtPulseRate1.Text;
                        dtCurrentTable.Rows[u]["txtRespRate1"] = txtRespRate1.Text;
                        dtCurrentTable.Rows[u]["txtVisitTime1"] = txtVisitTime1.Text;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;

                    grdPatientRecords.DataSource = dtCurrentTable;
                    grdPatientRecords.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int u = 0; u <= dt.Rows.Count - 1; u++)
                {
                    HiddenField PatientVisitRecordFollowupId = (grdPatientRecords.Items[u].FindControl("PatientVisitRecordFollowupId") as HiddenField);
                    TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                    TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                    TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                    TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                    TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        PatientVisitRecordFollowupId.Value = dt.Rows[u]["PatientVisitRecordFollowupId"].ToString();
                        txtPatientTem1.Text = dt.Rows[u]["txtPatientTem1"].ToString();
                        txtPatientBp1.Text = dt.Rows[u]["txtPatientBp1"].ToString();
                        txtPulseRate1.Text = dt.Rows[u]["txtPulseRate1"].ToString();
                        txtRespRate1.Text = dt.Rows[u]["txtRespRate1"].ToString();
                        txtVisitTime1.Text = dt.Rows[u]["txtVisitTime1"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }


    protected void AddPatientVisitation(int? PatId, int? PatVId)
    {
        //try
        //{
        foreach (ListViewItem lv in grdPatientRecords.Items)
        {
            TextBox txtPatientTem1 = (lv.FindControl("txtPatientTem1") as TextBox);
            TextBox txtPatientBp1 = (lv.FindControl("txtPatientBp1") as TextBox);
            TextBox txtPulseRate1 = (lv.FindControl("txtPulseRate1") as TextBox);
            TextBox txtRespRate1 = (lv.FindControl("txtRespRate1") as TextBox);
            TextBox txtVisitTime1 = (lv.FindControl("txtVisitTime1") as TextBox);


            if (!string.IsNullOrEmpty(txtPatientTem1.Text) && !string.IsNullOrEmpty(txtPatientBp1.Text))
            {

                var stu = (from u in db.Patients
                           where u.PatientId == PatId
                           select u).SingleOrDefault();
                if (stu != null)
                {
                    //Update Patient Visitation Followup table
                    var fup = (from u in db.PatientVisitRecordFollowups
                               where u.PatientId == PatId && u.PatientVisitRecordId == PatVId
                               orderby u.PatientVisitRecordFollowupId descending
                               select u).Take(1).SingleOrDefault();
                    if (fup != null)
                    {
                        if (!string.IsNullOrEmpty(txtPulseRate1.Text))
                            fup.PulseRate = txtPulseRate1.Text;
                        if (!string.IsNullOrEmpty(txtPatientTem1.Text))
                            fup.PatientTemperature = txtPatientTem1.Text;
                        if (!string.IsNullOrEmpty(txtPatientBp1.Text))
                            fup.PatientBP = txtPatientBp1.Text;
                        if (!string.IsNullOrEmpty(txtRespRate1.Text))
                            fup.RespiratoryRate = txtRespRate1.Text;
                        if (!string.IsNullOrEmpty(txtVisitTime1.Text))
                            fup.VisitTme = txtVisitTime1.Text;
                                                
                        //save to db
                        db.SubmitChanges();
                    }

                }

            }
            else
            {

            }
        }
        //}
        //catch (Exception ex)
        //{


        //}
    }

    protected void getPatientVisitationData(int? PatId, int? PatVId)
    {
        var stu = (from u in db.PatientVisitRecordFollowups
                   join ps in db.Patients on u.PatientId equals ps.PatientId
                   where u.PatientId == ps.PatientId && ps.PatientId == PatId
                   && u.PatientVisitRecordId == PatVId
                   && u.Main_PatientVisitRecordId == u.PatientVisitRecordId
                   select new
                   {
                       u.PatientBP,
                       u.PatientTemperature,
                       u.RespiratoryRate,
                       u.PulseRate,
                       PatientVisitationId = u.PatientVisitRecordId,
                       u.VisitTme,
                       u.PatientId,
                       u.PatientVisitRecordFollowupId
                   }).Distinct().ToList();
        if (stu.Count() > 0)
        {
            grdPatientRecords.DataSource = stu;
            grdPatientRecords.DataBind();
            hidefollowupVitals.Visible = true;

            foreach (ListViewItem lv in grdPatientRecords.Items)
            {
                HiddenField PatientVisitRecordFollowupId = (lv.FindControl("PatientVisitRecordFollowupId") as HiddenField);
                TextBox txtPatientTem1 = (lv.FindControl("txtPatientTem1") as TextBox);
                TextBox txtPatientBp1 = (lv.FindControl("txtPatientBp1") as TextBox);
                TextBox txtPulseRate1 = (lv.FindControl("txtPulseRate1") as TextBox);
                TextBox txtRespRate1 = (lv.FindControl("txtRespRate1") as TextBox);
                TextBox txtVisitTime1 = (lv.FindControl("txtVisitTime1") as TextBox);

                if (!string.IsNullOrEmpty(PatientVisitRecordFollowupId.Value))
                {
                    var std = (from u in db.PatientVisitRecordFollowups
                               join ps in db.Patients on u.PatientId equals ps.PatientId
                               where u.PatientId == ps.PatientId && ps.PatientId == PatId
                               && u.PatientVisitRecordId == PatVId
                               && u.PatientVisitRecordFollowupId == Convert.ToInt32(PatientVisitRecordFollowupId.Value)
                               select new
                               {
                                   u.PatientBP,
                                   u.PatientTemperature,
                                   u.RespiratoryRate,
                                   u.PulseRate,
                                   PatientVisitationId = u.PatientVisitRecordId,
                                   u.VisitTme,
                                   u.PatientId,
                                   u.PatientVisitRecordFollowupId
                               }).SingleOrDefault();
                    if (std != null)
                    {
                        txtPatientTem1.Text = std.PatientTemperature;
                        txtPatientBp1.Text = std.PatientBP;
                        txtPulseRate1.Text = std.PulseRate;
                        txtRespRate1.Text = std.RespiratoryRate;
                        txtVisitTime1.Text = std.VisitTme;
                    }
                    if (!string.IsNullOrEmpty(std.PatientTemperature))
                    txtPatientTem1.Enabled = false;
                    txtPatientTem1.BackColor = System.Drawing.Color.White;
                    txtPatientTem1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.PatientBP))
                    txtPatientBp1.Enabled = false;
                    txtPatientBp1.BackColor = System.Drawing.Color.White;
                    txtPatientBp1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.PulseRate))
                    txtPulseRate1.Enabled = false;
                    txtPulseRate1.BackColor = System.Drawing.Color.White;
                    txtPulseRate1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.RespiratoryRate))
                    txtRespRate1.Enabled = false;
                    txtRespRate1.BackColor = System.Drawing.Color.White;
                    txtRespRate1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.VisitTme))
                        txtVisitTime1.Enabled = false;
                    txtVisitTime1.BackColor = System.Drawing.Color.White;
                    txtVisitTime1.CssClass = "form-control";
                }
            }

            //AddNewRowToGrid();
        }

    }
    void InsertAdmissionPaymentBillingDetails(DateTime? BillDate, int AdmissionID, int? PatientVisitRecordId, int? PatientId)
    {
        decimal roomAmt = 0;
        int patRoom = Convert.ToInt32(ddlRoomNumber.SelectedValue);
        var a = (from i in db.wardcategories
                 join b in db.wardrooms on i.WardCategoryid equals b.WardCategoryID
                 where b.WardRoomID == patRoom
                 select i).SingleOrDefault();
        if (a != null)
        {
            roomAmt = Convert.ToDecimal(a.WardAmount);
        }
        string billDesc = "";
        var bill = (from i in db.BillingTypes
                    where i.BillingTypeId == 107
                    select i).SingleOrDefault();
        if (bill != null)
        {
            billDesc = bill.BillingTypeDesc;
        }

        //go and insert into patientbillstatement table
        PatientBillStatementDetail d = new PatientBillStatementDetail();
        d.Amount = Convert.ToDecimal(roomAmt);
        d.BillDate = Convert.ToDateTime(BillDate).ToString("yyyy-MM-dd");
        d.BillingTypeId = 107;
        d.Description = Convert.ToString(billDesc);
        d.ID = Convert.ToInt32(AdmissionID);
        d.PatientVisitRecordId = PatientVisitRecordId;
        d.PatientId = PatientId;
        d.CreatedBy = EmployeeNumber;
        d.CreatedDate = Convert.ToDateTime(BillDate).ToString("yyyy-MM-dd");
        d.PaymentStatus = "Billed";

        db.PatientBillStatementDetails.InsertOnSubmit(d);
        db.SubmitChanges();


    }
    protected void insertPatientWait()
    {
        if (this.Page.Request["id"] != null || PatId > 0)
        {
            id = Page.Request["id"];

            
            //Bind data to upper textboxes
            var pt = (from a in db.PatientInWaits
                      where a.PatientID == Convert.ToInt32(id) || a.PatientID == PatId
                      select new
                      {
                          Name = a.Patient.FirstName.ToUpper() + " " + a.Patient.LastName.ToUpper(),
                          
                      }).SingleOrDefault();
            if (pt != null)
            {
                txtPatientName.Text = pt.Name;
               
            }
        } 

    }
   
    void loadingDropData()
    {
        var doc = (from i in db.Staffs
                   join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                   where i.StaffCatID == 1 //&& sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper() == wl.DoctorName
                   select new
                   {
                       i.StaffID,
                       DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                   });

        if (doc.Count() > 0)
        {
            ddlDoctorName.DataSource = doc;
            ddlDoctorName.DataTextField = "DoctorName";
            ddlDoctorName.DataValueField = "StaffID";
            ddlDoctorName.DataBind();
            ddlDoctorName.Items.Insert(0, "Select Doctor");
        }

        var c = (from i in db.wardrooms
                 join f in db.wardcategories on i.WardCategoryID equals f.WardCategoryid
                 select new
                 {
                     i.WardRoomID,
                     Description = i.RoomNumber + " " + f.WardCategoryDesc,

                 }).ToList();
        if (c != null)
        {
            ddlRoomNumber.DataSource = c;
            ddlRoomNumber.DataTextField = "Description";
            ddlRoomNumber.DataValueField = "WardRoomID";
            ddlRoomNumber.DataBind();
            ddlRoomNumber.Items.Insert(0, "Select Room");
        }
    }

    protected void GridWaitingPat1_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        HideAdmissionForm.Visible = true;
        insertPatientWait();
        patientPage.Visible = false;
        switch (e.CommandName)
        {
            case "Edt":

                // int patientID;          

                //LinkButton LinkButton = (LinkButton)e.Item.FindControl("LinkButton1");
                edate = DateTime.Now.ToString("yyyy-MM-dd");
                hfStaffId.Value = e.CommandArgument.ToString();

                int PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                var stat = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId && i.CreatedDate == edate
                            select i).SingleOrDefault();
                if (stat != null)
                {
                    hfStaffId.Value = stat.PatientID.ToString();
                    PatId = Convert.ToInt32(stat.PatientID);

                    HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);

                    // stat.Status = "Waiting to see Doctor";
                    //db.SubmitChanges();

                    SubmitButton.Text = "Edit";
                    SubmitButton.CausesValidation = false;
                }

                DateTime VisitDate = DateTime.Now.Date;
                DateTime CurrentDate = DateTime.Now.Date;
                DateTime PrevExpiryDate = DateTime.Now;

                try
                {
                    //Bind data to upper textboxes
                    var pt = (from a in db.Patients
                              where a.PatientId == PatId
                              select new
                              {
                                  Name = getPatientName(a.PatientId),
                                  a.PatientId,
                                  a.DOB,
                                  a.Gender,
                                  a.PatientCategoryId,
                                  a.UHIDNo,
                                  a.INOUTPatient
                              }).SingleOrDefault();
                    if (pt != null)
                    {
                        if (pt.Gender == "M")
                        {
                            txtGender.Text = "MALE";
                        }
                        else if (pt.Gender == "F")
                        {
                            txtGender.Text = "FEMALE";
                        }

                        if (!string.IsNullOrEmpty(pt.INOUTPatient))
                        {
                            ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                        }

                        if (!string.IsNullOrEmpty(pt.DOB))
                        {
                            txtDOB.Text = pt.DOB;

                            DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                            DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                            //To get the number of days between two dates.
                            DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                            DateTime TodaysDate = Currentdate;
                            int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                            int NoDays = (daysDiff / 365);
                            txtAge.Text = Convert.ToString(NoDays);
                        }

                        if (pt.PatientCategoryId > 0)
                        {
                            ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                        }

                        patientPage.Visible = false;

                        txtname.Text = pt.Name;
                        txtPatientName.Text = pt.Name;
                        

                    }
                }
                catch (Exception)
                {
                    MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
                    MessageLabel.Focus();
                }

                try
                {
                    var pa = from a in db.Patients
                             where a.PatientId == PatId
                             select new
                             {
                                 Name = getPatientName(a.PatientId),
                                 a.PatientId
                             };
                    if (pa.Count() > 0)
                    {
                        ddlPatientId.DataSource = pa;
                        ddlPatientId.DataTextField = "Name";
                        ddlPatientId.DataValueField = "PatientId";
                        ddlPatientId.DataBind();

                        ddlPatientId.Enabled = false;
                        ddlPatientId.CssClass = "form-control";
                        ddlPatientId.BackColor = Color.White;
                    }

                }
                catch (Exception ex)
                {

                }
                var com = (from i in db.PatientAdmissions
                           select new
                           {
                               i.DoctorID,
                               i.AdmissionRemark,
                           }).SingleOrDefault();
                if (com != null)
                {
                    txtDoctorComment.Text = com.AdmissionRemark;
                }
                          

                try
                {

                    var o = (from a in db.PatientVisitRecords
                             where a.PatientId == PatId && a.PatientVisitRecordId == stat.PatientVisitRecordId
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtPatientBp.Text = o.PatientBP;
                        txtVisitTime.Text = o.VisitTme;
                        txtPatientTem.Text = o.PatientTemperature;
                        txtVisitDate.Text = o.VisitDate;
                        txtPulseRate.Text = o.PulseRate;
                        txtRespRate.Text = o.RespiratoryRate;
                        txtPatientWeight.Text = o.PatientWeight;
                        txtDescription.Text = o.Description;
                        txtPatientHeight.Text = o.PatientHeight;

                        if (o.BillingIdUsed > 0)
                        {
                            var prev = (from a in db.PatientBillStatementDetails
                                        join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                        where a.PatientBillStateDetailsId == o.BillingIdUsed
                                        && a.BillingTypeId == 101 && (a.PaymentStatus == "Paid" || a.PaymentStatus == "HMO Cleared")
                                        select new
                                        {
                                            a.PatientVisitRecordId,
                                            a.Amount,
                                            PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                            m.VisitDate

                                        }).SingleOrDefault();
                            if (prev != null)
                            {
                                txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                                HidePreviousPyament.Visible = true;

                                txtFamilyMember.Text = prev.PName;
                                HideFamilyMember.Visible = true;

                                
                            }
                        }


                        var wl = (from ka in db.PatientInWaits
                                  where ka.PatientID == o.PatientId
                                  && ka.PatientVisitRecordId == o.PatientVisitRecordId
                                  select ka).SingleOrDefault();

                        var doc = (from i in db.Staffs
                                   join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                                   where i.StaffCatID == 1 && sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper() == wl.DoctorName
                                   select new
                                   {
                                       i.StaffID,
                                       DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                                   });

                        if (doc.Count() > 0)
                        {
                            ddlDoctor.DataSource = doc;
                            ddlDoctor.DataTextField = "DoctorName";
                            ddlDoctor.DataValueField = "StaffID";
                            ddlDoctor.DataBind();
                        }


                        ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorStaffID);
                        ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                        ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                        ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;

                        ddlPayStatus.Enabled = false;
                        ddlPayStatus.CssClass = "form-control";
                        ddlPayStatus.BackColor = Color.White;

                        var fup = (from u in db.PatientVisitRecordFollowups
                                   where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                   && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                   orderby u.PatientVisitRecordFollowupId descending
                                   select u).ToList();
                        if (fup.Count() > 0)
                        {
                            if (fup.Count() == 1)
                            {
                                var fup1 = (from u in db.PatientVisitRecordFollowups
                                            where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                            && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                            orderby u.PatientVisitRecordFollowupId descending
                                            select u).SingleOrDefault();
                                if (fup1.PatientTemperature == null)
                                    SetInitialRow();
                            }

                            hidefollowupVitals.Visible = true;
                            getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);
                        }

                    }
                    else
                    {
                        //Patient Vitals/Visitation Section Starts Here
                        getdesc();
                    }
                }
                catch (Exception ex)
                {

                }
                break;

        }
    }

    protected void ItemCollectionButton_Click(object sender, EventArgs e)
    {
        if (txtSearch.Text != null)
        {
            string PatName = Convert.ToString(txtSearch.Text);
            string docName = Convert.ToString(txtDoc.Text);
            var a = (from i in db.PatientAdmissions
                     select i).SingleOrDefault();
            if (a != null)
            {
                txtPatientAdmittedName.Text = PatName;
                txtDoc.Text=docName;
                inpatientcollection IC = new inpatientcollection();
                IC.NurRemarks = txtNurRemarks.Text;
                IC.Date = Convert.ToDateTime(txtDateCollected.Text);
                IC.ItemID =Convert.ToInt32(ddlItemType.SelectedValue);
                IC.DocRemarks = txtDoctorComment.Text;
                IC.Quantitycollected = txtItemCollected.Text;
                IC.Itemtype = ddlItemType.SelectedValue;
                IC.Quantityused = txtItemUsed.Text;
                IC.ItemID = Convert.ToInt32(ddlItemName.SelectedValue);
                IC.PatientID = Convert.ToInt32(PatName);
                IC.DoctorID = Convert.ToInt32(docName);

                db.inpatientcollections.InsertOnSubmit(IC);
                db.SubmitChanges();

            }
        }
    }
    void UpdateAdmissionDetails(int? PatientVisitRecordId, int? PatientId)
    {
        var admit = (from i in db.PatientInWaits
                     where i.PatientID == PatientId
                     && i.PatientVisitRecordId == PatientVisitRecordId
                     && i.Status == "Waiting for Admission"
                     select i).ToList().SingleOrDefault();
        if (admit != null)
        {
            admit.Status = "Admission Room Assigned";
            db.SubmitChanges();
        }


    }
    protected void grdPatientAdmission_ItemCommand(object sender, ListViewCommandEventArgs e)
    {

        switch (e.CommandName)
        {
            case "Edt":
                HideAdmissionForm.Visible = true;
                //LinkButton LinkButton = (LinkButton)e.Item.FindControl("LinkButton1");

                int PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                var stat = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId
                            select i).ToList().SingleOrDefault();
                if (stat != null)
                {
                    hfStaffId.Value = stat.PatientID.ToString();
                    PatId = Convert.ToInt32(stat.PatientID);
                    HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);

                  btnAdmission.Text = "Edit";
                   btnAdmission.CausesValidation = false;

                    DateTime VisitDate = Convert.ToDateTime(stat.DateAdmitted).Date;
                    DateTime CurrentDate = DateTime.Now.Date;


                    //Bind data to upper textboxes
                    var pt = (from a in db.Patients
                              where a.PatientId == PatId
                              select new
                              {
                                  Name = getPatientName(a.PatientId),
                                  a.PatientId,
                                  a.DOB,
                                  a.Gender,
                                  a.PatientCategoryId,
                                  a.UHIDNo,
                                  a.INOUTPatient
                              }).SingleOrDefault();
                    if (pt != null)
                    {
                        if (pt.Gender == "M")
                        {
                            txtGender.Text = "MALE";
                        }
                        else if (pt.Gender == "F")
                        {
                            txtGender.Text = "FEMALE";
                        }

                        if (!string.IsNullOrEmpty(pt.INOUTPatient))
                        {
                            ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                        }

                        if (!string.IsNullOrEmpty(pt.DOB))
                        {
                            txtDOB.Text = pt.DOB;

                            DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                            DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                            //To get the number of days between two dates.
                            DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                            DateTime TodaysDate = Currentdate;
                            int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                            int NoDays = (daysDiff / 365);
                            txtAge.Text = Convert.ToString(NoDays);
                        }

                        if (pt.PatientCategoryId > 0)
                        {
                            ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                        }

                        txtname.Text = pt.Name;
                        txtPatientName.Text = pt.Name;
                    }

                    var pa = from a in db.Patients
                             where a.PatientId == PatId
                             select new
                             {
                                 Name = getPatientName(a.PatientId),
                                 a.PatientId
                             };
                    if (pa.Count() > 0)
                    {
                        ddlPatientId.DataSource = pa;
                        ddlPatientId.DataTextField = "Name";
                        ddlPatientId.DataValueField = "PatientId";
                        ddlPatientId.DataBind();

                        ddlPatientId.Enabled = false;
                        ddlPatientId.CssClass = "form-control";
                        ddlPatientId.BackColor = Color.White;
                    }


                    var com = (from i in db.PatientAdmissions
                               where i.PatientId == PatId
                               && i.PatientVisitRecordId == stat.PatientVisitRecordId
                               select new
                               {
                                   i.DoctorID,
                                   i.AdmissionRemark,
                               }).ToList().SingleOrDefault();
                    if (com != null)
                    {
                        txtDoctorComment.Text = com.AdmissionRemark;
                    }


                    try
                    {

                        var o = (from a in db.PatientVisitRecords
                                 where a.PatientId == PatId
                                 && a.PatientVisitRecordId == stat.PatientVisitRecordId
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtPatientBp.Text = o.PatientBP;
                            txtVisitTime.Text = o.VisitTme;
                            txtPatientTem.Text = o.PatientTemperature;
                            txtVisitDate.Text = o.VisitDate;
                            txtPulseRate.Text = o.PulseRate;
                            txtRespRate.Text = o.RespiratoryRate;
                            txtPatientWeight.Text = o.PatientWeight;
                            txtDescription.Text = o.Description;
                            txtPatientHeight.Text = o.PatientHeight;

                            if (o.BillingIdUsed > 0)
                            {
                                var prev = (from a in db.PatientBillStatementDetails
                                            join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                            where a.PatientBillStateDetailsId == o.BillingIdUsed                                           
                                            select new
                                            {
                                                a.PatientVisitRecordId,
                                                a.Amount,
                                                PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                                m.VisitDate

                                            }).Take(1).SingleOrDefault();
                                if (prev != null)
                                {
                                    txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                                    HidePreviousPyament.Visible = true;

                                    txtFamilyMember.Text = prev.PName;
                                    HideFamilyMember.Visible = true;


                                }
                            }


                            var wl = (from ka in db.PatientInWaits
                                      where ka.PatientID == o.PatientId
                                      && ka.PatientVisitRecordId == o.PatientVisitRecordId
                                      select ka).SingleOrDefault();

                            var doc = (from i in db.Staffs
                                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                                       where i.StaffCatID == 1 && sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper() == wl.DoctorName
                                       select new
                                       {
                                           i.StaffID,
                                           DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                                       });

                            if (doc.Count() > 0)
                            {
                                ddlDoctor.DataSource = doc;
                                ddlDoctor.DataTextField = "DoctorName";
                                ddlDoctor.DataValueField = "StaffID";
                                ddlDoctor.DataBind();
                            }


                            ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorStaffID);
                            ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                            ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                            ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;

                            ddlPayStatus.Enabled = false;
                            ddlPayStatus.CssClass = "form-control";
                            ddlPayStatus.BackColor = Color.White;

                            var fup = (from u in db.PatientVisitRecordFollowups
                                       where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                       && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                       orderby u.PatientVisitRecordFollowupId descending
                                       select u).ToList();
                            if (fup.Count() > 0)
                            {
                                if (fup.Count() == 1)
                                {
                                    var fup1 = (from u in db.PatientVisitRecordFollowups
                                                where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                                && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                                orderby u.PatientVisitRecordFollowupId descending
                                                select u).SingleOrDefault();
                                    if (fup1.PatientTemperature == null)
                                        SetInitialRow();
                                }

                                hidefollowupVitals.Visible = true;
                                getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);

                                DateTime PDate = Convert.ToDateTime(o.VisitDate).Date;
                                getPatientAdmissionData(PDate, Convert.ToInt32(o.PatientId));

                                getPatientVisitationRecords();
                            }

                        }
                        else
                        {
                            //Patient Vitals/Visitation Section Starts Here
                            getdesc();
                        }
                    }
                    catch (Exception ex)
                    {

                    }

                }

                break;

        }
    }

    protected void getPatientVisitationRecords()
    {
        try
        {
            txtUHIDNo.BackColor = System.Drawing.Color.White;

            var doc = (from i in db.Staffs
                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                       where i.StaffCatID == 1
                       select new
                       {
                           i.StaffID,
                           DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                       });

            if (doc.Count() > 0)
            {
                ddlDoctor.DataSource = doc;
                ddlDoctor.DataTextField = "DoctorName";
                ddlDoctor.DataValueField = "StaffID";
                ddlDoctor.DataBind();
            }

            var pCat = (from k in db.PatientCategories
                        select new
                        {
                            k.PatientCatId,
                            k.Description

                        });
            if (pCat.Count() > 0)
            {
                ddlPatientCat.DataSource = pCat;
                ddlPatientCat.DataTextField = "Description";
                ddlPatientCat.DataValueField = "PatientCatId";
                ddlPatientCat.DataBind();

                ddlPatientCat.Enabled = false;
                ddlPatientCat.CssClass = "form-control";
                ddlPatientCat.BackColor = Color.White;
            }

            var pat = from a in db.PatientTypes
                      select new
                      {
                          Name = a.TypeDescription,
                          a.PatientTypeID
                      };
            if (pat.Count() > 0)
            {
                ddlPatientType.DataSource = pat;
                ddlPatientType.DataTextField = "Name";
                ddlPatientType.DataValueField = "PatientTypeID";
                ddlPatientType.DataBind();

            }

           var tag = from a in db.Patients
                       
                        select new
                        {
                            Name = a.FirstName + " " + a.LastName,
                            a.PatientId
                        };
                if (tag.Count() > 0)
                {
                    ddlPatientId.DataSource = tag;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

            if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
            {
                PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                edate = Convert.ToDateTime(txtSearchDate.Text).ToString("yyyy-MM-dd");

                var c = (from s in db.PatientVisitRecords
                         where s.PatientId == PatId
                         && s.VisitDate == edate 
                         orderby s.PatientVisitRecordId descending
                         select s).SingleOrDefault();
                if (c != null)
                {
                    VisitId = c.PatientVisitRecordId.ToString();
                }

                visitId = VisitId;
                var n = from a in db.Patients
                        join w in db.PatientVisitRecords on a.PatientId equals w.PatientId
                        where w.PatientVisitRecordId.ToString() == visitId || w.PatientVisitRecordId.ToString() == VisitId                       
                        select new
                        {
                            Name = a.FirstName + " " + a.LastName,
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlPatientId.DataSource = n;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(visitId)
                          select new
                          {
                              Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                              a.PatientId,
                              a.DOB,
                              a.Gender,
                              a.PatientCategoryId,
                              a.INOUTPatient
                          }).SingleOrDefault();
                if (pt != null)
                {
                    if (!string.IsNullOrEmpty(pt.DOB))
                    {
                        txtDOB.Text = pt.DOB;

                        DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(edate).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }

                    if (pt.PatientCategoryId != null && pt.PatientCategoryId == 3)
                    {
                        string hmoname = string.Empty;

                        var hmo = (from k in db.HMOs
                                   join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                                   where h.PatientId == PatId && k.HMOID == k.HMOID
                                   select k).SingleOrDefault();
                        if (hmo != null)
                        {
                            hmoname = hmo.HMOName;

                            txtname.Text = pt.Name + "-" + hmoname;
                        }
                    }
                    else
                        txtname.Text = pt.Name;

                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }

                    if (!string.IsNullOrEmpty(pt.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                    }
                }
            }

            var lm = from i in db.tblConsultations
                     select new
                     {
                         i.ConsultationID,
                         i.Description
                     };
            if (lm.Count() > 0)
            {
                ddlConsulationType.DataSource = lm;
                ddlConsulationType.DataTextField = "Description";
                ddlConsulationType.DataValueField = "ConsultationID";
                ddlConsulationType.DataBind();
                ddlConsulationType.Items.Insert(0, "Select Consultation-Type Billing");
            }


            if (!string.IsNullOrEmpty(VisitId))
            {

                var o = (from a in db.PatientVisitRecords
                         where a.PatientVisitRecordId.ToString() == VisitId                        
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtPatientBp.Text = o.PatientBP;
                        txtVisitTime.Text = o.VisitTme;
                    txtPatientTem.Text = o.PatientTemperature;
                    txtVisitDate.Text = o.VisitDate;
                    txtPulseRate.Text = o.PulseRate;
                    txtRespRate.Text = o.RespiratoryRate;
                    txtPatientWeight.Text = o.PatientWeight;
                    txtDescription.Text = o.Description;
                    txtPatientHeight.Text = o.PatientHeight;
                    ddlPatientType.SelectedValue = Convert.ToString(o.Patient.PatientTypeId);
                    txtUHIDNo.Text = o.Patient.UHIDNo;
                    if (o.Patient.PatientCategoryId != null)
                        ddlPatientCat.SelectedValue = Convert.ToString(o.Patient.PatientCategoryId);

                    ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                    ddlConsultationVisitType.SelectedValue = Convert.ToString(o.ConsultationVisitType);
                    ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                    ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                    txtFrontdeskRemark.Text = o.FrontDeskRemark;
                    ddlDoctor.SelectedValue =  Convert.ToString(o.DoctorStaffID);

                    if (o.BillingIdUsed > 0)
                    {
                        DateTime VisitDate = Convert.ToDateTime(edate);

                        var prev = (from a in db.PatientBillStatementDetails
                                    join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                    where a.PatientBillStateDetailsId == o.BillingIdUsed
                                    && a.BillingTypeId == 101 
                                    select new
                                    {
                                        a.PatientVisitRecordId,
                                        a.Amount,
                                        PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                        m.VisitDate

                                    }).Take(1).SingleOrDefault();
                        if (prev != null)
                        {
                            txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                            HidePreviousPyament.Visible = true;

                            txtFamilyMember.Text = prev.PName;
                            HideFamilyMember.Visible = true;

                            try
                            {
                                VisitDate = Convert.ToDateTime(prev.VisitDate);
                                DateTime PrevExpiryDate = Convert.ToDateTime(edate).AddDays(-8);

                                int? Remainningdays = Convert.ToInt32((Convert.ToDateTime(VisitDate) - PrevExpiryDate).TotalDays);
                                if (Remainningdays > 0)
                                {
                                    txtRemainingDays.Text = Convert.ToString(Remainningdays) + " day(s) remaining";
                                    HideRemainingDays.Visible = true;

                                    HideLastVisit.Visible = true;
                                    txtLastVisit.Text = prev.VisitDate;
                                }
                            }
                            catch (Exception ex)
                            {
                                //
                            }
                        }
                    }

                    if (o.ConsultationPayStatus == "Paid" || o.ConsultationPayStatus == "HMO Cleared" || o.ConsultationPayStatus == "Not Billable")
                    {
                        lblStatus.Style.Add("color", "blue");
                    }
                    else if (o.ConsultationPayStatus == "Billed")
                    {
                        lblStatus.Style.Add("color", "red");
                    }

                    ddlPayStatus.Enabled = false;
                    ddlPayStatus.CssClass = "form-control";
                    ddlPayStatus.BackColor = Color.White;

                    SubmitButton.Text = "Edit";

                    var pay = (from d in db.PatientBillStatementDetails
                               where d.PatientId == o.PatientId
                               && d.PatientVisitRecordId == o.PatientVisitRecordId
                               && d.ID == Convert.ToInt32(o.ConsultationID)
                               && d.Amount > 0
                               && d.BillingTypeId == 101
                               select d).Take(1).SingleOrDefault();
                    if (pay != null)
                    {
                        
                            SubmitButton.Text = "Edit";
                            ReadOnly();
                            SubmitButton.CausesValidation = false;

                            var fup = (from u in db.PatientVisitRecordFollowups
                                       where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                       && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                       orderby u.PatientVisitRecordFollowupId descending
                                       select u).ToList();
                            if (fup.Count() > 0)
                            {
                                if (fup.Count() == 1)
                                {
                                    var fup1 = (from u in db.PatientVisitRecordFollowups
                                                where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                                && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                                orderby u.PatientVisitRecordFollowupId descending
                                                select u).SingleOrDefault();
                                    if (fup1.PatientTemperature == null)
                                        SetInitialRow();
                                }

                                hidefollowupVitals.Visible = true;
                                getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);
                            }
                       
                    }
                    else
                    {
                        var fup = (from u in db.PatientVisitRecordFollowups
                                   where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                   && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                   orderby u.PatientVisitRecordFollowupId descending
                                   select u).ToList();
                        if (fup.Count() > 0)
                        {
                            if (fup.Count() == 1)
                            {
                                var fup1 = (from u in db.PatientVisitRecordFollowups
                                            where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                            && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                            orderby u.PatientVisitRecordFollowupId descending
                                            select u).SingleOrDefault();
                                if (fup1.PatientTemperature == null)
                                    SetInitialRow();
                            }

                            hidefollowupVitals.Visible = true;
                            getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);
                        }
                    }

                    patientPage.Visible = true;
                }

                
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected void getPatientAdmissionData(DateTime edate, int PatId)
    {
        var pat = (from u in db.Patients
                   where u.PatientId == PatId
                   select u).ToList().SingleOrDefault();

        var o = (from a in db.PatientAdmissions
                 where a.AdimissionDate == edate && a.PatientId == PatId
                 select a).ToList().SingleOrDefault();
        if (o != null)
        {
            txtDateAdmitted.Text = Convert.ToString(o.AdimissionDate);
            txtDoctorComment.Text = o.AdmissionRemark;
            if (o.WardRoomID > 0)
                ddlRoomNumber.SelectedValue = Convert.ToString(o.WardRoomID);

            txtPatientAdmittedName.Text = pat.FirstName + " " + pat.LastName;
            txtPatientName.Text = pat.FirstName + " " + pat.LastName;
            ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorID);

            btnAdmission.Text = "Edit";
            txtDoctorComment.Enabled = false;
            txtDoctorComment.BackColor = Color.White;
            txtDoctorComment.CssClass = "form-control";

            txtDoctorComment.Enabled = false;
            txtDoctorComment.BackColor = Color.White;
            txtDoctorComment.CssClass = "form-control";
            btnAdmission.CausesValidation = false;
        }
    }

    protected void btnAdmission_Click(object sender, EventArgs e)
    {
        if (btnAdmission.Text == "Edit")
        {
            btnAdmission.Text = "Save";
            txtDoctorComment.Enabled = true;
            ddlRoomNumber.Enabled = true;
            txtDateAdmitted.Enabled = true;
            btnAdmission.CausesValidation = false;
        }
        else if (btnAdmission.Text == "Save")
        {
            //try
            //{
                DateTime edate = Convert.ToDateTime(txtDateAdmitted.Text).Date; 
                int PatId = Convert.ToInt32(hfStaffId.Value);


                        var s = (from w in db.PatientAdmissions
                                 where w.AdimissionDate == edate 
                                 && w.PatientId == PatId
                                 select w).SingleOrDefault();
                        if (s != null)
                        {
                            if (!string.IsNullOrEmpty(txtDoctorComment.Text))
                             s.AdmissionRemark = txtDoctorComment.Text;
                            s.ModifiedDate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");
                            s.WardRoomID = Convert.ToInt32(ddlRoomNumber.SelectedValue);
                            db.SubmitChanges();


                            UpdateAdmissionDetails(s.PatientVisitRecordId, PatId);

                            //Insert Generate Patient Bill for Admission
                            InsertAdmissionPaymentBillingDetails(s.AdimissionDate, s.AdmissionId, s.PatientVisitRecordId, s.PatientId);
                        }
                    
            //}
            //catch (Exception ex)
            //{
            //    MessageLabel.Text = "Unable to update Patient record with " + txtDoctorComment.Text + ", please try again.";
            //    MessageLabel.Focus();
            //}
        }
    }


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

    protected void btnHistory_Click(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtSearchDate.Text))
            {
                DateTime edate = Convert.ToDateTime(txtSearchDate.Text);
                int PId = Convert.ToInt32(ddlPatientId.SelectedValue);

                var vis = (from k in db.PatientVisitRecords
                           where k.VisitDate == Convert.ToDateTime(edate).ToString("yyyy-MM-dd")
                           && k.PatientId == PId
                           select k).ToList().SingleOrDefault();
                if (vis != null)
                {
                    var tm = (from i in db.Treatments
                              where i.PatientId == Convert.ToInt32(PId)
                              && i.PatientVisitRecordId == Convert.ToInt32(vis.PatientVisitRecordId)
                              select i).SingleOrDefault();
                    if (tm != null)
                    {
                        // Call and display history Modal
                        hfStaffId.Value = tm.PatientId.ToString();
                        int PatId = Convert.ToInt32(tm.PatientId);
                        int Pid = Convert.ToInt32(PatId);
                        getPatientHistoryModal(Pid, tm.PatientVisitRecordId);
                        StringBuilder sb = new StringBuilder();
                        sb.Append(@"<script language='javascript'>");
                        sb.Append(@"$('#popupx').modal('show');");
                        sb.Append(@"</script>");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);

                    }

                }
            }
        }
        catch (Exception ex)
        {

        }
    }



    void getPatientHistoryModal(int id, int? pvId)
    {

        edate = DateTime.Now.ToString("yyyy-MM-dd");
        if (!string.IsNullOrEmpty(txtSearchDate.Text))
            edate = txtSearchDate.Text;

        try
        {
            var s = (from a in db.PatientComplains
                     join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                     //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b                    
                     orderby a.ComplainId descending
                     // from ba in b.DefaultIfEmpty()
                     where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                   && a.PatientVisitRecordId == pvId
                     //&& (ba.Main_PatientVisitRecordId == pvId)
                     select new
                     {
                         PatientName = getPatientName(a.Patient.PatientId),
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
                          PatientName = getPatientName(a.Patient.PatientId),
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
                       join c in db.LaboratoryNames on a.LaboratoryNameId equals c.LaboratoryNameId
                       join pay in db.PatientBillStatementDetails on a.LaboratoryNameId equals pay.ID into pa
                       //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                       orderby a.LabTestRequestId descending
                       // from ba in b.DefaultIfEmpty()
                       from pp in pa.DefaultIfEmpty()
                       where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                   && a.PatientVisitRecordId == pvId
                   && a.LaboratoryNameId == pp.ID && pp.BillingTypeId == 100
                       //&& (ba.Main_PatientVisitRecordId == pvId)
                       select new
                       {
                           PatientName = getPatientName(a.Patient.PatientId),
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
                           pp.PaymentStatus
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
                      join pay in db.PatientBillStatementDetails on a.DrugId equals pay.ID into pa
                      //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                      orderby a.PrescriptionId descending
                      //from ba in b.DefaultIfEmpty()
                      from pp in pa.DefaultIfEmpty()
                      where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                  && a.PatientVisitRecordId == pvId
                  && a.DrugId == pp.ID && pp.BillingTypeId == 102
                      //&& (ba.Main_PatientVisitRecordId == pvId)
                      select new
                      {
                          PatientName = getPatientName(a.Patient.PatientId),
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

                           //&& (ba.Main_PatientVisitRecordId == pvId)
                           select new
                           {
                               PatientName = getPatientName(a.Patient.PatientId),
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
    }


    //Treatment

    protected void btnTreatSubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (btnTreatSubmitButton.Text == "Submit")
            {
                try
                {
                        var pv = (from u in db.PatientVisitRecords
                                  where u.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                      && u.VisitDate == edate
                                  select u).SingleOrDefault();
                        if (pv != null)
                        {
                            var au = (from a in db.NurseTreatments
                                      where a.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                      && a.PatientVisitRecordId == pv.PatientVisitRecordId
                                      select a).SingleOrDefault();
                            if (au == null)
                            {
                                NurseTreatment nt = new NurseTreatment();
                                nt.NurseRemark = txtNurseRemark.Text;
                                nt.NurseId = Convert.ToInt32(ddlNurse.SelectedValue);
                                nt.TreatmentGiven = txtTreatmentGiven.Text;
                                nt.TreatmentTime = txtTreamentTime.Text;
                                nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                                nt.TreatmentDate = DateTime.Now.ToString("yyyy-MM-dd");
                                nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                                nt.PatientVisitRecordId = Convert.ToInt32(pv.PatientVisitRecordId);

                                if (!string.IsNullOrEmpty(txtTreamentTime.Text) && !string.IsNullOrEmpty(txtNurseRemark.Text))
                                {
                                    db.NurseTreatments.InsertOnSubmit(nt);
                                    db.SubmitChanges();

                                    if (nt.NurseTreatId > 0)
                                    {
                                        //go and update audit trail 
                                        UserAuditClass u = new UserAuditClass();
                                        string fieldname, oldvalue, newvalue;
                                        fieldname = oldvalue = newvalue = "";
                                        //name & concatinate all the fields here
                                        fieldname = "NurseTreatId, NurseRemark, PatientId, NurseId, PatientVisitRecordId, TreatmentDate, TreatmentTime, TreatmentGiven";
                                        newvalue = nt.NurseTreatId.ToString() + ", " + nt.NurseRemark + ", " + nt.PatientId.ToString() + ", " + nt.NurseId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.TreatmentDate + ", " + nt.TreatmentTime + ", " + nt.TreatmentGiven;
                                        u.insertAtrail("NurseTreatment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                        //audit trail ends here

                                        MessageLabel.Text = "Record of " + txtTreatmentGiven.Text + " is saved.";
                                        string Message = MessageLabel.Text;

                                        string url = "AddPatientServiceCharge.aspx?Pid=" + nt.PatientId + "&PVId=" + nt.PatientVisitRecordId;
                                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                                    }
                                }
                            }
                        }
                }
                catch (Exception)
                {
                    MessageLabel.Text = "Unable to save " + txtTreatmentGiven.Text + " treatment record, please try again.";
                    MessageLabel.Focus();
                }

            }
            else if (btnTreatSubmitButton.Text == "Edit")
            {
                btnTreatSubmitButton.Text = "Save";
                NoReadOnlyTreat();
                btnTreatSubmitButton.CausesValidation = true;
            }
            else if (btnTreatSubmitButton.Text == "Save")
            {
                try
                {
                    if (!string.IsNullOrEmpty(txtSearchDate.Text) && !string.IsNullOrEmpty(hfStaffId.Value))
                    {
                        edate = txtSearchDate.Text;
                        int Pid = Convert.ToInt32(hfStaffId.Value);

                            var nt = (from a in db.NurseTreatments
                                      where a.PatientId == Pid
                                      && a.TreatmentDate  == edate
                                      select a).SingleOrDefault();
                            if (nt != null)
                            {
                                var au = (from a in db.NurseTreatments
                                          where a.NurseTreatId == nt.NurseTreatId
                                          select a).SingleOrDefault();

                                string NurseTreatId = au.NurseTreatId.ToString();
                                string NurseRemark = au.NurseRemark;
                                string PatientId = au.PatientId.ToString();
                                string NurId = au.NurseId.ToString();
                                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                                string TreatmentDate = au.TreatmentDate;
                                string TreatmentTime = au.TreatmentTime;
                                string TreatmentGiven = au.TreatmentGiven;

                                nt.NurseRemark = txtNurseRemark.Text;
                                nt.TreatmentGiven = txtTreatmentGiven.Text;
                                nt.NurseId = Convert.ToInt32(ddlNurse.SelectedValue);
                                nt.TreatmentTime = txtTreamentTime.Text;
                                nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                                nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "NurseTreatId, NurseRemark, PatientId, NurseId, PatientVisitRecordId, TreatmentDate, TreatmentTime, TreatmentGiven";
                                newvalue = nt.NurseTreatId.ToString() + ", " + nt.NurseRemark + ", " + nt.PatientId.ToString() + ", " + nt.NurseId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.TreatmentDate + ", " + nt.TreatmentTime + ", " + nt.TreatmentGiven;
                                oldvalue = NurseTreatId + ", " + NurseRemark + ", " + PatientId + ", " + nt.NurseTreatId + ", " + PatientVisitRecordId + ", " + TreatmentDate + ", " + TreatmentTime + ", " + TreatmentGiven;
                                u.insertAtrail("NurseTreatment", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here

                                MessageLabel.Text = "Record of " + txtTreatmentGiven.Text + " has been updated.";
                                string Message = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                            }
                        

                    }
                }
                catch (Exception ex)
                {
                    MessageLabel.Text = "Unable to update treatment record to " + txtTreatmentGiven.Text + ", please try again.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
            //MessageLabel.Focus();
        }
    }

    protected void ReadOnlyTreat()
    {
        txtNurseRemark.ReadOnly = true;
        txtNurseRemark.CssClass = "form-control";
        txtNurseRemark.BackColor = Color.White;

        txtTreatmentGiven.ReadOnly = true;
        txtTreatmentGiven.CssClass = "form-control";
        txtTreatmentGiven.BackColor = Color.White;

        txtTreamentTime.ReadOnly = true;
        txtTreamentTime.CssClass = "form-control";
        txtTreamentTime.BackColor = Color.White;

        ddlPatientId.Enabled = false;
        ddlPatientId.CssClass = "form-control";
        ddlPatientId.BackColor = Color.White;

        ddlNurse.Enabled = false;
        ddlNurse.CssClass = "form-control";
        ddlNurse.BackColor = Color.White;
    }
    protected void NoReadOnlyTreat()
    {
        txtNurseRemark.ReadOnly = false;
        txtTreatmentGiven.ReadOnly = false;
        txtTreamentTime.ReadOnly = false;
        ddlPatientId.Enabled = true;
        ddlNurse.Enabled = true;
    }

    void TreatmentData(int id, int? pvId)
    {
        var i = from a in db.Staffs
                where a.StaffCatID == 2
                && a.StaffNumber == EmployeeNumber
                select new
                {
                    Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                    a.StaffID
                };
        if (i.Count() > 0)
        {
            ddlNurse.DataSource = i;
            ddlNurse.DataTextField = "Name";
            ddlNurse.DataValueField = "StaffID";
            ddlNurse.DataBind();
        }


        if (!string.IsNullOrEmpty(txtSearchDate.Text))
        {
            edate = txtSearchDate.Text;

            var o = (from a in db.NurseTreatments
                     where a.NurseTreatId == id 
                     && a.PatientVisitRecordId == pvId
                     select a).SingleOrDefault();
            if (o != null)
            {
                ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                txtNurseRemark.Text = o.NurseRemark;
                txtTreatmentGiven.Text = o.TreatmentGiven;
                txtTreamentTime.Text = o.TreatmentTime;
                ddlNurse.SelectedValue = Convert.ToString(o.NurseId);

                btnTreatSubmitButton.Text = "Edit";
                ReadOnlyTreat();
                btnTreatSubmitButton.CausesValidation = false;
                btnTreatSubmitButton.Enabled = false;
                btnTreatSubmitButton.CssClass = "btn btn-info";
            }
        }
    }
}