using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StaffAttend_TimeSettingAdduc : System.Web.UI.UserControl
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
            MessageLabel.Text = "Server encountered an error";
            MessageLabel.Focus();
        }
    }
    protected void getdata()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                if (id != null)
                {
                    var o = (from a in db.tblTimeSettings
                             where a.TimeSettingId.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtCheckInTime.Text = o.Time.ToUpper();
                        txtClosingTime.Text = o.ClosingTime.ToUpper();
                        txtGraceTime.Text = o.GracePeriod.ToUpper();
                        ddlShift.SelectedValue = o.TimeShift.ToUpper();

                        SubmitButton.Text = "Edit";
                        txtCheckInTime.Enabled = false;
                        txtCheckInTime.BackColor = Color.White;
                        txtCheckInTime.CssClass = "form-control";

                        txtClosingTime.Enabled = false;
                        txtClosingTime.BackColor = Color.White;
                        txtClosingTime.CssClass = "form-control";

                        txtGraceTime.Enabled = false;
                        txtGraceTime.BackColor = Color.White;
                        txtGraceTime.CssClass = "form-control";

                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Setting record not found.";
                        MessageLabel.Focus();
                    }

                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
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

                    tblTimeSetting lc = new tblTimeSetting();
                    lc.Time = txtCheckInTime.Text.ToUpper();
                    lc.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
                    lc.ClosingTime = txtClosingTime.Text.ToUpper();
                    lc.GracePeriod = txtGraceTime.Text.ToUpper();
                    lc.TimeShift = ddlShift.SelectedValue;


                    var q = (from w in db.tblTimeSettings
                             where w.TimeShift ==  ddlShift.SelectedValue
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Shift with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.tblTimeSettings.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.TimeSettingId.ToString() + ", " + lc.Time;
                        u.insertAtrail("LaboratoryCategory", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Time Setting record has been saved, you will be redirected to view page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TimeSettingView.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtCheckInTime.Text + " Shift into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtCheckInTime.Enabled = true;
            txtClosingTime.Enabled = true;
            txtGraceTime.Enabled = true;
            ddlShift.Enabled = true;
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
                        var s = (from a in db.tblTimeSettings
                                 where a.TimeSettingId.ToString() == id
                                 select a).SingleOrDefault();
                        
                        string LabCatId = s.TimeSettingId.ToString();
                        string LabCatDesc = s.TimeShift;

                       
                        //if (s != null)
                        //{
                        //    MessageLabel.Text = "Shift with the same name already exist!";
                        //    MessageLabel.Focus();
                        //}
                        //else
                        //{
                            s.Time = txtCheckInTime.Text.ToUpper();
                            s.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
                            s.ClosingTime = txtClosingTime.Text.ToUpper();
                            s.GracePeriod = txtGraceTime.Text.ToUpper();
                            s.TimeShift = ddlShift.SelectedValue;

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = s.TimeSettingId.ToString() + ", " + s.TimeShift;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("LaboratoryCategory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = " record has been updated, you will be redirected to view  page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TimeSettingView.aspx';</script>");
                        //}
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update  record with " + txtCheckInTime.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }
}