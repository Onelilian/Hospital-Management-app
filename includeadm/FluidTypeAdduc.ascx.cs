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
            MessageLabel.Text = "Server encountered an error while attempting to load page.";
            MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.FluidTypes
                         where a.FluidTypeId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtFDesc.Text = o.Description;

                    SubmitButton.Text = "Edit";

                    txtFDesc.Enabled = false;
                    txtFDesc.BackColor = Color.White;
                    txtFDesc.CssClass = "form-control";
                    SubmitButton.CausesValidation = false;
                }
                else
                {
                    MessageLabel.Text = "Fluid type record not found in the database.";
                    MessageLabel.Focus();
                }
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Unable to contact server, please try again later.";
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

                    FluidType s = new FluidType();
                    s.Description = txtFDesc.Text;
                    s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var fi = (from i in db.FluidTypes
                              where i.Description == txtFDesc.Text
                              select i.Description).SingleOrDefault();
                    if (fi != null)
                    {
                        MessageLabel.Text = "Fluid type already exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.FluidTypes.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "FluidTypeId, Description";
                        newvalue = s.FluidTypeId.ToString() + ", " + s.Description;
                        u.insertAtrail("FluidType", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtFDesc.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidTypeView.aspx';</script>");
                    }
                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtFDesc.Text + " fluid type into the database, please try again later.";
                MessageLabel.Focus();
            }
            
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtFDesc.Enabled = true;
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
                        var s = (from a in db.FluidTypes
                                 where a.FluidTypeId.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.FluidTypes
                                  where a.FluidTypeId.ToString() == id
                                  select a).SingleOrDefault();

                        string FluidTypeId = au.FluidTypeId.ToString();
                        string Description = au.Description;

                        var fi = (from i in db.FluidTypes
                                  where i.Description == txtFDesc.Text
                                  select i.Description).SingleOrDefault();
                        if (fi != null)
                        {
                            MessageLabel.Text = "Fluid type already exist in the database.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            s.Description = txtFDesc.Text;
                            s.ModifiedBy = sname;
                            s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "FluidTypeId, Description";
                            newvalue = s.FluidTypeId.ToString() + ", " + s.Description;
                            oldvalue = FluidTypeId + ", " + Description;
                            u.insertAtrail("FluidType", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtFDesc.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidTypeView.aspx';</script>");
                        }
                    }

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update fluid type record with " + txtFDesc.Text + ", please try again later.";
                MessageLabel.Focus();
            }
        }
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("FluidTypeView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Page not found on the server at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
}