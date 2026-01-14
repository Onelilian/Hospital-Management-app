using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_Treatment : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string id, EmployeeNumber, sname, RoleDesc, RoleId;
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
                    //txtDOB.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Error encountered while loading page, you will be redirected to view treatment page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TreatmentView.aspx';</script>");
        }
    }

    protected void getData()
    {
        try
        {
            txtUHIDNo.BackColor = System.Drawing.Color.White;

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var p = from i in db.Patients                        
                        where i.PatientId.ToString() == id
                        select new
                        {
                            Name = i.Title + " " + i.FirstName + " " + i.LastName,
                            i.PatientId
                        };
                if (p.Count() > 0)
                {
                    ddlPatientName.DataSource = p;
                    ddlPatientName.DataTextField = "Name";
                    ddlPatientName.DataValueField = "PatientId";
                    ddlPatientName.DataBind();
                    getDataComp();
                }

                var pat = from a in db.PatientTypes
                          join k in db.Patients on a.PatientTypeID equals k.PatientTypeId
                          where a.PatientTypeID == k.PatientTypeId 
                          && k.PatientId == Convert.ToInt32(id)
                          select new
                          {
                              Name = a.TypeDescription,
                              a.PatientTypeID
                          };
                if (pat.Count() > 0)
                {
                    ddlPatientType.DataSource = pat;
                    ddlPatientType.DataTextField = "Name";
                    ddlPatientType.DataValueField = "PatientTypeID";
                    ddlPatientType.DataBind();
                }

                var pt = (from i in db.Patients
                         where i.PatientId == Convert.ToInt32(id)
                         select i).SingleOrDefault();

                if (pt != null)
                {
                    txtUHIDNo.Text = pt.UHIDNo;
                }
            }

            //Bind patient details to upper textboxes
            var t = (from i in db.Patients                     
                     where i.PatientId.ToString() == id
                     select new
                     {
                         Name = i.FirstName.ToUpper() + " " + i.LastName.ToUpper(),
                         i.PatientId,
                         i.DOB,
                         i.Gender
                     }).SingleOrDefault();
            if (t != null)
            {
                txtAge.Text = t.DOB;
                //txtname.Text = t.Name;
                if(t.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                else if(t.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }
            }

            var s = from j in db.Staffs
                    where j.StaffCatID == 1
                    select new
                    {
                        Name = j.FirstName + " " + j.LastName + "_" + j.StaffCategory.StaffCatDescr,
                        j.StaffID
                    };
            if (s.Count() > 0)
            {
                ddlTreatedBy.DataSource = s;
                ddlTreatedBy.DataTextField = "Name";
                ddlTreatedBy.DataValueField = "StaffID";
                ddlTreatedBy.DataBind();
            }

            if (this.Page.Request["tid"] != null)
            {
                id = this.Page.Request["tid"];

                var o = (from i in db.Treatments
                         where i.TreatmentId.ToString() == id
                         select i).SingleOrDefault();

                if (o != null)
                {
                    ddlPatientName.SelectedValue = Convert.ToString(o.PatientId);
                    ddlTreatedBy.SelectedValue = Convert.ToString(o.TreatedBy);
                    txtRemark.Text = o.Remark;
                    txtTreatmentDesc.Text = o.TreatmentDescr;

                    SubmitButton.Text = "Edit";
                    SubmitButton.Enabled = false;
                    SubmitButton.CssClass = "btn btn-info";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }

                var pat = from a in db.PatientTypes
                          join k in db.Patients on a.PatientTypeID equals k.PatientTypeId
                          where a.PatientTypeID == k.PatientTypeId
                          && k.PatientId == Convert.ToInt32(id)
                          select new
                          {
                              Name = a.TypeDescription,
                              a.PatientTypeID
                          };
                if (pat.Count() > 0)
                {
                    ddlPatientType.DataSource = pat;
                    ddlPatientType.DataTextField = "Name";
                    ddlPatientType.DataValueField = "PatientTypeID";
                    ddlPatientType.DataBind();
                }

                var pt = (from i in db.Patients
                          where i.PatientId == Convert.ToInt32(id)
                          select i).SingleOrDefault();

                if (pt != null)
                {
                    txtUHIDNo.Text = pt.UHIDNo;
                }
            }
        }
        catch(Exception ex)
        {
            lblMessage.Text = "Unable to contact database server, please try again.";
            lblMessage.Focus();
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

                    Treatment t = new Treatment();
                    t.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                    t.TreatedBy = Convert.ToInt32(ddlTreatedBy.SelectedValue);
                    t.Remark = txtRemark.Text;
                    t.TreatmentDescr = txtTreatmentDesc.Text;
                    t.CreatedBy = sname;
                    t.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var s = (from a in db.PatientComplains
                             orderby a.ComplainId descending
                             where a.PatientId.ToString() == ddlPatientName.SelectedValue
                             select new
                             {
                                 // PatientId = a.Patient.Title + " " + a.Patient.FirstName + " " + a.Patient.LastName,
                                 // StaffId = a.Staff.FirstName + " " + a.Staff.LastName,
                                 a.TreatmentPlan,
                                 a.ComplainDate,
                                 a.ComplainsDesc,
                                 a.DiagnosisNote,
                                 a.ComplainId
                             }).Take(1).SingleOrDefault();
                    if (s != null)
                    {
                        t.ComplainId = s.ComplainId;
                    }

                    db.Treatments.InsertOnSubmit(t);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                    newvalue = t.TreatmentId.ToString() + ", " + t.PatientVisitRecordId.ToString() + ", " + t.ComplainId.ToString() + ", " + t.TreatmentDescr + ", " + t.PatientId.ToString() + ", " + t.TreatedBy.ToString() + ", " + t.Remark;
                    u.insertAtrail("Treatment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    lblMessage.Text = "Treatment for " + ddlPatientName.SelectedItem.Text + " record is saved.";
                    string Message = lblMessage.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TreatmentView.aspx';</script>");
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Unable to save treatment record for " + ddlPatientName.SelectedItem.Text + ", please try again.";
                lblMessage.Focus();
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

                        var t = (from i in db.Treatments
                                 where i.TreatmentId.ToString() == id
                                 select i).SingleOrDefault();

                        var au = (from i in db.Treatments
                                  where i.TreatmentId.ToString() == id
                                  select i).SingleOrDefault();

                        string TreatmentId = au.TreatmentId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string ComplainId = au.ComplainId.ToString();
                        string TreatmentDescr = au.TreatmentDescr;
                        string PatientId = au.PatientId.ToString();
                        string TreatedBy = au.TreatedBy.ToString();
                        string Remark = au.Remark;

                        t.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                        t.TreatedBy = Convert.ToInt32(ddlTreatedBy.SelectedValue);
                        t.Remark = txtRemark.Text;
                        t.TreatmentDescr = txtTreatmentDesc.Text;
                        t.ModifiedBy = sname;
                        t.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                        newvalue = t.TreatmentId.ToString() + ", " + t.PatientVisitRecordId.ToString() + ", " + t.ComplainId.ToString() + ", " + t.TreatmentDescr + ", " + t.PatientId.ToString() + ", " + t.TreatedBy.ToString() + ", " + t.Remark;
                        oldvalue = TreatmentId + ", " + PatientVisitRecordId + ", " + ComplainId + ", " + TreatmentDescr + ", " + PatientId + ", " + TreatedBy + ", " + Remark;
                        u.insertAtrail("Treatment", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        lblMessage.Text = "Treatment for " + ddlPatientName.SelectedItem.Text + " record is updated.";
                        string Message = lblMessage.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TreatmentView.aspx';</script>");
                    }

                }
            }
            catch(Exception s)
            {
                lblMessage.Text = "Unable to update treatment record for " + ddlPatientName.SelectedItem.Text + ", please try again.";
                lblMessage.Focus();
            }
        }
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("TreatmentAdd.aspx");
        }
        catch(Exception ex)
        {
            //lblMessage.Text = "Unable to reach page at the moment, please try again later.";
            //lblMessage.Focus();
        }
    }
    protected void NoReadOnly()
    {
        ddlPatientName.Enabled = true;
        ddlTreatedBy.Enabled = true;
        txtRemark.ReadOnly = false;
        txtTreatmentDesc.ReadOnly = false;
    }
    protected void ReadOnly()
    {
        ddlPatientName.Enabled = false;
        ddlPatientName.CssClass = "form-control";
        ddlPatientName.BackColor = Color.White;

        ddlTreatedBy.Enabled = false;
        ddlTreatedBy.CssClass = "form-control";
        ddlTreatedBy.BackColor = Color.White;

        txtRemark.ReadOnly = true;
        txtRemark.BackColor = Color.White;

        txtTreatmentDesc.ReadOnly = true;
        txtTreatmentDesc.BackColor = Color.White;
    }

    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("treatmentView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Unable to reach page at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TreatmentAdd.aspx';</script>");
        }
    }
    void getDataComp()
    {
        try
        {
            var s = (from a in db.PatientComplains
                     orderby a.ComplainId descending
                     where a.PatientId.ToString() == ddlPatientName.SelectedValue
                     select new
                     {
                         // PatientId = a.Patient.Title + " " + a.Patient.FirstName + " " + a.Patient.LastName,
                         // StaffId = a.Staff.FirstName + " " + a.Staff.LastName,
                         a.TreatmentPlan,
                         a.ComplainDate,
                         a.ComplainsDesc,
                         a.DiagnosisNote,
                         a.ComplainId
                     }).Take(1);
            if (s != null)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();

                //idcompid.Text = s.ComplainId.ToString();
            }
            else
            {
                lblMessage.Text = " No Record Found";
                string Message = "No complaint record found for this patient.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                SubmitButton.Enabled = false;
            }
        }
        catch(Exception ex)
        {
            lblMessage.Text = "Error fetching patient complaints record, please try again.";
            lblMessage.Focus();
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try {
            var c = from s in db.Patients
                    where s.PatientId == Convert.ToInt32(hfStaffId.Value)
                    select new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientName.DataSource = c;
                ddlPatientName.DataTextField = "Name";
                ddlPatientName.DataValueField = "PatientId";
                ddlPatientName.DataBind();

                getDataComp();

                var q = (from s in db.Patients
                         where s.PatientId == Convert.ToInt32(hfStaffId.Value)
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }

                var pat = from a in db.PatientTypes
                          join k in db.Patients on a.PatientTypeID equals k.PatientTypeId
                          where a.PatientTypeID == k.PatientTypeId
                          && k.PatientId == Convert.ToInt32(hfStaffId.Value)
                          select new
                          {
                              Name = a.TypeDescription,
                              a.PatientTypeID
                          };
                if (pat.Count() > 0)
                {
                    ddlPatientType.DataSource = pat;
                    ddlPatientType.DataTextField = "Name";
                    ddlPatientType.DataValueField = "PatientTypeID";
                    ddlPatientType.DataBind();
                }

                var p = (from i in db.Patients
                         where i.PatientId == Convert.ToInt32(hfStaffId.Value)
                         select i).SingleOrDefault();

                if (p != null)
                {
                    txtUHIDNo.Text = p.UHIDNo;
                }
            }
            else
            {
                lblMessage.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            lblMessage.Focus();
        }
    }
}
