using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_ConsentFormAdd : System.Web.UI.UserControl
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
                    getDataView();
                    loadingDropData();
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
                    var o = (from a in db.consent_forms
                             where a.Consentid.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtDateGive.Text = Convert.ToString(o.Date);
                        ddlDoctorName.SelectedValue =Convert.ToString(o.Doctorid);
                        ddlConsentType.SelectedValue = Convert.ToString(o.ConsentType);
                        ddlPatientNumber.SelectedValue = Convert.ToString(o.Patientid);
                        ddlRelationType.SelectedValue = Convert.ToString(o.Relationship);
                        txtRelativeName.Text = o.RelativeName;
                        txtRelativeNote.Text = o.ConsentNote;
                        ddlApproval.SelectedValue = Convert.ToString(o.ConsentApproval);
                        

                        SubmitButton.Text = "Edit";
                        txtRelativeNote.Enabled = false;
                        txtRelativeNote.BackColor = Color.White;
                        txtRelativeNote.CssClass = "form-control";

                        txtDateGive.Enabled = false;
                        txtDateGive.BackColor = Color.White;
                        txtDateGive.CssClass = "form-control";

                        txtRelativeName.Enabled = false;
                        txtRelativeName.BackColor = Color.White;
                        txtRelativeName.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Consent Given is not found.";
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
        string extImg1 = "", img1Url = "";

        if (this.FileUpload1.HasFile == true)
        {
            extImg1 = System.IO.Path.GetExtension(this.FileUpload1.PostedFile.FileName);
            img1Url = this.Request.ApplicationPath + "Image/" + txtRelativeName.Text + "img1" + extImg1;
        }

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

                    consent_form lc = new consent_form();
                    lc.ConsentType = Convert.ToString(ddlConsentType.SelectedValue);
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                    lc.Patientid = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                    lc.RelativeName = txtRelativeName.Text;
                    lc.Relationship = Convert.ToString(ddlRelationType.SelectedValue);
                    lc.ConsentApproval = Convert.ToString(ddlApproval.SelectedValue);
                    lc.ConsentNote = Convert.ToString(txtRelativeNote.Text);
                    lc.Date = Convert.ToDateTime(txtDateGive.Text);
                    lc.Doctorid = Convert.ToInt32(ddlDoctorName.SelectedValue);

                    if (this.FileUpload1.HasFile == true)
                    {
                        object strFileName = FileUpload1.PostedFile.FileName;
                        this.FileUpload1.PostedFile.SaveAs(Server.MapPath(img1Url));
                        lc.SignatureImage = img1Url;
                    }

                    var q = (from w in db.consent_forms
                             where w.Consentid == lc.Consentid
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Ward Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.consent_forms.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.Consentid.ToString() + ", " + lc.Patient.FirstName;
                        u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Consent record has been saved, you will be redirected to view Ward category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsentPage.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + ddlPatientNumber.Text + " Patient Name into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtRelativeName.Enabled = true;
            txtRelativeNote.Enabled = true;
            txtDateGive.Enabled = true;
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
                        var lc = (from a in db.consent_forms
                                 where a.Consentid.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.consent_forms
                                  where a.Consentid.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.Consentid.ToString();
                        string LabCatDesc = au.Patientid.ToString();


                        var q = (from w in db.consent_forms
                                 where w.Consentid.ToString() == LabCatDesc
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            
                            MessageLabel.Text = "Ward Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {

                            lc.ConsentType = Convert.ToString(ddlConsentType.SelectedValue);
                            lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                            lc.Patientid = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                            lc.RelativeName = txtRelativeName.Text;
                            lc.Relationship = Convert.ToString(ddlRelationType.SelectedValue);
                            lc.ConsentApproval = Convert.ToString(ddlApproval.SelectedValue);
                            lc.ConsentNote = Convert.ToString(txtRelativeNote.Text);
                            lc.Date = Convert.ToDateTime(txtDateGive.Text);
                            lc.Doctorid = Convert.ToInt32(ddlDoctorName.SelectedValue);

                            if (this.FileUpload1.HasFile == true)
                            {
                                object strFileName = FileUpload1.PostedFile.FileName;
                                this.FileUpload1.PostedFile.SaveAs(Server.MapPath(img1Url));
                                q.SignatureImage = img1Url;
                            }
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.Consentid.ToString() + ", " + lc.Patientid;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("Ward Category", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Ward category record has been updated, you will be redirected to view Ward category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='labCategoryView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Ward record with " + txtRelativeName.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected string getDate(DateTime? dt)
    {
        string dat = string.Empty;

        if (dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("MMM-dd-yyyy");
        }

        return dat;
    }
    void getDataView()
    {
        try
        {
            var b = (from a in db.admission_forms
                     join c in db.Patients on a.PatientID equals c.PatientId
                     join d in db.doctors on a.DoctorID equals d.Doctorid
                     orderby a.AdmissionID descending
                     select new
                     {
                         a.AdmissionID,
                         a.DateAdmitted,
                         a.CommentsAdded,
                         DoctorID = d.FirstName + " " + d.LastName,
                         PatientID = c.FirstName + " " + c.LastName
                     }).AsEnumerable().Select(p => new
                     {
                         p.PatientID,
                         p.DoctorID,
                         p.AdmissionID,
                         DateAdmitted = getDate(p.DateAdmitted),
                         p.CommentsAdded,


                     }).ToList();
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
            }
            else
            {
                //string Message = "No ward record found, you will be redirected to add ward page.";
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWard.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
        {
            switch (e.CommandName)
            {
                //==== This case will fire when link button placed
                //==== inside Listview having command name "Delte" is clicked.

                case ("Del"):
                    //==== Getting id of the selelected record(We have passed on link button's command argument property).
                    int id = Convert.ToInt32(e.CommandArgument);
                    //==== Call delete method and pass id as argument.
                    deleteEmployee(id);

                    break;

                //==== This case will fire when link button placed
                //==== inside ListView having command name "Edt" is clicked.
                case ("Edt"):
                    //==== Getting id of the selelected record(We have passed on link button's command argument property).
                    id = Convert.ToInt32(e.CommandArgument);
                    Response.Redirect("WardCategoryView.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    void loadingDropData()
    {
        var a = (from i in db.doctors
                 select new
                 {
                     i.Doctorid,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        if (a != null)
        {
            ddlDoctorName.DataSource = a;
            ddlDoctorName.DataTextField = "FullName";
            ddlDoctorName.DataValueField = "Doctorid";
            ddlDoctorName.DataBind();
            ddlDoctorName.Items.Insert(0, "Select Doctor");
        }

        var b = (from i in db.Patients
                 select new
                 {
                     i.PatientId,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        if (b != null)
        {
            ddlPatientNumber.DataSource = b;
            ddlPatientNumber.DataTextField = "FullName";
            ddlPatientNumber.DataValueField = "PatientId";
            ddlPatientNumber.DataBind();
            ddlPatientNumber.Items.Insert(0, "Select Patient");
        }
    }
    void deleteEmployee(int id)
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

                var deleteWard = from details in db.wardcategories
                                 where details.WardCategoryid == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.wardcategories.DeleteOnSubmit(detail);
                }

                var au = (from y in db.wardcategories
                          where y.WardCategoryid == id
                          select y).SingleOrDefault();

                string WardId = au.WardCategoryid.ToString();
                string WardName = au.WardCategoryDesc;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "WardId, WardName";
                oldvalue = WardId + ", " + WardName;
                u.insertAtrail("Ward", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
                getDataView();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete ward record from the database, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getDataView();
    }
}