using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientParent : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, Patid;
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
                    txtRegRef.ReadOnly = true;
                    txtRegRef.BackColor = Color.White;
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
            string Message = "Error encountered while loading page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void getData()
    {
        try
        {
            if (this.Page.Request["Patid"] != null)
            {
                Patid = Page.Request["Patid"];

                var n = from a in db.Patients
                        where a.PatientId.ToString() == Patid
                        select new
                        {
                            Name = getPatientName(a.PatientId),
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlcn.DataSource = n;
                    ddlcn.DataTextField = "Name";
                    ddlcn.DataValueField = "PatientId";
                    ddlcn.DataBind();
                }

                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(Patid)
                          select new
                          {
                              Name = getPatientName(a.PatientId),
                              a.PatientId,
                              a.DOB,
                              a.Gender,
                              a.ReferenceCardNumber
                          }).SingleOrDefault();
                if (pt != null)
                {
                    txtAge.Text = pt.DOB;
                    //txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    txtRegRef.Text = pt.ReferenceCardNumber;
                }
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var n = from a in db.Patients
                        join w in db.PatientParents on a.PatientId equals w.Patientid
                        where w.ParentId.ToString() == id
                        select new
                        {
                            Name = getPatientName(a.PatientId),
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlcn.DataSource = n;
                    ddlcn.DataTextField = "Name";
                    ddlcn.DataValueField = "PatientId";
                    ddlcn.DataBind();
                }

                //Bind data to upper textboxes
                var pt = (from a in db.PatientParents
                          join t in db.Patients on a.Patientid equals t.PatientId
                          where a.ParentId == Convert.ToInt32(id)
                          select new
                          {
                              Name = getPatientName(t.PatientId),
                              a.ParentId,
                              t.DOB,
                              t.Gender
                          }).SingleOrDefault();
                if (pt != null)
                {
                    txtAge.Text = pt.DOB;
                    //txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                }

            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from a in db.PatientParents
                         where a.ParentId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    ddlcn.SelectedValue = Convert.ToString(o.Patientid);
                    txtRegRef.Text = o.ParentPinNum;
                    txtpn.Text = o.ParentsName;
                    txtPE.Text = o.Email;
                    txtPM.Text = o.Mobile1;
                    txtPM2.Text = o.Mobile2;
                    txtAd.Text = o.Address;

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }
                else
                {
                    MessageLabel.Text = "Selected patient parent record not found!";
                    MessageLabel.Focus();
                }
                
                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(id)
                          select new
                          {
                              Name = getPatientName(a.PatientId),
                              a.PatientId,
                              a.DOB,
                              a.Gender
                          }).SingleOrDefault();
                if (pt != null)
                {
                    txtAge.Text = pt.DOB;
                    //txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                }
            }
        }
        catch(Exception)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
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
        return sname;
    }

    protected string GetNewID()
    {
        //gets Id and for reg.reference number
        Random p = new Random();
        int id = p.Next(1, 80000);
        char alpha1 = (char)p.Next('A', 'Z');
        char alpha2 = (char)p.Next('A', 'Z');
        string str = id.ToString("D5");
        string year = DateTime.Now.ToString("yy");
        string day = DateTime.Now.ToString("dd");
        string month = DateTime.Now.ToString("MM");
        string sid = "BC" + year + str + day + alpha1 + alpha2 + month;//passes all the code to SID that makes a one time pass code for parents
        return sid;
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try {
            if (SubmitButton.Text == "Submit")
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    PatientParent pp = new PatientParent();
                    pp.Address = txtAd.Text;
                    pp.ParentPinNum = txtRegRef.Text;
                    pp.Email = txtPE.Text;
                    pp.Mobile1 = txtPM.Text;
                    if (txtPM2.Text != null)
                        pp.Mobile2 = txtPM2.Text;
                    else
                        pp.Mobile2 = null;
                    pp.ParentsName = txtpn.Text;
                    pp.Patientid = Convert.ToInt32(ddlcn.SelectedValue);

                    if (txtpn.Text == string.Empty || (txtPM.Text == string.Empty && txtPM2.Text == string.Empty) || txtAd.Text == string.Empty)
                    {
                        MessageLabel.Text = "Fill in the necessary details";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                    else
                    {
                        var q = (from w in db.PatientParents
                                 where w.Patientid.ToString() == ddlcn.SelectedValue
                                 select w).SingleOrDefault();

                        if (q != null)
                        {
                            MessageLabel.Text = "Parent record already exist for Patient!";
                            string mssg = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                        }
                        else
                        {
                            try
                            {
                                db.PatientParents.InsertOnSubmit(pp);
                                db.SubmitChanges();

                                Patid = pp.Patientid.ToString();

                                string Message = "Record is successfully saved.";
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                                Response.Redirect("AddPatientHistory.aspx?Patid=" + Patid);
                            }
                            catch(Exception)
                            {
                                MessageLabel.Text = "Unable to save patient parent record, please try again.";
                                MessageLabel.Focus();
                            }

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "ParentId, Email, Mobile2, Mobile1, Address, ParentsName, ParentPinNum, PatientId";
                            newvalue = pp.ParentId.ToString() + ", " + pp.Email + ", " + pp.Mobile2 + ", " + pp.Mobile1 + ", " + pp.Address + ", " + pp.ParentsName + ", " + pp.ParentPinNum + ", " + pp.Patientid.ToString();

                                u.insertAtrail("PatientParent", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                //audit trail ends here
                        }
                    }
                }
                
            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                txtpn.ReadOnly = false;
                txtPE.ReadOnly = false;
                txtPM.ReadOnly = false;
                txtAd.ReadOnly = false;
                txtPM2.ReadOnly = false;
                ddlcn.Enabled = true;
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
                            var pp = (from a in db.PatientParents
                                      where a.ParentId.ToString() == id
                                      select a).SingleOrDefault();
                            var au = (from a in db.PatientParents
                                      where a.ParentId.ToString() == id
                                      select a).SingleOrDefault();

                            string ParentId = au.ParentId.ToString();
                            string Email = au.Email;
                            string Mobile1 = au.Mobile1;
                            string Mobile2 = au.Mobile2;
                            string Address = au.Address;
                            string ParentsName = au.ParentsName;
                            string ParentPinNum = au.ParentPinNum;
                            string Patientid = au.Patientid.ToString();

                            pp.Address = txtAd.Text;
                            pp.Email = txtPE.Text;
                            pp.Mobile1 = txtPM.Text;
                            pp.Mobile2 = txtPM2.Text;
                            pp.ParentsName = txtpn.Text;
                            pp.Patientid = Convert.ToInt32(ddlcn.SelectedValue);

                            db.SubmitChanges();
                            MessageLabel.Text = txtpn.Text + " Record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientParentView.aspx';</script>");
                            
                            
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "ParentId, Email, Mobile2, Mobile1, Address, ParentsName, ParentPinNum, PatientId";
                            newvalue = pp.ParentId.ToString() + ", " + pp.Email + ", " + pp.Mobile2 + ", " + pp.Mobile1 + ", " + pp.Address + ", " + pp.ParentsName + ", " + pp.ParentPinNum + ", " + pp.Patientid.ToString();
                            oldvalue = ParentId + ", " + Email + ", " + Mobile1 + ", " + Mobile2 + ", " + Address + ", " + ParentsName + ", " + ParentPinNum + ", " + Patientid;

                                u.insertAtrail("PatientParent", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here
                        }
                    }
                }
                catch(Exception es)
                {
                    MessageLabel.Text = "Unable to update record, please try again.";
                    MessageLabel.Focus();
                }
            }
        }
        catch(Exception s)
        {
            //MessageLabel.Text = s.Message;
        }
    }
    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientParentView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Unable to contact database server, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void ReadOnly()
    {
        txtpn.ReadOnly = true;
        txtpn.BackColor = Color.White;
        txtpn.CssClass = "form-control";

        txtPE.ReadOnly = true;
        txtPE.BackColor = Color.White;
        txtPE.CssClass = "form-control";

        txtPM.ReadOnly = true;
        txtPM.BackColor = Color.White;
        txtPM.CssClass = "form-control";

        txtAd.ReadOnly = true;
        txtAd.BackColor = Color.White;
        txtAd.CssClass = "form-control";

        txtPM2.ReadOnly = true;
        txtPM2.BackColor = Color.White;
        txtPM2.CssClass = "form-control";

        ddlcn.Enabled = false;
        ddlcn.BackColor = Color.White;
        ddlcn.CssClass = "form-control";
    }

    protected void Submit(object sender, EventArgs e)
    {
        try {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var c = from s in db.Patients
                    where s.PatientId == StaffID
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

                MessageLabel.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }

                txtRegRef.Text = GetNewID();
            }
            else
            {
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch(Exception )
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }      
    }
}