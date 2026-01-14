using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ConsultationFeeadduc : System.Web.UI.UserControl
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
                    if (this.Page.Request["id"] != null)
                    {
                        id = this.Page.Request["id"];
                        var o = (from a in db.tblConsultations
                                 where a.ConsultationID.ToString() == id
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtChLA.Text = Convert.ToString(o.ConsultationFee);
                            txtChLD.Text = o.Description;

                            SubmitButton.Text = "Edit";
                            Readonly();
                            SubmitButton.CausesValidation = false;
                        }                  
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Server error while attempting to load page, you will be redirected to view service charge list page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsultationFeesView';</script>");
        }
    }
    protected void Readonly()
    {
        txtChLA.ReadOnly = true;
        txtChLA.CssClass = "form-control";
        txtChLA.BackColor = Color.White;

        txtChLD.ReadOnly = true;
        txtChLD.CssClass = "form-control";
        txtChLD.BackColor = Color.White;
    }

    protected void NoReadOnly()
    {
        txtChLA.ReadOnly = false;
        txtChLD.ReadOnly = false;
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

                    tblConsultation l = new tblConsultation();
                    l.Description = txtChLD.Text;
                    l.ConsultationFee = Convert.ToDecimal(txtChLA.Text);
                    l.CreatedBy = sname;
                    l.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    db.tblConsultations.InsertOnSubmit(l);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "ConsultationID, Description, ConsultationFee";
                    newvalue = l.ConsultationID.ToString() + ", " + l.Description + ", " + l.ConsultationFee.ToString();
                    u.insertAtrail("tblConsultation", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    MessageLabel.Text = txtChLD.Text + " record is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsultationFeesView.aspx';</script>");
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to save " + txtChLD.Text + " record, please try again.";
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

                        id = (string)this.Page.Request["id"];
                        var l = (from a in db.tblConsultations
                                 where a.ConsultationID.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.tblConsultations
                                  where a.ConsultationID.ToString() == id
                                  select a).SingleOrDefault();

                        string ConsultationID = au.ConsultationID.ToString();
                        string Description = au.Description;
                        string ConsultationFee = au.ConsultationFee.ToString();

                        l.Description = txtChLD.Text;
                        l.ConsultationFee = Convert.ToDecimal(txtChLA.Text);
                        l.ModifiedBy = sname;
                        l.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ConsultationID, Description, ConsultationFee";
                        newvalue = l.ConsultationID.ToString() + ", " + l.Description + ", " + l.ConsultationFee.ToString();
                        oldvalue = ConsultationID + ", " + Description + ", " + ConsultationFee;
                        u.insertAtrail("tblConsultation", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtChLD.Text + " record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsultationFeesView.aspx';</script>");
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update record with " + txtChLD.Text;
                MessageLabel.Focus();
            }
        }
    }
}