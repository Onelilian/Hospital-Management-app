using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_PatientCollection : System.Web.UI.UserControl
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

        var c = (from i in db.Items
                 select new
                 {
                     i.ItemNameId,
                     i.ItemName,

                 }).ToList();
        if (c != null)
        {
            ddlItemName.DataSource = c;
            ddlItemName.DataTextField = "ItemName";
            ddlItemName.DataValueField = "ItemNameId";
            ddlItemName.DataBind();
            ddlItemName.Items.Insert(0, "Select Drugs");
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
                    var o = (from a in db.inpatientcollections
                             where a.InpatientCollectionID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtDateCollected.Text = Convert.ToString(o.Date);
                        ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorID);
                        ddlPatientNumber.SelectedValue = Convert.ToString(o.PatientID);
                        //txtQuantityUsed.Text = Convert.ToString(o.Quantityused);
                        txtItemCollected.Text = o.Quantitycollected;
                        txtItemUsed.Text = o.Quantityused;
                        txtNurRemarks.Text = o.NurRemarks;
                        txtDoRemarks.Text = o.DocRemarks;
                        
                       
                        SubmitButton.Text = "Edit";
                        txtNurRemarks.Enabled = false;
                        txtNurRemarks.BackColor = Color.White;
                        txtNurRemarks.CssClass = "form-control";

                        txtItemCollected.Enabled = false;
                        txtItemCollected.BackColor = Color.White;
                        txtItemCollected.CssClass = "form-control";

                        txtItemUsed.Enabled = false;
                        txtItemUsed.BackColor = Color.White;
                        txtItemUsed.CssClass = "form-control";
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

                    inpatientcollection lc = new inpatientcollection();
                    lc.Itemtype = Convert.ToString(ddlItemType.SelectedValue);
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                    lc.PatientID = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                    lc.NurRemarks = txtNurRemarks.Text;
                    lc.Quantitycollected =txtItemCollected.Text;
                    lc.Quantityused = txtItemUsed.Text;
                    lc.ItemID = Convert.ToInt32(ddlItemName.SelectedItem.Text);
                    lc.Date = Convert.ToDateTime(txtDateCollected.Text);
                    lc.DoctorID = Convert.ToInt32(ddlDoctorName.SelectedValue);
                    lc.DocRemarks = txtDoRemarks.Text;
                    lc.StaffID = sname;
                   
                    var q = (from w in db.inpatientcollections
                             where w.InpatientCollectionID == lc.InpatientCollectionID
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Ward Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.inpatientcollections.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.InpatientCollectionID.ToString() + ", " + lc.Patient.FirstName;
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
            txtDoRemarks.Enabled = true;
            txtItemCollected.Enabled = true;
            txtNurRemarks.Enabled = true;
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
                        var lc = (from a in db.inpatientcollections
                                  where a.InpatientCollectionID.ToString() == id
                                  select a).SingleOrDefault();
                        var au = (from a in db.inpatientcollections
                                  where a.InpatientCollectionID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.InpatientCollectionID.ToString();
                        string LabCatDesc = au.InpatientCollectionID.ToString();


                        var q = (from w in db.inpatientcollections
                                 where w.InpatientCollectionID.ToString() == LabCatDesc
                                 select w).SingleOrDefault();
                        if (q != null)
                        {

                            MessageLabel.Text = "Ward Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            lc.Itemtype = Convert.ToString(ddlItemType.SelectedValue);
                            lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                            lc.PatientID = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                            lc.NurRemarks = txtNurRemarks.Text;
                            lc.Quantitycollected = txtItemCollected.Text;
                            lc.Quantityused = txtItemUsed.Text;
                            lc.ItemID = Convert.ToInt32(ddlItemName.SelectedItem.Text);
                            lc.Date = Convert.ToDateTime(txtDateCollected.Text);
                            lc.DoctorID = Convert.ToInt32(ddlDoctorName.SelectedValue);
                            lc.DocRemarks = txtDoRemarks.Text;
                            lc.StaffID = sname;


                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.InpatientCollectionID.ToString() + ", " + lc.PatientID;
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
                MessageLabel.Text = "Unable to update Item Collection record with " + txtItemCollected.Text + ", please try again.";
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
}