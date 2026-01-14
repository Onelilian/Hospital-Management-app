using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_PatientFolderAdd : System.Web.UI.UserControl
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
                    var o = (from a in db.paitent_folders
                             where a.PatientFolderID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtDateCommented.Text = Convert.ToString(o.DateCommented);
                        ddlDocName.SelectedValue = Convert.ToString(o.DoctorID);
                        ddlLaboratory.SelectedValue = Convert.ToString(o.LaboratoryID);
                        ddlPatientNumber.SelectedValue = Convert.ToString(o.PaitentID);
                        txtDoctorComment.Text = o.Comments;
                        


                        SubmitButton.Text = "Edit";
                        txtDateCommented.Enabled = false;
                        txtDateCommented.BackColor = Color.White;
                        txtDateCommented.CssClass = "form-control";

                        txtDateCommented.Enabled = false;
                        txtDateCommented.BackColor = Color.White;
                        txtDateCommented.CssClass = "form-control";

                        
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "No Folder is not found.";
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

                    paitent_folder lc = new paitent_folder();
                    
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                    lc.PaitentID = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                    
                    lc.LaboratoryID = Convert.ToInt32(ddlLaboratory.SelectedValue);
                    lc.Comments = Convert.ToString(txtDoctorComment.Text);
                    lc.DateCommented = Convert.ToDateTime(txtDateCommented.Text);
                    lc.DoctorID = Convert.ToInt32(ddlDocName.SelectedValue);

                    
                    var q = (from w in db.paitent_folders
                             where w.PatientFolderID == lc.PatientFolderID
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Ward Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.paitent_folders.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.PatientFolderID.ToString() + ", " + lc.Patient.FirstName;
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
            txtDoctorComment.Enabled = true;
            txtDateCommented.Enabled = true;
            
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
                        var lc = (from a in db.paitent_folders
                                  where a.PatientFolderID.ToString() == id
                                  select a).SingleOrDefault();
                        var au = (from a in db.paitent_folders
                                  where a.PatientFolderID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.PatientFolderID.ToString();
                        string LabCatDesc = au.PaitentID.ToString();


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

                            lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                            lc.PaitentID = Convert.ToInt32(ddlPatientNumber.SelectedValue);

                            lc.LaboratoryID = Convert.ToInt32(ddlLaboratory.SelectedValue);
                            lc.Comments = Convert.ToString(txtDoctorComment.Text);
                            lc.DateCommented = Convert.ToDateTime(txtDateCommented.Text);
                            lc.DoctorID = Convert.ToInt32(ddlDocName.SelectedValue);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.PatientFolderID.ToString() + ", " + lc.PaitentID;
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
                MessageLabel.Text = "Unable to update Patient Folder record with " + ddlPatientNumber.Text + ", please try again.";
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
            ddlDocName.DataSource = a;
            ddlDocName.DataTextField = "FullName";
            ddlDocName.DataValueField = "Doctorid";
            ddlDocName.DataBind();
            ddlDocName.Items.Insert(0, "Select Doctor");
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

        var c = (from i in db.Drugs
                 select new
                 {
                     i.DrugId,
                     i.DrugDescription,

                 }).ToList();
        if (c != null)
        {
            ddlDrugs.DataSource = c;
            ddlDrugs.DataTextField = "DrugDescription";
            ddlDrugs.DataValueField = "DrugId";
            ddlDrugs.DataBind();
            ddlDrugs.Items.Insert(0, "Select Drugs");
        }

        var d = (from i in db.LaboratoryNames
                 select new
                 {
                     i.LaboratoryNameId,
                     i.LaboratoryName1,

                 }).ToList();
        if (d != null)
        {
            ddlLaboratory.DataSource = d;
            ddlLaboratory.DataTextField = "LaboratoryName1";
            ddlLaboratory.DataValueField = "LaboratoryNameId";
            ddlLaboratory.DataBind();
            ddlLaboratory.Items.Insert(0, "Select Labs");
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