using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_WorkHourAdd : System.Web.UI.UserControl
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

                    getData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Error encountered while loading page, you will be redirected to view work hours record page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WorkHourView.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var s = from a in db.Staffs
                    where a.StaffNumber == EmployeeNumber
                    select new
                    {
                        Name = a.FirstName + " " + a.LastName,
                        a.StaffID

                    };
            if (s.Count() > 0)
            {
                ddlStaffId.DataSource = s;
                ddlStaffId.DataTextField = "Name";
                ddlStaffId.DataValueField = "StaffID";
                ddlStaffId.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from a in db.WorkHours
                         where a.WorkHourId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    ddlStaffId.SelectedValue = Convert.ToString(o.StaffId);
                    txtResumptiontime.Text = o.ResumptionTime;
                    txtClosingTime.Text = o.ClosingTime;
                    txtWorkHourDesc.Text = o.WorkHourDescription;
                    txtWorkHourDate.Text = o.WorkHourDate;

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];
            if (SubmitButton.Text == "Submit")
            {
                try
                {
                    WorkHour wh = new WorkHour();
                    wh.StaffId = Convert.ToInt32(ddlStaffId.SelectedValue);
                    wh.ResumptionTime = txtResumptiontime.Text;
                    wh.ClosingTime = txtClosingTime.Text;
                    wh.WorkHourDescription = txtWorkHourDesc.Text;
                    wh.WorkHourDate = txtWorkHourDate.Text;

                    db.WorkHours.InsertOnSubmit(wh);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "WorkHourId, StaffId, ResumptionTime, ClosingTime, WorkHourDescription, WorkHourDate";
                    newvalue = wh.WorkHourId.ToString() + ", " + wh.StaffId.ToString() + ", " + wh.ResumptionTime + ", " + wh.ClosingTime + ", " + wh.WorkHourDescription + ", " + wh.WorkHourDate;
                    u.insertAtrail("WorkHour", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    MessageLabel.Text = " Record is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WorkHourView.aspx';</script>");
                }
                catch (Exception ex)
                {
                    MessageLabel.Text = "Work hour record NOT saved, please try again.";
                    MessageLabel.Focus();
                }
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

                    id = (string)this.Page.Request["id"];
                    var wh = (from a in db.WorkHours
                              where a.WorkHourId.ToString() == id
                              select a).SingleOrDefault();

                    var au = (from a in db.WorkHours
                              where a.WorkHourId.ToString() == id
                              select a).SingleOrDefault();

                    string WorkHourId = au.WorkHourId.ToString();
                    string StaffId = au.StaffId.ToString();
                    string ResumptionTime = au.ResumptionTime;
                    string ClosingTime = au.ClosingTime;
                    string WorkHourDescription = au.WorkHourDescription;
                    string WorkHourDate = au.WorkHourDate;

                    wh.StaffId = Convert.ToInt32(ddlStaffId.SelectedValue);
                    wh.ResumptionTime = txtResumptiontime.Text;
                    wh.ClosingTime = txtClosingTime.Text;
                    wh.WorkHourDescription = txtWorkHourDesc.Text;
                    wh.WorkHourDate = txtWorkHourDate.Text;

                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "WorkHourId, StaffId, ResumptionTime, ClosingTime, WorkHourDescription, WorkHourDate";
                    newvalue = wh.WorkHourId.ToString() + ", " + wh.StaffId.ToString() + ", " + wh.ResumptionTime + ", " + wh.ClosingTime + ", " + wh.WorkHourDescription + ", " + wh.WorkHourDate;
                    oldvalue = WorkHourId + ", " + StaffId + ", " + ResumptionTime + ", " + ClosingTime + ", " + WorkHourDescription + ", " + WorkHourDate;
                    u.insertAtrail("WorkHour", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                    //audit trail ends here

                    MessageLabel.Text = " Record is updated.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WorkHourView.aspx';</script>");

                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update work hour record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void NoReadOnly()
    {
        txtResumptiontime.ReadOnly = false;
        txtClosingTime.ReadOnly = false;
        txtWorkHourDesc.ReadOnly = false;
        txtWorkHourDate.ReadOnly = false;
        ddlStaffId.Enabled = true;
    }
    protected void ReadOnly()
    {
        txtResumptiontime.ReadOnly = true;
        txtResumptiontime.CssClass = "form-control";
        txtResumptiontime.BackColor = Color.White;

        txtClosingTime.ReadOnly = true;
        txtClosingTime.CssClass = "form-control";
        txtClosingTime.BackColor = Color.White;

        txtWorkHourDesc.ReadOnly = true;
        txtWorkHourDesc.CssClass = "form-control";
        txtWorkHourDesc.BackColor = Color.White;

        txtWorkHourDate.ReadOnly = true;
        txtWorkHourDate.CssClass = "form-control";
        txtWorkHourDate.BackColor = Color.White;

        ddlStaffId.Enabled = false;
        ddlStaffId.CssClass = "form-control";
        ddlStaffId.BackColor = Color.White;
    }
}
