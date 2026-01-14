using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_HMOAdd : System.Web.UI.UserControl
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
                var o = (from a in db.HMOs
                         where a.HMOID.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtcatDecr.Text = o.HMOName;
                    txtcatDecr.Enabled = false;
                    txtcatDecr.CssClass = "form-control";
                    txtcatDecr.BackColor = Color.White;

                   txtRegNumber.Text = o.HMORegNumber;
                   txtRegNumber.Enabled = false;
                   txtRegNumber.CssClass = "form-control";
                   txtRegNumber.BackColor = Color.White;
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

                    HMO s = new HMO();
                    s.HMOName = txtcatDecr.Text;
                    s.HMORegNumber = txtRegNumber.Text;
                    s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var pc = (from i in db.HMOs
                              where i.HMOName == s.HMOName
                              select i).SingleOrDefault();
                    if (pc != null)
                    {                       
                        MessageLabel.Text = pc + " HMO record already exist.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(txtRegNumber.Text))
                        {
                            db.HMOs.InsertOnSubmit(s);
                            db.SubmitChanges();


                            if (s.HMOID > 0)
                            {
                                SchemePriceCategory sh = new SchemePriceCategory();
                                sh.SchemeName = s.HMOName;
                                sh.SchemePricePercent = Convert.ToDecimal("0.00");
                                sh.CreatedDate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");

                                db.SchemePriceCategories.InsertOnSubmit(sh);
                                db.SubmitChanges();

                            }

                            try
                            {

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "HMORegNumber, HMOName";
                                newvalue = s.HMORegNumber.ToString() + ", " + s.HMOName;
                                u.insertAtrail("HMO", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                //audit trail ends here

                            }
                            catch (Exception ex)
                            {

                            }
                            MessageLabel.Text = txtcatDecr.Text + " record is saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='HMOView.aspx';</script>");
                        }
                        else
                        {
                            MessageLabel.Text = "Please provide HMO Number.";
                            MessageLabel.Focus();
                        }
                    
                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to submit " + txtcatDecr.Text + " HMO record, please try again.";
                MessageLabel.Focus();
            }

        }
        else if(SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtcatDecr.Enabled = true;
            txtRegNumber.Enabled = true;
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
                        var s = (from a in db.HMOs
                                 where a.HMOID.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.HMOs
                                  where a.HMOID.ToString() == id
                                  select a).SingleOrDefault();

                        string HMOID = au.HMOID.ToString();
                        string HMOName = au.HMOName;

                        s.HMOName = txtcatDecr.Text;
                        s.HMORegNumber = txtRegNumber.Text;
                        s.ModifiedBy = sname;
                        s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        
                        if(s != null)
                        {
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "HMOID, HMOName";
                            newvalue = s.HMOID.ToString() + ", " + s.HMOName;
                            oldvalue = HMOID + ", " + HMOName;
                            u.insertAtrail("HMO", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtcatDecr.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='HMOView.aspx';</script>");
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update HMO record, please try again later.";
                MessageLabel.Focus();
            }
        }
    }  
    protected void CancelButton_Click(object sender, EventArgs e)
   {
        try
        {
            Response.Redirect("HMOView.aspx");
        }
        catch(Exception s)
        {
            string Message = "Page not found at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
}