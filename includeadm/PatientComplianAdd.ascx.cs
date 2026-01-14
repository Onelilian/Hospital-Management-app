using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientComplianAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId, patid, staffCat, staffID, edate;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                staffCat = CookieValue.Values["StaffCatDescr"];
                staffID = CookieValue.Values["StaffId"];
                StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);

                if (!IsPostBack)
                {
                    if (StaffCatID > 3)
                    {
                        SubmitButton.Enabled = false;
                    }
                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    // txtname.BackColor = System.Drawing.Color.White;
                }

            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error.";
            MessageLabel.Focus();
        }
    }

    protected void getData()
    {
        try
        {
            //var na = from a in db.Patients
            //         select new
            //         {
            //             Name = a.FirstName + " " + a.LastName,
            //             a.PatientId

            //         };
            //if (na.Count() > 0)
            //{
            //    ddlPatientId.DataSource = na;
            //    ddlPatientId.DataTextField = "Name";
            //    ddlPatientId.DataValueField = "PatientId";
            //    ddlPatientId.DataBind();
            //}

            if (this.Page.Request["patid"] != null)
            {
                patid = this.Page.Request["patid"];
                var n = from a in db.PatientComplains
                        join d in db.Patients on a.PatientId equals d.PatientId
                        where a.PatientId == Convert.ToInt32(patid)
                        select new
                        {
                            Name = d.FirstName.ToUpper() + " " + d.LastName.ToUpper(),
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlPatientId.DataSource = n;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var n = from a in db.PatientComplains
                        join d in db.Patients on a.PatientId equals d.PatientId
                        where a.ComplainId == Convert.ToInt32(id)
                        select new
                        {
                            Name = d.FirstName.ToUpper() + " " + d.LastName.ToUpper(),
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlPatientId.DataSource = n;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

            }

            var r = from a in db.Staffs
                    where a.StaffNumber == EmployeeNumber
                    select new
                    {
                        Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                        a.StaffID

                    };
            if (r.Count() > 0)
            {
                ddlStaffId.DataSource = r;
                ddlStaffId.DataTextField = "Name";
                ddlStaffId.DataValueField = "StaffID";
                ddlStaffId.DataBind();
            }



            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from a in db.PatientComplains
                         where a.ComplainId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                    ddlStaffId.SelectedValue = Convert.ToString(o.StaffId);
                    txtdynogsis.Text = o.DiagnosisNote;
                    txtTreatmentDesc.Text = o.TreatmentPlan;
                    txtComplainDate.Text = o.ComplainDate;
                    txtComplainDescription.Text = o.ComplainsDesc;
                    txtPhysicalExamination.Text = o.PhysicalExamination;
                }

                //Bind to upper textboxes
                var q = (from s in db.Patients
                         where s.PatientId == o.PatientId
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

                SubmitButton.Text = "Edit";
                SubmitButton.Enabled = false;
                SubmitButton.CssClass = "btn btn-info";
                ReadOnly();
                SubmitButton.CausesValidation = false;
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

                    var t = (from i in db.PatientVisitRecords
                             where i.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                             && i.VisitDate == edate
                             select i).SingleOrDefault();
                    if (t != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        // Check if not exist
                        var au = (from a in db.PatientComplains
                                  where a.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                  && a.PatientVisitRecordId == Convert.ToInt32(t.PatientVisitRecordId)
                                  select a).SingleOrDefault();
                        if (au == null)
                        {
                            string fieldname, oldvalue, newvalue;

                            PatientComplain nt = new PatientComplain();
                            nt.ComplainDate = txtComplainDate.Text;
                            nt.ComplainsDesc = txtComplainDescription.Text;
                            nt.PhysicalExamination = txtPhysicalExamination.Text;
                            nt.DiagnosisNote = txtdynogsis.Text;
                            nt.StaffId = Convert.ToInt32(ddlStaffId.SelectedValue);
                            nt.TreatmentPlan = txtTreatmentDesc.Text;
                            nt.PatientVisitRecordId = t.PatientVisitRecordId;
                            nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                            nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                            db.PatientComplains.InsertOnSubmit(nt);
                            db.SubmitChanges();

                            if (nt.ComplainId > 0)
                            {
                                int compid = Convert.ToInt32(nt.ComplainId);
                                Treatment ta = new Treatment();
                                ta.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                                ta.TreatedBy = Convert.ToInt32(ddlStaffId.SelectedValue);
                                ta.PatientVisitRecordId = t.PatientVisitRecordId;
                                ta.ComplainId = compid;
                                ta.Remark = null;
                                ta.TreatmentDescr = txtTreatmentDesc.Text;
                                ta.CreatedBy = sname;
                                ta.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                                db.Treatments.InsertOnSubmit(ta);
                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass ux = new UserAuditClass();
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                                newvalue = ta.TreatmentId.ToString() + ", " + t.PatientVisitRecordId.ToString() + ", " + ta.ComplainId.ToString() + ", " + ta.TreatmentDescr + ", " + t.PatientId.ToString() + ", " + ta.TreatedBy.ToString() + ", " + ta.Remark;
                                ux.insertAtrail("Treatment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                //audit trail ends here

                            }

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "ComplainId, PatientId, StaffId, TreatmentId, PatientVisitRecordId, ComplainDesc, ComplainDate, DiagnosisNote, TreatmentPlan";
                            newvalue = nt.ComplainId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.StaffId.ToString() + ", " + nt.TreatmentId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.ComplainsDesc + ", " + nt.ComplainDate + ", " + nt.DiagnosisNote + ", " + nt.TreatmentPlan;
                            u.insertAtrail("PatientComplain", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            MessageLabel.Text = ddlPatientId.SelectedItem.Text + " " + txtComplainDescription.Text + " record is saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientComplainView.aspx';</script>");
                        }
                        else
                        {
                            string Message = "Patient complaint record already exist for the current date, you will be redirected away from page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientComplainView.aspx';</script>");
                        }

                    }
                    else
                    {
                        string Message = "Patient vitals record does not exist for the current date, you will be redirected to add patient vitals page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordAdd.aspx';</script>");
                    }
                }

            }
            catch (Exception ex)
            {
                string Message = "Unable to add Patient Complaint(s) at this time. Please try again later.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtComplainDate.Enabled = true;
            txtComplainDescription.ReadOnly = false;
            txtdynogsis.ReadOnly = false;
            txtTreatmentDesc.ReadOnly = false;
            ddlStaffId.Enabled = true;
            ddlPatientId.Enabled = true;
            SubmitButton.CausesValidation = true;
            txtPhysicalExamination.ReadOnly = false;
        }

        else if (SubmitButton.Text == "Save")
        {
            if (this.Page.Request["id"] != null)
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

                        string fieldname, oldvalue, newvalue;
                        if (this.Page.Request["id"] != null)
                        {
                            id = (string)this.Page.Request["id"];
                            var nt = (from a in db.PatientComplains
                                      where a.ComplainId.ToString() == id
                                      select a).SingleOrDefault();

                            var au = (from a in db.PatientComplains
                                      where a.ComplainId.ToString() == id
                                      select a).SingleOrDefault();

                            string ComplainId = au.ComplainId.ToString();
                            string PatientId = au.PatientId.ToString();
                            string StaffId = au.StaffId.ToString();
                            string TreatmentId = au.TreatmentId.ToString();
                            string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                            string ComplainDesc = au.ComplainsDesc;
                            string ComplainDate = au.ComplainDate;
                            string DiagnosisNote = au.DiagnosisNote;
                            string TreatmentPlan = au.TreatmentPlan;

                            if (nt.PatientVisitRecordId == 0)
                            {
                                var t = (from i in db.PatientVisitRecords
                                         where i.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                         && i.VisitDate == edate
                                         select i).SingleOrDefault();

                                nt.PatientVisitRecordId = t.PatientVisitRecordId;
                            }
                            //nt.ComplainDate = txtComplainDate.Text;
                            nt.ComplainsDesc = txtComplainDescription.Text;
                            nt.PhysicalExamination = txtPhysicalExamination.Text;
                            nt.StaffId = Convert.ToInt32(ddlStaffId.SelectedValue);
                            nt.DiagnosisNote = txtdynogsis.Text;
                            nt.TreatmentPlan = txtTreatmentDesc.Text;
                            nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                            nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                            db.SubmitChanges();

                            if (nt.ComplainId > 0)
                            {
                                int compid = Convert.ToInt32(nt.ComplainId);
                                var ta = (from i in db.Treatments
                                          where i.ComplainId.ToString() == id
                                          select i).SingleOrDefault();

                                var aux = (from i in db.Treatments
                                           where i.ComplainId.ToString() == id
                                           select i).SingleOrDefault();

                                ta.TreatedBy = Convert.ToInt32(ddlStaffId.SelectedValue);
                                ta.Remark = null;
                                ta.TreatmentDescr = txtTreatmentDesc.Text;
                                ta.ModifiedBy = sname;
                                ta.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass ux = new UserAuditClass();
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                                newvalue = ta.TreatmentId.ToString() + ", " + ta.PatientVisitRecordId.ToString() + ", " + ta.ComplainId.ToString() + ", " + ta.TreatmentDescr + ", " + ta.PatientId.ToString() + ", " + ta.TreatedBy.ToString() + ", " + ta.Remark;
                                ux.insertAtrail("Treatment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                //audit trail ends here

                            }

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();

                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "ComplainId, PatientId, StaffId, TreatmentId, PatientVisitRecordId, ComplainDesc, ComplainDate, DiagnosisNote, TreatmentPlan";
                            newvalue = nt.ComplainId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.StaffId.ToString() + ", " + nt.TreatmentId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.ComplainsDesc + ", " + nt.ComplainDate + ", " + nt.DiagnosisNote + ", " + nt.TreatmentPlan;
                            oldvalue = ComplainId + ", " + PatientId + ", " + StaffId + ", " + TreatmentId + ", " + PatientVisitRecordId + ", " + ComplainDesc + ", " + ComplainDate + ", " + DiagnosisNote + ", " + TreatmentPlan;
                            u.insertAtrail("PatientComplain", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = ddlPatientId.SelectedItem.Text + " " + txtComplainDescription.Text + " record has been updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientComplainView.aspx';</script>");
                        }
                    }

                }
                catch (Exception ex)
                {
                    string Message = "Unable to update Patient Complaint(s) at this time. Please try again later.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
        }
    }
    protected void ReadOnly()
    {
        txtComplainDate.Enabled = false;
        txtComplainDate.BackColor = Color.White;
        txtComplainDate.CssClass = "form-control";

        txtComplainDescription.ReadOnly = true;
        txtComplainDescription.BackColor = Color.White;
        txtComplainDescription.CssClass = "form-control";

        txtPhysicalExamination.ReadOnly = true;
        txtPhysicalExamination.BackColor = Color.White;
        txtPhysicalExamination.CssClass = "form-control";

        txtTreatmentDesc.ReadOnly = true;
        txtTreatmentDesc.BackColor = Color.White;
        txtTreatmentDesc.CssClass = "form-control";

        txtdynogsis.ReadOnly = true;
        txtdynogsis.BackColor = Color.White;
        txtdynogsis.CssClass = "form-control";

        ddlStaffId.Enabled = false;
        ddlStaffId.BackColor = Color.White;
        ddlStaffId.CssClass = "form-control";

        ddlPatientId.Enabled = false;
        ddlPatientId.BackColor = Color.White;
        ddlPatientId.CssClass = "form-control";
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

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
                Label1.Text = "";
            }
            else
            {
                Label1.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}