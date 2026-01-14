using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientBillStatementDetailsAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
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

                    getdata();
                   
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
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
        var p = from i in db.Patients
                select new
                {
                    Name = i.FirstName + " " + i.LastName,
                    i.PatientId
                };
        if (p.Count() > 0)
        {
            ddlName.DataSource = p;
            ddlName.DataTextField = "Name";
            ddlName.DataValueField = "PatientId";
            ddlName.DataBind();
        }

        var q = from k in db.PatientVisitRecords
                select new
                {
                    k.PatientVisitRecordId,
                    k.Description
                };
        if (q.Count() > 0)
        {
            ddlVi.DataSource = q;
            ddlVi.DataTextField = "Description";
            ddlVi.DataValueField = "PatientVisitRecordId";
            ddlVi.DataBind();
        }

        var it = from j in db.ServiceChargeLists
                 select new
                 {
                     j.ServiceChargeDesc,
                     j.ServiceChargeAmount
                 };
        if (it.Count() > 0)
        {
            ddlsc.DataSource = it;
            ddlsc.DataTextField = "ServiceChargeDesc";
            ddlsc.DataValueField = "ServiceChargeAmount";
            ddlsc.DataBind();
        }

        if (this.Page.Request["id"] != null)
        {
            id = this.Page.Request["id"];
            var s = (from a in db.PatientBillStatementDetails
                     where a.PatientBillStateDetailsId.ToString() == id
                     select a).SingleOrDefault();
            if (s != null)
            {
                txtAm.Text = Convert.ToString(s.Amount);
                txtDate.Text = s.BillDate;
                ddlName.SelectedValue = Convert.ToString(s.PatientVisitRecordId);
                //ddlsc.SelectedValue = Convert.ToString(s.ServiceChargeListId);

                SubmitButton.Text = "Edit";
                ReadOnly();
                SubmitButton.CausesValidation = false;
            }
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

                    PatientBillStatementDetail s = new PatientBillStatementDetail();
                    s.Amount = Convert.ToDecimal(txtAm.Text);
                    s.BillDate = txtDate.Text;
                    //s.ServiceChargeListId = Convert.ToInt32(ddlsc.SelectedValue);
                    s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                    s.PatientVisitRecordId = Convert.ToInt32(ddlVi.SelectedValue);
                    s.PatientId = Convert.ToInt32(ddlName.SelectedValue);
                    s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    db.PatientBillStatementDetails.InsertOnSubmit(s);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "PatientBillStateDetailsId, PatientVisitRecordId, ID, BillingTypeId, Amount, PatientId, Description, BillDate";
                    newvalue = s.PatientBillStateDetailsId.ToString() + ", " + s.PatientVisitRecordId.ToString() + ", " + s.ID.ToString() + ", " + s.BillingTypeId.ToString() + ", " + s.Amount.ToString() + ", " + s.PatientId.ToString() + ", " + s.Description + ", " + s.BillDate;
                    u.insertAtrail("PatientBillStatementDetails", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    MessageLabel.Text = "Patient Bill Statement for " + ddlName.SelectedItem.Text + " record is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientBillStatementDetailsView.aspx';</script>");
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to save "+ ddlName.SelectedItem.Text + " bill statement record, please try again.";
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
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = this.Page.Request["id"];
                        var s = (from a in db.PatientBillStatementDetails
                                 where a.PatientBillStateDetailsId.ToString() == id
                                 select a).SingleOrDefault();

                        var au = (from a in db.PatientBillStatementDetails
                                  where a.PatientBillStateDetailsId.ToString() == id
                                  select a).SingleOrDefault();

                        string PatientBillStateDetailsId = au.PatientBillStateDetailsId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string ID = au.ID.ToString();
                        string BillingTypeId = au.BillingTypeId.ToString();
                        string Amount = au.Amount.ToString();
                        string PatientId = au.PatientId.ToString();
                        string Description = au.Description;
                        string BillDate = au.BillDate;

                        s.Amount = Convert.ToDecimal(txtAm.Text);
                        s.BillDate = txtDate.Text;
                        //s.ServiceChargeListId = Convert.ToInt32(ddlsc.SelectedValue);
                        s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        s.PatientVisitRecordId = Convert.ToInt32(ddlVi.SelectedValue);
                        s.PatientId = Convert.ToInt32(ddlName.SelectedValue);
                        s.ModifiedBy = sname;
                        s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientBillStateDetailsId, PatientVisitRecordId, ID, BillingTypeId, Amount, PatientId, Description, BillDate";
                        newvalue = s.PatientBillStateDetailsId.ToString() + ", " + s.PatientVisitRecordId.ToString() + ", " + s.ID.ToString() + ", " + s.BillingTypeId.ToString() + ", " + s.Amount.ToString() + ", " + s.PatientId.ToString() + ", " + s.Description + ", " + s.BillDate;
                        oldvalue = PatientBillStateDetailsId + ", " + PatientVisitRecordId + ", " + ID + ", " + BillingTypeId + ", " + Amount + ", " + PatientId + ", " + Description + ", " + BillDate;
                        u.insertAtrail("PatientBillStatementDetails", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = "Patient Bill Statement for " + ddlName.SelectedItem.Text + " record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientBillStatementDetailsView.aspx';</script>");
                    }

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update " + ddlName.SelectedItem.Text + " bill statement record, please try again.";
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

        ddlName.Enabled = false;
        ddlName.BackColor = Color.White;
        ddlName.CssClass = "form-control";

        ddlVi.Enabled = false;
        ddlVi.BackColor = Color.White;
        ddlVi.CssClass = "form-control";

        ddlsc.Enabled = false;
        ddlsc.BackColor = Color.White;
        ddlsc.CssClass = "form-control";
    }
    protected void NoReadOnly()
    {
        txtAm.ReadOnly = false;
        txtDate.ReadOnly = false;
        ddlName.Enabled = true;
        ddlsc.Enabled = true;
        ddlVi.Enabled = true;
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientBillStatementDetailsView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Unable to reach page at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientBillStatementDetailsAdd.aspx';</script>");
        }
    }
}