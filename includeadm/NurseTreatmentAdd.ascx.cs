using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_NurseTreatmentAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId, edate;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            edate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                if (!IsPostBack)
                {
                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    txtname.BackColor = System.Drawing.Color.White;
                }

            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error";
            MessageLabel.Focus();
        }
    }

    protected void getData()
    {
        txtUHIDNo.BackColor = System.Drawing.Color.White;

        if (this.Page.Request["id"] != null)
        {
            id = Page.Request["id"];

            var n = from a in db.Patients
                    where a.PatientId.ToString() == id
                    select new
                    {
                        Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                        a.PatientId
                    };
            if (n.Count() > 0)
            {
                ddlPatientId.DataSource = n;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();
            }

            var pat = from m in db.PatientTypes
                     join a in db.Patients on m.PatientTypeID equals a.PatientTypeId
                    where a.PatientId == Convert.ToInt32(id)
                    select new
                    {
                        m.PatientTypeID,
                        m.TypeDescription
                    };
            if (pat.Count() > 0)
            {
                ddlPatType.DataSource = pat;
                ddlPatType.DataTextField = "TypeDescription";
                ddlPatType.DataValueField = "PatientTypeID";
                ddlPatType.DataBind();
            }

            var uh = (from a in db.Patients
                      where a.PatientId == Convert.ToInt32(id)
                      select a).SingleOrDefault();

            if(uh != null)
            {
                txtUHIDNo.Text = uh.UHIDNo;
            }

            var pCat = (from k in db.PatientCategories
                        join m in db.Patients on k.PatientCatId equals m.PatientCategoryId
                        where k.PatientCatId == m.PatientCategoryId
                        && m.PatientId == Convert.ToInt32(id)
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
            //Bind patient DOB, NAME and GENDER data to upper three boxes
            var pt = (from a in db.Patients
                      where a.PatientId.ToString() == id
                      select new
                      {
                          Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                          a.PatientId,
                          a.DOB,
                          a.Gender
                      }).SingleOrDefault();
            if (pt != null)
            {
                txtAge.Text = pt.DOB;
                txtname.Text = pt.Name;
                if(pt.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                else if(pt.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }
            }
            else
            {
                MessageLabel.Text = "Patient information not found!";
                MessageLabel.Focus();
            }
        }


        if (this.Page.Request["NurseId"] != null)
        {
            NurseId = this.Page.Request["NurseId"];
            var n = from a in db.Patients
                    join w in db.NurseTreatments on a.PatientId equals w.PatientId
                    where w.NurseTreatId.ToString() == NurseId
                    select new
                    {
                        Name = a.FirstName + " " + a.LastName,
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

        var i = from a in db.Staffs
                where a.StaffCatID == 2
                && a.StaffNumber == EmployeeNumber
                select new
                {
                    Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                    a.StaffID
                };
        if (i.Count() > 0)
        {
            ddlNurse.DataSource = i;
            ddlNurse.DataTextField = "Name";
            ddlNurse.DataValueField = "StaffID";
            ddlNurse.DataBind();
        }
        

        if (this.Page.Request["NurseId"] != null)
        {
            NurseId = this.Page.Request["NurseId"];
            int NId = Convert.ToInt32(NurseId);

            var o = (from a in db.NurseTreatments
                     where a.NurseTreatId == NId
                     select a).SingleOrDefault();
            if (o != null)
            {
                ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                txtNurseRemark.Text = o.NurseRemark;
                txtTreatmentGiven.Text = o.TreatmentGiven;
                txtTreamentTime.Text = o.TreatmentTime;
                ddlNurse.SelectedValue = Convert.ToString(o.NurseId);

                SubmitButton.Text = "Edit";
                ReadOnly();
                SubmitButton.CausesValidation = false;
                SubmitButton.Enabled = false;
                SubmitButton.CssClass = "btn btn-info";
            }
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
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

                        var pv = (from u in db.PatientVisitRecords
                                  where u.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                      && u.VisitDate == edate
                                  select u).SingleOrDefault();
                        if (pv != null)
                        {
                            var au = (from a in db.NurseTreatments
                                      where a.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                      && a.PatientVisitRecordId == pv.PatientVisitRecordId
                                      select a).SingleOrDefault();
                            if (au == null)
                            {
                                NurseTreatment nt = new NurseTreatment();
                                nt.NurseRemark = txtNurseRemark.Text;
                                nt.NurseId = Convert.ToInt32(ddlNurse.SelectedValue);
                                nt.TreatmentGiven = txtTreatmentGiven.Text;
                                nt.TreatmentTime = txtTreamentTime.Text;
                                nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                                nt.TreatmentDate = DateTime.Now.ToString("yyyy-MM-dd");
                                nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                                nt.PatientVisitRecordId = Convert.ToInt32(ddlsc.SelectedValue);

                                if (!string.IsNullOrEmpty(txtTreamentTime.Text) && !string.IsNullOrEmpty(txtNurseRemark.Text))
                                {
                                    db.NurseTreatments.InsertOnSubmit(nt);
                                    db.SubmitChanges();

                                    if (nt.NurseTreatId > 0)
                                    {
                                        //go and update audit trail 
                                        UserAuditClass u = new UserAuditClass();
                                        string fieldname, oldvalue, newvalue;
                                        fieldname = oldvalue = newvalue = "";
                                        //name & concatinate all the fields here
                                        fieldname = "NurseTreatId, NurseRemark, PatientId, NurseId, PatientVisitRecordId, TreatmentDate, TreatmentTime, TreatmentGiven";
                                        newvalue = nt.NurseTreatId.ToString() + ", " + nt.NurseRemark + ", " + nt.PatientId.ToString() + ", " + nt.NurseId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.TreatmentDate + ", " + nt.TreatmentTime + ", " + nt.TreatmentGiven;
                                        u.insertAtrail("NurseTreatment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                        //audit trail ends here

                                        MessageLabel.Text = "Record of " + txtTreatmentGiven.Text + " is saved.";
                                        string Message = MessageLabel.Text;

                                        string url = "AddPatientServiceCharge.aspx?Pid=" + nt.PatientId + "&PVId=" + nt.PatientVisitRecordId;
                                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='" + url + "';</script>");
                                    }
                                }
                            }
                        }
                    }
                }
                catch(Exception )
                {
                    MessageLabel.Text = "Unable to save " + txtTreatmentGiven.Text + " treatment record, please try again.";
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
                    if (this.Page.Request["NurseId"] != null)
                    {
                        HttpCookie CookieValue = Request.Cookies["UserInfo"];
                        if (CookieValue != null)
                        {
                            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                            sname = CookieValue.Values["sname"];
                            RoleDesc = CookieValue.Values["Rolename"];
                            RoleId = CookieValue.Values["RoleId"];

                            NurseId = (string)this.Page.Request["NurseId"];
                            var nt = (from a in db.NurseTreatments
                                      where a.NurseTreatId.ToString() == NurseId
                                      select a).SingleOrDefault();
                            if (nt != null)
                            {
                                var au = (from a in db.NurseTreatments
                                          where a.NurseTreatId.ToString() == NurseId
                                          select a).SingleOrDefault();

                                string NurseTreatId = au.NurseTreatId.ToString();
                                string NurseRemark = au.NurseRemark;
                                string PatientId = au.PatientId.ToString();
                                string NurId = au.NurseId.ToString();
                                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                                string TreatmentDate = au.TreatmentDate;
                                string TreatmentTime = au.TreatmentTime;
                                string TreatmentGiven = au.TreatmentGiven;

                                nt.NurseRemark = txtNurseRemark.Text;
                                nt.TreatmentGiven = txtTreatmentGiven.Text;
                                nt.NurseId = Convert.ToInt32(ddlNurse.SelectedValue);
                                nt.TreatmentTime = txtTreamentTime.Text;
                                nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                                nt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "NurseTreatId, NurseRemark, PatientId, NurseId, PatientVisitRecordId, TreatmentDate, TreatmentTime, TreatmentGiven";
                                newvalue = nt.NurseTreatId.ToString() + ", " + nt.NurseRemark + ", " + nt.PatientId.ToString() + ", " + nt.NurseId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.TreatmentDate + ", " + nt.TreatmentTime + ", " + nt.TreatmentGiven;
                                oldvalue = NurseTreatId + ", " + NurseRemark + ", " + PatientId + ", " + NurseId + ", " + PatientVisitRecordId + ", " + TreatmentDate + ", " + TreatmentTime + ", " + TreatmentGiven;
                                u.insertAtrail("NurseTreatment", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here

                                MessageLabel.Text = "Record of " + txtTreatmentGiven.Text + " has been updated.";
                                string Message = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='NurseTreatmentView.aspx';</script>");
                            }
                        }

                    }
                }
                catch(Exception ex)
                {
                    MessageLabel.Text = "Unable to update treatment record to " + txtTreatmentGiven.Text + ", please try again.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
            //MessageLabel.Focus();
        }
    }
    
    protected void ReadOnly()
    {
        txtNurseRemark.ReadOnly = true;
        txtNurseRemark.CssClass = "form-control";
        txtNurseRemark.BackColor = Color.White;

        txtTreatmentGiven.ReadOnly = true;
        txtTreatmentGiven.CssClass = "form-control";
        txtTreatmentGiven.BackColor = Color.White;

        txtTreamentTime.ReadOnly = true;
        txtTreamentTime.CssClass = "form-control";
        txtTreamentTime.BackColor = Color.White;

        ddlPatientId.Enabled = false;
        ddlPatientId.CssClass = "form-control";
        ddlPatientId.BackColor = Color.White;

        ddlNurse.Enabled = false;
        ddlNurse.CssClass = "form-control";
        ddlNurse.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtNurseRemark.ReadOnly = false;
        txtTreatmentGiven.ReadOnly = false;
        txtTreamentTime.ReadOnly = false;
        ddlPatientId.Enabled = true;
        ddlNurse.Enabled = true;
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int PatientId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            edate = DateTime.Now.ToString("yyyy-MM-dd");
            if (!string.IsNullOrEmpty(txtSearchDate.Text))
                edate = txtSearchDate.Text;

            var c = from s in db.Patients
                    where s.PatientId == PatientId
                    select new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientId.DataSource = c;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();

                Label1.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == PatientId
                         select s).SingleOrDefault();

                if (q != null)
                {
                    txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;

                    var pat = from m in db.PatientTypes
                              join a in db.Patients on m.PatientTypeID equals a.PatientTypeId
                              where a.PatientId == PatientId
                              select new
                              {
                                  m.PatientTypeID,
                                  m.TypeDescription
                              };
                    if (pat.Count() > 0)
                    {
                        ddlPatType.DataSource = pat;
                        ddlPatType.DataTextField = "TypeDescription";
                        ddlPatType.DataValueField = "PatientTypeID";
                        ddlPatType.DataBind();
                    }

                    var uh = (from a in db.Patients
                              where a.PatientId == PatientId
                              select a).SingleOrDefault();

                    if (uh != null)
                    {
                        txtUHIDNo.Text = uh.UHIDNo;
                    }

                    var pCat = (from k in db.PatientCategories
                                join m in db.Patients on k.PatientCatId equals m.PatientCategoryId
                                where k.PatientCatId == m.PatientCategoryId
                                && m.PatientId == PatientId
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
                }


                var pvs = from s in db.PatientVisitRecords
                          where s.VisitDate == edate
                          && s.PatientId == PatientId
                          select new
                          {
                              s.Description,
                              s.PatientVisitRecordId
                          };
                if (pvs.Count() > 0)
                {
                    ddlsc.DataSource = pvs;
                    ddlsc.DataTextField = "Description";
                    ddlsc.DataValueField = "PatientVisitRecordId";
                    ddlsc.DataBind();
                    //ddlsc.Items.Insert(0, "Select Patient's Visitation");
                }

                var vst = (from u in db.PatientVisitRecords
                           where u.PatientId == PatientId && u.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                           select u).SingleOrDefault();
                if(vst != null)
                {
                    txtTreamentTime.Text = vst.VisitTme;
                }

                MessageLabel.Text = "";


                int PatId = Convert.ToInt32(PatientId);
                int PatVid = Convert.ToInt32(ddlsc.SelectedValue);
                getPatientHistoryModal(PatId, PatVid);

                AddNurseTreatment.Visible = true;
            }
            else
            {
                Label1.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }           
        }
        catch (Exception ex)
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty, hmoname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
        if (p != null)
        {

            if (!string.IsNullOrEmpty(p.MidleName))
            {
                sname = p.FirstName + " " + p.MidleName + " " + p.LastName;
            }
            else if (!string.IsNullOrEmpty(p.Title))
            {
                sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName;
            }
            else
            {
                sname = p.FirstName + " " + p.LastName;
            }

            var hmo = (from k in db.HMOs
                       join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                       where h.PatientId == id && k.HMOID == k.HMOID
                       select k).SingleOrDefault();
            if (hmo != null)
            {
                hmoname = "-" + hmo.HMOName;
            }
        }
        return sname.ToUpper() + "-" + p.ReferenceCardNumber + hmoname;
    }

    protected string getStaffName(int? id)
    {
        string sname = string.Empty;
        int? CatId = 0; string CatDes = null;

        var p = (from i in db.Staffs
                 where i.StaffID == id
                 select i).SingleOrDefault();
        if (p.StaffCatID != null)
        {
            var stc = (from k in db.StaffCategories
                       where k.StaffCategoryID == p.StaffCatID
                       select k).SingleOrDefault();
            CatId = p.StaffCatID;
            CatDes = stc.StaffCatDescr;
        }

        if (!string.IsNullOrEmpty(CatDes))
        {
            sname = CatDes + " " + p.FirstName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

    protected void btnHistory_Click(object sender, EventArgs e)
    {
        try
        {
            var tm = (from i in db.Treatments
                      where i.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                      && i.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                      select i).SingleOrDefault();
            if (tm != null)
            {
                // Call and display history Modal
                hfStaffId.Value = tm.PatientId.ToString();
                int PatId = Convert.ToInt32(tm.PatientId);
                int Pid = Convert.ToInt32(PatId);
                getPatientHistoryModal(Pid, tm.PatientVisitRecordId);
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#popupx').modal('show');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);



            }
        }
        catch (Exception ex)
        {

        }
    }



    void getPatientHistoryModal(int id, int? pvId)
    {        

        edate = DateTime.Now.ToString("yyyy-MM-dd");
        if (!string.IsNullOrEmpty(txtSearchDate.Text))
            edate = txtSearchDate.Text;

        try
        {
            var s = (from a in db.PatientComplains
                     join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId        
                     //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b                    
                     orderby a.ComplainId descending
                     // from ba in b.DefaultIfEmpty()
                     where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                   && a.PatientVisitRecordId == pvId
                     //&& (ba.Main_PatientVisitRecordId == pvId)
                     select new
                     {
                         PatientName = getPatientName(a.Patient.PatientId),
                         StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                         PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                         a.ComplainDate,
                         Complaints = a.ComplainsDesc,
                         a.ComplainsDescSecond,
                         a.DiagnosisNote,
                         vs.VisitDate,
                         a.CreatedDate,
                         a.ComplainId,

                     }).Distinct().ToList();
            if (s.Count() > 0)
            {
                dlComplaintPatientHistory.DataSource = s;
                dlComplaintPatientHistory.DataBind();
                ComplaintHisDiv.Visible = true;
                HideMedicalDetails.Visible = true;
            }
            else
            {
                dlComplaintPatientHistory.DataSource = null;
                dlComplaintPatientHistory.DataBind();
                ComplaintHisDiv.Visible = false;
            }
        }
        catch (Exception p)
        {

        }

        try
        {
            var tm = (from a in db.Treatments
                      join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                      //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                      orderby a.TreatmentId descending
                      //from ba in b.DefaultIfEmpty()
                      where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                   && a.PatientVisitRecordId == pvId
                      //&& (ba.Main_PatientVisitRecordId == pvId)
                      select new
                      {
                          PatientName = getPatientName(a.Patient.PatientId),
                          StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                          PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                          TreatmentDesc = a.TreatmentDescr,
                          a.TreatmentDescrSecond,
                          Doctor = getStaffName(a.TreatedBy),
                          vs.VisitDate,
                          a.CreatedDate,
                          a.TreatmentId,

                      }).Distinct().ToList();
            if (tm.Count() > 0)
            {
                dlTreatmentPatientHistory.DataSource = tm;
                dlTreatmentPatientHistory.DataBind();
                TreatmentHisDiv.Visible = true;
            }
            else
            {
                dlTreatmentPatientHistory.DataSource = null;
                dlTreatmentPatientHistory.DataBind();
                TreatmentHisDiv.Visible = false;
            }

        }
        catch (Exception p)
        {

        }

        try
        {
            var lab = (from a in db.LabTestRequests
                       join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                       join c in db.LaboratoryNames on a.LaboratoryNameId equals c.LaboratoryNameId
                       join pay in db.PatientBillStatementDetails on a.LaboratoryNameId equals pay.ID into pa
                       //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                       orderby a.LabTestRequestId descending
                       // from ba in b.DefaultIfEmpty()
                       from pp in pa.DefaultIfEmpty()
                       where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                   && a.PatientVisitRecordId == pvId
                   && a.LaboratoryNameId == pp.ID && pp.BillingTypeId == 100
                       //&& (ba.Main_PatientVisitRecordId == pvId)
                       select new
                       {
                           PatientName = getPatientName(a.Patient.PatientId),
                           StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                           PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                           TreatmentDesc = a.SpecimenDescr,
                           Labtestname = a.LaboratoryNameId,
                           LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                           a.RequestedDoctorId,
                           Testresult = a.UploadUrl2,
                           Doctor = getStaffName(a.RequestedDoctorId),
                           vs.VisitDate,
                           a.CreatedDate,
                           a.LabTestRequestId,
                           pp.PaymentStatus
                       }).Distinct().ToList();
            if (lab.Count() > 0)
            {
                dlLabPatientHistory.DataSource = lab;
                dlLabPatientHistory.DataBind();
                LabHisDiv.Visible = true;
            }
            else
            {
                dlLabPatientHistory.DataSource = null;
                dlLabPatientHistory.DataBind();
                LabHisDiv.Visible = false;
            }
        }
        catch (Exception p)
        {

        }

        try
        {
            var pc = (from a in db.Prescriptions
                      join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                      join pay in db.PatientBillStatementDetails on a.PrescriptionId equals pay.ID //into pa
                      where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                  && a.PatientVisitRecordId == pvId
                  && (a.PrescriptionId == pay.ID && pay.BillingTypeId == 102)
                      orderby a.PrescriptionId descending
                      select new
                      {
                          PatientName = getPatientName(a.Patient.PatientId),
                          StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                          PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                          a.PrescriptionId,
                          a.PrescribedBy,
                          a.NoOfPrescription,
                          a.PrescriptionDate,
                          Prescription = a.Drugs,
                          DrusDescription = a.Drug.DrugDescription,
                          Doctor = getStaffName(a.PrescribedBy),
                          vs.VisitDate,
                          a.CreatedDate,
                          pay.PaymentStatus
                      }).Distinct().ToList();
            if (pc.Count() > 0)
            {
                dlPrescriptionPatientHistory.DataSource = pc;
                dlPrescriptionPatientHistory.DataBind();
                PrescriptionHisDiv.Visible = true;

                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#popupx').modal('show');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);
            }
            else
            {
                var pac = (from a in db.Prescriptions
                      join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                      //join pv in db.PatientVisitRecordFollowups on vs.PatientId equals pv.PatientId into b
                      orderby a.PrescriptionId descending
                      //from ba in b.DefaultIfEmpty()
                      where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                    && a.PatientVisitRecordId == pvId
                 
                      //&& (ba.Main_PatientVisitRecordId == pvId)
                      select new
                      {
                          PatientName = getPatientName(a.Patient.PatientId),
                          StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                          PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                          a.PrescriptionId,
                          a.PrescribedBy,
                          a.NoOfPrescription,
                          a.PrescriptionDate,
                          Prescription = a.Drugs,
                          DrusDescription = a.Drug.DrugDescription,
                          Doctor = getStaffName(a.PrescribedBy),
                          vs.VisitDate,
                          a.CreatedDate,
                          PaymentStatus = "Payment not found!"
                      }).Distinct().ToList();
                if (pac.Count() > 0)
                {
                    dlPrescriptionPatientHistory.DataSource = pac;
                    dlPrescriptionPatientHistory.DataBind();
                    PrescriptionHisDiv.Visible = true;
                }
                else
                {
                    dlPrescriptionPatientHistory.DataSource = null;
                    dlPrescriptionPatientHistory.DataBind();
                    PrescriptionHisDiv.Visible = false;
                }
            }
        }
        catch (Exception p)
        {

        }


    }
}