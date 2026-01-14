using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class paymentadd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, StaffId, OrderTrackingCodex, OrderTrackingCode;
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
                    StaffId = CookieValue.Values["StaffId"];

                    getData();


                    DateTime billDate = DateTime.UtcNow.AddHours(1).Date;
                    String OdaDate = Convert.ToDateTime(billDate.Date).ToString("ddMMyyyy");
                    String BilTime = Convert.ToDateTime(billDate).ToString("HH:mm");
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
            string edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
            txtFilterbyDate.Text = edate;

            //Pull Today's Patients Currently Having Outstanding Payment in PatientBillStatementDetails Table.
            var pt = (from i in db.PatientBillStatementDetails
                      where (i.PaymentStatus == "Billed" && i.Amount > 0)
                      && i.Patient.PatientCategoryId != 3
                      && i.BillDate == edate
                      orderby i.PatientBillStateDetailsId descending
                      select i.PatientId).Distinct().ToList();

            var n = (from a in db.Patients.Where(m => pt.Contains(m.PatientId))
                     select new
                     {
                         Name = getPatientName(a.PatientId),
                         a.PatientId,
                         BillDate = getBillDate(a.PatientId)
                     }).ToList();
            if (n.Count() > 0)
            {
                gvPendingPayments.DataSource = n;
                gvPendingPayments.DataBind();
                HidePanel.Visible = true;
                hideNoRecord.Visible = false;

                //foreach (ListViewItem lv in gvPendingPayments.Items)
                //{
                //    HtmlTableRow trRecordId = (HtmlTableRow)lv.FindControl("trRecordId");
                //    HiddenField BillDate = (HiddenField)lv.FindControl("BillDate");

                //    string bDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                //    if (!string.IsNullOrEmpty(BillDate.Value))
                //    {
                //        bDate = Convert.ToDateTime(BillDate.Value).ToString("yyyy-MM-dd");

                //        if (bDate == edate)
                //            trRecordId.Attributes.Add("class", "myHighlightClass");
                //    }
                //}
            }
            else
            {
                hideNoRecord.Visible = true;
                hidePatientDetails.Visible = false;
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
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
        return sname.ToUpper() + "-" + p.ReferenceCardNumber;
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

    protected void CancelButton_Click(object sender, EventArgs e)
    {

    }

    protected void SubmitButton_Click1(object sender, EventArgs e)
    {
        //  try
        //{
        if (ddlpay.SelectedItem.Text != "Select Mode of Payment")
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                if (!string.IsNullOrEmpty(TotalAmttxt.Text) && Convert.ToDecimal(TotalAmttxt.Text) > 0)
                {
                    BillingPayment s = new BillingPayment();

                    int ptvRecordId = 0;
                    ptvRecordId = getPvRecId();

                    //Check if any of the records has visitationId. If yes, use the id when inserting into this table.
                    if (ptvRecordId > 0)
                    {
                        s.PatientVisitRecordId = ptvRecordId;
                        s.TotalAmount = Convert.ToDecimal(TotalAmttxt.Text);
                        s.AmountPaid = Convert.ToDecimal(txtamount.Text);
                        s.Balance = (s.TotalAmount - s.AmountPaid);
                    }
                    else
                    {
                        s.TotalAmount = Convert.ToDecimal(TotalAmttxt.Text);
                        s.AmountPaid = Convert.ToDecimal(txtamount.Text);
                        s.Balance = (s.TotalAmount - s.AmountPaid);
                    }

                    s.CreatedBy = sname;
                    s.PatientId = Convert.ToInt32(hfPatientId.Value);
                    s.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    s.ModeOfPayment = ddlpay.SelectedValue;

                    if (!string.IsNullOrEmpty(hfUniqueIdentifier.Value))
                    {
                        OrderTrackingCode = hfPatientId.Value + "-" + hfUniqueIdentifier.Value + "-" + txtamount.Text;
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
                        db.BillingPayments.InsertOnSubmit(s);
                        db.SubmitChanges();

                        if (s.BillPayId > 0)
                        {
                            if (ddlpay.SelectedValue == "Deposit")
                            {
                                tblPatientDepositUsed cdu = new tblPatientDepositUsed();

                                ///Check if Patient has Deposit in tblPatientDepositUsed
                                var deposit = (from dep in db.tblPatientDepositBalances
                                               where dep.PatientID == s.PatientId
                                               select dep).ToList().SingleOrDefault();
                                if (deposit != null)
                                {
                                    if (deposit.ClosingBalance > 0)
                                    {
                                        decimal OlddepositBal = Convert.ToDecimal(deposit.ClosingBalance);
                                        decimal AmtPaid = Convert.ToDecimal(s.AmountPaid);
                                        decimal NewdepositBal = 0;
                                        if (OlddepositBal > AmtPaid)
                                        {
                                            NewdepositBal = OlddepositBal - AmtPaid;
                                            deposit.ClosingBalance = NewdepositBal;

                                            MessageLabel.Text = "You have a credit deposit balance of: ₦" + string.Format("{0:N}", NewdepositBal);
                                        }
                                        else
                                        {
                                            NewdepositBal = OlddepositBal - AmtPaid;
                                            deposit.ClosingBalance = NewdepositBal;

                                            MessageLabel.Text = "You have a debit deposit balance of: ₦" + string.Format("{0:N}", NewdepositBal);
                                        }

                                        db.SubmitChanges();


                                        //Insert into PatientDepositUsed
                                        cdu.AmountUsed = AmtPaid;
                                        cdu.Balance = NewdepositBal;
                                        cdu.DepositUsedDate = DateTime.Now.Date;
                                        cdu.PatientID = deposit.PatientID;
                                        cdu.CreatedBy = Convert.ToInt32(StaffId);
                                        cdu.CreatedDate = DateTime.Now.Date;

                                        var used = (from a in db.tblPatientDepositUseds
                                                    where a.PatientID == cdu.PatientID && a.DepositUsedDate == cdu.DepositUsedDate
                                                    && a.AmountUsed == cdu.AmountUsed
                                                    select a).ToList().SingleOrDefault();
                                        if (used == null)
                                        {
                                            //Save
                                            db.tblPatientDepositUseds.InsertOnSubmit(cdu);
                                            db.SubmitChanges();

                                            if (cdu.PatientDepositUsedID > 0)
                                            {
                                                var dep = (from i in db.PatientDeposits
                                                           where i.PatientID == cdu.PatientID
                                                           orderby i.PatientDepositID descending
                                                           select i).ToList().Take(1).SingleOrDefault();
                                                if (dep != null)
                                                {
                                                    //Update the last deposited record - Balance field
                                                    dep.Balance = cdu.Balance;
                                                    db.SubmitChanges();
                                                }
                                            }
                                        }
                                    }
                                }
                            }


                            foreach (ListViewItem gv in ListViewData.Items)
                            {
                                HiddenField BillingTypeId = (HiddenField)gv.FindControl("BillingTypeId");
                                HiddenField BillStateDetailsId = (HiddenField)gv.FindControl("BillStateDetailsId");
                                HiddenField PatientVisitRecordId = (HiddenField)gv.FindControl("PatientVisitRecordId");
                                CheckBox chkSingle = (CheckBox)gv.FindControl("chkSingle");
                                Label lblDescription = (Label)gv.FindControl("lblDescription");

                                int pvRecordId = 0;

                                if (chkSingle.Checked)
                                {
                                    //For individual billstatementdetails. Should not be mistaken with BillingPayment's
                                    if (!string.IsNullOrEmpty(PatientVisitRecordId.Value))
                                        pvRecordId = Convert.ToInt32(PatientVisitRecordId.Value);

                                    if (pvRecordId > 0)
                                    {
                                        var y = (from i in db.PatientBillStatementDetails
                                                 where i.PatientId == Convert.ToInt32(hfPatientId.Value)
                                                 && i.PatientVisitRecordId == pvRecordId
                                                 && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                                 && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                                 select i).Take(1).SingleOrDefault();
                                        if (y != null)
                                        {
                                            y.PaymentStatus = "Paid";

                                            y.BillPayId = s.BillPayId;

                                            db.SubmitChanges();

                                            if (y.BillingTypeId == 100)
                                            {
                                                var labreq = (from ud in db.LabTestRequests
                                                              where ud.LaboratoryNameId == y.ID && ud.PatientId == y.PatientId
                                                              && ud.PatientVisitRecordId == y.PatientVisitRecordId
                                                              select ud).SingleOrDefault();
                                                if (labreq != null)
                                                {
                                                    var lab = (from d in db.LabBillingForms
                                                               where d.PatientVisitRecordId == pvRecordId
                                                               && d.LabTestRequestId == labreq.LabTestRequestId
                                                               select d).SingleOrDefault();
                                                    if (lab != null)
                                                    {
                                                        lab.PaymentStatus = "Paid";
                                                        lab.Remarks = "Lab Test bill paid.";

                                                        var bil = (from k in db.BillingPayments
                                                                   where k.PatientId == s.PatientId
                                                                       && k.PatientVisitRecordId == s.PatientVisitRecordId
                                                                       && k.CreatedDate == s.CreatedDate
                                                                       && k.AmountPaid == s.AmountPaid
                                                                       && k.BillingUniqueId == s.BillingUniqueId
                                                                   select k).SingleOrDefault();
                                                        if (bil != null)
                                                        {
                                                            bil.Description = "Lab Test bill payment.";
                                                            db.SubmitChanges();
                                                        }
                                                    }
                                                }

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
                                                var pv = (from d in db.PatientVisitRecords
                                                          where d.PatientVisitRecordId == s.PatientVisitRecordId
                                                          && d.ConsultationPayStatus == "Billed"
                                                          select d).SingleOrDefault();
                                                if (pv != null)
                                                {

                                                    pv.ConsultationPayStatus = "Paid";
                                                    pv.FrontDeskRemark = "Paid. Okay for vitals.";
                                                    db.SubmitChanges();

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

                                                    PatientInWait pw = new PatientInWait();
                                                    pw.PatientID = pv.PatientId;
                                                    if (string.IsNullOrEmpty(pv.PatientBP))
                                                        pw.Status = "Waiting for Vitals";
                                                    else if (string.IsNullOrEmpty(pv.PatientBP))
                                                        pw.Status = "Waiting to see Doctor";
                                                    pw.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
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
                                                        if (string.IsNullOrEmpty(pv.PatientBP))
                                                            stat.Status = "Waiting for Vitals";
                                                        else if (string.IsNullOrEmpty(pv.PatientBP))
                                                            stat.Status = "Waiting to see Doctor";

                                                        db.SubmitChanges();
                                                    }
                                                }



                                            }
                                            else if (y.BillingTypeId == 102)
                                            {
                                                var pr = (from d in db.Prescriptions
                                                          where d.PatientVisitRecordId == pvRecordId
                                                          && d.PrescriptionId == y.ID
                                                          select d).SingleOrDefault();
                                                if (pr != null)
                                                {
                                                    pr.PaymentStatus = "Paid";


                                                    var bil = (from k in db.BillingPayments
                                                               where k.PatientId == s.PatientId
                                                                   && k.PatientVisitRecordId == s.PatientVisitRecordId
                                                                   && k.BillPayId == s.BillPayId
                                                               select k).SingleOrDefault();
                                                    if (bil != null)
                                                    {
                                                        bil.Description = "Bill payment for drug(s).";
                                                        db.SubmitChanges();
                                                    }


                                                }
                                            }
                                            else if (y.BillingTypeId == 103)
                                            {
                                                // Nursing Care Bill
                                                var nur = (from d in db.PatientServiceCharges
                                                           where d.PatientVisitRecordID == pvRecordId
                                                           && d.PatientID == Convert.ToInt32(hfPatientId.Value)
                                                           && (d.PatientServiceChargeID == y.ID || d.ServiceChargeListID == y.ID)
                                                           select d).SingleOrDefault();
                                                if (nur != null)
                                                {
                                                    nur.PaymentStatus = "Paid";


                                                    var bil = (from k in db.BillingPayments
                                                               where k.PatientId == s.PatientId
                                                                   && k.PatientVisitRecordId == s.PatientVisitRecordId
                                                                   && k.BillPayId == s.BillPayId
                                                               select k).SingleOrDefault();
                                                    if (bil != null)
                                                    {
                                                        bil.Description = "Nursing Care Bill";
                                                        db.SubmitChanges();
                                                    }


                                                }

                                            }
                                            else if (y.BillingTypeId == 106)
                                            {
                                                // for Vaccination Fee payment
                                                var vacfeepay = (from i in db.PatientBillStatementDetails
                                                                 where i.PatientId.ToString() == hfPatientId.Value
                                                                 && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                                                 && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                                                 && i.BillingTypeId == 106 //Patient Vaccination Fee
                                                                 select i).SingleOrDefault();
                                                if (vacfeepay != null)
                                                {
                                                    vacfeepay.PaymentStatus = "Paid";
                                                    db.SubmitChanges();

                                                    var vacc = (from u in db.PatientVaccinations
                                                                where u.PatientId == vacfeepay.PatientId
                                               && u.PatientVisitRecordId == vacfeepay.PatientVisitRecordId
                                               && u.PatientVaccineId == Convert.ToInt32(vacfeepay.ID)
                                                                select u).SingleOrDefault();
                                                    if (vacc != null)
                                                    {
                                                        vacc.PaymentStatus = "Paid";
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
                                    else // for other Fee payments
                                    {
                                        // for Registration Fee payment
                                        var regfeepay = (from i in db.PatientBillStatementDetails
                                                         where i.PatientId.ToString() == hfPatientId.Value
                                                         && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                                         && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                                         && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value) //Patient Registration Fee
                                                         select i).SingleOrDefault();
                                        if (regfeepay != null)
                                        {
                                            regfeepay.PaymentStatus = "Paid";
                                            db.SubmitChanges();

                                            if (regfeepay.BillingTypeId == 104)
                                            {
                                                var bil = (from k in db.BillingPayments
                                                           where k.PatientId == s.PatientId
                                                               && k.BillPayId == s.BillPayId
                                                               && k.BillingUniqueId == s.BillingUniqueId
                                                           select k).SingleOrDefault();
                                                if (bil != null)
                                                {
                                                    bil.Description = "Patient Registration Fee Payment";
                                                    db.SubmitChanges();
                                                }
                                            }
                                            else if (regfeepay.BillingTypeId == 109)
                                            {
                                                var bil = (from k in db.BillingPayments
                                                           where k.PatientId == s.PatientId
                                                               && k.BillPayId == s.BillPayId
                                                               && k.BillingUniqueId == s.BillingUniqueId
                                                           select k).SingleOrDefault();
                                                if (bil != null)
                                                {
                                                    bil.Description = "Family Registration Fee Payment";
                                                    db.SubmitChanges();
                                                }
                                            }
                                        }

                                        // for Vaccination Fee payment
                                        var vacfeepay = (from i in db.PatientBillStatementDetails
                                                         where i.PatientId.ToString() == hfPatientId.Value
                                                         && i.PatientBillStateDetailsId == Convert.ToInt32(BillStateDetailsId.Value)
                                                         && i.BillingTypeId == Convert.ToInt32(BillingTypeId.Value)
                                                         && i.BillingTypeId == 106 //Patient Vaccination Fee
                                                         select i).SingleOrDefault();
                                        if (vacfeepay != null)
                                        {
                                            vacfeepay.PaymentStatus = ddlpay.SelectedValue;
                                            db.SubmitChanges();

                                            var vacc = (from u in db.PatientVaccinations
                                                        where u.PatientId == vacfeepay.PatientId
                                       && u.PatientVisitRecordId == vacfeepay.PatientVisitRecordId
                                       && u.PatientVaccineId == Convert.ToInt32(vacfeepay.ID)
                                                        select u).SingleOrDefault();
                                            if (vacc != null)
                                            {
                                                vacc.PaymentStatus = ddlpay.SelectedValue;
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
                                    MessageLabel.Text = hfPatientName.Value + " " + ddlpay.SelectedValue + " collection is saved.";
                                    string Message = MessageLabel.Text;
                                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PaymentView.aspx';</script>");
                                }
                            }
                        }
                        else
                        {
                            MessageLabel.Text = "Kindly fill all the items";
                            MessageLabel.Focus();
                        }
                    }
                }
                else
                {
                    MessageLabel.Text = "Amount payable must be greater than zero.";
                    MessageLabel.Focus();
                }
            }

            //}
            //  catch (Exception c)
            //  {
            //      string Message = "Unable to save Biiling Payment record. Please try again later.";
            //      Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            //  }
        }
        else
        {
            MessageLabel.Text = "Please select a mode of payment";
            Page.SetFocus(ddlpay);
        }
    }
    protected void GetPendingPayments(string PatientId)
    {
        try
        {
            int pid = Convert.ToInt32(PatientId);
            hfPatientId.Value = Convert.ToString(PatientId);
            hidePatientDetails.Visible = true;

            var y = (from i in db.PatientBillStatementDetails
                     where i.PatientId == pid
                     && i.PaymentStatus == "Billed" && i.Amount > 0
                     orderby i.PatientBillStateDetailsId descending
                     select new
                     {
                         i.PatientBillStateDetailsId,
                         Name = i.Patient.FirstName + " " + i.Patient.LastName,
                         i.Description,
                         Amount = getAmount(i.Amount),
                         Total = getAmount(i.Amount),
                         BillingType = i.BillingType.BillingTypeDesc,
                         i.BillDate,
                         i.BillingTypeId,
                         i.PatientVisitRecordId
                     }).ToList().Distinct();
            if (y.Count() > 0)
            {
                ListViewData.DataSource = y;
                ListViewData.DataBind();
                grid1.Visible = true;

                txtdate.Text = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                txtdate.Enabled = false;
                txtdate.CssClass = "form-control";
                txtdate.BackColor = Color.White;
                HidePanel.Visible = true;

                MessageLabel.Text = "";

                decimal totAmtPayable = 0, regFeeAmt = 0;
                bool regFee = false;

                //Select Registration Fee Payment by Default if BillStatement Contains Registration Fee Bill.
                foreach (ListViewItem lv in ListViewData.Items)
                {
                    HiddenField BillingTypeId = (HiddenField)lv.FindControl("BillingTypeId");
                    CheckBox chkSingle = (CheckBox)lv.FindControl("chkSingle");
                    Label lblTotal = (Label)lv.FindControl("lblTotal");

                    //Individual or Family Registration.
                    if (BillingTypeId.Value == "104" || BillingTypeId.Value == "109")
                    {
                        chkSingle.Checked = true;
                        if (!string.IsNullOrEmpty(lblTotal.Text))
                        {
                            totAmtPayable += Convert.ToDecimal(lblTotal.Text);
                            regFeeAmt += Convert.ToDecimal(lblTotal.Text);
                        }

                        //The list contains Reg. Fee Record.
                        regFee = true;
                    }
                }

                if (regFee == false)
                {
                    TotalAmttxt.Text = "0.00";
                    TotalAmttxt.ReadOnly = true;
                    TotalAmttxt.BackColor = System.Drawing.Color.White;
                    TotalAmttxt.CssClass = "form-control";

                    txtamount.Text = "0.00";
                    HidePanel.Visible = true;
                }
                else
                {
                    //Set Amount Payable by Default to be Registration Fee Amount ONLY.
                    TotalAmttxt.Text = string.Format("{0:N}", regFeeAmt);
                    TotalAmttxt.ReadOnly = true;
                    TotalAmttxt.BackColor = System.Drawing.Color.White;
                    TotalAmttxt.CssClass = "form-control";

                    txtamount.Text = string.Format("{0:N}", regFeeAmt);
                    HidePanel.Visible = true;
                }
            }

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
                    DateTime Currentdate = DateTime.UtcNow.AddHours(1).Date;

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
                                   where f.HMOID == ka.HMOID && ka.PatientId == pa.PatientId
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

                    hfPatientName.Value = pa.Name;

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
    }

    protected string getAmount(decimal? amt)
    {
        string totAmt = "N/A";

        if (amt > 0)
        {
            totAmt = string.Format("{0:N}", amt);
        }

        return totAmt;
    }

    protected void gvPendingPayments_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("View"):
                string PatId = Convert.ToString(e.CommandArgument);
                GetPendingPayments(PatId);
                break;
        }
    }

    protected void chkAll_CheckedChanged(object sender, EventArgs e)
    {
        decimal totPayable = 0;

        if (chkAll.Checked)
        {
            foreach (ListViewItem lv in ListViewData.Items)
            {
                CheckBox chkSingle = (CheckBox)lv.FindControl("chkSingle");
                Label lblTotal = (Label)lv.FindControl("lblTotal");
                chkSingle.Checked = true;

                if (chkSingle.Checked)
                {
                    if (!string.IsNullOrEmpty(lblTotal.Text))
                        totPayable += Convert.ToDecimal(lblTotal.Text);
                }
            }

            TotalAmttxt.Text = string.Format("{0:N}", totPayable);
            TotalAmttxt.ReadOnly = true;
            TotalAmttxt.BackColor = System.Drawing.Color.White;
            TotalAmttxt.CssClass = "form-control";

            txtamount.Text = string.Format("{0:N}", totPayable);
            HidePanel.Visible = true;
        }
        else
        {
            foreach (ListViewItem lv in ListViewData.Items)
            {
                CheckBox chkSingle = (CheckBox)lv.FindControl("chkSingle");
                chkSingle.Checked = false;
            }

            TotalAmttxt.Text = "0.00";
            TotalAmttxt.ReadOnly = true;
            TotalAmttxt.BackColor = System.Drawing.Color.White;
            TotalAmttxt.CssClass = "form-control";

            txtamount.Text = "0.00";
            HidePanel.Visible = true;
        }
    }

    protected int getPvRecId()
    {
        int pvrec = 0;

        //I only need one of the visitationid if it exists, else return 0.
        foreach (ListViewItem lv in ListViewData.Items)
        {
            HiddenField PatientVisitRecordId = (HiddenField)lv.FindControl("PatientVisitRecordId");

            if (!string.IsNullOrEmpty(PatientVisitRecordId.Value))
                pvrec = Convert.ToInt32(PatientVisitRecordId.Value);
        }

        return pvrec;
    }

    protected void chkSingle_CheckedChanged(object sender, EventArgs e)
    {
        decimal totPayable = 0;

        foreach (ListViewItem lv in ListViewData.Items)
        {
            CheckBox chkSingle = (CheckBox)lv.FindControl("chkSingle");
            Label lblTotal = (Label)lv.FindControl("lblTotal");

            if (chkSingle.Checked)
            {
                if (!string.IsNullOrEmpty(lblTotal.Text))
                    totPayable += Convert.ToDecimal(lblTotal.Text);
            }
        }

        TotalAmttxt.Text = string.Format("{0:N}", totPayable);
        TotalAmttxt.ReadOnly = true;
        TotalAmttxt.BackColor = System.Drawing.Color.White;
        TotalAmttxt.CssClass = "form-control";

        txtamount.Text = string.Format("{0:N}", totPayable);
        HidePanel.Visible = true;
    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string SearchName = Request.Form[txtSearch.UniqueID];
            int SearchId = Convert.ToInt32(Request.Form[hfSearchId.UniqueID]);

            string edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

            //Pull Patients Currently Having Outstanding Payment in PatientBillStatementDetails Table.
            var pt = (from i in db.PatientBillStatementDetails
                      where (i.PaymentStatus == "Billed" && i.Amount > 0)
                      && i.Patient.PatientCategoryId != 3
                      && i.PatientId == SearchId
                      orderby i.PatientBillStateDetailsId descending
                      select i.PatientId).Distinct().ToList();

            var n = (from a in db.Patients.Where(m => pt.Contains(m.PatientId))
                     select new
                     {
                         Name = getPatientName(a.PatientId),
                         a.PatientId,
                         BillDate = getBillDate(a.PatientId)
                     }).ToList();
            if (n.Count() > 0)
            {
                gvPendingPayments.DataSource = n;
                gvPendingPayments.DataBind();
                HidePanel.Visible = true;
                hideNoRecord.Visible = false;
            }
            else
            {
                hideNoRecord.Visible = true;
                hidePatientDetails.Visible = false;
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 1 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }

    protected void gvPendingPayments_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        string edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

        //foreach (ListViewItem lv in gvPendingPayments.Items)
        //{
        //    HtmlTableRow trRecordId = (HtmlTableRow)lv.FindControl("trRecordId");
        //    HiddenField BillDate = (HiddenField)lv.FindControl("BillDate");

        //    string bDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

        //    if (!string.IsNullOrEmpty(BillDate.Value))
        //    {
        //        bDate = Convert.ToDateTime(BillDate.Value).ToString("yyyy-MM-dd");

        //        if (bDate == edate)
        //            trRecordId.Attributes.Add("class", "myHighlightClass");
        //    }
        //}
    }

    protected string getBillDate(int? pattId)
    {
        string bDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

        try
        {
            //Pull Latest Patient Bill Date.
            var pbill = (from i in db.PatientBillStatementDetails
                         where (i.PaymentStatus == "Billed" && i.Amount > 0)
                         && i.Patient.PatientCategoryId != 3
                         && i.PatientId == pattId
                         orderby i.PatientBillStateDetailsId descending
                         select Convert.ToDateTime(i.BillDate)).Max();

            if (pbill != null)
            {
                bDate = pbill.ToString();
            }
        }
        catch (Exception ex) { }

        return bDate;
    }

    protected void txtFilterbyDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            MessageLabel.Text = string.Empty;

            string edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

            if (txtFilterbyDate.Text != "")
            {
                edate = Convert.ToDateTime(txtFilterbyDate.Text).ToString("yyyy-MM-dd");

                //Pull Patients Currently Having Outstanding Payment in PatientBillStatementDetails Table.
                var pt = (from i in db.PatientBillStatementDetails
                          where (i.PaymentStatus == "Billed" && i.Amount > 0)
                          && i.Patient.PatientCategoryId != 3
                          && i.BillDate == edate
                          orderby i.PatientBillStateDetailsId descending
                          select i.PatientId).Distinct().ToList();

                var n = (from a in db.Patients.Where(m => pt.Contains(m.PatientId))
                         select new
                         {
                             Name = getPatientName(a.PatientId),
                             a.PatientId,
                             BillDate = getBillDate(a.PatientId)
                         }).ToList();
                if (n.Count() > 0)
                {
                    gvPendingPayments.DataSource = n;
                    gvPendingPayments.DataBind();
                    HidePanel.Visible = true;
                    hideNoRecord.Visible = false;
                }
                else
                {
                    hideNoRecord.Visible = true;
                    hidePatientDetails.Visible = false;
                    MessageLabel.Text = "No patient found with outstanding balance in the selected date.";
                    MessageLabel.Focus();
                }
            }
            else//Not Filtered by Date
            {
                try
                {
                    //Pull Patients Currently Having Outstanding Payment in PatientBillStatementDetails Table.
                    var pt = (from i in db.PatientBillStatementDetails
                              where (i.PaymentStatus == "Billed" && i.Amount > 0)
                              && i.Patient.PatientCategoryId != 3
                              orderby i.PatientBillStateDetailsId descending
                              select i.PatientId).Distinct().ToList();

                    var n = (from a in db.Patients.Where(m => pt.Contains(m.PatientId))
                             select new
                             {
                                 Name = getPatientName(a.PatientId),
                                 a.PatientId,
                                 BillDate = getBillDate(a.PatientId)
                             }).ToList();
                    if (n.Count() > 0)
                    {
                        gvPendingPayments.DataSource = n;
                        gvPendingPayments.DataBind();
                        HidePanel.Visible = true;
                        hideNoRecord.Visible = false;
                    }
                    else
                    {
                        hideNoRecord.Visible = true;
                        hidePatientDetails.Visible = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageLabel.Text = "Unable to contact database server, please try again.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "An error which was not handled occured.";
            MessageLabel.Focus();
        }
    }
}