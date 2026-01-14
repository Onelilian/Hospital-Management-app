using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_WebUserControl : System.Web.UI.UserControl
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
            MessageLabel.Text = "Error ecnoutered while attempting to load page.";
            MessageLabel.Focus();
        }
    }

    void getdata()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                if (id != null)
                {
                    hdLabSpecimen.InnerText = "Edit Laboratory Specimen";

                    var o = (from a in db.LaboratorySpecimens
                             where a.LabSpecimenId.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtLSDesc.Text = o.LaboratorySpecimenDesc;
                    }
                    else
                    {
                        MessageLabel.Text = "Selected laboratory specimen record not found in the database.";
                        MessageLabel.Focus();
                    }

                    SubmitButton.Text = "Edit";
                    txtLSDesc.ReadOnly = true;
                    txtLSDesc.CssClass = "form-control";
                    txtLSDesc.BackColor = Color.White;
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Unable to contact database, please try again later.";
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

                    LaboratorySpecimen s = new LaboratorySpecimen();
                    s.LaboratorySpecimenDesc = txtLSDesc.Text;
                    //  s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var q = (from w in db.LaboratorySpecimens
                             where w.LaboratorySpecimenDesc == txtLSDesc.Text
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Specimen with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.LaboratorySpecimens.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LabSpecimenId & LaboratorySpecimenDesc";
                        newvalue = s.LabSpecimenId.ToString() + ", " + s.LaboratorySpecimenDesc;
                        u.insertAtrail("LaboratorySpecimen", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtLSDesc.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabSpecimenView.aspx';</script>");
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to insert laboratory specimen " + txtLSDesc.Text + " into the database, please try again.";
                MessageLabel.Focus();
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtLSDesc.ReadOnly = false;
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
                        var s = (from a in db.LaboratorySpecimens
                                 where a.LabSpecimenId.ToString() == id
                                 select a).SingleOrDefault();

                        var au = (from a in db.LaboratorySpecimens
                                  where a.LabSpecimenId.ToString() == id
                                  select a).SingleOrDefault();

                        string LabSpecimenId = au.LabSpecimenId.ToString();
                        string LaboratorySpecimenDesc = au.LaboratorySpecimenDesc;

                        s.LaboratorySpecimenDesc = txtLSDesc.Text;
                        //s.ModifiedBy = sname;
                        //s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        var q = (from w in db.LaboratorySpecimens
                                 where w.LaboratorySpecimenDesc == txtLSDesc.Text
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Specimen with the same name already exist!";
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
                            fieldname = "LabSpecimenId & LaboratorySpecimenDesc";
                            newvalue = s.LabSpecimenId.ToString() + ", " + s.LaboratorySpecimenDesc;
                            oldvalue = LabSpecimenId + ", " + LaboratorySpecimenDesc;
                            u.insertAtrail("LaboratorySpecimen", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtLSDesc.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabSpecimenView.aspx';</script>");
                        }
                    }

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update record with " + txtLSDesc.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("LabSpecimenView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Page not found at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
}
