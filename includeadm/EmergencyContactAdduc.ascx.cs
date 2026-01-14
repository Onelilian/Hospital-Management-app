using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_EmergencyContactAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    private readonly Color Color;

    protected void Page_Load(object sender, EventArgs e)
    {
        try {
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
                        var o = (from a in db.EmergencyContacts
                                 where a.ContactId.ToString() == id
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtContactName.Text = o.ContactName;
                            txtMobile.Text = o.ContactMobile;

                            SubmitButton.Text = "Edit";
                            ReadOnly();
                        }
                        else
                        {
                            MessageLabel.Text = "Contact record not found!";
                            MessageLabel.Focus();
                        }
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = s.Message;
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

                    EmergencyContact s = new EmergencyContact();
                    s.ContactName = txtContactName.Text;
                    s.ContactMobile = txtMobile.Text;
                    s.CreatedBy = EmployeeNumber;
                    // s.cr = DateTime.Now.ToString("yyyy-MM-dd");

                    var ec = (from i in db.EmergencyContacts
                              where i.ContactMobile == txtMobile.Text
                              select i.ContactMobile).SingleOrDefault();
                    if (ec != null)
                    {
                        MessageLabel.Text = "Contact Mobile already exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.EmergencyContacts.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ContactId, ContactMobile & ContactName";
                        newvalue = s.ContactId.ToString() + ", " + s.ContactMobile + ", " + s.ContactName;
                        u.insertAtrail("EmergencyContact", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtContactName.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='EmergencyContactview.aspx';</script>");
                        
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to insert emergency contact record into the database, please try again.";
                MessageLabel.Focus();
            }
            
        }
        else if(SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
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
                        var s = (from a in db.EmergencyContacts
                                 where a.ContactId.ToString() == id
                                 select a).SingleOrDefault();

                        var au = (from a in db.EmergencyContacts
                                  where a.ContactId.ToString() == id
                                  select a).SingleOrDefault();

                        string ContactId = au.ContactId.ToString();
                        string ContactName = au.ContactName;
                        string ContactMobile = au.ContactMobile;
                        string CreatedBy = au.CreatedBy;

                        var ec = (from i in db.EmergencyContacts
                                  where i.ContactMobile == txtMobile.Text
                                  select i.ContactMobile).SingleOrDefault();
                        if (ec != null)
                        {
                            MessageLabel.Text = "Contact Mobile already exist in the database.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            s.ContactName = txtContactName.Text;
                            s.ContactMobile = txtMobile.Text;

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "ContactId, ContactMobile, ContactName, CreatedBy";
                            newvalue = s.ContactId.ToString() + ", " + s.ContactMobile + ", " + s.ContactName + ", " + s.CreatedBy;
                            oldvalue = ContactId + ", " + ContactMobile + ", " + ContactName + ", " + CreatedBy;
                            u.insertAtrail("EmergencyContact", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtContactName.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='EmergencyContactview.aspx';</script>");
                        }
                    }

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update emergency contact record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        txtContactName.Text = "";
        txtMobile.Text = "";
    }
    protected void ReadOnly()
    {
        txtContactName.ReadOnly = true;
        txtContactName.CssClass = "form-control";
        txtContactName.BackColor = Color.White;

        txtMobile.ReadOnly = true;
        txtMobile.CssClass = "form-control";
        txtMobile.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtContactName.ReadOnly = false;
        txtMobile.ReadOnly = false;
    }
}