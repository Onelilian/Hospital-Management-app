using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_FrontDeskPatientAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, edate;
    private string VisitId, VisitationDesc;
    protected void Page_Load(object sender, EventArgs e)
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
                if (!IsPostBack)
                {
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    getdata();
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='/Login';</script>");
            }

        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error.";
            MessageLabel.Focus();
        }
    }
    protected void getdata()
    {
        try
        {
            txtUHIDNo.BackColor = System.Drawing.Color.White;

            var setting = (from k in db.tblSettings
                           select k).ToList().SingleOrDefault();
            if (setting.MultipleConsultant == "Yes")
            {
                var lm = from i in db.tblConsultations
                         where i.ConsultationID == 1 || i.ConsultationID == 5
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

                var tp = from i in db.tblConsultations
                         where i.ConsultationID == 1 || i.ConsultationID == 5
                         select new
                         {
                             i.ConsultationID,
                             i.Description
                         };
                if (tp.Count() > 0)
                {
                    ddlConsulationTypeTopup.DataSource = tp;
                    ddlConsulationTypeTopup.DataTextField = "Description";
                    ddlConsulationTypeTopup.DataValueField = "ConsultationID";
                    ddlConsulationTypeTopup.DataBind();
                    ddlConsulationTypeTopup.Items.Insert(0, "Select Consultation-Type Billing");
                }
            }
            else
            {
                var lm = from i in db.tblConsultations
                          where i.ConsultationID == 1 || i.ConsultationID == 5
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

                var tp = from i in db.tblConsultations
                          where i.ConsultationID == 1 || i.ConsultationID == 5
                         select new
                         {
                             i.ConsultationID,
                             i.Description
                         };
                if (tp.Count() > 0)
                {
                    ddlConsulationTypeTopup.DataSource = tp;
                    ddlConsulationTypeTopup.DataTextField = "Description";
                    ddlConsulationTypeTopup.DataValueField = "ConsultationID";
                    ddlConsulationTypeTopup.DataBind();
                    ddlConsulationTypeTopup.Items.Insert(0, "Select Consultation-Type Billing");
                }
            }

           


            if (this.Page.Request["visitId"] != null)
            {
                id = this.Page.Request["visitId"];
                var o = (from y in db.PatientVisitRecords
                         where y.PatientVisitRecordId.ToString() == id
                         select y).SingleOrDefault();
                if (o != null)
                {
                    ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                    txtFrontdeskRemark.Text = o.FrontDeskRemark;

                    if (!string.IsNullOrEmpty(o.ConsultationVisitType))
                        ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;
                    if (o.ConsultationPayStatus == "Paid")
                    {
                        lblStatus.Style.Add("color", "blue");
                        txtFrontdeskRemark.Text = "Paid. Okay for vitals.";
                    }
                    else if (o.ConsultationPayStatus == "HMO Cleared")
                    {
                        lblStatus.Style.Add("color", "blue");
                        txtFrontdeskRemark.Text = "HMO Cleared. Okay for vitals.";
                    }

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }

                FetchFrontDest();
            }

            txtBiilingAmt.Enabled = false;
            txtBiilingAmt.CssClass = "form-control";
            txtBiilingAmt.BackColor = Color.White;

            ddlPatientCat.Enabled = false;
            ddlPatientCat.CssClass = "form-control";
            ddlPatientCat.BackColor = Color.White;
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected void getdesc()
    {
        try
        {
            int PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
            var st = (from w in db.Patients
                      where w.PatientId == PatId
                      select w).SingleOrDefault();
            if (st != null)
            {
                string date1 = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");
                VisitationDesc = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;

            }

        }
        catch (Exception s)
        {
            //
        }
    }

    protected void FetchFrontDest()
    {
        try
        {
            if (this.Page.Request["visitId"] != null || VisitId != null)
            {
                id = this.Page.Request["visitId"];

                var c = (from s in db.PatientVisitRecords
                         where s.PatientVisitRecordId == Convert.ToInt32(id)
                         orderby s.PatientVisitRecordId descending
                         select s).SingleOrDefault();
                if (c != null)
                {
                    VisitId = c.PatientVisitRecordId.ToString();
                    if (!string.IsNullOrEmpty(c.ConsultationVisitType))
                        ddlConsultationVisitType.SelectedValue = c.ConsultationVisitType;
                }

                int PatId = Convert.ToInt32(c.PatientId);

                var q = (from s in db.Patients
                         where s.PatientId == PatId
                         select s).SingleOrDefault();
                if (q != null)
                {
                    var pCat = (from k in db.PatientCategories
                                where k.PatientCatId == q.PatientCategoryId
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
                    }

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

                            //txtname.Text = q.FirstName + " " + q.LastName + "-" + hmoname;
                        }
                    }
                    else
                       // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;

                    if (!string.IsNullOrEmpty(q.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = q.INOUTPatient;
                    }

                    PatientInfoId.Visible = true;
                    PatVisitnReasonId.Visible = true;

                    var pt = (from i in db.Patients
                              where i.PatientId == PatId
                              select new
                              {
                                  i.PatientId,
                                  TypeDesc = getDesc(Convert.ToInt32(i.PatientTypeId))
                              });
                    if (pt.Count() > 0)
                    {
                        ddlPatType.DataSource = pt;
                        ddlPatType.DataTextField = "TypeDesc";
                        ddlPatType.DataValueField = "PatientId";
                        ddlPatType.DataBind();
                    }

                    var p = (from i in db.Patients
                             where i.PatientId == PatId
                             select i).SingleOrDefault();

                    if (p != null)
                    {
                        txtUHIDNo.Text = p.UHIDNo;
                    }

                    edate = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");

                    var setting = (from k in db.tblSettings
                                   select k).ToList().SingleOrDefault();
                    if (setting.MultipleConsultant == "Yes")
                    {
                        var lm = from i in db.tblConsultations
                                  where i.ConsultationID == 1 || i.ConsultationID == 5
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

                        var tp = from i in db.tblConsultations
                                  where i.ConsultationID == 1 || i.ConsultationID == 5
                                 select new
                                 {
                                     i.ConsultationID,
                                     i.Description
                                 };
                        if (tp.Count() > 0)
                        {
                            ddlConsulationTypeTopup.DataSource = tp;
                            ddlConsulationTypeTopup.DataTextField = "Description";
                            ddlConsulationTypeTopup.DataValueField = "ConsultationID";
                            ddlConsulationTypeTopup.DataBind();
                            ddlConsulationTypeTopup.Items.Insert(0, "Select Consultation-Type Billing");
                        }
                    }
                    else
                    {
                        var lm = from i in db.tblConsultations
                                  where i.ConsultationID == 1 || i.ConsultationID == 5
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

                        var tp = from i in db.tblConsultations
                                  where i.ConsultationID == 1 || i.ConsultationID == 5
                                 select new
                                 {
                                     i.ConsultationID,
                                     i.Description
                                 };
                        if (tp.Count() > 0)
                        {
                            ddlConsulationTypeTopup.DataSource = tp;
                            ddlConsulationTypeTopup.DataTextField = "Description";
                            ddlConsulationTypeTopup.DataValueField = "ConsultationID";
                            ddlConsulationTypeTopup.DataBind();
                            ddlConsulationTypeTopup.Items.Insert(0, "Select Consultation-Type Billing");
                        }
                    }

                    ddlPatientCat.Enabled = false;
                    ddlPatientCat.CssClass = "form-control";
                    ddlPatientCat.BackColor = Color.White;

                    ddlPayStatus.Enabled = false;
                    ddlPayStatus.CssClass = "form-control";
                    ddlPayStatus.BackColor = Color.White;

                    int tid = Convert.ToInt32(id);
                    int vid = Convert.ToInt32(VisitId);

                    var o = (from y in db.PatientVisitRecords
                             where (y.PatientVisitRecordId == tid || y.PatientVisitRecordId == vid)
                             select y).SingleOrDefault();
                    if (o != null)
                    {
                        ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);

                        if (!string.IsNullOrEmpty(o.ConsultationVisitType))
                            ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;
                        if (o.ConsultationPayStatus == "Paid")
                        {
                            lblStatus.Style.Add("color", "blue");
                            txtFrontdeskRemark.Text = "Paid. Okay for vitals.";
                        }
                        else if (o.ConsultationPayStatus == "HMO Cleared")
                        {
                            lblStatus.Style.Add("color", "blue");
                            txtFrontdeskRemark.Text = "HMO Cleared. Okay for vitals.";
                        }
                        else
                        {
                            txtFrontdeskRemark.Text = o.FrontDeskRemark;
                            ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                        }

                        var bl = (from d in db.PatientBillStatementDetails
                                  where d.PatientId == o.PatientId
                                  && d.PatientVisitRecordId == o.PatientVisitRecordId
                                  //&& d.ID == Convert.ToInt32(o.ConsultationID)
                                  && d.BillingTypeId == 101
                                  select d).Take(1).SingleOrDefault();
                        if (bl != null)
                        {
                            txtBiilingAmt.Text = Convert.ToString(bl.Amount);
                            ddlConsulationType.SelectedItem.Text = Convert.ToString(bl.Description);
                            amountId.Visible = true;

                            ddlConsulationType.Enabled = false;
                            ddlConsulationType.CssClass = "form-control";
                            ddlConsulationType.BackColor = Color.White;
                        }
                        SubmitButton.Text = "Edit";
                        ReadOnly();
                        SubmitButton.CausesValidation = false;
                    }
                }

            }
            else
            {
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {

        }
    }

    protected string getDesc(int? patTypeID)
    {
        string desc;

        var pt = (from i in db.PatientTypes
                  where i.PatientTypeID == patTypeID
                  select i).SingleOrDefault();

        desc = pt.TypeDescription;

        return desc;
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            //try
            //{
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                int PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
                

                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];
                    int MainPVId = 0;

                    var setting = (from k in db.tblSettings select k).Take(1).ToList().SingleOrDefault();
                    //Get number of days Consultation Fee is valid 
                    int Validity = Convert.ToInt32(setting.ConsultationFeeValidity);
                                       
                    DateTime todate = DateTime.UtcNow.Date.AddDays(-Validity);
                    DateTime VisitDate = DateTime.UtcNow.Date;
                    DateTime ExpiryDate = DateTime.UtcNow.Date.AddDays(Validity);
                    DateTime PrevExpiryDate = DateTime.UtcNow ;

                    var lastvisit = (from k in db.PatientVisitRecords
                                     where k.PatientId == PatId && k.VisitDate != DateTime.UtcNow.ToString("yyyy-MM-dd")
                                     && k.ConsultationVisitType == "DAY 1"
                                     orderby k.PatientVisitRecordId descending
                                     select k).Take(1).SingleOrDefault();
                    if (lastvisit != null)
                    {
                        MainPVId = lastvisit.PatientVisitRecordId;                        
                    }

                    if (!string.IsNullOrEmpty(txtLastVisit.Text) && HideLastVisit.Visible == true)
                    {
                        VisitDate = Convert.ToDateTime(txtLastVisit.Text);
                        PrevExpiryDate = VisitDate.AddDays(Validity);
                    }

                    PatientVisitRecord pv = new PatientVisitRecord();

                    if ((hideConsultationFeeTopup.Visible == false || ddlTopuPaymentStatus.SelectedValue == "Paid" || ddlTopuPaymentStatus.SelectedValue == "HMO Cleared") && ddlConsultationVisitType.SelectedItem.Text != "Select Consultation Type")
                    {
                        pv.ConsultationID = Convert.ToInt32(ddlConsulationType.SelectedValue);
                        pv.ConsultationPayStatus = ddlPayStatus.SelectedValue;
                        pv.ConsultationVisitType = ddlConsultationVisitType.SelectedValue;
                    }
                    else if (hideConsultationFeeTopup.Visible == true && ddlConsultationVisitTypetopup.SelectedItem.Text != "Select Consultation Type")
                    {
                        pv.ConsultationID = Convert.ToInt32(ddlConsulationTypeTopup.SelectedValue);
                        pv.ConsultationPayStatus = ddlTopuPaymentStatus.SelectedValue;
                        pv.ConsultationVisitType = ddlConsultationVisitTypetopup.SelectedValue;

                    }

                    pv.PatientId = PatId;
                    pv.VisitDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                    pv.VisitTme = DateTime.UtcNow.ToString("HH:mm:ss");                    
                    if (!string.IsNullOrEmpty(txtFrontdeskRemark.Text))
                    {
                        pv.FrontDeskRemark = txtFrontdeskRemark.Text;
                    }
                    pv.CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");

                    if (pv.ConsultationID == 6)
                    {
                        pv.PatientBP = "N/A";
                        pv.PatientTemperature = "N/A";
                        pv.PatientWeight = "N/A";
                        pv.RespiratoryRate = "N/A";
                        pv.PulseRate = "N/A";
                        pv.PatientHeight = "N/A";

                    }

                    var st = (from w in db.Patients
                              where w.PatientId == PatId
                              select w).SingleOrDefault();
                    if (st != null)
                    {
                        string date1 = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");
                        VisitationDesc = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;
                        pv.Description = VisitationDesc;

                        st.INOUTPatient = "Outpatient";
                        db.SubmitChanges();
                    }

                    var la = (from i in db.PatientVisitRecords
                              where i.CreatedDate == pv.CreatedDate
                               && i.PatientId == PatId 
                               && i.Description == pv.Description
                              select i).SingleOrDefault();
                    if (la != null)
                    {
                        MessageLabel.Text = "Patient Visitation exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        if(!string.IsNullOrEmpty(hfBillingId.Value))
                        {
                            pv.BillingIdUsed = Convert.ToInt32(hfBillingId.Value);
                        }

                        if (!string.IsNullOrEmpty(hfTopupId.Value))
                        {
                            pv.TopupIdUsed = Convert.ToInt32(hfTopupId.Value);
                        }

                        db.PatientVisitRecords.InsertOnSubmit(pv);
                        db.SubmitChanges();
                        int pvid = pv.PatientVisitRecordId;


                        if (pv.PatientVisitRecordId > 0)
                        {
                            if (txtBiilingAmt.Text == "0.00" && txtFrontdeskRemark.Text.Contains("No Billing."))
                            {
                                    decimal Amount = Convert.ToDecimal(txtBiilingAmt.Text);
                                    string BillDate = pv.CreatedDate;
                                    int BillingTypeId = 101;
                                    string Description = Convert.ToString(ddlConsulationType.SelectedItem.Text);
                                    int ConsultationID = Convert.ToInt32(ddlConsulationType.SelectedValue);
                                    int PatientVisitRecordId = pv.PatientVisitRecordId;
                                    int PatientId = Convert.ToInt32(pv.PatientId);
                                    string PaymentStatus = ddlPayStatus.SelectedValue;

                                    InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme,null);
                                if (!string.IsNullOrEmpty(hfPrevpatientId.Value))
                                {
                                    int PrevPatientId = Convert.ToInt32(hfPrevpatientId.Value);
                                      ExpiryDate = PrevExpiryDate;
                                       //Insert/Update FamilyConsultationLimit table
                                    InsertFamilyConsultationLimit(PrevPatientId,ExpiryDate,VisitDate);
                                }
                            }

                            if (ddlPayStatus.SelectedValue == "Not Billable" && (ddlConsultationVisitType.SelectedValue == "REVIEW" || ddlConsultationVisitType.SelectedValue == "SUBSEQUENT REVIEWS" || ddlConsultationVisitTypetopup.SelectedValue == "REVIEW" || ddlConsultationVisitTypetopup.SelectedValue == "SUBSEQUENT REVIEWS"))
                            {                               
                                int ConsultationTypeId = Convert.ToInt32(ddlConsultationVisitType.SelectedValue);
                                //Insert Into Followup, if it is a consultation Followup
                                InsertPatientVisitRecordFollowup(VisitDate,ConsultationTypeId,MainPVId,pv.PatientVisitRecordId, PatId,pv.VisitTme,Validity);

                            }
                            else if ((ddlPayStatus.SelectedValue == "Billable" || ddlPayStatus.SelectedValue == "Not Billable") && (ddlConsultationVisitType.SelectedValue == "DAY 1" || ddlConsultationVisitType.SelectedValue == "REVIEW" || ddlConsultationVisitType.SelectedValue == "SUBSEQUENT REVIEWS") && hideConsultationFeeTopup.Visible == true && !string.IsNullOrEmpty(txtTopuBillingAmount.Text))
                            {
                                string dddate = Convert.ToDateTime(DateTime.UtcNow.Date).ToString("yyyy-MM-dd");

                                var pbill = (from m in db.PatientBillStatementDetails
                                             where m.BillingTypeId == 101
                                                 && m.PatientId == PatId
                                                 && m.PatientVisitRecordId == pv.PatientVisitRecordId
                                             //&& m.BillDate == dddate
                                             select m).SingleOrDefault();
                                if (pbill != null)
                                {
                                    if (!string.IsNullOrEmpty(txtTopuBillingAmount.Text))
                                        pbill.ConsultationFeeTopup = Convert.ToDecimal(txtTopuBillingAmount.Text);
                                    if (pbill.Amount > 0)
                                        pbill.NetAmount = pbill.Amount + Convert.ToDecimal(txtTopuBillingAmount.Text);
                                    pbill.ModifiedDate = Convert.ToDateTime(DateTime.UtcNow.Date).ToString("yyyy-MM-dd");
                                    pbill.ModifiedBy = EmployeeNumber;
                                    if (pbill.ConsultationFeeTopup > 0)
                                        pbill.PaymentStatus = ddlTopuPaymentStatus.SelectedValue;

                                    db.SubmitChanges();

                                    hfTopupId.Value = Convert.ToString(pbill.PatientBillStateDetailsId);

                                    //Update BillPayment Table
                                    var billpay = (from k in db.BillingPayments
                                                   where k.PatientBillStateDetailsId == pbill.PatientBillStateDetailsId
                                                   && k.PatientVisitRecordId == pv.PatientVisitRecordId
                                                   select k).SingleOrDefault();
                                    if (billpay != null)
                                    {
                                        decimal InitialTotal = 0, InitialBalance = 0;
                                        if (billpay.TotalAmount > 0)
                                            InitialTotal = Convert.ToDecimal(billpay.TotalAmount);
                                        if (billpay.Balance > 0)
                                            InitialBalance = Convert.ToDecimal(billpay.Balance);

                                        billpay.Balance = pbill.ConsultationFeeTopup + InitialBalance;
                                        billpay.TotalAmount = InitialTotal + pbill.ConsultationFeeTopup;

                                        db.SubmitChanges();
                                    }

                                }
                                else
                                {
                                    if (!string.IsNullOrEmpty(txtBiilingAmt.Text) && Convert.ToDecimal(txtBiilingAmt.Text) > 0)
                                    {
                                        string ExpiryDatex = Convert.ToDateTime(ExpiryDate).ToString("yyyy-MM-dd");
                                        decimal Amount = Convert.ToDecimal(txtBiilingAmt.Text);
                                        string BillDate = pv.CreatedDate;
                                        int BillingTypeId = 101;
                                        string Description = Convert.ToString(ddlConsulationType.SelectedItem.Text);
                                        int ConsultationID = Convert.ToInt32(ddlConsulationType.SelectedValue);
                                        int PatientVisitRecordId = pv.PatientVisitRecordId;
                                        int PatientId = Convert.ToInt32(pv.PatientId);
                                        string PaymentStatus = ddlPayStatus.SelectedValue;

                                        ////go and insert into patientbillstatement table
                                        if (ddlConsultationVisitType.SelectedValue == "DAY 1" && Amount > 0)
                                        {

                                            InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme, ExpiryDatex);
                                        }
                                        else if (ddlConsultationVisitType.SelectedValue == "DAY 1" && Amount == 0)
                                        {
                                            InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme, null);
                                        }

                                    }
                                    else if ((txtBiilingAmt.Text == "0.00" || txtBiilingAmt.Text == "") && (!string.IsNullOrEmpty(txtTopuBillingAmount.Text) && hideConsultationFeeTopup.Visible == true))
                                    {

                                        decimal Amount = Convert.ToDecimal(txtTopuBillingAmount.Text);
                                        string BillDate = pv.CreatedDate;
                                        int BillingTypeId = 101;
                                        string Description = Convert.ToString(ddlConsulationTypeTopup.SelectedItem.Text);
                                        int ConsultationID = Convert.ToInt32(ddlConsulationTypeTopup.SelectedValue);
                                        int PatientVisitRecordId = pv.PatientVisitRecordId;
                                        int PatientId = Convert.ToInt32(pv.PatientId);
                                        string PaymentStatus = ddlTopuPaymentStatus.SelectedValue;

                                        if (ddlConsultationVisitTypetopup.SelectedValue == "DAY 1" && Amount > 0)
                                        {
                                            PaymentStatus = ddlTopuPaymentStatus.SelectedValue;
                                        }

                                        //Insert TopUp record if any
                                        InsertTopUpPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus);

                                    }
                                    else
                                    {
                                        ////go and insert into patientbillstatement table
                                        decimal Amount = Convert.ToDecimal(txtBiilingAmt.Text);
                                        string BillDate = pv.CreatedDate;
                                        int BillingTypeId = 101;
                                        string Description = Convert.ToString(ddlConsulationType.SelectedItem.Text);
                                        int ConsultationID = Convert.ToInt32(ddlConsulationType.SelectedValue);
                                        int PatientVisitRecordId = pv.PatientVisitRecordId;
                                        int PatientId = Convert.ToInt32(pv.PatientId);
                                        string PaymentStatus = ddlPayStatus.SelectedValue;

                                        InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme, null);
                                    }
                                }


                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(txtBiilingAmt.Text) && Convert.ToDecimal(txtBiilingAmt.Text) > 0)
                                {
                                    string ExpiryDatex = Convert.ToDateTime(ExpiryDate).ToString("yyyy-MM-dd");
                                    decimal Amount = Convert.ToDecimal(txtBiilingAmt.Text);
                                    string BillDate = pv.CreatedDate;
                                    int BillingTypeId = 101;
                                    string Description = Convert.ToString(ddlConsulationType.SelectedItem.Text);
                                    int ConsultationID = Convert.ToInt32(ddlConsulationType.SelectedValue);
                                    int PatientVisitRecordId = pv.PatientVisitRecordId;
                                    int PatientId = Convert.ToInt32(pv.PatientId);
                                    string PaymentStatus = ddlPayStatus.SelectedValue;

                                    ////go and insert into patientbillstatement table
                                    if (ddlConsultationVisitType.SelectedValue == "DAY 1" && Amount > 0)
                                    {                                       

                                        InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme, ExpiryDatex);
                                    }
                                    else if (ddlConsultationVisitType.SelectedValue == "DAY 1" && Amount == 0)
                                    {
                                        InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme,null);
                                    }


                                }
                                else if ((txtBiilingAmt.Text == "0.00" || txtBiilingAmt.Text == string.Empty) && (!string.IsNullOrEmpty(txtTopuBillingAmount.Text) && hideConsultationFeeTopup.Visible == true))
                                {

                                    ////go and insert into patientbillstatement table
                                    decimal Amount = Convert.ToDecimal(txtTopuBillingAmount.Text);
                                    string BillDate = pv.CreatedDate;
                                    int BillingTypeId = 101;
                                    string Description = Convert.ToString(ddlConsulationTypeTopup.SelectedItem.Text);
                                    int ConsultationID = Convert.ToInt32(ddlConsulationTypeTopup.SelectedValue);
                                    int PatientVisitRecordId = pv.PatientVisitRecordId;
                                    int PatientId = Convert.ToInt32(pv.PatientId);
                                    string PaymentStatus = ddlTopuPaymentStatus.SelectedValue;

                                    //Insert TopUp record if any
                                    InsertTopUpPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus);

                                }
                                else
                                {
                                    ////go and insert into patientbillstatement table
                                    decimal Amount = Convert.ToDecimal(txtBiilingAmt.Text);
                                    string BillDate = pv.CreatedDate;
                                    int BillingTypeId = 101;
                                    string Description = Convert.ToString(ddlConsulationType.SelectedItem.Text);
                                    int ConsultationID = Convert.ToInt32(ddlConsulationType.SelectedValue);
                                    int PatientVisitRecordId = pv.PatientVisitRecordId;
                                    int PatientId = Convert.ToInt32(pv.PatientId);
                                    string PaymentStatus = ddlPayStatus.SelectedValue;

                                    InsertPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus, pv.VisitTme,null);
                                }


                            }


                            if (!string.IsNullOrEmpty(hfTopupId.Value))
                            {
                                UpdatePatientVisitation(PatId);
                            }

                            if (!string.IsNullOrEmpty(hfBillingId.Value))
                            {
                                UpdatePatientVisitation(PatId);
                            }

                            try
                            { 
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientVisitRecordId, ConsultationID, FrontDeskRemark";
                            newvalue = pvid + ", " + pv.ConsultationID + ", " + pv.FrontDeskRemark.ToString();
                            u.insertAtrail("PatientVisitRecord", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here
                            }
                            catch (Exception ex)
                            {

                            }

                            MessageLabel.Text = "Patient visitation record has been saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVisitationReasonAdd.aspx';</script>");
                        }
                    }
                }
            //}
            //catch (Exception ex)
            //{
            //    MessageLabel.Text = "Unable to insert record into the database, please try again.";
            //    MessageLabel.Focus();
            //}

                
        }
        else if (SubmitButton.Text == "Edit")
        {
            ddlConsulationType.Enabled = true;
            ddlConsulationType.CssClass = "form-control";
            ddlConsulationType.BackColor = Color.White;

            SubmitButton.Text = "Save";
            NoReadOnly();

            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                int PatId = 0;
                if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
                    PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
                else
                    PatId = Convert.ToInt32(this.Page.Request["visitId"]);
                edate = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");

                var c = (from s in db.PatientVisitRecords
                         where s.PatientId == PatId
                         && s.VisitDate == edate
                         orderby s.PatientVisitRecordId descending
                         select s).SingleOrDefault();
                if (c != null)
                {
                    VisitId = c.PatientVisitRecordId.ToString();
                }

                if (Page.Request["visitId"] != null)
                {
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = this.Page.Request["visitId"];
                        
                        var pv = (from y in db.PatientVisitRecords
                                  where (y.PatientVisitRecordId.ToString() == id || y.PatientVisitRecordId.ToString() == VisitId)
                                  select y).SingleOrDefault();

                        var au = (from y in db.PatientVisitRecords
                                  where (y.PatientVisitRecordId.ToString() == id || y.PatientVisitRecordId.ToString() == VisitId)
                                  select y).SingleOrDefault();

                        string LabCatId = au.PatientVisitRecordId.ToString();
                        string LabName = au.FrontDeskRemark;
                        string LabNameId = au.ConsultationID.ToString();
                        if (pv != null)
                        {
                            pv.FrontDeskRemark = txtFrontdeskRemark.Text;
                            pv.ModifiedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                            pv.ModifiedBy = EmployeeNumber;
                            //Update PatientVisitation Table
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientVisitRecordId, ConsultationID, FrontDeskRemark";
                            newvalue = pv.PatientVisitRecordId + ", " + pv.ConsultationID + ", " + pv.FrontDeskRemark.ToString();
                            oldvalue = LabCatId + ", " + LabName + ", " + LabNameId;
                            u.insertAtrail("PatientVisitRecord", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = "Patient visitation record has been updated";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVisitationReasonAdd.aspx';</script>");
                        }
                    }

                }
                else
                {

                    var setting = (from k in db.tblSettings
                                   select k).Take(1).ToList().SingleOrDefault();
                    //Get number of days Consultation Fee is valid 
                    int Validity = Convert.ToInt32(setting.ConsultationFeeValidity);

                    DateTime todate = DateTime.UtcNow.Date.AddDays(-Validity);
                    DateTime VisitDate = DateTime.UtcNow.Date;
                    DateTime ExpiryDate = DateTime.UtcNow.Date.AddDays(Validity);
                    DateTime PrevExpiryDate = DateTime.UtcNow;

                    var pv = (from k in db.PatientVisitRecords
                                     where k.PatientId == PatId 
                                     && k.VisitDate == DateTime.UtcNow.Date.ToString("yyyy-MM-dd")
                                     orderby k.PatientVisitRecordId descending
                                     select k).Take(1).SingleOrDefault();
                    if (pv != null)
                    {

                        if ((txtBiilingAmt.Text == "0.00" || txtBiilingAmt.Text == "") && (!string.IsNullOrEmpty(txtTopuBillingAmount.Text) && Convert.ToDecimal(txtTopuBillingAmount.Text) > 0 && hideConsultationFeeTopup.Visible == true))
                        {

                            ////go and insert into patientbillstatement table
                            decimal Amount = Convert.ToDecimal(txtTopuBillingAmount.Text);
                            string BillDate = pv.CreatedDate;
                            int BillingTypeId = 101;
                            string Description = Convert.ToString(ddlConsulationTypeTopup.SelectedItem.Text);
                            int ConsultationID = Convert.ToInt32(ddlConsulationTypeTopup.SelectedValue);
                            int PatientVisitRecordId = pv.PatientVisitRecordId;
                            int PatientId = Convert.ToInt32(pv.PatientId);
                            string PaymentStatus = ddlTopuPaymentStatus.SelectedValue;

                            //Insert TopUp record if any
                            InsertTopUpPaymentBillingDetails(Amount, BillDate, BillingTypeId, ConsultationID, Description, PatientVisitRecordId, PatientId, PaymentStatus);

                        }

                       
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to update Visitation record, please try again.";
                MessageLabel.Focus();
            }
        }
    }


    protected void ReadOnly()
    {
        txtFrontdeskRemark.Enabled = false;
        txtFrontdeskRemark.CssClass = "form-control";
        txtFrontdeskRemark.BackColor = Color.White;

        ddlPayStatus.Enabled = false;
        ddlPayStatus.CssClass = "form-control";
        ddlPayStatus.BackColor = Color.White;

        txtBiilingAmt.Enabled = false;
        txtBiilingAmt.CssClass = "form-control";
        txtBiilingAmt.BackColor = Color.White;

        ddlPatientCat.Enabled = false;
        ddlPatientCat.CssClass = "form-control";
        ddlPatientCat.BackColor = Color.White;

        ddlPatType.Enabled = false;
        ddlPatType.CssClass = "form-control";
        ddlPatType.BackColor = Color.White;

        ddlConsulationType.Enabled = false;
        ddlConsulationType.CssClass = "form-control";
        ddlConsulationType.BackColor = Color.White;

        ddlConsultationVisitType.Enabled = false;
        ddlConsultationVisitType.CssClass = "form-control";
        ddlConsultationVisitType.BackColor = Color.White;

        //txtname.Enabled = false;
        //txtname.CssClass = "form-control";
       // txtname.BackColor = Color.White;

        txtAge.Enabled = false;
        txtAge.CssClass = "form-control";
        txtAge.BackColor = Color.White;

        txtGender.Enabled = false;
        txtGender.CssClass = "form-control";
        txtGender.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtFrontdeskRemark.Enabled = true;
        ddlPayStatus.Enabled = false;
        ddlConsulationType.Enabled = true;

        ddlPayStatus.Enabled = false;
        ddlPayStatus.CssClass = "form-control";
        ddlPayStatus.BackColor = Color.White;

        txtBiilingAmt.Enabled = false;
        txtBiilingAmt.CssClass = "form-control";
        txtBiilingAmt.BackColor = Color.White;

        ddlPatientCat.Enabled = false;
        ddlPatientCat.CssClass = "form-control";
        ddlPatientCat.BackColor = Color.White;

        ddlPatType.Enabled = false;
        ddlPatType.CssClass = "form-control";
        ddlPatType.BackColor = Color.White;

        ddlConsulationType.Enabled = true;
        ddlConsulationType.CssClass = "form-control";
        ddlConsulationType.BackColor = Color.White;

        ddlConsultationVisitType.Enabled = true;
        ddlConsultationVisitType.CssClass = "form-control";
        ddlConsultationVisitType.BackColor = Color.White;

        //txtname.Enabled = false;
        //txtname.CssClass = "form-control";
        //txtname.BackColor = Color.White;

        txtAge.Enabled = false;
        txtAge.CssClass = "form-control";
        txtAge.BackColor = Color.White;

        txtGender.Enabled = false;
        txtGender.CssClass = "form-control";
        txtGender.BackColor = Color.White;
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientVisitationReasonAdd.aspx");
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to reach page at this moment, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected void ddlConsultationVisitType_SelectedIndexChanged(object sender, EventArgs e)
    {
        var setting = (from k in db.tblSettings
                       select k).Take(1).ToList().SingleOrDefault();
        //Get number of days Consultation Fee is valid 
        int Validity = Convert.ToInt32(setting.ConsultationFeeValidity);

        int? PatId = 0; DateTime todaysDate = DateTime.UtcNow.AddDays(-Validity);

        if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
            PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
                    string mydate = Convert.ToDateTime(DateTime.UtcNow.Date).ToString("yyyy-MM-dd");

                    var myvisittoday = (from k in db.PatientVisitRecords
                                        where k.PatientId == PatId && k.VisitDate == mydate
                                        select k).SingleOrDefault();
                    if (myvisittoday != null)
                    {
                        SubmitButton.Text = "Edit";
                    }
                    else
                    {
                        SubmitButton.Text = "Submit";
                    }
        
    }

    protected void Submit(object sender, EventArgs e)
    {
        //try
        //{
            Reset();
            Label2.Text = "";
            MessageLabel.Text = "";

            string PatientName = Request.Form[txtSearch.UniqueID];
            int PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var regfee = (from m in db.PatientBillStatementDetails
                          where m.PatientId == PatId
                              && m.BillingTypeId == 104 && m.PaymentStatus == "Billed"
                          select m).SingleOrDefault();

            var setting = (from u in db.tblSettings
                           select u).ToList().SingleOrDefault();
            if (setting != null)
            {
                int Validity = Convert.ToInt32(setting.ConsultationFeeValidity);

                if (setting.PaymentPattern == "Before Service")
                {

                    var regfeep = (from m in db.PatientBillStatementDetails
                                   where m.PatientId == PatId
                                       && m.BillingTypeId == 104 && (m.PaymentStatus == "Paid" || m.PaymentStatus == "HMO Cleared")
                                   select m).SingleOrDefault();
                    if (regfeep != null || regfee == null)
                    {

                        GetSevenDaysFamilyConsultations(PatId);

                        var q = (from s in db.Patients
                                 where s.PatientId == PatId
                                 select s).SingleOrDefault();
                        if (q != null)
                        {
                            if(string.IsNullOrEmpty(q.UHIDNo))
                            {
                                q.UHIDNo = q.ReferenceCardNumber;
                                db.SubmitChanges();
                            }

                            var pCat = (from k in db.PatientCategories
                                        where k.PatientCatId == q.PatientCategoryId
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
                            }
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

                                   // txtname.Text = q.FirstName + " " + q.LastName + "-" + hmoname;
                                }
                            }
                            else
                               // txtname.Text = q.FirstName + " " + q.LastName;

                            if (q.Gender == "F")
                                txtGender.Text = "FEMALE";
                            else if (q.Gender == "M")
                            {
                                txtGender.Text = "MALE";
                            }
                            txtAge.Text = q.DOB;

                            if (!string.IsNullOrEmpty(q.INOUTPatient))
                            {
                                ddlPatientCareType.SelectedValue = q.INOUTPatient;
                            }

                            PatientInfoId.Visible = true;
                            PatVisitnReasonId.Visible = true;

                            var pt = (from i in db.Patients
                                      where i.PatientId == PatId
                                      select new
                                      {
                                          i.PatientId,
                                          TypeDesc = getDesc(Convert.ToInt32(i.PatientTypeId))
                                      });
                            if (pt.Count() > 0)
                            {
                                ddlPatType.DataSource = pt;
                                ddlPatType.DataTextField = "TypeDesc";
                                ddlPatType.DataValueField = "PatientId";
                                ddlPatType.DataBind();
                            }

                            var p = (from i in db.Patients
                                     where i.PatientId == PatId
                                     select i).SingleOrDefault();

                            if (p != null)
                            {
                                txtUHIDNo.Text = p.UHIDNo;
                            }
                          

                            ddlPatientCat.Enabled = false;
                            ddlPatientCat.CssClass = "form-control";
                            ddlPatientCat.BackColor = Color.White;

                            ddlPayStatus.Enabled = false;
                            ddlPayStatus.CssClass = "form-control";
                            ddlPayStatus.BackColor = Color.White;

                            ddlPatType.Enabled = false;
                            ddlPatType.CssClass = "form-control";
                            ddlPatType.BackColor = Color.White;

                            txtAge.Enabled = false;
                            txtAge.CssClass = "form-control";
                            txtAge.BackColor = Color.White;

                            txtGender.Enabled = false;
                            txtGender.CssClass = "form-control";
                            txtGender.BackColor = Color.White;

                            DateTime VisitDate = DateTime.UtcNow.Date;
                            DateTime todayDate = DateTime.UtcNow.Date.AddDays(-Validity);
                            edate = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");
                            int? remainingdays = 0;

                            //Query for today
                            var c = (from s in db.PatientVisitRecords
                                     where s.PatientId == PatId
                                     && s.VisitDate == edate
                                     //&& s.ConsultationID > 0
                                     orderby s.PatientVisitRecordId descending
                                     select s).SingleOrDefault();
                            if (c != null)
                            {
                                VisitId = c.PatientVisitRecordId.ToString();
                                if (c.ConsultationID > 0)
                                    ddlConsulationType.SelectedValue = Convert.ToString(c.ConsultationID);
                                txtFrontdeskRemark.Text = c.FrontDeskRemark;
                                ddlPayStatus.SelectedValue = c.ConsultationPayStatus;

                                if (!string.IsNullOrEmpty(c.ConsultationVisitType))
                                    ddlConsultationVisitType.SelectedValue = c.ConsultationVisitType;
                                if (c.ConsultationPayStatus == "Paid")
                                {
                                    lblStatus.Style.Add("color", "blue");
                                }
                                else if (c.ConsultationPayStatus == "HMO Cleared")
                                {
                                    lblStatus.Style.Add("color", "blue");
                                }

                                var bl = (from d in db.PatientBillStatementDetails
                                          where d.PatientId == c.PatientId
                                          && d.PatientVisitRecordId == c.PatientVisitRecordId
                                          && d.BillingTypeId == 101
                                          && d.ID == Convert.ToInt32(c.ConsultationID)
                                          select d).Take(1).SingleOrDefault();
                                if (bl != null)
                                {
                                    txtBiilingAmt.Text = Convert.ToString(bl.Amount);
                                    ddlConsulationType.SelectedItem.Text = Convert.ToString(bl.Description);
                                    amountId.Visible = true;
                                    feeStatus.Visible = true;

                                    if (bl.PaymentStatus == "Paid" || bl.PaymentStatus == "HMO Cleared" || bl.PaymentStatus == "Not Billable")
                                    {
                                        Label3.Style.Add("color", "blue");
                                        txtFrontdeskRemark.Text = c.FrontDeskRemark;
                                        ddlPayStatus.SelectedValue = bl.PaymentStatus;
                                        txtBiilingAmt.ForeColor = System.Drawing.Color.Green;

                                        GetSevenDaysFamilyConsultations(PatId);

                                        if (!string.IsNullOrEmpty(hfPatientBillStateDetailsId.Value))
                                        {
                                            int? BillingId = Convert.ToInt32(hfPatientBillStateDetailsId.Value);

                                            var pay = (from d in db.PatientBillStatementDetails
                                                       where d.PatientBillStateDetailsId == BillingId
                                                       && d.BillingTypeId == 101 && d.Amount > 0
                                                       && (d.PaymentStatus == "Paid" || d.PaymentStatus == "HMO Cleared")
                                                       select d).SingleOrDefault();
                                            if (pay != null)
                                            {
                                                remainingdays = Convert.ToInt32((Convert.ToDateTime(pay.BillDate) - todayDate).TotalDays);
                                                if (remainingdays > 0)
                                                {
                                                    feeStatus.Visible = true;
                                                    HideLastVisit.Visible = true;
                                                    txtLastVisit.Text = Convert.ToDateTime(pay.BillDate).ToString("yyyy-MMM-dd");
                                                    txtLastVisit.ForeColor = Color.Green;

                                                    HideRemainingDays.Visible = true;
                                                    txtRemainingDays.Text = remainingdays + " day(s) remaining";
                                                }

                                            }
                                        }
                                        else
                                        {
                                            feeStatus.Visible = true;
                                            HideLastVisit.Visible = true;
                                            txtLastVisit.Text = Convert.ToDateTime(c.VisitDate).ToString("yyyy-MMM-dd");
                                            txtLastVisit.ForeColor = Color.Green;

                                            HideRemainingDays.Visible = true;
                                            txtRemainingDays.Text = Convert.ToString(Validity) + " day(s) remaining";
                                        }

                                    }
                                    else
                                    {
                                        //yet to pay for consultation
                                        txtFrontdeskRemark.Text = c.FrontDeskRemark;
                                        ddlPayStatus.SelectedValue = bl.PaymentStatus;
                                        txtBiilingAmt.ForeColor = System.Drawing.Color.Red;
                                        HideRemainingDays.Visible = false;
                                        feeStatus.Visible = true;
                                        HideLastVisit.Visible = false;
                                    }

                                    ddlConsulationType.Enabled = false;
                                    ddlConsulationType.CssClass = "form-control";
                                    ddlConsulationType.BackColor = Color.White;
                                    txtBiilingAmt.Enabled = false;
                                    txtBiilingAmt.CssClass = "form-control";
                                    txtBiilingAmt.BackColor = Color.White;
                                }

                                SubmitButton.Text = "Edit";
                                ReadOnly();
                                SubmitButton.CausesValidation = false;
                                hideFrontDeskRemark.Visible = true;
                            }
                            else
                            {
                                //New Consultation

                                GetSevenDaysFamilyConsultations(PatId);

                                if (!string.IsNullOrEmpty(hfPatientBillStateDetailsId.Value))
                                {
                                    int? BillingId = Convert.ToInt32(hfPatientBillStateDetailsId.Value);

                                    var pay = (from d in db.PatientBillStatementDetails
                                               where d.PatientBillStateDetailsId == BillingId
                                               && d.BillingTypeId == 101 && d.Amount > 0
                                               && (d.PaymentStatus == "Paid" || d.PaymentStatus == "HMO Cleared")
                                               select d).SingleOrDefault();
                                    if (pay != null)
                                    {
                                        remainingdays = Convert.ToInt32((Convert.ToDateTime(pay.BillDate) - todayDate).TotalDays);
                                        if (remainingdays > 0)
                                        {
                                            feeStatus.Visible = true;
                                            HideLastVisit.Visible = true;
                                            txtLastVisit.Text = Convert.ToDateTime(pay.BillDate).ToString("yyyy-MMM-dd");
                                            txtLastVisit.ForeColor = Color.Green;

                                            HideRemainingDays.Visible = true;
                                            txtRemainingDays.Text = remainingdays + " day(s) remaining";
                                        }

                                    }
                                }
                                HideRemainingDays.Visible = false;
                                feeStatus.Visible = false;
                                HideLastVisit.Visible = false;
                                hideFrontDeskRemark.Visible = false;

                                SubmitButton.Text = "Submit";

                            }

                        }
                        else
                        {
                            MessageLabel.Text = "Patient name does not exist, You can add new patient";
                            Page.Focus();
                        }

                    }
                    else
                    {
                        Label1.Text = "You have an outstanding registration fee payment. Please proceed to make payment.";
                        Label1.Visible = true;
                        Label1.Focus();
                    }
                }
                else if(setting.PaymentPattern == "After Service")
                {
                    //Get number of days Consultation Fee is valid 
                     Validity = Convert.ToInt32(setting.ConsultationFeeValidity);
                     edate = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");

                    var regfeep = (from m in db.PatientBillStatementDetails
                                   where m.PatientId == PatId
                                       && m.BillingTypeId == 104 
                                       && m.BillDate == edate
                                   select m).SingleOrDefault();
                    if (regfeep != null || regfeep == null)
                    {
                        if (setting.ConsultationFeeValidity == Validity)
                        {
                            GetSevenDaysFamilyConsultations(PatId);
                        }

                        var q = (from s in db.Patients
                                 where s.PatientId == PatId
                                 select s).SingleOrDefault();
                        if (q != null)
                        {
                            if (string.IsNullOrEmpty(q.UHIDNo))
                            {
                                q.UHIDNo = q.ReferenceCardNumber;
                                db.SubmitChanges();
                            }

                            var pCat = (from k in db.PatientCategories
                                        where k.PatientCatId == q.PatientCategoryId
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
                            }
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

                                    //txtname.Text = q.FirstName + " " + q.LastName + "-" + hmoname;
                                }
                            }
                            else
                               // txtname.Text = q.FirstName + " " + q.LastName;

                            if (q.Gender == "F")
                                txtGender.Text = "FEMALE";
                            else if (q.Gender == "M")
                            {
                                txtGender.Text = "MALE";
                            }
                            txtAge.Text = q.DOB;
                            if (!string.IsNullOrEmpty(q.INOUTPatient))
                            {
                                ddlPatientCareType.SelectedValue = q.INOUTPatient;
                            }

                            PatientInfoId.Visible = true;
                            PatVisitnReasonId.Visible = true;

                            var pt = (from i in db.Patients
                                      where i.PatientId == PatId
                                      select new
                                      {
                                          i.PatientId,
                                          TypeDesc = getDesc(Convert.ToInt32(i.PatientTypeId))
                                      });
                            if (pt.Count() > 0)
                            {
                                ddlPatType.DataSource = pt;
                                ddlPatType.DataTextField = "TypeDesc";
                                ddlPatType.DataValueField = "PatientId";
                                ddlPatType.DataBind();
                            }

                            var p = (from i in db.Patients
                                     where i.PatientId == PatId
                                     select i).SingleOrDefault();

                            if (p != null)
                            {
                                txtUHIDNo.Text = p.UHIDNo;
                            }
                           
                            ddlPatientCat.Enabled = false;
                            ddlPatientCat.CssClass = "form-control";
                            ddlPatientCat.BackColor = Color.White;

                            ddlPayStatus.Enabled = false;
                            ddlPayStatus.CssClass = "form-control";
                            ddlPayStatus.BackColor = Color.White;

                            ddlPatType.Enabled = false;
                            ddlPatType.CssClass = "form-control";
                            ddlPatType.BackColor = Color.White;

                            txtAge.Enabled = false;
                            txtAge.CssClass = "form-control";
                            txtAge.BackColor = Color.White;

                            txtGender.Enabled = false;
                            txtGender.CssClass = "form-control";
                            txtGender.BackColor = Color.White;

                            DateTime VisitDate = DateTime.UtcNow.Date;
                            DateTime todayDate = DateTime.UtcNow.Date.AddDays(-Validity);
                            edate = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd");
                            int? remainingdays = 0;

                            //Query for today
                            var c = (from s in db.PatientVisitRecords
                                     where s.PatientId == PatId
                                     && s.VisitDate == edate
                                     //&& s.ConsultationID > 0
                                     orderby s.PatientVisitRecordId descending
                                     select s).SingleOrDefault();
                            if (c != null)
                            {
                                VisitId = c.PatientVisitRecordId.ToString();
                                if (c.ConsultationID > 0)
                                    ddlConsulationType.SelectedValue = Convert.ToString(c.ConsultationID);
                                txtFrontdeskRemark.Text = c.FrontDeskRemark;
                                ddlPayStatus.SelectedValue = c.ConsultationPayStatus;

                                if (!string.IsNullOrEmpty(c.ConsultationVisitType))
                                    ddlConsultationVisitType.SelectedValue = c.ConsultationVisitType;
                                if (c.ConsultationPayStatus == "Paid")
                                {
                                    lblStatus.Style.Add("color", "blue");
                                }
                                else if (c.ConsultationPayStatus == "HMO Cleared")
                                {
                                    lblStatus.Style.Add("color", "blue");
                                }

                                var bl = (from d in db.PatientBillStatementDetails
                                          where d.PatientId == c.PatientId
                                          && d.PatientVisitRecordId == c.PatientVisitRecordId
                                          && d.BillingTypeId == 101
                                          && d.ID == Convert.ToInt32(c.ConsultationID)
                                          select d).Take(1).SingleOrDefault();
                                if (bl != null)
                                {
                                    txtBiilingAmt.Text = Convert.ToString(bl.Amount);
                                    ddlConsulationType.SelectedItem.Text = Convert.ToString(bl.Description);
                                    amountId.Visible = true;
                                    feeStatus.Visible = true;

                                    if (bl.PaymentStatus == "Paid" || bl.PaymentStatus == "HMO Cleared" || bl.PaymentStatus == "Not Billable")
                                    {
                                        Label3.Style.Add("color", "blue");
                                        txtFrontdeskRemark.Text = c.FrontDeskRemark;
                                        ddlPayStatus.SelectedValue = bl.PaymentStatus;
                                        txtBiilingAmt.ForeColor = System.Drawing.Color.Green;

                                        if (setting.ConsultationFeeValidity == Validity)
                                        {
                                            GetSevenDaysFamilyConsultations(PatId);
                                        }

                                        if (!string.IsNullOrEmpty(hfPatientBillStateDetailsId.Value))
                                        {
                                            int? BillingId = Convert.ToInt32(hfPatientBillStateDetailsId.Value);

                                            var pay = (from d in db.PatientBillStatementDetails
                                                       where d.PatientBillStateDetailsId == BillingId
                                                       && d.BillingTypeId == 101 && d.Amount > 0
                                                       && (d.PaymentStatus == "Paid" || d.PaymentStatus == "HMO Cleared")
                                                       select d).SingleOrDefault();
                                            if (pay != null)
                                            {
                                                remainingdays = Convert.ToInt32((Convert.ToDateTime(pay.BillDate) - todayDate).TotalDays);
                                                if (remainingdays > 0)
                                                {
                                                    feeStatus.Visible = true;
                                                    HideLastVisit.Visible = true;
                                                    txtLastVisit.Text = Convert.ToDateTime(pay.BillDate).ToString("yyyy-MMM-dd");
                                                    txtLastVisit.ForeColor = Color.Green;

                                                    HideRemainingDays.Visible = true;
                                                    txtRemainingDays.Text = remainingdays + " day(s) remaining";
                                                }

                                            }
                                        }
                                        else
                                        {
                                            feeStatus.Visible = true;
                                            HideLastVisit.Visible = true;
                                            txtLastVisit.Text = Convert.ToDateTime(c.VisitDate).ToString("yyyy-MMM-dd");
                                            txtLastVisit.ForeColor = Color.Green;

                                            HideRemainingDays.Visible = true;
                                            txtRemainingDays.Text = Validity + " day(s) remaining";
                                        }

                                    }
                                    else
                                    {
                                        //yet to pay for consultation
                                        txtFrontdeskRemark.Text = c.FrontDeskRemark;
                                        ddlPayStatus.SelectedValue = bl.PaymentStatus;
                                        txtBiilingAmt.ForeColor = System.Drawing.Color.Red;
                                        HideRemainingDays.Visible = false;
                                        feeStatus.Visible = true;
                                        HideLastVisit.Visible = false;
                                    }

                                    ddlConsulationType.Enabled = false;
                                    ddlConsulationType.CssClass = "form-control";
                                    ddlConsulationType.BackColor = Color.White;
                                    txtBiilingAmt.Enabled = false;
                                    txtBiilingAmt.CssClass = "form-control";
                                    txtBiilingAmt.BackColor = Color.White;
                                }

                                SubmitButton.Text = "Edit";
                                ReadOnly();
                                SubmitButton.CausesValidation = false;
                                hideFrontDeskRemark.Visible = true;
                            }
                            else
                            {
                                //New Consultation

                                GetSevenDaysFamilyConsultations(PatId);

                                if (!string.IsNullOrEmpty(hfPatientBillStateDetailsId.Value))
                                {
                                    int? BillingId = Convert.ToInt32(hfPatientBillStateDetailsId.Value);

                                    var pay = (from d in db.PatientBillStatementDetails
                                               where d.PatientBillStateDetailsId == BillingId
                                               && d.BillingTypeId == 101 && d.Amount > 0
                                               && (d.PaymentStatus == "Paid" || d.PaymentStatus == "HMO Cleared")
                                               select d).SingleOrDefault();
                                    if (pay != null)
                                    {
                                        remainingdays = Convert.ToInt32((Convert.ToDateTime(pay.BillDate) - todayDate).TotalDays);
                                        if (remainingdays > 0)
                                        {
                                            feeStatus.Visible = true;
                                            HideLastVisit.Visible = true;
                                            txtLastVisit.Text = Convert.ToDateTime(pay.BillDate).ToString("yyyy-MMM-dd");
                                            txtLastVisit.ForeColor = Color.Green;

                                            HideRemainingDays.Visible = true;
                                            txtRemainingDays.Text = remainingdays + " day(s) remaining";
                                        }

                                    }
                                }
                                HideRemainingDays.Visible = false;
                                feeStatus.Visible = false;
                                HideLastVisit.Visible = false;
                                hideFrontDeskRemark.Visible = false;

                                SubmitButton.Text = "Submit";

                            }

                        }
                        else
                        {
                            MessageLabel.Text = "Patient name does not exist, You can add new patient";
                            Page.Focus();
                        }

                    }
                }
            }
        //}
        //catch (Exception ex)
        //{
        //    MessageLabel.Text = ex.Message;
        //    MessageLabel.Focus();
        //}
    }

    protected void ddlVisitationReason_SelectedIndexChanged(object sender, EventArgs e)
    {
        hideConsultationFeeTopup.Visible = false;

        if (!string.IsNullOrEmpty(ddlConsulationType.SelectedValue))
        {
            var setting = (from k in db.tblSettings
                           select k).Take(1).ToList().SingleOrDefault();
            //Get number of days Consultation Fee is valid 
            int Validity = Convert.ToInt32(setting.ConsultationFeeValidity) ;

            int? PatId = 0, BillingId = 0, remainingdays = 0, topCount = 0;
            DateTime todaysDate = DateTime.UtcNow.AddDays(-Validity +1);
            if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
            PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var au = (from y in db.tblConsultations
                      where y.ConsultationID == Convert.ToInt32(ddlConsulationType.SelectedValue)
                      select y).SingleOrDefault();
            if (au != null)
            {
                GetSevenDaysFamilyConsultations(PatId);

                if (!string.IsNullOrEmpty(hfPatientBillStateDetailsId.Value))
                {
                    BillingId = Convert.ToInt32(hfPatientBillStateDetailsId.Value);

                    var pay = (from d in db.PatientBillStatementDetails
                                               where d.PatientBillStateDetailsId == BillingId
                                               && d.BillingTypeId == 101 && d.Amount > 0
                                               && (d.PaymentStatus == "Paid" || d.PaymentStatus == "HMO Cleared")
                                               select d).SingleOrDefault();
                    if (pay != null)
                    {
                        decimal previousamt = Convert.ToDecimal(pay.Amount);

                        if (previousamt >= au.ConsultationFee && !au.Description.Contains("Topup"))
                        {
                            txtBiilingAmt.Text = Convert.ToString("0.00");
                            txtBiilingAmt.ForeColor = System.Drawing.Color.Red;
                            txtBiilingAmt.Enabled = false;
                            txtBiilingAmt.CssClass = "form-control";
                            txtBiilingAmt.BackColor = Color.White;
                            amountId.Visible = true;
                            txtFrontdeskRemark.Text = "No Billing. Family member fee still valid.";
                            ddlPayStatus.SelectedValue = "Not Billable";
                            feeStatus.Visible = true;
                            hideFrontDeskRemark.Visible = true;
                        }
                        else if (previousamt < au.ConsultationFee && !au.Description.Contains("Topup"))
                        {
                            txtBiilingAmt.Text = Convert.ToString("0.00");
                            txtBiilingAmt.ForeColor = System.Drawing.Color.Red;
                            txtBiilingAmt.Enabled = false;
                            txtBiilingAmt.CssClass = "form-control";
                            txtBiilingAmt.BackColor = Color.White;
                            amountId.Visible = true;
                            txtFrontdeskRemark.Text = "No Billing. Family member fee still valid.";
                            ddlPayStatus.SelectedValue = "Not Billable";
                            feeStatus.Visible = true;
                            hideFrontDeskRemark.Visible = true;


                            string mssg = "No new billing. Family member consultation fee still valid. Please use the topup panel below to add a topup fee.";
                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");

                            txtTopuBillingAmount.Enabled = false;
                            txtTopuBillingAmount.CssClass = "form-control";
                            txtTopuBillingAmount.BackColor = Color.White;
                            hideConsultationFeeTopup.Visible = true;

                            topCount = topCount + 1;
                            ddlConsulationTypeTopup.Focus();

                        }
                        else
                        {
                            string mssg = "No new billing. Family member consultation fee still valid. Please use the topup panel below to add a topup fee.";
                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");

                            txtBiilingAmt.Text = Convert.ToString("0.00");
                            txtBiilingAmt.ForeColor = System.Drawing.Color.Red;
                            txtBiilingAmt.Enabled = false;
                            txtBiilingAmt.CssClass = "form-control";
                            txtBiilingAmt.BackColor = Color.White;
                            amountId.Visible = true;
                            txtFrontdeskRemark.Text = "No Billing. Family member fee still valid.";
                            ddlPayStatus.SelectedValue = "Not Billable";
                            feeStatus.Visible = true;
                            hideFrontDeskRemark.Visible = true;

                            txtTopuBillingAmount.Text = Convert.ToString(au.ConsultationFee);                            
                            ddlTopuPaymentStatus.SelectedValue = "Billed";
                            txtTopuBillingAmount.Enabled = false;
                            txtTopuBillingAmount.CssClass = "form-control";
                            txtTopuBillingAmount.BackColor = Color.White;

                            topCount = topCount + 1;
                            hideConsultationFeeTopup.Visible = true;
                            ddlConsulationTypeTopup.Focus();
                        }

                        // Check remaining days here..
                        remainingdays = Convert.ToInt32((Convert.ToDateTime(pay.PatientVisitRecord.VisitDate) - todaysDate).TotalDays);
                         if (remainingdays > 0)
                         {
                             txtRemainingDays.Text = remainingdays + " day(s) remaining";

                             HideLastVisit.Visible = true;
                             txtLastVisit.Text = Convert.ToDateTime(pay.PatientVisitRecord.VisitDate).ToString("yyyy-MMM-dd");
                             txtLastVisit.ForeColor = Color.Green;
                             HideRemainingDays.Visible = true;

                             //ddlConsulationType.SelectedValue = Convert.ToString(pay.PatientVisitRecord.ConsultationID);
                             ddlConsultationVisitType.SelectedValue = pay.PatientVisitRecord.ConsultationVisitType;

                             hfPrevpatientId.Value = Convert.ToString(pay.PatientId);
                             hfBillingId.Value = Convert.ToString(pay.PatientBillStateDetailsId);
                         }

                         if (!string.IsNullOrEmpty(hftopPatientBillStateDetailsId.Value))
                         {
                             int topBillingId = Convert.ToInt32(hftopPatientBillStateDetailsId.Value);

                             var top = (from d in db.PatientBillStatementDetails
                                        where d.PatientBillStateDetailsId == topBillingId
                                        && (d.BillingTypeId == 101 && d.Amount > 0)
                                        && (d.PaymentStatus == "Paid" || d.PaymentStatus == "HMO Cleared")
                                        && Convert.ToDateTime(d.BillDate) >= Convert.ToDateTime(pay.BillDate)
                                        select d).SingleOrDefault();
                             if (top != null)
                             {
                                 txtTopuBillingAmount.Text = Convert.ToString(top.Amount);
                                 txtTopuBillingAmount.CssClass = "form-control";
                                 txtTopuBillingAmount.BackColor = Color.White;

                                 ddlConsulationTypeTopup.SelectedValue = Convert.ToString(top.PatientVisitRecord.ConsultationID);
                                 hideConsultationFeeTopup.Visible = true;

                                 ddlConsulationTypeTopup.Enabled = false;
                                 ddlConsulationTypeTopup.CssClass = "form-control";
                                 ddlConsulationTypeTopup.BackColor = Color.White;

                                 if (top.PatientVisitRecord.ConsultationPayStatus == "Paid")
                                 {
                                     ddlTopuPaymentStatus.SelectedValue = top.PaymentStatus;
                                 }

                                 
                                 hfTopupId.Value = Convert.ToString(top.PatientBillStateDetailsId);

                             }
                             else
                             {
                                 if (topCount == 1)
                                 {
                                     hideConsultationFeeTopup.Visible = true;
                                 }
                                 else
                                 {
                                     hideConsultationFeeTopup.Visible = false;
                                 }
                             }
                         }

                    }
                    
                }
                else
                {

                    txtBiilingAmt.Text = Convert.ToString(au.ConsultationFee);
                    txtBiilingAmt.Enabled = false;
                    txtBiilingAmt.CssClass = "form-control";
                    txtBiilingAmt.BackColor = Color.White;

                    amountId.Visible = true;
                    feeStatus.Visible = true;
                    hideFrontDeskRemark.Visible = true;

                    if (ddlConsulationType.SelectedItem.Text == "Nurse Treatment")
                    {
                        txtFrontdeskRemark.Text = "Not Billed. No consultation fee for Nurse Treatment.";
                        ddlPayStatus.SelectedValue = "Not Billable";
                    }
                    else
                    {
                        txtFrontdeskRemark.Text = "Billed. Yet to pay.";
                        ddlPayStatus.SelectedValue = "Billed";

                    }

                }

            }
        }
    }

    protected void ddlVisitationReasonTopup_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(ddlConsulationTypeTopup.SelectedValue))
        {
            var au = (from y in db.tblConsultations
                      where y.ConsultationID == Convert.ToInt32(ddlConsulationTypeTopup.SelectedValue)
                      select y).SingleOrDefault();
            if (au != null)
            {
                txtTopuBillingAmount.Text = Convert.ToString(au.ConsultationFee);

                txtTopuBillingAmount.Enabled = false;
                txtTopuBillingAmount.CssClass = "form-control";
                txtTopuBillingAmount.BackColor = Color.White;
                hideConsultationFeeTopup.Visible = true;
                txtBiilingAmt.Text = "0.00";

                if (ddlConsulationType.SelectedItem.Text == "Nurse Treatment")
                    txtFrontdeskRemark.Text = "Not Billed. No consultation fee for Nurse Treatment.";
                else
                    ddlTopuPaymentStatus.SelectedValue = "Billed";
            }
        }
    }

    protected void btnView_Click(object sender, EventArgs e)
    {
        Response.Redirect("PatientVistRecordView");
    }

    void Reset()
    {
        txtFrontdeskRemark.Text = "";
        txtFrontdeskRemark.CssClass = "form-control";
        txtFrontdeskRemark.BackColor = Color.White;

        txtBiilingAmt.Text = "";
        txtLastVisit.Text = "";

        ddlPayStatus.ClearSelection();
        ddlPayStatus.CssClass = "form-control";
        ddlPayStatus.BackColor = Color.White;

        txtBiilingAmt.Text = "";
        txtBiilingAmt.CssClass = "form-control";
        txtBiilingAmt.BackColor = Color.White;

        ddlConsulationType.ClearSelection();
        ddlConsulationType.CssClass = "form-control";
        ddlConsulationType.BackColor = Color.White;

        ddlConsultationVisitType.ClearSelection();
        ddlConsultationVisitType.CssClass = "form-control";
        ddlConsultationVisitType.BackColor = Color.White;
    }

    void GetSevenDaysFamilyConsultations(int? PatId)
    {
        var setting = (from k in db.tblSettings
                       select k).Take(1).ToList().SingleOrDefault();
        //Get number of days Consultation Fee is valid 
        int Validity = Convert.ToInt32(setting.ConsultationFeeValidity);

        DateTime VisitDate = DateTime.UtcNow.Date;
        DateTime CurrentDate = DateTime.UtcNow.Date;
        DateTime PrevExpiryDate = DateTime.UtcNow.AddDays(-Validity);
        int? familyheadId = 0;

        //Query Family Head of the above Patient
        var fam = (from ak in db.FamilyRelations
                   where (ak.FamilyRelations_PatientId == PatId)
                   select ak).SingleOrDefault();
        if (fam != null)
        {
            familyheadId = fam.FamilyHead_PatientId;
        }

        grid1.Visible = false;
        ListViewData.DataSource = null;
        ListViewData.DataBind();

        ListViewData2.DataSource = null;
        ListViewData2.DataBind();

        ListViewData3.DataSource = null;
        ListViewData3.DataBind();

        ListViewData4.DataSource = null;
        ListViewData4.DataBind();



        //Current Patient Personal Query
        var y = (from i in db.PatientBillStatementDetails
                 join pv in db.PatientVisitRecords on i.PatientVisitRecordId equals pv.PatientVisitRecordId
                 where i.PatientId == PatId && (i.PaymentStatus == "Paid" || i.PaymentStatus == "HMO Cleared") && i.Amount > 0
                 && i.BillingTypeId == 101
                 && (pv.ConsultationPayStatus == "Paid" || pv.ConsultationPayStatus == "HMO Cleared")
                 && Convert.ToInt32((Convert.ToDateTime(pv.VisitDate) - PrevExpiryDate).TotalDays) > 0
                 orderby i.PatientBillStateDetailsId descending
                 select new
                 {
                     i.PatientBillStateDetailsId,
                     Name = i.Patient.FirstName + " " + i.Patient.LastName,
                     i.Description,
                     i.Amount,
                     Total = i.Amount,
                     BillingType = i.BillingType.BillingTypeDesc,
                     i.BillDate,
                     i.BillingTypeId,
                     i.PaymentStatus,
                     //Remaining = Convert.ToInt32((Convert.ToDateTime(pv.VisitDate) - PrevExpiryDate).TotalDays)

                 }).ToList().Distinct();
        if (y.Count() > 0)
        {
            ListViewData.DataSource = y;
            ListViewData.DataBind();
            grid1.Visible = true;

            foreach (ListViewItem lv in ListViewData.Items)
            {
                HiddenField BillStateDetailsId = (lv.FindControl("BillStateDetailsId") as HiddenField);
                Label lblDescription = (lv.FindControl("lblDescription") as Label);
                if (!string.IsNullOrEmpty(BillStateDetailsId.Value))
                {
                    if (!string.IsNullOrEmpty(lblDescription.Text))
                    {
                        if (lblDescription.Text == "Specialist Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "General Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "Paediatrician")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Consultation"))
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Topup"))
                            hftopPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                    }


                }
            }
        }
        //Family Head Query
        var famHead = (from bil in db.PatientBillStatementDetails
                       join kk in db.PatientVisitRecords on bil.PatientVisitRecordId equals kk.PatientVisitRecordId
                       join con in db.tblConsultations on kk.ConsultationID equals con.ConsultationID
                       join i in db.FamilyRelations on bil.PatientId equals i.FamilyHead_PatientId
                       where (bil.PatientId == i.FamilyHead_PatientId)
                       && bil.PatientVisitRecordId == kk.PatientVisitRecordId
                       && (bil.BillingTypeId == 101 && bil.Amount > 0)
                       && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared")
                       && (kk.ConsultationID == con.ConsultationID)
                       && bil.PatientId == kk.PatientId
                       && i.FamilyRelations_PatientId == PatId
                       && bil.BillDate == kk.VisitDate
                       && (kk.ConsultationPayStatus == "Paid" || kk.ConsultationPayStatus == "HMO Cleared")
                       && Convert.ToInt32((Convert.ToDateTime(kk.VisitDate) - PrevExpiryDate).TotalDays) > 0
                       orderby kk.PatientVisitRecordId descending
                       select new
                       {

                           bil.PatientBillStateDetailsId,
                           Name = bil.Patient.FirstName + " " + bil.Patient.LastName,
                           bil.Description,
                           bil.Amount,
                           Total = bil.Amount,
                           BillingType = bil.BillingType.BillingTypeDesc,
                           bil.BillDate,
                           bil.BillingTypeId,
                           bil.PaymentStatus,
                           //Remaining = Convert.ToInt32((Convert.ToDateTime(kk.VisitDate) - PrevExpiryDate).TotalDays)
                       }).ToList().Distinct();
        if (famHead.Count() > 0)
        {
            ListViewData2.DataSource = famHead;
            ListViewData2.DataBind();
            grid1.Visible = true;

            foreach (ListViewItem lv in ListViewData2.Items)
            {
                HiddenField BillStateDetailsId = (lv.FindControl("BillStateDetailsId") as HiddenField);
                Label lblDescription = (lv.FindControl("lblDescription") as Label);
                if (!string.IsNullOrEmpty(BillStateDetailsId.Value))
                {
                    if (!string.IsNullOrEmpty(lblDescription.Text))
                    {
                        if (lblDescription.Text == "Specialist Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "General Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "Paediatrician")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Consultation"))
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Topup"))
                            hftopPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                    }
                }
            }
        }

        //Other family members Query
        var fammember = (from bil in db.PatientBillStatementDetails
                         join kk in db.PatientVisitRecords on bil.PatientVisitRecordId equals kk.PatientVisitRecordId
                         join pat in db.Patients on bil.PatientId equals pat.PatientId
                         join i in db.FamilyRelations on bil.PatientId equals i.FamilyRelations_PatientId
                         where (bil.PatientId == i.FamilyRelations_PatientId)
                       && bil.PatientVisitRecordId == kk.PatientVisitRecordId
                       && (bil.BillingTypeId == 101 && bil.Amount > 0)
                       && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared")
                       && Convert.ToInt32(pat.RelativeID) == familyheadId
                       && bil.PatientId == pat.PatientId
                       && bil.PatientId != PatId
                       && bil.BillDate == kk.VisitDate
                       && (kk.ConsultationPayStatus == "Paid" || kk.ConsultationPayStatus == "HMO Cleared")
                       && Convert.ToInt32((Convert.ToDateTime(kk.VisitDate) - PrevExpiryDate).TotalDays) > 0
                         orderby kk.PatientVisitRecordId descending
                         select new
                         {

                             bil.PatientBillStateDetailsId,
                             Name = bil.Patient.FirstName + " " + bil.Patient.LastName,
                             bil.Description,
                             bil.Amount,
                             Total = bil.Amount,
                             BillingType = bil.BillingType.BillingTypeDesc,
                             bil.BillDate,
                             bil.BillingTypeId,
                             bil.PaymentStatus,
                             //Remaining = Convert.ToInt32((Convert.ToDateTime(kk.VisitDate) - PrevExpiryDate).TotalDays)
                         }).ToList().Distinct();
        if (fammember.Count() > 0)
        {
            ListViewData3.DataSource = fammember;
            ListViewData3.DataBind();
            grid1.Visible = true;

            foreach (ListViewItem lv in ListViewData3.Items)
            {
                HiddenField BillStateDetailsId = (lv.FindControl("BillStateDetailsId") as HiddenField);
                Label lblDescription = (lv.FindControl("lblDescription") as Label);
                if (!string.IsNullOrEmpty(BillStateDetailsId.Value))
                {
                    if (!string.IsNullOrEmpty(lblDescription.Text))
                    {
                        if (lblDescription.Text == "Specialist Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "General Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "Paediatrician")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Consultation"))
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Topup"))
                            hftopPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                    }
                }
            }
        }

        //Family Head Dependents Query
        var FamilyHeadDependents = (from bil in db.PatientBillStatementDetails
                                    join kk in db.PatientVisitRecords on bil.PatientVisitRecordId equals kk.PatientVisitRecordId
                                    join pat in db.Patients on bil.PatientId equals pat.PatientId
                                    join i in db.FamilyRelations on bil.PatientId equals i.FamilyRelations_PatientId
                                    where (bil.PatientId == i.FamilyRelations_PatientId)
                                  && bil.PatientVisitRecordId == kk.PatientVisitRecordId
                                  && (bil.BillingTypeId == 101 && bil.Amount > 0)
                                  && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared")
                                  && Convert.ToInt32(pat.RelativeID) == PatId
                                  && bil.PatientId == pat.PatientId
                                  && bil.PatientId != PatId
                                  && bil.BillDate == kk.VisitDate
                                  && (kk.ConsultationPayStatus == "Paid" || kk.ConsultationPayStatus == "HMO Cleared")
                                  && Convert.ToInt32((Convert.ToDateTime(kk.VisitDate) - PrevExpiryDate).TotalDays) > 0
                                    orderby kk.PatientVisitRecordId descending
                                    select new
                                    {

                                        bil.PatientBillStateDetailsId,
                                        Name = bil.Patient.FirstName + " " + bil.Patient.LastName,
                                        bil.Description,
                                        bil.Amount,
                                        Total = bil.Amount,
                                        BillingType = bil.BillingType.BillingTypeDesc,
                                        bil.BillDate,
                                        bil.BillingTypeId,
                                        bil.PaymentStatus,
                                        //Remaining = Convert.ToInt32((Convert.ToDateTime(kk.VisitDate) - PrevExpiryDate).TotalDays)
                                    }).ToList().Distinct();
        if (FamilyHeadDependents.Count() > 0)
        {
            ListViewData4.DataSource = FamilyHeadDependents;
            ListViewData4.DataBind();
            grid1.Visible = true;

            foreach (ListViewItem lv in ListViewData4.Items)
            {
                HiddenField BillStateDetailsId = (lv.FindControl("BillStateDetailsId") as HiddenField);
                Label lblDescription = (lv.FindControl("lblDescription") as Label);
                if (!string.IsNullOrEmpty(BillStateDetailsId.Value))
                {
                    if (!string.IsNullOrEmpty(lblDescription.Text))
                    {
                        if (lblDescription.Text == "Specialist Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "General Consultation")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text == "Paediatrician")
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Consultation"))
                            hfPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                        else if (lblDescription.Text.EndsWith("Topup"))
                            hftopPatientBillStateDetailsId.Value = BillStateDetailsId.Value;
                    }
                }
            }
        }
    }


    void InsertPaymentBillingDetails(decimal amount, string BillDate, int BillingTypeId, int ConsultationId, string ConsulTypeDesc, int PatientVisitRecordId, int PatientId, string PaymentStatus, string VisitTime, string ExpiryDatex)
    {
        ////go and insert into patientbillstatement table
        PatientBillStatementDetail d = new PatientBillStatementDetail();
        d.Amount = Convert.ToDecimal(amount);
        d.BillDate = BillDate;
        d.BillingTypeId = 101;
        d.Description = ConsulTypeDesc;
        d.ID = ConsultationId;
        d.PatientVisitRecordId = PatientVisitRecordId;
        d.PatientId = PatientId;
        d.CreatedBy = EmployeeNumber;
        d.CreatedDate = BillDate;
        d.PaymentStatus = PaymentStatus;
        d.ExpiryDate = ExpiryDatex;

        var pbilla = (from m in db.PatientBillStatementDetails
                      where m.BillDate == d.BillDate
                          && m.BillingTypeId == d.BillingTypeId
                          && m.PatientId == d.PatientId
                          && m.PatientVisitRecordId == d.PatientVisitRecordId
                          && m.ID == d.ID
                      select m).SingleOrDefault();
        if (pbilla == null)
        {
            db.PatientBillStatementDetails.InsertOnSubmit(d);
            db.SubmitChanges();

            try
            {
                //Family member
                PatientInWait pw = new PatientInWait();
                pw.PatientID = PatientId;
                pw.Status = "Waiting for Vitals";
                pw.CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
                pw.DateAdmitted = VisitTime;//used DateAdmitted to store Time
                pw.PatientVisitRecordId = PatientVisitRecordId;

                var stat = (from i in db.PatientInWaits
                            where i.PatientID == PatientId && i.CreatedDate == pw.CreatedDate
                            && i.PatientVisitRecordId == PatientVisitRecordId
                            select i).SingleOrDefault();
                if (stat == null)
                {
                    db.PatientInWaits.InsertOnSubmit(pw);
                    db.SubmitChanges();
                }
            }
            catch (Exception ex)
            {

            }
        }
    
    }

    void InsertPatientVisitRecordFollowup(DateTime BillDate, int ConsultationId, int MainPVI, int PatientVisitRecordId, int PatientId, string VisitTime, int ValidityDays)
    {
        DateTime VisitDate = Convert.ToDateTime(BillDate).Date;
        int remainingdays = Convert.ToInt32((VisitDate - DateTime.UtcNow.Date).TotalDays);
        int MainPVId = MainPVI;
        PatientVisitRecordFollowup pvf = new PatientVisitRecordFollowup();
        pvf.ConsultationTypeId = ddlConsultationVisitType.SelectedValue;

        if (remainingdays > 0 && remainingdays <= ValidityDays)
        {
            pvf.WithinSchedule = "Yes";
        }
        pvf.PatientId = PatientId;
        pvf.Main_PatientVisitRecordId = MainPVId;
        pvf.PatientVisitRecordId = PatientVisitRecordId;
        pvf.FollowupDate = DateTime.UtcNow.Date;

        db.PatientVisitRecordFollowups.InsertOnSubmit(pvf);
        db.SubmitChanges();

        if (pvf.PatientVisitRecordFollowupId > 0)
        {
            PatientInWait pw = new PatientInWait();
            pw.PatientID = PatientId;
            pw.Status = "Waiting for Vitals";
            pw.CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            pw.DateAdmitted = VisitTime;//used DateAdmitted to store Time
            pw.PatientVisitRecordId = PatientVisitRecordId;

            var stat = (from i in db.PatientInWaits
                        where i.PatientID == PatientId
                        && i.CreatedDate == pw.CreatedDate
                        && i.PatientVisitRecordId == PatientVisitRecordId
                        select i).SingleOrDefault();
            if (stat == null)
            {
                db.PatientInWaits.InsertOnSubmit(pw);
                db.SubmitChanges();
            }
            else
            {
                stat.Status = "Waiting for Vitals";
                stat.DateAdmitted = DateTime.UtcNow.ToString("HH:mm:ss"); //used DateAdmitted to store Time
                db.SubmitChanges();
            }

        }
    }

    void InsertFamilyConsultationLimit(int PrevpatientId, DateTime PrevExpiryDate, DateTime VisitDate)
    {
        var prevfam = (from ap in db.FamilyConsultationLimits
                       where ap.FamilyRelations_PatientId == PrevpatientId
                       && ap.ExpiryDate >= DateTime.UtcNow.Date
                       select ap).SingleOrDefault();
        if (prevfam != null)
        {
            int count = Convert.ToInt32(prevfam.NumberofConsultation);

            prevfam.NumberofConsultation = count + 1;
            db.SubmitChanges();
        }
        else
        {
            FamilyConsultationLimit prevfamn = new FamilyConsultationLimit();
            prevfamn.ExpiryDate = PrevExpiryDate;
            prevfamn.FamilyRelations_PatientId = PrevpatientId;
            prevfamn.NumberofConsultation = 1;
            prevfamn.VisitDate = VisitDate;

            db.FamilyConsultationLimits.InsertOnSubmit(prevfamn);
            db.SubmitChanges();
        }
    }

    void UpdatePatientVisitation(int PatientId)
    {
        if (!string.IsNullOrEmpty(hfTopupId.Value))
        {
            edate = DateTime.UtcNow.ToString("yyyy-MM-dd");

            var pvs = (from i in db.PatientVisitRecords
                       where i.CreatedDate == edate
                        && i.PatientId == PatientId
                       select i).SingleOrDefault();
            if (pvs != null)
            {
                pvs.TopupIdUsed = Convert.ToInt32(hfTopupId.Value);
                db.SubmitChanges();
            }
        }

        if (!string.IsNullOrEmpty(hfBillingId.Value))
        {
            edate = DateTime.UtcNow.ToString("yyyy-MM-dd");

            var pvs = (from i in db.PatientVisitRecords
                       where i.CreatedDate == edate
                        && i.PatientId == PatientId
                       select i).SingleOrDefault();
            if (pvs != null)
            {
                if (pvs.BillingIdUsed == 0 || pvs.BillingIdUsed == null)
                {
                    pvs.BillingIdUsed = Convert.ToInt32(hfBillingId.Value);
                    db.SubmitChanges();
                }
            }
        }
    }

    void InsertTopUpPaymentBillingDetails(decimal Topupamount, string BillDate, int BillingTypeId, int ConsultationId, string ConsulTypeDesc, int PatientVisitRecordId, int PatientId, string PaymentStatus)
    {
        ////go and insert into patientbillstatement table
        PatientBillStatementDetail d = new PatientBillStatementDetail();
        d.Amount = Convert.ToDecimal(Topupamount);
        d.BillDate = BillDate;
        d.BillingTypeId = 101;
        d.Description = Convert.ToString(ConsulTypeDesc);
        d.ID = Convert.ToInt32(ConsultationId);
        d.PatientVisitRecordId = PatientVisitRecordId;
        d.PatientId = PatientId;
        d.CreatedBy = EmployeeNumber;
        d.CreatedDate = BillDate;
        d.PaymentStatus = PaymentStatus;

        db.PatientBillStatementDetails.InsertOnSubmit(d);
        db.SubmitChanges();
        hfTopupId.Value = Convert.ToString(d.PatientBillStateDetailsId);

        MessageLabel.Text = "Patient visitation topup record has been saved";
        string Message = MessageLabel.Text;

        //For same day followup
        PatientVisitRecordFollowup pvf = new PatientVisitRecordFollowup();

        pvf.ConsultationTypeId = ddlConsultationVisitType.SelectedValue;
        pvf.PatientId = PatientId;
        pvf.Main_PatientVisitRecordId = PatientVisitRecordId;
        pvf.PatientVisitRecordId = PatientVisitRecordId;
        pvf.FollowupDate = DateTime.UtcNow.Date;
        pvf.CreatedDate = DateTime.UtcNow.Date;

        var st = (from u in db.Staffs
                  where u.StaffNumber == EmployeeNumber
                  select u).SingleOrDefault();
        if (st != null)
        {
            pvf.CreatedBy = st.StaffID;
        }

        db.PatientVisitRecordFollowups.InsertOnSubmit(pvf);
        db.SubmitChanges();

        if (pvf.PatientVisitRecordFollowupId > 0)
        {
            //Family member
            PatientInWait pw = new PatientInWait();
            pw.PatientID = PatientId;
            pw.Status = "Waiting for Vitals";
            pw.CreatedDate = DateTime.UtcNow.ToString("yyyy-MM-dd");
            pw.DateAdmitted = DateTime.UtcNow.ToString("HH:mm:ss"); //used DateAdmitted to store Time
            pw.PatientVisitRecordId = PatientVisitRecordId;

            var stat = (from i in db.PatientInWaits
                        where i.PatientID == PatientId
                        && i.CreatedDate == pw.CreatedDate
                        && i.PatientVisitRecordId == PatientVisitRecordId
                        select i).SingleOrDefault();
            if (stat == null)
            {
                db.PatientInWaits.InsertOnSubmit(pw);
                db.SubmitChanges();

            }
            else
            {
                stat.Status = "Waiting for Vitals";
                stat.DateAdmitted = DateTime.UtcNow.ToString("HH:mm:ss"); //used DateAdmitted to store Time
                db.SubmitChanges();
            }

            MessageLabel.Text = "Patient visitation record has been updated";
            Message = MessageLabel.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVisitationReasonAdd.aspx';</script>");
        }



    }
    
}