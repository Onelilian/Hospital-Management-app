using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_LabNameAdd : System.Web.UI.UserControl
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
            MessageLabel.Text = "Server returned an error.";
            MessageLabel.Focus();
        }
    }
 protected void getdata()
    {
        try
        {
            var ln = from i in db.LaboratoryCategories
                     select new
                     {
                         i.LaboratoryCategoryDesc,
                         i.LaboratoryCategoryId
                     };
            if (ln.Count() > 0)
            {
                ddlLC.DataSource = ln;
                ddlLC.DataTextField = "LaboratoryCategoryDesc";
                ddlLC.DataValueField = "LaboratoryCategoryId";
                ddlLC.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from y in db.LaboratoryNames
                         where y.LaboratoryNameId.ToString() == id
                         select y).SingleOrDefault();
                if (o != null)
                {
                    ddlLC.SelectedValue = Convert.ToString(o.LaboratoryCategoryId);
                    txtLabN.Text = o.LaboratoryName1;
                    //txtBabyNR.Text = o.BabyNR;
                    //txtChildNR.Text = o.ChildNR;
                    //txtMaleNR.Text = o.MaleNR;
                    //txtFemaleNR.Text = o.FemaleNR;
                    txtInvFee.Text = Convert.ToString(o.TestFee);
                    spanAddEdit.InnerText = "EDIT";

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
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

                    LaboratoryName ln = new LaboratoryName();

                    ln.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                    ln.LaboratoryName1 = txtLabN.Text;
                    //ln.ChildNR = txtChildNR.Text;
                    //ln.BabyNR = txtBabyNR.Text;
                    //ln.MaleNR = txtMaleNR.Text;
                    //ln.FemaleNR = txtFemaleNR.Text;
                    ln.TestFee = Convert.ToDecimal(txtInvFee.Text);
                    ln.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var la = (from i in db.LaboratoryNames
                              where i.LaboratoryName1 == txtLabN.Text
                               && i.LaboratoryCategoryId == Convert.ToInt32(ddlLC.SelectedValue)
                              select i.LaboratoryName1).SingleOrDefault();
                    if (la != null)
                    {
                        MessageLabel.Text = "Laboratory investigation exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.LaboratoryNames.InsertOnSubmit(ln);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryName, LaboratoryNameId";
                        newvalue = ln.LaboratoryCategoryId.ToString() + ", " + ln.LaboratoryName1 + ", " + ln.LaboratoryNameId.ToString();
                        u.insertAtrail("LaboratoryName", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtLabN.Text + " investigation record has been saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
                    }
                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to insert record into the database, please try again.";
                MessageLabel.Focus();
            }
            
        }
        else if(SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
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
                        var o = (from y in db.LaboratoryNames
                                 where y.LaboratoryNameId.ToString() == id
                                 select y).SingleOrDefault();
                        var au = (from y in db.LaboratoryNames
                                  where y.LaboratoryNameId.ToString() == id
                                  select y).SingleOrDefault();

                        string LabCatId = au.LaboratoryCategoryId.ToString();
                        string LabName = au.LaboratoryName1;
                        string LabNameId = au.LaboratoryNameId.ToString();

                        var la = (from i in db.LaboratoryNames
                                  where i.LaboratoryName1 == txtLabN.Text
                                  && i.LaboratoryCategoryId == Convert.ToInt32(ddlLC.SelectedValue)
                                  select i.LaboratoryName1).SingleOrDefault();
                        if (la != null)
                        {
                            MessageLabel.Text = "Laboratory investigation exist in the database.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            o.LaboratoryName1 = txtLabN.Text;
                            o.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                            //o.ChildNR = txtChildNR.Text;
                            //o.BabyNR = txtBabyNR.Text;
                            //o.MaleNR = txtMaleNR.Text;
                            //o.FemaleNR = txtFemaleNR.Text;
                            o.TestFee = Convert.ToDecimal(txtInvFee.Text);

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryName, LaboratoryNameId";
                            newvalue = o.LaboratoryCategoryId.ToString() + ", " + o.LaboratoryName1 + ", " + o.LaboratoryNameId.ToString();
                            oldvalue = LabCatId + ", " + LabName + ", " + LabNameId;
                            u.insertAtrail("LaboratoryName", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtLabN.Text + " investigation record has been updated";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
                        }
                    }

                }
            }
            catch(Exception s)
            {
                MessageLabel.Text = "Unable to update laboratory record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void ReadOnly()
    {
        txtLabN.Enabled = false;
        txtLabN.CssClass = "form-control";
        txtLabN.BackColor = Color.White;

        //txtBabyNR.Enabled = false;
        //txtBabyNR.CssClass = "form-control";
        //txtBabyNR.BackColor = Color.White;

        //txtFemaleNR.Enabled = false;
        //txtFemaleNR.CssClass = "form-control";
        //txtFemaleNR.BackColor = Color.White;

        //txtMaleNR.Enabled = false;
        //txtMaleNR.CssClass = "form-control";
        //txtMaleNR.BackColor = Color.White;

        //txtChildNR.Enabled = false;
        //txtChildNR.CssClass = "form-control";
        //txtChildNR.BackColor = Color.White;

        txtInvFee.Enabled = false;
        txtInvFee.CssClass = "form-control";
        txtInvFee.BackColor = Color.White;

        ddlLC.Enabled = false;
        ddlLC.CssClass = "form-control";
        ddlLC.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtLabN.Enabled = true;
        //txtBabyNR.Enabled = true;
        //txtChildNR.Enabled = true;
        //txtFemaleNR.Enabled = true;
        //txtMaleNR.Enabled = true;
        txtInvFee.Enabled = true;
        ddlLC.Enabled = true;
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("LabView.aspx");
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to reach page at this moment, please try again later.";
            MessageLabel.Focus();
        }
    }
}