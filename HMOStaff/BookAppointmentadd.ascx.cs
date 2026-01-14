using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_BookAppointmentadd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                if (!IsPostBack)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;

                    getData();
                }
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Sever Error, try again later.";
        }
    }
    protected void getData()
    {
        try
        {
            //Bind logged in staff name to staff dropdownlist
            var n = from a in db.Staffs
                    where a.StaffNumber == EmployeeNumber
                    select new
                    {
                        Name = a.FirstName + " " + a.LastName,
                        a.StaffID
                    };
            if (n.Count() > 0)
            {
                ddlStaff.DataSource = n;
                ddlStaff.DataTextField = "Name";
                ddlStaff.DataValueField = "StaffID";
                ddlStaff.DataBind();
            }

            
            if (this.Page.Request["id"] != null)
                {
                    id = Page.Request["id"];
                    var q = (from w in db.BookAppointments
                             where w.BookAppointmentId == Convert.ToInt32(id)
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                    //Bind patient name to the Patient DropDownList.
                    var pt = from t in db.Patients
                             where t.PatientId == q.PatientId
                             select new
                             {
                                 t.PatientId,
                                 Name = t.FirstName.ToUpper() + " " + t.LastName.ToUpper()
                             };
                    if (pt.Count() > 0)
                    {
                        ddlcn.DataSource = pt;
                        ddlcn.DataTextField = "Name";
                        ddlcn.DataValueField = "PatientId";
                        ddlcn.DataBind();
                    }
                    
                        ddlStaff.SelectedValue = Convert.ToString(q.StaffId);
                        txtAppD.Text = q.AppointmentDate;
                        txtAppT.Text = q.AppointmentTime;
                        bool myresch = Convert.ToBoolean(q.RescheduleAppointment);
                    if (myresch == true)
                    {
                        ddlRApp.SelectedValue = "1";
                        txtReAppD.Text = q.RescheduleAppointmentDate;
                        ReAppD.Visible = true;
                    }
                    else
                    {
                        ddlRApp.SelectedValue = "0";
                        ReAppD.Visible = false;
                    }
                        txtcatDecr.Text = q.Description;

                        SubmitButton.Text = "Edit";
                        ReadOnly();
                        SubmitButton.CausesValidation = false;
                    }

                }

           

            //Bind to the top textboxes
            var m = (from w in db.BookAppointments
                     join p in db.Patients on w.PatientId equals p.PatientId
                     where w.BookAppointmentId.ToString() == id
                     select new
                     {
                         w.PatientId,
                         Name = p.FirstName + " " + p.LastName,
                         p.DOB,
                         p.Gender
                     }).SingleOrDefault();
            if(m != null)
            {
                txtAge.Text = m.DOB;
             //   txtname.Text = m.Name;
                txtGender.Text = m.Gender.ToUpper();
            }

        }
        catch(Exception)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            try
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                        BookAppointment b = new BookAppointment();
                        b.AppointmentDate = txtAppD.Text;
                        b.AppointmentTime = txtAppT.Text;
                        b.Description = txtcatDecr.Text;
                        b.RescheduleAppointmentDate = txtReAppD.Text;
                        if (ddlRApp.SelectedValue == "1")
                            b.RescheduleAppointment = true;
                        else if (ddlRApp.SelectedValue == "0")
                            b.RescheduleAppointment = false;
                        b.StaffId = Convert.ToInt32(ddlStaff.SelectedValue);
                        b.PatientId = Convert.ToInt32(ddlcn.SelectedValue);
                        //b.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        //b.CreatedBy = sname;

                        try
                        {
                            db.BookAppointments.InsertOnSubmit(b);
                            db.SubmitChanges();
                            MessageLabel.Text = ddlcn.SelectedItem.Text + " appointment record saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BookAppointView.aspx';</script>");
                        }
                        catch(Exception ex)
                        {
                            MessageLabel.Text = "Unable to save appointment record.";
                        }

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "BookAppointmentId, Description, StaffId, PatientId, AppointmentDate, AppointmentTime, RescheduleAppointment, RescheduleAppointmentDate";
                        newvalue = b.BookAppointmentId.ToString() + ", " + b.Description + ", " + b.StaffId.ToString() + ", " + b.PatientId.ToString() + ", " + b.AppointmentDate + ", " + b.AppointmentTime + ", " + b.RescheduleAppointment + ", " + b.RescheduleAppointmentDate;
                        try
                        {
                            u.insertAtrail("BookAppointment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here
                        }
                        catch(Exception ex)
                        {
                            MessageLabel.Text = ex.Message;
                        }
                        
                  
            }
            catch (Exception)
            {
                MessageLabel.Text = "Sever Error, try again later.";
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
                        var b = (from a in db.BookAppointments
                                 where a.BookAppointmentId.ToString() == id
                                 select a).SingleOrDefault();

                        var au = (from a in db.BookAppointments
                                  where a.BookAppointmentId.ToString() == id
                                  select a).SingleOrDefault();

                        string bookAptId = au.BookAppointmentId.ToString();
                        string descr = au.Description;
                        string staffID = au.StaffId.ToString();
                        string patientID = au.PatientId.ToString();
                        string aptDate = au.AppointmentDate;
                        string aptTime = au.AppointmentTime;
                        string reschApt = au.RescheduleAppointment.ToString();
                        string reschAptDate = au.RescheduleAppointmentDate;

                        b.AppointmentDate = txtAppD.Text;
                        b.AppointmentTime = txtAppT.Text;
                        b.Description = txtcatDecr.Text;
                        b.RescheduleAppointmentDate = txtReAppD.Text;
                        if (ddlRApp.SelectedValue == "1")
                            b.RescheduleAppointment = true;
                        else if (ddlRApp.SelectedValue == "0")
                            b.RescheduleAppointment = false;
                        b.StaffId = Convert.ToInt32(ddlStaff.SelectedValue);
                        b.PatientId = Convert.ToInt32(ddlcn.SelectedValue);
                        //b.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        //b.ModifiedBy = sname;

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "BookAppointmentId, Description, StaffId, PatientId, AppointmentDate, AppointmentTime, RescheduleAppointment, RescheduleAppointmentDate";
                        newvalue = b.BookAppointmentId.ToString() + ", " + b.Description + ", " + b.StaffId.ToString() + ", " + b.PatientId.ToString() + ", " + b.AppointmentDate + ", " + b.AppointmentTime + ", " + b.RescheduleAppointment + ", " + b.RescheduleAppointmentDate;
                        oldvalue = bookAptId + ", " + descr + ", " + staffID + ", " + patientID + ", " + aptDate + ", " + aptTime + ", " + reschApt + ", " + reschAptDate;
                        try
                        {
                            u.insertAtrail("BookAppointment", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        }
                        catch(Exception ex)
                        {

                        }
                        //audit trail ends here

                        try
                        {
                            db.SubmitChanges();

                            MessageLabel.Text = ddlcn.SelectedItem.Text + " appointment record updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BookAppointView.aspx';</script>");
                        }
                        catch(Exception s)
                        {
                            MessageLabel.Text = "Unable to update appointment record, please try again.";
                            MessageLabel.Focus();
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                //
            }
        }
    }
    protected void ReadOnly()
    {
        ddlcn.Enabled = false;
        ddlcn.CssClass = "form-control";
        ddlcn.BackColor = Color.White;

        ddlRApp.Enabled = false;
        ddlRApp.CssClass = "form-control";
        ddlRApp.BackColor = Color.White;

        txtAppD.Enabled = false;
        txtAppD.CssClass = "form-control";
        txtAppD.BackColor = Color.White;

        txtAppT.Enabled = false;
        txtAppT.CssClass = "form-control";
        txtAppT.BackColor = Color.White;

        txtReAppD.Enabled = false;
        txtReAppD.CssClass = "form-control";
        txtReAppD.BackColor = Color.White;

        txtcatDecr.Enabled = false;
        txtcatDecr.CssClass = "form-control";
        txtcatDecr.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        ddlcn.Enabled = true;
        ddlRApp.Enabled = true;
        txtAppD.Enabled = true;
        txtAppT.Enabled = true;
        txtReAppD.Enabled = true;
        txtcatDecr.Enabled = true;

    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            string sid = Request.Form[hfStaffId.UniqueID];

            var c = from s in db.Patients
                    where s.PatientId == Convert.ToInt32(sid)
                    select new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlcn.DataSource = c;
                ddlcn.DataTextField = "Name";
                ddlcn.DataValueField = "PatientId";
                ddlcn.DataBind();

                Label1.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == Convert.ToInt32(sid)
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "Female";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "Male";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                Label1.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        Response.Redirect("");
    }

    protected void ddlRApp_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlRApp.SelectedValue == "1")
            {
                ReAppD.Visible = true;
            }
            else if (ddlRApp.SelectedValue == "0")
            {
                ReAppD.Visible = false;
            }
        }
        catch(Exception)
        {
            //
        }
    }
}