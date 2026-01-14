using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientParent : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, Patid;
    private string id;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                var n = from a in db.Patients
                        select new
                        {
                            a.PatientId,
                            a.ReferenceCardNumber

                        };
                if (n.Count() > 0)
                {
                    ddlcn.DataSource = n;
                    ddlcn.DataValueField = "PatientId";
                    ddlcn.DataTextField = "ReferenceCardNumber";
                    ddlcn.DataBind();
                }

                getData();
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Server error.";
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

                var o = (from a in db.PatientParents
                         where a.ParentId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    ddlcn.SelectedValue = Convert.ToString(o.ParentId);
                    txtpn.Text = o.ParentsName;
                    txtPE.Text = o.Email;
                    txtPM.Text = o.Mobile1;
                    txtPM2.Text = o.Mobile2;
                    txtAd.Text = o.Address;

                    SubmitButton.Text = "Edit";
                    txtpn.ReadOnly = true;
                    txtPE.ReadOnly = true;
                    txtPM.ReadOnly = true;
                    txtAd.ReadOnly = true;
                    txtPM2.ReadOnly = true;
                    ddlcn.Enabled = false;
                    SubmitButton.CausesValidation = false;
                }
                else
                {
                    MessageLabel.Text = "Patient parent record not found";
                    MessageLabel.Focus();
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

                    PatientParent pp = new PatientParent();
                    pp.Address = txtAd.Text;
                    pp.Email = txtPE.Text;
                    pp.Mobile1 = txtPM.Text;
                    pp.Mobile2 = txtPM2.Text;
                    pp.ParentsName = txtpn.Text;
                    pp.Patientid = Convert.ToInt32(ddlcn.SelectedValue);

                    var ppt = (from i in db.PatientParents
                               where i.Patientid == Convert.ToInt32(ddlcn.SelectedValue)
                               select i.Patientid).SingleOrDefault();
                    if (ppt != null)
                    {
                        MessageLabel.Text = "Parent record already exist for the selected patient.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.PatientParents.InsertOnSubmit(pp);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ParentId, Email, Mobile1, Mobile2, Address, ParentsName, ParentPinNum, Patientid";
                        newvalue = pp.ParentId.ToString() + ", " + pp.Email + ", " + pp.Mobile1 + ", " + pp.Mobile2 + ", " + pp.Address + ", " + pp.ParentsName + ", " + pp.ParentPinNum + ", " + pp.Patientid.ToString();
                        u.insertAtrail("PatientParent", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = "Record is successfully saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientParentView';</script>");
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to save patient parent record, please try again.";
                MessageLabel.Focus();
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtpn.ReadOnly = false;
            txtPE.ReadOnly = false;
            txtPM.ReadOnly = false;
            txtAd.ReadOnly = false;
            txtPM2.ReadOnly = false;
            ddlcn.Enabled = true;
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
                        var pp = (from a in db.PatientParents
                                  where a.ParentId.ToString() == id
                                  select a).SingleOrDefault();

                        var au = (from a in db.PatientParents
                                  where a.ParentId.ToString() == id
                                  select a).SingleOrDefault();

                        string ParentId = au.ParentId.ToString();
                        string Email = au.Email;
                        string Mobile1 = au.Mobile1;
                        string Mobile2 = au.Mobile2;
                        string Address = au.Address;
                        string ParentsName = au.ParentsName;
                        string ParentPinNum = au.ParentPinNum;
                        string Patientid = au.Patientid.ToString();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ParentId, Email, Mobile1, Mobile2, Address, ParentsName, ParentPinNum, Patientid";
                        newvalue = pp.ParentId.ToString() + ", " + pp.Email + ", " + pp.Mobile1 + ", " + pp.Mobile2 + ", " + pp.Address + ", " + pp.ParentsName + ", " + pp.ParentPinNum + ", " + pp.Patientid.ToString();
                        oldvalue = ParentId + ", " + Email + ", " + Mobile1 + ", " + Mobile2 + ", " + Address + ", " + ParentsName + ", " + ParentPinNum + ", " + Patientid;
                        u.insertAtrail("PatientParent", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        pp.Address = txtAd.Text;
                        pp.Email = txtPE.Text;
                        pp.Mobile1 = txtPM.Text;
                        pp.Mobile2 = txtPM2.Text;
                        pp.ParentsName = txtpn.Text;
                        pp.Patientid = Convert.ToInt32(ddlcn.SelectedValue);

                        db.SubmitChanges();

                        MessageLabel.Text = "Record is successfully updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientParentView';</script>");
                    }

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update record, please try again.";
                MessageLabel.Focus();
            }
        }

    }

}