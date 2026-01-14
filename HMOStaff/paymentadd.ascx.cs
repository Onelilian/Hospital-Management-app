using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class includeadm_paymentadd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, edate, OrderTrackingCodex, OrderTrackingCode;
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

                    getData();

                    DateTime billDate = DateTime.Now;
                    String OdaDate = Convert.ToDateTime(billDate.Date).ToString("ddMMyyyy");
                    String BilTime = Convert.ToDateTime(billDate).ToString("HH:mm:ss");
                    OrderTrackingCodex = OdaDate + "-" + BilTime.Replace(":", "");
                    hfUniqueIdentifier.Value = OrderTrackingCodex;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Server error! You will be redirected to view payment record.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PaymentView.aspx';</script>");
        }

    }
    protected void getData()
    {
        try
        {
            string Patid;
            // if (this.Page.Request["Patid"] != null)
            // {
            //Patid = Page.Request["Patid"];

            string edate = DateTime.Now.ToString("yyyy-MM-dd");
            var n = (from a in db.Patients
                     join p in db.PatientBillStatementDetails on a.PatientId equals p.PatientId
                     where a.PatientId == p.PatientId
                     && ((p.PaymentStatus == "Billed" || p.PaymentStatus == "HMO Uncleared") && p.Amount > 0)
                     && a.PatientCategoryId == 3 && a.PatientSchemeId > 0
                     orderby p.PatientBillStateDetailsId ascending
                     select new
                     {
                         p.PatientBillStateDetailsId,
                         Name = getPatientName(a.PatientId),
                         a.PatientId
                     });
            if (n.Count() > 0)
            {
                var myAsc = n.OrderBy(p => p.PatientBillStateDetailsId);

                ddlpn.DataSource = myAsc;
                ddlpn.DataTextField = "Name";
                ddlpn.DataValueField = "PatientId";
                ddlpn.DataBind();
                ddlpn.Items.Insert(0, "Select Patient Name");
                patientBillDiv.Visible = true;

               
            }
            else
            {
                hideNoRecord.Visible = true;
                MessageLabel.Text = "No HMO Billed patient record found!";
                MessageLabel.Visible = true;
                MessageLabel.Focus();
                patientBillDiv.Visible = false;
            }

            var pvs = (from s in db.PatientVisitRecords
                      join p in db.PatientBillStatementDetails on s.PatientVisitRecordId equals p.PatientVisitRecordId
                      where s.PatientVisitRecordId == p.PatientVisitRecordId 
                      && (p.PaymentStatus == "Billed" || p.PaymentStatus == "HMO Uncleared")
                      && s.Patient.PatientCategoryId == 3 // HMO
                      && s.Patient.PatientSchemeId > 0
                      //s.PatientId == Convert.ToInt32(Patid)
                      select new
                      {
                          s.Description,
                          s.PatientVisitRecordId
                      }).Distinct();
            if (pvs.Count() > 0)
            {
                ddlsc.DataSource = pvs;
                ddlsc.DataTextField = "Description";
                ddlsc.DataValueField = "PatientVisitRecordId";
                ddlsc.DataBind();
                ddlsc.Items.Insert(0, "Select Patient's Visitation");
            }

        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
        //}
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
                sname = p.FirstName + " " + p.MidleName + " " + p.LastName + " - ";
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

    public class getDetails
    {
        public string billingType { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public DateTime date { get; set; }
        public decimal amount { get; set; }
        public decimal total { get; set; }
    }

    protected void SearchButton_Click(object sender, EventArgs e)
    {
        try
        {
            edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");

            int PVisitId = Convert.ToInt32(ddlsc.SelectedValue);
            int Pid = Convert.ToInt32(ddlpn.SelectedValue);

            var y = (from i in db.PatientBillStatementDetails
                    where i.PatientId == Pid 
                    && i.PatientVisitRecordId == PVisitId
                    && (i.PaymentStatus == "Billed" || i.PaymentStatus == "HMO Uncleared")
                    //&& (i.BillDate == edate || i.PatientVisitRecord.VisitDate == edate)
                    && i.Patient.PatientCategoryId == 3 // HMO
                     && i.Patient.PatientSchemeId > 0
                    orderby i.PatientVisitRecordId, i.PatientBillStateDetailsId  descending
                    select new
                    {
                        Name = i.Patient.FirstName + " " + i.Patient.LastName,
                        i.Description,
                        i.Amount,
                       Total = i.Amount,
                        BillingType = i.BillingType.BillingTypeDesc,
                        i.BillDate,
                        i.BillingTypeId,
                        i.PatientBillStateDetailsId


                    }).Distinct();
            if (y.Count() > 0)
            {
                ListViewData.DataSource = y;
                ListViewData.DataBind();
                grid1.Visible = true;

                HideSubmit.Visible = true;
                HideTotal.Visible = true;

                
                getPatientHistoryModal(PVisitId);

                var pv = (from m in db.PatientVisitRecords
                          where m.PatientId == Pid
                          && m.PatientVisitRecordId == PVisitId
                              select m).SingleOrDefault();
                if (pv != null)
                {
                    if (!string.IsNullOrEmpty(pv.HMOTreatmentCode))
                    {

                        txtTreatmentCode.Text = pv.HMOTreatmentCode;
                        txtTreatmentCode.Enabled = false;
                        txtTreatmentCode.CssClass = "form-control";
                        txtTreatmentCode.BackColor = System.Drawing.Color.White;

                    }
                }

               

            }
            else
            {
                MessageLabel.Text = "No Bill payment record found for " + ddlpn.SelectedItem.Text;
                MessageLabel.Focus();

                grid1.Visible = false;
                HideSubmit.Visible = false;
                HideTotal.Visible = false;
            }
            var p = (from c in db.PatientBillStatementDetails
                     where c.PatientVisitRecordId.ToString() == ddlsc.SelectedValue
                     && (c.PaymentStatus == "Billed" || c.PaymentStatus == "HMO Uncleared")
                     && c.Patient.PatientCategoryId == 3 // HMO
                     select c.Amount).Sum();
            if (p != null)
            {
                TotalAmttxt.Text = p.ToString();
                TotalAmttxt.ReadOnly = true;
                TotalAmttxt.BackColor = System.Drawing.Color.White;
                TotalAmttxt.CssClass = "form-control";

                HideSubmit.Visible = true;
                HideTotal.Visible = true;
            }
            else
            {
                //grid1.Visible = false;
                //HideSubmit.Visible = false;
                //HideTotal.Visible = false;
            }
            //grid1.Visible = true;

            //Registration fee only
            var pa = (from c in db.PatientBillStatementDetails
                      where c.PatientId == Pid && (c.BillingTypeId == 104)
                     && (c.PaymentStatus == "Billed" || c.PaymentStatus == "HMO Uncleared") && c.Amount > 0
                      select c.Amount).Sum();
            if (pa != null)
            {
                TotalAmttxt.Text = string.Format("{0:N}", pa);
                TotalAmttxt.ReadOnly = true;
                TotalAmttxt.BackColor = System.Drawing.Color.White;
                TotalAmttxt.CssClass = "form-control";

                //txtamount.Text = string.Format("{0:N}", pa);
                HideSubmit.Visible = true;
                HideTotal.Visible = true;
            }

        }
        catch(Exception ex)
        {
            //MessageLabel.Text = " to ";
            //MessageLabel.Focus();
        }
    }


    protected void CancelButton_Click(object sender, EventArgs e)
    {

    }

    protected void SubmitButton_Click1(object sender, EventArgs e)
    {
        //try
        //{
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                //sname = CookieValue.Values["sname"];
                //RoleDesc = CookieValue.Values["Rolename"];
                //RoleId = CookieValue.Values["RoleId"];

                //BillingPayment s = new BillingPayment();
                //if (hideVisit.Visible == true)
                //{
                //    s.PatientVisitRecordId = Convert.ToInt32(ddlsc.SelectedValue);
                //}
                //s.TotalAmount = Convert.ToDecimal(TotalAmttxt.Text);
                //s.CreatedBy = sname;
                //s.PatientId = Convert.ToInt32(ddlpn.SelectedValue);
                //s.AmountPaid = Convert.ToDecimal(TotalAmttxt.Text);
                //s.Balance = s.TotalAmount - s.AmountPaid;
                //s.CreatedDate = HttpContext.Current.Timestamp.ToString("yyyy-MM-dd");
                //s.ModeOfPayment = null;

                //db.BillingPayments.InsertOnSubmit(s);
                //db.SubmitChanges();


                BillingPayment s = new BillingPayment();
                if (hideVisit.Visible == true)
                {
                    if (!string.IsNullOrEmpty(ddlsc.SelectedValue) && ddlsc.SelectedItem.Text != "Select Patient's Visitation")
                    {
                        s.PatientVisitRecordId = Convert.ToInt32(ddlsc.SelectedValue);
                        s.TotalAmount = Convert.ToDecimal(TotalAmttxt.Text);
                        s.AmountPaid = Convert.ToDecimal(TotalAmttxt.Text);
                        s.Balance = (s.TotalAmount - s.AmountPaid);
                    }
                    else
                    {
                        MessageLabel.Text = "You must select Patient's Visitation Description";
                        MessageLabel.Visible = true;
                        Page.SetFocus(ddlsc);
                    }
                }
                else
                {
                    s.TotalAmount = Convert.ToDecimal(TotalAmttxt.Text);
                    s.AmountPaid = Convert.ToDecimal(TotalAmttxt.Text);
                    s.Balance = (s.TotalAmount - s.AmountPaid);
                }
                s.CreatedBy = sname;
                s.PatientId = Convert.ToInt32(ddlpn.SelectedValue);
                s.CreatedDate = HttpContext.Current.Timestamp.ToString("yyyy-MM-dd");
                s.ModeOfPayment = null;

                if (!string.IsNullOrEmpty(hfUniqueIdentifier.Value))
                {
                    OrderTrackingCode = ddlpn.SelectedValue + "-" + hfUniqueIdentifier.Value + "-" + TotalAmttxt.Text;
                    s.BillingUniqueId = OrderTrackingCode;
                }

                var billp = (from u in db.BillingPayments
                             where u.PatientId == s.PatientId
                                 && u.PatientVisitRecordId == s.PatientVisitRecordId
                                 && u.CreatedDate == s.CreatedDate
                                 && u.AmountPaid == s.AmountPaid
                                 && u.TotalAmount == s.TotalAmount
                                 && u.BillingUniqueId == s.BillingUniqueId
                             select u).Take(1).SingleOrDefault();
                if (billp == null)
                {
                    if (hideVisit.Visible == true)
                    {
                        if (!string.IsNullOrEmpty(ddlsc.SelectedValue) && ddlsc.SelectedItem.Text != "Select Patient's Visitation")
                        {
                            db.BillingPayments.InsertOnSubmit(s);
                            db.SubmitChanges();
                        }
                        else
                        {
                            MessageLabel.Text = "You must select Patient's Visitation Description";
                            MessageLabel.Visible = true;
                            ddlsc.Focus();

                        }
                    }
                    else
                    {
                        db.BillingPayments.InsertOnSubmit(s);
                        db.SubmitChanges();
                    }

                    if (s.BillPayId > 0)
                    {
                        //RadioButtonList rdbtnStat = (RadioButtonList)sender;
                        // ListViewItem gv = (ListViewItem)rdbtnStat.NamingContainer;

                        // Check to Update HMO TreatmentCode
                        if (!string.IsNullOrEmpty(txtTreatmentCode.Text))
                        {
                            var pv = (from m in db.PatientVisitRecords
                                      where m.PatientId == s.PatientId && m.PatientVisitRecordId == s.PatientVisitRecordId
                                      select m).SingleOrDefault();
                            if (pv != null)
                            {
                                pv.HMOTreatmentCode = txtTreatmentCode.Text;

                                db.SubmitChanges();
                            }
                        }
                        foreach (ListViewItem gv in ListViewData.Items)
                        {
                            RadioButtonList rdbtnStat = (RadioButtonList)gv.FindControl("rdbtnStat");
                            HiddenField BillingTypeId = (HiddenField)gv.FindControl("BillingTypeId");
                            HiddenField BillStateDetailsId = (HiddenField)gv.FindControl("BillStateDetailsId");
                            HtmlControl greenlight = (HtmlControl)gv.FindControl("greenlight");
                            HtmlControl redlight = (HtmlControl)gv.FindControl("redlight");

                            if (hideVisit.Visible == true)
                            {
                                var y = (from i in db.PatientBillStatementDetails
                                         where i.PatientId.ToString() == ddlpn.SelectedValue
                                         && i.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                                         && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                         && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                         select i).SingleOrDefault();
                                if (y != null)
                                {
                                    if (y.BillingTypeId == 100)
                                    {
                                        var lab = (from d in db.LabBillingForms
                                                   where d.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                                                   && d.LabTestRequestId == y.ID
                                                   select d).SingleOrDefault();
                                        if (lab != null)
                                        {
                                            lab.PaymentStatus = rdbtnStat.SelectedValue;
                                        }

                                        var bil = (from k in db.BillingPayments
                                                   where k.PatientId == s.PatientId
                                                       && k.PatientVisitRecordId == s.PatientVisitRecordId
                                                        && k.BillPayId == s.BillPayId
                                                           && k.BillingUniqueId == s.BillingUniqueId
                                                   select k).SingleOrDefault();
                                        if (bil != null)
                                        {
                                            bil.Description = "Lab Test bill payment.";
                                            db.SubmitChanges();
                                        }

                                        y.PaymentStatus = rdbtnStat.SelectedValue;
                                        db.SubmitChanges();

                                        var stat = (from i in db.PatientInWaits
                                                    where i.PatientID == y.PatientId
                                                    && i.PatientVisitRecordId == y.PatientVisitRecordId
                                                    select i).SingleOrDefault();
                                        if (stat != null)
                                        {
                                            stat.Status = "Waiting For Lab Test";
                                            db.SubmitChanges();

                                        }
                                    }
                                    else if (y.BillingTypeId == 101)
                                    {
                                        var bil = (from k in db.BillingPayments
                                                   where k.PatientId == s.PatientId
                                                       && k.PatientVisitRecordId == s.PatientVisitRecordId
                                                        && k.BillPayId == s.BillPayId
                                                           && k.BillingUniqueId == s.BillingUniqueId
                                                   select k).SingleOrDefault();
                                        if (bil != null)
                                        {
                                            bil.Description = "Consultation bill payment.";
                                            bil.PatientBillStateDetailsId = Convert.ToInt32(BillStateDetailsId.Value);
                                            db.SubmitChanges();
                                        }

                                        var pv = (from d in db.PatientVisitRecords
                                                  where d.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                                                  select d).SingleOrDefault();
                                        if (pv != null)
                                        {
                                            if (rdbtnStat.SelectedValue == "HMO Cleared")
                                            {
                                                pv.ConsultationPayStatus = rdbtnStat.SelectedValue;
                                                pv.FrontDeskRemark = "HMO Cleared. Okay for vitals.";

                                                PatientInWait pw = new PatientInWait();
                                                pw.PatientID = pv.PatientId;
                                                pw.Status = "Waiting for Vitals";
                                                pw.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                                                pw.DateAdmitted = pv.VisitTme;//used DateAdmitted to store Time
                                                pw.PatientVisitRecordId = pv.PatientVisitRecordId;

                                                var stat = (from i in db.PatientInWaits
                                                            where i.PatientID == pv.PatientId //&& i.CreatedDate == pw.CreatedDate
                                                            && i.PatientVisitRecordId == pv.PatientVisitRecordId
                                                            select i).SingleOrDefault();
                                                if (stat == null)
                                                {
                                                    db.PatientInWaits.InsertOnSubmit(pw);
                                                    db.SubmitChanges();
                                                }
                                                else
                                                {
                                                    stat.Status = "Waiting for Vitals";
                                                    db.SubmitChanges();
                                                }

                                                y.PaymentStatus = rdbtnStat.SelectedValue;
                                                db.SubmitChanges();
                                            }
                                            else
                                            {
                                                pv.ConsultationPayStatus = rdbtnStat.SelectedValue;
                                                pv.FrontDeskRemark = "HMO Uncleared. Patient to pay  before vitals.";
                                            }
                                        }
                                    }
                                    else if (y.BillingTypeId == 102)
                                    {
                                        var pr = (from d in db.Prescriptions
                                                  where d.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                                                  && d.PrescriptionId == y.ID
                                                  select d).SingleOrDefault();
                                        if (pr != null)
                                        {
                                            pr.PaymentStatus = rdbtnStat.SelectedValue;
                                        }

                                        y.PaymentStatus = rdbtnStat.SelectedValue;
                                        db.SubmitChanges();
                                    }
                                    else if (y.BillingTypeId == 103)
                                    {
                                        // Nursing Care Bill
                                        var bil = (from k in db.BillingPayments
                                                   where k.PatientId == s.PatientId
                                                       && k.PatientVisitRecordId == s.PatientVisitRecordId
                                                        && k.BillPayId == s.BillPayId
                                                           && k.BillingUniqueId == s.BillingUniqueId
                                                   select k).SingleOrDefault();
                                        if (bil != null)
                                        {
                                            bil.Description = "Nursing Care Bill";
                                            db.SubmitChanges();
                                        }

                                        y.PaymentStatus = rdbtnStat.SelectedValue;
                                        db.SubmitChanges();

                                    }
                                    else if (y.BillingTypeId == 106)
                                    {
                                        // for Vaccination Fee payment
                                        var vacfeepay = (from i in db.PatientBillStatementDetails
                                                         where i.PatientId.ToString() == ddlpn.SelectedValue
                                                         && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                                         && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                                         && i.BillingTypeId == 106 //Patient Vaccination Fee
                                                         select i).SingleOrDefault();
                                        if (vacfeepay != null)
                                        {
                                            vacfeepay.PaymentStatus = rdbtnStat.SelectedValue;
                                            db.SubmitChanges();

                                            var vacc = (from u in db.PatientVaccinations
                                                        where u.PatientId == vacfeepay.PatientId
                                       && u.PatientVisitRecordId == vacfeepay.PatientVisitRecordId
                                       && u.PatientVaccineId == Convert.ToInt32(vacfeepay.ID)
                                                        select u).SingleOrDefault();
                                            if (vacc != null)
                                            {
                                                vacc.PaymentStatus = rdbtnStat.SelectedValue;
                                                db.SubmitChanges();
                                            }


                                            if (vacfeepay.BillingTypeId == 106)
                                            {
                                                var bil = (from k in db.BillingPayments
                                                           where k.PatientId == s.PatientId
                                                               && k.BillPayId == s.BillPayId
                                                               && k.BillingUniqueId == s.BillingUniqueId
                                                           select k).SingleOrDefault();
                                                if (bil != null)
                                                {
                                                    bil.Description = "Patient Vaccination Fee Payment";
                                                    db.SubmitChanges();
                                                }

                                            }


                                        }
                                    }
                                    db.SubmitChanges();


                                }
                            }
                            else
                            {
                                var patReg = (from i in db.PatientBillStatementDetails
                                              where i.PatientId.ToString() == ddlpn.SelectedValue
                                              && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                              && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                              && i.BillingTypeId == 104
                                              select i).SingleOrDefault();
                                if (patReg != null)
                                {
                                    patReg.PaymentStatus = rdbtnStat.SelectedValue;
                                    db.SubmitChanges();
                                }



                                // for Vaccination Fee payment
                                var vacfeepay = (from i in db.PatientBillStatementDetails
                                                 where i.PatientId.ToString() == ddlpn.SelectedValue
                                                 && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                                 && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                                 && i.BillingTypeId == 106 //Patient Vaccination Fee
                                                 select i).SingleOrDefault();
                                if (vacfeepay != null)
                                {
                                    vacfeepay.PaymentStatus = rdbtnStat.SelectedValue;
                                    db.SubmitChanges();


                                    var vacc = (from u in db.PatientVaccinations
                                                where u.PatientId == vacfeepay.PatientId
                               && u.PatientVisitRecordId == vacfeepay.PatientVisitRecordId
                               && u.PatientVaccineId == Convert.ToInt32(vacfeepay.ID)
                                                select u).SingleOrDefault();
                                    if (vacc != null)
                                    {
                                        vacc.PaymentStatus = rdbtnStat.SelectedValue;
                                        db.SubmitChanges();
                                    }

                                    if (vacfeepay.BillingTypeId == 106)
                                    {
                                        var bil = (from k in db.BillingPayments
                                                   where k.PatientId == s.PatientId
                                                       && k.BillPayId == s.BillPayId
                                                       && k.BillingUniqueId == s.BillingUniqueId
                                                   select k).SingleOrDefault();
                                        if (bil != null)
                                        {
                                            bil.Description = "Patient Vaccination Fee Payment";
                                            db.SubmitChanges();
                                        }

                                    }


                                }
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
                        fieldname = "BillPayId, PatientId, PatientVisitRecordId, PatientBillStateDetailsId, ModeOfPayment, AmountPaid, Balance, TotalAmount, Description";
                        newvalue = s.BillPayId.ToString() + ", " + s.PatientId.ToString() + ", " + s.PatientVisitRecordId.ToString() + ", " + s.PatientBillStateDetailsId.ToString() + ", " + s.ModeOfPayment + ", " + s.AmountPaid + ", " + s.Balance + ", " + s.TotalAmount + ", " + s.Description;
                        u.insertAtrail("BillingPayment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here
                    }
                    catch (Exception ex)
                    {

                    }

                    MessageLabel.Text = ddlpn.SelectedItem.Text + " cash collection is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PaymentBill.aspx';</script>");
                }
            }
            
        //}
        //catch (Exception c)
        //{
        //    string Message = "Unable to save Billing Payment record. Please try again later.";
        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        //}
        
    }
    protected void ddlpn_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
          int pid = Convert.ToInt32(ddlpn.SelectedValue);

            var y = (from i in db.PatientBillStatementDetails
                     where i.PatientId == pid
                     && (i.PatientVisitRecordId == null)
                     && (i.PaymentStatus == "Billed" || i.PaymentStatus == "HMO Uncleared") && i.Amount > 0
                      && i.Patient.PatientCategoryId == 3 // HMO
                     // && s.Patient.PatientSchemeId > 0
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
                         i.BillingTypeId


                     }).ToList().Distinct();
            if (y.Count() > 0)
            {
                ListViewData.DataSource = y;
                ListViewData.DataBind();
                grid1.Visible = true;

                HideSubmit.Visible = true;
                HideTotal.Visible = true;

            }
            var p = (from c in db.PatientBillStatementDetails
                     where c.PatientId == pid && (c.BillingTypeId == 104)
                    && (c.PaymentStatus == "Billed" || c.PaymentStatus == "HMO Uncleared") && c.Amount > 0
                     select c.Amount).Sum();
            if (p != null)
            {
                TotalAmttxt.Text = string.Format("{0:N}", p);
                TotalAmttxt.ReadOnly = true;
                TotalAmttxt.BackColor = System.Drawing.Color.White;
                TotalAmttxt.CssClass = "form-control";

            }
            //grid1.Visible = true;


            var pa = (from m in db.Patients 
                     where m.PatientId == Convert.ToInt32(pid)
                     select new
                     {
                         m.Gender,
                         m.PatientId,
                         m.DOB,
                         Name = m.FirstName.ToUpper() + " " + m.LastName.ToUpper(),
                         m.PatientSchemeId,
                         m.PatientCategoryId,
                         m.ReferenceCardNumber
                     }).SingleOrDefault();
            if (pa != null)
            {
                if (pa.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                else if (pa.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }

                txtGender.CssClass = "form-control";
                txtGender.BackColor = Color.White;

                txtPatientID.Text = Convert.ToString(pa.ReferenceCardNumber);

                if (!string.IsNullOrEmpty(pa.DOB))
                {
                    txtDOB.Text = pa.DOB;

                    DateTime Birthdate = Convert.ToDateTime(pa.DOB).Date;
                    DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                    //To get the number of days between two dates.
                    DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                    DateTime TodaysDate = Currentdate;
                    int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                    int NoDays = (daysDiff / 365);
                    txtAge.Text = Convert.ToString(NoDays);

                    txtAge.CssClass = "form-control";
                    txtAge.BackColor = Color.White;
                }


                txtDOB.CssClass = "form-control";
                txtDOB.BackColor = Color.White;

                txtPatientID.CssClass = "form-control";
                txtPatientID.BackColor = Color.White;
                try
                {
                    if (pa.PatientSchemeId != null && pa.PatientSchemeId > 0)
                    {
                        var sch = (from f in db.HMOs
                                   join ka in db.PatientTPAHMOs on f.HMOID equals ka.HMOID
                                   where f.HMOID == ka.HMOID &&  ka.PatientId == pa.PatientId
                                   select new
                                   {
                                       f.HMOName,
                                       f.HMOID
                                   });
                        if (sch.Count() > 0)
                        {
                            ddlSchemeName.DataSource = sch;
                            ddlSchemeName.DataTextField = "HMOName";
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
        catch (Exception ex)
        {
            //MessageLabel.Text = " to ";
            //MessageLabel.Focus();
        }

        try
        {
            string edate = DateTime.Now.ToString("yyyy-MM-dd");
            var pvs = from s in db.PatientVisitRecords
                      join p in db.PatientBillStatementDetails on s.PatientVisitRecordId equals p.PatientVisitRecordId
                      where s.PatientId == Convert.ToInt32(ddlpn.SelectedValue)
                      && s.PatientVisitRecordId == p.PatientVisitRecordId
                      && (p.PaymentStatus == "Billed" || p.PaymentStatus == "HMO Uncleared") && p.Amount > 0
                      && s.Patient.PatientCategoryId == 3 && s.Patient.PatientSchemeId > 0
                      // && s.VisitDate == edate
                      orderby s.PatientVisitRecordId descending
                      select new
                      {
                          s.Description,
                          s.PatientVisitRecordId
                      };
            if (pvs.Count() > 0)
            {
                ddlsc.DataSource = pvs;
                ddlsc.DataTextField = "Description";
                ddlsc.DataValueField = "PatientVisitRecordId";
                ddlsc.DataBind();
                ddlsc.Items.Insert(0, "Select Patient's Visitation");
                hideVisit.Visible = true;
            }
            else
            {
                if (ListViewData.Items.Count > 0)
                {

                }
                else
                {

                    MessageLabel.Text = "No Biiling Payment record found matching your selection. Please refine your search.";
                    MessageLabel.Visible = true;
                    MessageLabel.Focus();
                }
                
            }
        }
        catch(Exception ex)
        {

        }
    
    }


    protected void rdbtnStat_SelectedIndexChanged(object sender, EventArgs e)
    {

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

    void getPatientHistoryModal(int? vid)
    {

        var itm = (from i in db.PatientVisitRecords
                   join pt in db.Patients on i.PatientId equals pt.PatientId
                   join h in db.PatientTPAHMOs on pt.PatientId equals h.PatientId
                   join j in db.SchemePriceCategories on pt.PatientSchemeId equals j.SchemePriceCategoryId
                   where pt.PatientId == h.PatientId
                   && i.PatientId == pt.PatientId && i.PatientVisitRecordId == vid
                    && pt.PatientSchemeId > 0 && pt.PatientSchemeId == j.SchemePriceCategoryId
                   orderby i.PatientVisitRecordId ascending
                   select new
                   {
                       i.PatientVisitRecordId,
                       Name = getPatientName(i.PatientId),
                       PatientScheme = j.SchemeName,
                       i.PatientId,
                       i.VisitDate,
                       i.HMOTreatmentCode,
                   }).Distinct();
        if (itm.Count() > 0)
        {
            Repeater1.DataSource = itm;
            Repeater1.DataBind();
            hideDetails.Visible = true;

            foreach (RepeaterItem ri in Repeater1.Items)
            {
                LinkButton lblPatient = (LinkButton)ri.FindControl("lblPatient");
                int id = Convert.ToInt32(lblPatient.CommandArgument);
                HiddenField PatientVisitRecordIdx = (HiddenField)ri.FindControl("PatientVisitRecordIdx");
                int pvId = Convert.ToInt32(PatientVisitRecordIdx.Value);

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
                             where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                           && a.PatientVisitRecordId == pvId
                             orderby a.ComplainId descending
                             select new
                             {
                                 PatientName = getPatientName(a.PatientId),
                                 StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                 PatientVisitDesc = vs.Description.Replace("_", " ") + " - Seen by  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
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
                              where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                           && a.PatientVisitRecordId == pvId
                              orderby a.TreatmentId descending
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
                               join f in db.LaboratoryNames on a.LaboratoryNameId equals f.LaboratoryNameId
                               where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId

                            && a.PatientVisitRecordId == pvId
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