using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientAdmissionDeposit : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, edate;
    private decimal DepositAmt = 0, DepositBal = 0, TotalAmt = 0, OldBal = 0;
    private int StaffId = 0;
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
                    StaffId = Convert.ToInt32(CookieValue.Values["StaffId"]);

                    if (!IsPostBack)
                    {
                        getdata();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    txtname.BackColor = System.Drawing.Color.White;

                }
                   
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error occured.";
            MessageLabel.Focus();
        }              
    }
    protected void getdata()
    {
        txtDepositDescription.Text = "Patient Deposit";
        txtDepositDescription.Enabled = false;
        txtDepositDescription.BackColor = Color.White;
        txtDepositDescription.CssClass = "form-control";

        if (this.Page.Request["id"] != null)
        {
            id = this.Page.Request["id"];
            var s = (from a in db.PatientDeposits
                     where a.PatientDepositID.ToString() == id
                     select a).SingleOrDefault();
            if (s != null)
            {
                txtAm.Text = Convert.ToString(s.AmountDeposited);
                txtDate.Text = Convert.ToDateTime(s.DepositDate).ToString("yyyy/MM/dd");
                hfPatientId.Value = Convert.ToString(s.PatientID);

                SubmitButton.Text = "Edit";
                ReadOnly();
                SubmitButton.CausesValidation = false;
            }
        }
    }

    protected void Submit(object sender, EventArgs e)
 {
     try
     {
         string PatientName = Request.Form[txtSearch.UniqueID];
         int PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
         hfPatientId.Value = Convert.ToString(PatId);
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
                 txtname.Text = q.FirstName + " " + q.LastName;
                 if (q.Gender == "F")
                     txtGender.Text = "FEMALE";
                 else if (q.Gender == "M")
                 {
                     txtGender.Text = "MALE";
                 }
                 txtAge.Text = q.DOB;

                 PatientInfoId.Visible = true;
                 
                 edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");

                 
             }

        }
        catch (Exception s)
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

                    int pid = Convert.ToInt32(hfPatientId.Value);
                    PatientDeposit s = new PatientDeposit();
                    DepositAmt = Convert.ToDecimal(txtAm.Text);
                    DepositBal = Convert.ToDecimal(txtAm.Text);

                    s.AmountDeposited = DepositAmt;
                    s.Balance = DepositBal;
                    s.DepositDate = Convert.ToDateTime(txtDate.Text).Date;
                    s.ModifiedDate = DateTime.Now.Date;
                    s.PatientID = pid;
                    s.CreatedBy = StaffId;
                    s.CreatedDate = DateTime.Now.Date;

                    var patDep = (from a in db.PatientDeposits
                             where a.PatientID == pid
                             && a.AmountDeposited == Convert.ToDecimal(txtAm.Text)
                             && a.DepositDate == s.DepositDate
                             select a).SingleOrDefault();
                    if (patDep == null)
                    {
                        db.PatientDeposits.InsertOnSubmit(s);
                        db.SubmitChanges();

                        if (s.PatientDepositID > 0)
                        {
                            //Update of Insert into tblCustomerDepositBalance
                            tblPatientDepositBalance cusdepbal = new tblPatientDepositBalance();
                            var cusb = (from d in db.tblPatientDepositBalances
                                        where d.PatientID == s.PatientID
                                        select d).ToList().SingleOrDefault();
                            if (cusb != null)
                            {
                                decimal closingbalance = Convert.ToDecimal(cusb.ClosingBalance);
                                decimal? currentmonthdeposit = s.AmountDeposited;
                                decimal? newclosingbalance = closingbalance + currentmonthdeposit;
                                decimal? TotalDeposit = cusb.TotalDeposit + currentmonthdeposit;

                                cusb.ClosingBalance = newclosingbalance;
                                cusb.LastUpdated = Convert.ToDateTime(DateTime.Now).Date;
                                cusb.TotalDeposit = TotalDeposit;
                                if (cusb.ClosingBalance > 0)
                                {
                                    cusb.BalanceStatus = "Credit";
                                }
                                else
                                {
                                    cusb.BalanceStatus = "Debit";
                                }

                                db.SubmitChanges();
                            }
                            else
                            {
                                decimal closingbalance = Convert.ToDecimal(s.AmountDeposited);
                                decimal? currentmonthdeposit = s.AmountDeposited;
                                decimal? newclosingbalance = closingbalance;
                                decimal? TotalDeposit = currentmonthdeposit;

                                cusdepbal.ClosingBalance = newclosingbalance;
                                cusdepbal.CreatedDate = Convert.ToDateTime(DateTime.Now).Date.ToString("yyyy-MM-dd");
                                cusdepbal.CreatedBy = EmployeeNumber;
                                cusdepbal.TotalDeposit = TotalDeposit;
                                cusdepbal.PatientID = s.PatientID;
                                cusdepbal.StaffID = StaffId;
                                cusdepbal.OpeningAmount = closingbalance;

                                if (cusdepbal.ClosingBalance > 0)
                                {
                                    cusdepbal.BalanceStatus = "Credit";
                                }
                                else
                                {
                                    cusdepbal.BalanceStatus = "Debit";
                                }

                                db.tblPatientDepositBalances.InsertOnSubmit(cusdepbal);
                                db.SubmitChanges();
                            }

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientDepositID, AmountDeposited, PatientID, DepositDate";
                            newvalue = s.PatientDepositID.ToString() + ", " + s.AmountDeposited.ToString() + ", " + s.PatientID.ToString() + ", " + s.DepositDate;
                            u.insertAtrail("PatientDeposit", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            MessageLabel.Text = "Patient Deposit for " + txtname.Text + " is saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientAdmissionDeposit.aspx';</script>");
                        }
                    }
                    else
                    {
                        
                        var au = (from a in db.PatientDeposits
                                  where a.PatientID == pid
                                  select a).SingleOrDefault();

                        string PatientDepositID = au.PatientDepositID.ToString();
                        string AmountDeposited = au.AmountDeposited.ToString();
                        string PatientId = au.PatientID.ToString();

                        DateTime DepositDate = Convert.ToDateTime(au.DepositDate);
                        DepositAmt = Convert.ToDecimal(txtAm.Text);
                        if (au.Balance > 0)
                            OldBal = Convert.ToDecimal(au.Balance);
                        DepositBal = DepositAmt + OldBal;

                        patDep.AmountDeposited = DepositAmt;
                        patDep.DepositDate = DepositDate;
                        patDep.PatientID = Convert.ToInt32(hfPatientId.Value);
                        patDep.ModifiedBy = StaffId;
                        patDep.ModifiedDate = DateTime.Now.Date;
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientDepositID, AmountDeposited, PatientID, DepositDate";
                        newvalue = patDep.PatientDepositID.ToString() + ", " + patDep.AmountDeposited.ToString() + ", " + patDep.PatientID.ToString() + ", " + patDep.DepositDate;
                        oldvalue = PatientDepositID + ", " + AmountDeposited + ", " + PatientId + ", " + DepositDate;
                        u.insertAtrail("PatientDeposit", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        string Message = "Patient Deposit for " + txtname.Text + " is updated.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientAdmissionDeposit.aspx';</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to save " + txtname.Text + "  admission deposit record, please try again.";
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
            try
            {
                if (this.Page.Request["id"] != null)
                {
                        int pdid = Convert.ToInt32(this.Page.Request["id"]);
                        var s = (from a in db.PatientDeposits
                                 where a.PatientDepositID == pdid
                                 select a).SingleOrDefault();

                        var au = (from a in db.PatientDeposits
                                  where a.PatientDepositID == pdid
                                  select a).SingleOrDefault();

                        string PatientDepositID = au.PatientDepositID.ToString();
                        string AmountDeposited = au.AmountDeposited.ToString();
                        string PatientId = au.PatientID.ToString();

                        DateTime DepositDate = Convert.ToDateTime(au.DepositDate);
                        DepositAmt = Convert.ToDecimal(txtAm.Text);
                        if (au.Balance > 0)
                            OldBal = Convert.ToDecimal(au.Balance);
                        DepositBal = DepositAmt + OldBal;

                        s.AmountDeposited = DepositAmt;
                        s.DepositDate = DepositDate;
                        s.PatientID = Convert.ToInt32(hfPatientId.Value);
                        s.ModifiedBy = StaffId;
                        s.ModifiedDate = DateTime.Now.Date;
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientDepositID, AmountDeposited, PatientID, DepositDate";
                        newvalue = s.PatientDepositID.ToString() + ", " + s.AmountDeposited.ToString() + ", " + s.PatientID.ToString() + ", "  + s.DepositDate;
                        oldvalue = PatientDepositID + ", " + AmountDeposited + ", " + PatientId + ", " + DepositDate;
                        u.insertAtrail("PatientDeposit", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = "Patient Deposit for " + txtname.Text + " is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientAdmissionDeposit.aspx';</script>");
                    

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update " + txtname.Text + " Deposit record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void ReadOnly()
    {
        txtAm.ReadOnly = true;
        txtAm.BackColor = Color.White;

        txtDate.ReadOnly = true;
        txtDate.BackColor = Color.White;
        
        txtDepositDescription.Enabled = false;
        txtDepositDescription.BackColor = Color.White;
        txtDepositDescription.CssClass = "form-control";
    }
    protected void NoReadOnly()
    {
        txtAm.ReadOnly = false;
        txtDate.ReadOnly = false;
        txtDepositDescription.Enabled = true;
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientAdmissionDeposit.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Unable to reach page at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientAdmissionDeposit.aspx';</script>");
        }
    }
}