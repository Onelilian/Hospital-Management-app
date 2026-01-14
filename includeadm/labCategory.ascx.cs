using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_labCategory : System.Web.UI.UserControl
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
                    var o = (from a in db.LaboratoryCategories
                             where a.LaboratoryCategoryId.ToString() == id
                             select a).SingleOrDefault();
                    if(o != null)
                    {
                        txtLabCatDesc.Text = o.LaboratoryCategoryDesc.ToUpper();

                        SubmitButton.Text = "Edit";
                        txtLabCatDesc.Enabled = false;
                        txtLabCatDesc.BackColor = Color.White;
                        txtLabCatDesc.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Laboratory category record not found.";
                        MessageLabel.Focus();
                    }
                    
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

                    LaboratoryCategory lc = new LaboratoryCategory();
                    lc.LaboratoryCategoryDesc = txtLabCatDesc.Text.ToUpper();
                    lc.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var q = (from w in db.LaboratoryCategories
                             where w.LaboratoryCategoryDesc == txtLabCatDesc.Text
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Lab Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.LaboratoryCategories.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.LaboratoryCategoryId.ToString() + ", " + lc.LaboratoryCategoryDesc;
                        u.insertAtrail("LaboratoryCategory", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Laboratory category record has been saved, you will be redirected to view laboratory category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='labCategoryView.aspx';</script>");
                    }
                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtLabCatDesc.Text + " laboratory category into the database, please try again.";
                MessageLabel.Focus();
            }
            
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtLabCatDesc.Enabled = true;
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
                        var s = (from a in db.LaboratoryCategories
                                 where a.LaboratoryCategoryId.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.LaboratoryCategories
                                  where a.LaboratoryCategoryId.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.LaboratoryCategoryId.ToString();
                        string LabCatDesc = au.LaboratoryCategoryDesc;

                        var q = (from w in db.LaboratoryCategories
                                 where w.LaboratoryCategoryDesc == txtLabCatDesc.Text
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Lab Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            s.LaboratoryCategoryDesc = txtLabCatDesc.Text.ToUpper();

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = s.LaboratoryCategoryId.ToString() + ", " + s.LaboratoryCategoryDesc;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("LaboratoryCategory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Laboratory category record has been updated, you will be redirected to view laboratory category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='labCategoryView.aspx';</script>");
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update laboratory record with " + txtLabCatDesc.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }
}