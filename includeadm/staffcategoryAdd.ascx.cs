using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_staffcategoryAdd : System.Web.UI.UserControl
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

                    if (Convert.ToInt32(RoleId) > 2)
                    {
                        staffCatV.Visible = false;
                        Label1.Text = "You are not allowed to view this Page..";
                        Page.Focus();
                    }
                    
                    if (this.Page.Request["id"] != null)
                    {
                        id = this.Page.Request["id"];
                        var o = (from a in db.StaffCategories
                                 where a.StaffCategoryID.ToString() == id
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtStaffCat.Text = o.StaffCatDescr;

                            SubmitButton.Text = "Edit";
                            txtStaffCat.ReadOnly = true;
                            txtStaffCat.CssClass = "form-control";
                            txtStaffCat.BackColor = Color.White;
                            SubmitButton.CausesValidation = false;
                        }
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Server error, you will be redirected to view staff page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffView.aspx';</script>");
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

                    StaffCategory s = new StaffCategory();
                    s.StaffCatDescr = txtStaffCat.Text;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var q = (from w in db.StaffCategories
                             where w.StaffCatDescr == txtStaffCat.Text
                             select w).SingleOrDefault();

                    if (q != null)
                    {
                        MessageLabel.Text = "Category with the same name already exist!";
                        string mssg = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                    }
                    else if (string.IsNullOrEmpty(txtStaffCat.Text))
                    {
                        MessageLabel.Text = "Staff category description cannot be empty";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.StaffCategories.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "StaffCategoryID, StaffCatDescr";
                        newvalue = s.StaffCategoryID.ToString() + ", " + s.StaffCatDescr;
                        u.insertAtrail("StaffCategory", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtStaffCat.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='staffcategoryView.aspx';</script>");
                    }
                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to save " + txtStaffCat.Text;
                MessageLabel.Focus();
            } 
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtStaffCat.ReadOnly = false;
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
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

                    if (this.Page.Request["id"] != null)
                    {
                        id = (string)this.Page.Request["id"];
                        var s = (from a in db.StaffCategories
                                 where a.StaffCategoryID.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.StaffCategories
                                  where a.StaffCategoryID.ToString() == id
                                  select a).SingleOrDefault();
                        string prevValue = au.StaffCatDescr;

                        var q = (from w in db.StaffCategories
                                 where w.StaffCatDescr == txtStaffCat.Text
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            s.StaffCatDescr = txtStaffCat.Text;

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            if (prevValue != s.StaffCatDescr)
                            {
                                fieldname = "StaffCatDescr";
                                newvalue = s.StaffCatDescr;
                                oldvalue = prevValue;
                            }
                            u.insertAtrail("StaffCategory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtStaffCat.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='staffcategoryView.aspx';</script>");
                        }
                        else if (string.IsNullOrEmpty(txtStaffCat.Text))
                        {
                            MessageLabel.Text = "Staff category description cannot be empty";
                            MessageLabel.Focus();
                        }
                        
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update staff category record, please try again later.";
                MessageLabel.Focus();
            }
        }
    }
    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("staffcategoryView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Page not found, you will be redirected to staff view page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffView.aspx';</script>");
        }
    }
}