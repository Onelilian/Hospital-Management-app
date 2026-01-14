using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_WardAdd : System.Web.UI.UserControl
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
            string Message = "Server error occured while attempting to load page, you will be redirected to view ward page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
        }
    }
 protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from y in db.Wards
                         where y.WardId.ToString() == id
                         select y).SingleOrDefault();
                if (o != null)
                {
                    txtWardName.Text = o.WardName;

                    SubmitButton.Text = "Edit";
                    txtWardName.ReadOnly = true;
                    txtWardName.CssClass = "form-control";
                    txtWardName.BackColor = Color.White;
                    SubmitButton.CausesValidation = false;
                }
                else
                {
                    MessageLabel.Text = "Selected ward record not found!";
                    MessageLabel.Focus();
                }
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server,please try again later.";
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

                    Ward w = new Ward();
                    w.WardName = txtWardName.Text;
                    w.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var x = (from i in db.Wards
                             where i.WardName == txtWardName.Text
                             select i.WardName).SingleOrDefault();
                    if (x != null)
                    {
                        MessageLabel.Text = "Ward with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.Wards.InsertOnSubmit(w);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "WardId & WardName";
                        newvalue = w.WardId.ToString() + ", " + w.WardName;
                        u.insertAtrail("Ward", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtWardName.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
                    }
                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to save " + txtWardName.Text + " ward name, please try again.";
                MessageLabel.Focus();
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtWardName.ReadOnly = false;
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

                        id = this.Page.Request["id"];
                        var o = (from y in db.Wards
                                 where y.WardId.ToString() == id
                                 select y).SingleOrDefault();

                        var au = (from y in db.Wards
                                  where y.WardId.ToString() == id
                                  select y).SingleOrDefault();

                        string WardId = au.WardId.ToString();
                        string WardName = au.WardName;

                        o.WardName = txtWardName.Text;

                        var x = (from i in db.Wards
                                 where i.WardName == txtWardName.Text
                                 select i.WardName).SingleOrDefault();
                        if (x != null)
                        {
                            MessageLabel.Text = "Ward with the same name already exist!";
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
                            fieldname = "WardId & WardName";
                            newvalue = o.WardId.ToString() + ", " + o.WardName;
                            oldvalue = WardId + ", " + WardName;
                            u.insertAtrail("Ward", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtWardName.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update ward name to " + txtWardName.Text;
                MessageLabel.Focus();
            }
        }
    }
}