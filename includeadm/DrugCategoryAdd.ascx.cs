using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_DrugCategoryAdd : System.Web.UI.UserControl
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
                    var o = (from a in db.DrugCategorytbls
                             where a.DrugCategoryID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtDrugCatDesc.Text = o.DrugDescription.ToUpper();

                        txtDrugCatDesc.Text = "Edit";
                        txtDrugCatDesc.Enabled = false;
                        txtDrugCatDesc.BackColor = Color.White;
                        txtDrugCatDesc.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Drug category record not found.";
                        MessageLabel.Focus();
                    }

                }
            }
        }
        catch (Exception ex)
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

                    DrugCategorytbl lc = new DrugCategorytbl();
                    lc.DrugDescription = txtDrugCatDesc.Text.ToUpper();
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);

                    var q = (from w in db.DrugCategorytbls
                             where w.DrugDescription == txtDrugCatDesc.Text
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Drug Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.DrugCategorytbls.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "DrugCategoryId, DrugCategory";
                        newvalue = lc.DrugCategoryID.ToString() + ", " + lc.DrugDescription;
                        u.insertAtrail("DrugCategory", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Drug category record has been saved, you will be redirected to view laboratory category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DrugbCategoryView.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtDrugCatDesc.Text + " Drug category into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtDrugCatDesc.Enabled = true;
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
                        var s = (from a in db.DrugCategorytbls
                                 where a.DrugCategoryID.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.DrugCategorytbls
                                  where a.DrugCategoryID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.DrugCategoryID.ToString();
                        string LabCatDesc = au.DrugDescription;

                        var q = (from w in db.DrugCategorytbls
                                 where w.DrugDescription == txtDrugCatDesc.Text
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Drug Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            s.DrugDescription = txtDrugCatDesc.Text.ToUpper();

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "DrugCategoryId, DrugDescription";
                            newvalue = s.DrugCategoryID.ToString() + ", " + s.DrugDescription;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("DrugCategory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Drug category record has been updated, you will be redirected to view laboratory category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DrugbCategoryView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Drug record with " + txtDrugCatDesc.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }
}