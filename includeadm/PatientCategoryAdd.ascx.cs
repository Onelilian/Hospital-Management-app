using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_FluidTypeAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId;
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
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error while loading page.";
            MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        if (!IsPostBack)
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.PatientCategories
                         where a.PatientCatId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtcatDecr.Text = o.Description;
                    txtcatDecr.Enabled = false;
                    txtcatDecr.CssClass = "form-control";
                    txtcatDecr.BackColor = Color.White;
                    SubmitButton.Text = "Edit";
                    SubmitButton.CausesValidation = false;
                }
                else
                {
                    MessageLabel.Text = "Selected patient category not found!";
                    MessageLabel.Focus();
                }
            }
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

                    PatientCategory s = new PatientCategory();
                    s.Description = txtcatDecr.Text;
                    s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var pc = (from i in db.PatientCategories
                              where i.Description == txtcatDecr.Text
                              select i.Description).SingleOrDefault();
                    if (pc != null)
                    {
                        MessageLabel.Text = "Patient Category already exist.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.PatientCategories.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientCatId, Description";
                        newvalue = s.PatientCatId.ToString() + ", " + s.Description;
                        u.insertAtrail("PatientCategory", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtcatDecr.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientCategoryview.aspx';</script>");
                    }
                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to submit " + txtcatDecr.Text + " patient category record, please try again.";
                MessageLabel.Focus();
            }

        }
        else if(SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtcatDecr.Enabled = true;
            SubmitButton.CausesValidation = true;
        }
        else if(SubmitButton.Text == "Save")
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
                        var s = (from a in db.PatientCategories
                                 where a.PatientCatId.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.PatientCategories
                                  where a.PatientCatId.ToString() == id
                                  select a).SingleOrDefault();

                        string PatientCatId = au.PatientCatId.ToString();
                        string Description = au.Description;

                        s.Description = txtcatDecr.Text;
                        s.ModifiedBy = sname;
                        s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        var pc = (from i in db.PatientCategories
                                  where i.Description == txtcatDecr.Text
                                  select i.Description).SingleOrDefault();
                        if (pc != null)
                        {
                            MessageLabel.Text = "Patient Category already exist.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientCatId, Description";
                            newvalue = s.PatientCatId.ToString() + ", " + s.Description;
                            oldvalue = PatientCatId + ", " + Description;
                            u.insertAtrail("PatientCategory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtcatDecr.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientCategoryView.aspx';</script>");
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update Patient category record, please try again later.";
                MessageLabel.Focus();
            }
        }
    }  
    protected void CancelButton_Click(object sender, EventArgs e)
   {
        try
        {
            Response.Redirect("PatientCategoryView.aspx");
        }
        catch(Exception s)
        {
            string Message = "Page not found at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
}