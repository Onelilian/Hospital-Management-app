using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_Vaccineadduc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    private int? StaffId;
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
                    if (this.Page.Request["id"] != null)
                    {
                        id = this.Page.Request["id"];
                        var o = (from a in db.Vaccination1s
                                 where a.VaccinationId.ToString() == id
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtChLA.Text = Convert.ToString(o.VaccinePrice);
                            txtChLD.Text = o.VaccinationName;

                            SubmitButton.Text = "Edit";
                            Readonly();
                            SubmitButton.CausesValidation = false;
                        }                  
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Server error while attempting to load page, you will be redirected to view service charge list page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsultationFeesView';</script>");
        }
    }
    protected void Readonly()
    {
        txtChLA.ReadOnly = true;
        txtChLA.CssClass = "form-control";
        txtChLA.BackColor = Color.White;

        txtChLD.ReadOnly = true;
        txtChLD.CssClass = "form-control";
        txtChLD.BackColor = Color.White;
    }

    protected void NoReadOnly()
    {
        txtChLA.ReadOnly = false;
        txtChLD.ReadOnly = false;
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
                    StaffId = Convert.ToInt32(CookieValue.Values["StaffId"]);

                    Vaccination1 l = new Vaccination1();
                    l.VaccinationName = txtChLD.Text;
                    l.VaccinePrice = Convert.ToDecimal(txtChLA.Text);
                    l.CreatedBy = StaffId;
                    l.CreatedDate = DateTime.Now.Date;

                    db.Vaccination1s.InsertOnSubmit(l);
                    db.SubmitChanges();


                    MessageLabel.Text = txtChLD.Text + " record is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VaccineView.aspx';</script>");
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to save " + txtChLD.Text + " record, please try again.";
                MessageLabel.Focus();
            }
            
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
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
                        StaffId = Convert.ToInt32(CookieValue.Values["StaffId"]);

                        id = (string)this.Page.Request["id"];
                        var l = (from a in db.Vaccination1s
                                 where a.VaccinationId.ToString() == id
                                 select a).SingleOrDefault();
                     
                        l.VaccinationName = txtChLD.Text;
                        l.VaccinePrice = Convert.ToDecimal(txtChLA.Text);

                        db.SubmitChanges();


                        MessageLabel.Text = txtChLD.Text + " record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VaccineView.aspx';</script>");
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update record with " + txtChLD.Text;
                MessageLabel.Focus();
            }
        }
    }
}