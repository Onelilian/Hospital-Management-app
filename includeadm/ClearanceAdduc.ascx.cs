using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ClearanceAdd : System.Web.UI.UserControl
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

                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    // txtname.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact server, please try again later.";
        }
    }
    protected void getData()
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int idx = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var p = from a in db.Patients
                    where a.PatientId == idx
                    //where w.PatientClearanceId == id
                    select new
                    {
                        Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                        a.PatientId

                    };
            if (p.Count() > 0)
            {
                ddlPatientId.DataSource = p;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();
            }


            var k = from a in db.Staffs
                    where a.StaffCatID == 2 || a.StaffCatID == 1
                    select new
                    {
                        Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                        a.StaffID
                    };
            if (k.Count() > 0)
            {
                ddlStaff.DataSource = k;
                ddlStaff.DataTextField = "Name";
                ddlStaff.DataValueField = "StaffID";
                ddlStaff.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.PatientClearances
                         where a.PatientClearanceId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtClear1.Text = o.ClearanceReason1;
                    txtClear2.Text = o.ClearanceReason2;
                    txtdate.Text = o.DateCleared;
                    ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                    ddlStaff.SelectedValue = Convert.ToString(o.ClearedBy);
                    ddlstat.SelectedValue = o.Status;

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }

                //Bind to the top textboxes
                var m = (from w in db.PatientClearances
                         join pa in db.Patients on w.PatientId equals pa.PatientId
                         where w.PatientClearanceId.ToString() == id
                         select new
                         {
                             w.PatientId,
                             Name = pa.FirstName.ToUpper() + " " + pa.LastName.ToUpper(),
                             pa.DOB,
                             pa.Gender
                         }).SingleOrDefault();
                if (m != null)
                {
                    txtAge.Text = m.DOB;
                   // txtname.Text = m.Name;
                    if(m.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if(m.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    
                }

                //Bind patient name to the Patient DropDownList.
                var pt = from a in db.PatientClearances
                         join t in db.Patients on a.PatientId equals t.PatientId
                         where a.PatientClearanceId.ToString() == id
                         select new
                         {
                             a.PatientId,
                             Name = t.FirstName.ToUpper() + " " + t.LastName.ToUpper()
                         };
                if (pt.Count() > 0)
                {
                    ddlPatientId.DataSource = pt;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }
            }
        }
        catch(Exception ex)
        {

        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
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
                    }
                }
            }
            catch (Exception)
            {
                //do nothing
            }

                    PatientClearance s = new PatientClearance();
                    s.ClearanceReason1 = txtClear1.Text;
                    s.ClearedBy = Convert.ToInt32(ddlStaff.SelectedValue);
                    s.DateCleared = txtdate.Text;
                    s.ClearanceReason2 = txtClear2.Text;
                    s.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                    s.Status = ddlstat.SelectedValue;

                    db.PatientClearances.InsertOnSubmit(s);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "PatientClearanceId, Status, ClearanceReason1, ClearanceReason2, ClearedBy";
                    newvalue = s.PatientClearanceId.ToString() + ", " + s.Status + ", " + s.ClearanceReason1 + ", " + s.ClearanceReason2 + ", " + s.ClearedBy.ToString();
                    u.insertAtrail("PatientClearance", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    MessageLabel.Text = ddlPatientId.SelectedItem.Text + " cleared record is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ClearanceView.aspx';</script>");
                }
                else if (SubmitButton.Text == "Edit")
                {
                    SubmitButton.Text = "Save";
                    NoReadOnly();
                    SubmitButton.CausesValidation = true;
                }
                else if (SubmitButton.Text == "Save")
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
                            var s = (from a in db.PatientClearances
                                     where a.PatientClearanceId.ToString() == id
                                     select a).SingleOrDefault();
                            var au = (from a in db.PatientClearances
                                      where a.PatientClearanceId.ToString() == id
                                      select a).SingleOrDefault();

                            string PatClearanceID = au.PatientClearanceId.ToString();
                            string PatientId = au.PatientId.ToString();
                            string Status = au.Status;
                            string ClearanceReason1 = au.ClearanceReason1;
                            string ClearanceReason2 = au.ClearanceReason2;
                            string DateCleared = au.DateCleared;
                            string ClearedBy = au.ClearedBy.ToString();

                            s.ClearanceReason1 = txtClear1.Text;
                            s.ClearedBy = Convert.ToInt32(ddlStaff.SelectedValue);
                            s.DateCleared = txtdate.Text;
                            s.ClearanceReason2 = txtClear2.Text;
                            s.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                            s.Status = ddlstat.SelectedValue;

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientClearanceID, PatientId, Status, ClearanceReason1, ClearanceReason2, DateCleared, ClearedBy";
                            newvalue = s.PatientClearanceId.ToString() + ", " + s.PatientId.ToString() + ", " + s.Status + ", " + s.ClearanceReason1 + ", " + s.ClearanceReason2 + ", " + s.DateCleared + ", " + s.ClearedBy.ToString();
                            oldvalue = au.PatientClearanceId.ToString() + ", " + au.PatientId.ToString() + ", " + au.Status + ", " + au.ClearanceReason1 + ", " + au.ClearanceReason2 + ", " + au.DateCleared + ", " + au.ClearedBy.ToString();
                            u.insertAtrail("PatientClearance", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            db.SubmitChanges();

                            MessageLabel.Text = ddlPatientId.SelectedItem.Text + " cleared record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ClearanceView.aspx';</script>");
                        }

                    }
                }
    }
    protected void ReadOnly()
    {
        txtClear1.ReadOnly = true;
        txtClear1.BackColor = Color.White;

        txtClear2.ReadOnly = true;
        txtClear2.BackColor = Color.White;

        txtdate.Enabled = false;
        txtdate.BackColor = Color.White;
        txtdate.CssClass = "form-control";

        ddlStaff.Enabled = false;
        ddlStaff.BackColor = Color.White;
        ddlStaff.CssClass = "form-control";

        ddlstat.Enabled = false;
        ddlstat.BackColor = Color.White;
        ddlstat.CssClass = "form-control";

        ddlPatientId.Enabled = false;
        ddlPatientId.BackColor = Color.White;
        ddlPatientId.CssClass = "form-control";
    }
    protected void NoReadOnly()
    {
        txtClear1.ReadOnly = false;
        txtClear2.ReadOnly = false;
        txtdate.Enabled = true;
        ddlStaff.Enabled = true;
        ddlPatientId.Enabled = true;
        ddlstat.Enabled = true;
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var c = from s in db.Patients
                    where s.PatientId == StaffID
                    select new
                    {
                        Name = s.FirstName.ToUpper() + " " + s.LastName.ToUpper(),
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientId.DataSource = c;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();
                MessageLabel.Text = "";
                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                    //txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch(Exception c)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
        }    
    }
}