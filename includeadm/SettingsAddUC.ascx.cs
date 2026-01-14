using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_SettingsAddUC : System.Web.UI.UserControl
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
                    getDataView();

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
                    var o = (from a in db.tblSettings
                             where a.SettingID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                   ddlConsultationFee.SelectedValue = Convert.ToString(o.FamilyConsultationFee);
                    ddlMultipleConstant.SelectedValue = Convert.ToString(o.MultipleConsultant);
                    ddlPaymentPattern.SelectedValue = Convert.ToString(o.PaymentPattern);

                        SubmitButton.Text = "Edit";
                        ddlPaymentPattern.Enabled = false;
                        ddlPaymentPattern.BackColor = Color.White;
                        ddlPaymentPattern.CssClass = "form-control";

                        ddlMultipleConstant.Enabled = false;
                        ddlMultipleConstant.BackColor = Color.White;
                        ddlMultipleConstant.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Setting record not found.";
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

                    tblSetting lc = new tblSetting();
                    lc.PaymentPattern = ddlPaymentPattern.SelectedValue;
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                    lc.MultipleConsultant = ddlMultipleConstant.SelectedValue;
                    lc.FamilyConsultationFee = ddlConsultationFee.SelectedValue;
                    lc.InitialDeposit = Convert.ToDecimal(txtInitialDeposit.Text);
                    lc.DrugMaxAmount = Convert.ToDecimal(txtDrugMaxAmount.Text);

                    var q = (from w in db.tblSettings
                             where w.PaymentPattern == ddlPaymentPattern.SelectedValue
                             && w.MultipleConsultant == ddlMultipleConstant.SelectedValue
                             && w.FamilyConsultationFee == ddlConsultationFee.SelectedValue
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Setting with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.tblSettings.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "SettingID, PaymentPattern";
                        newvalue = lc.SettingID.ToString() + ", " + lc.PaymentPattern;
                        u.insertAtrail("Setting Name", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Setting Name record has been saved, you will be redirected to view Ward category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SettingPage.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + ddlPaymentPattern.SelectedValue + " Setting  into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            ddlConsultationFee.Enabled = true;
            ddlMultipleConstant.Enabled = true;
            ddlPaymentPattern.Enabled = true;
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
                        var s = (from a in db.tblSettings
                                 where a.SettingID.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.tblSettings
                                  where a.SettingID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.SettingID.ToString();
                        string LabCatDesc = au.PaymentPattern;

                        var q = (from w in db.tblProcedures
                                 where w.ProcedureName == ddlPaymentPattern.SelectedValue
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Setting  with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {

                            s.PaymentPattern = ddlPaymentPattern.SelectedValue;
                            s.CreatedDate = DateTime.UtcNow.AddDays(1);
                            s.MultipleConsultant = ddlMultipleConstant.SelectedValue;
                            s.FamilyConsultationFee = ddlConsultationFee.SelectedValue;
                            s.InitialDeposit = Convert.ToDecimal(txtInitialDeposit.Text);
                            s.DrugMaxAmount = Convert.ToDecimal(txtDrugMaxAmount.Text);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "SettingID, PaymentPattern";
                            newvalue = s.SettingID.ToString() + ", " + s.PaymentPattern;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("Setting Name", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Setting Name record has been updated, you will be redirected to view Setting page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SettingPage.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Setting record with " + ddlPaymentPattern.SelectedValue + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        Response.Redirect("/bcu/settingPage.aspx");
    }
    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.

            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property). 
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteEmployee(id);

                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("/bcu/SettingPage.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void getDataView()
    {
        try
        {
            var p = (from i in db.tblSettings
                     orderby i.SettingID descending
                     select new
                     {
                         i.PaymentPattern,
                         i.MultipleConsultant,
                         i.FamilyConsultationFee,
                         i.SettingID,
                         i.CreatedDate,
                         i.InitialDeposit,
                         i.DrugMaxAmount
                     });
            if (p.Count() > 0)
            {
                ListViewData.DataSource = p;
                ListViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                //string Message = "No Setting record found, you will be redirected to add laboratory category page.";
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SettingPage.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            lblMessage.Text = "Record not found in the database.";
            lblMessage.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getDataView();
    }
    void deleteEmployee(int id)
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

                var deleteStudentDetails =
               from details in db.tblSettings
               where details.SettingID == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.tblSettings.DeleteOnSubmit(detail);
                }

                var au = (from a in db.tblSettings
                          where a.SettingID == id
                          select a).SingleOrDefault();

                if (au != null)
                {
                    string LabCatId = au.SettingID.ToString();
                    string LabCatDesc = au.PaymentPattern;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "SettingID, PaymemtPattern";
                    oldvalue = LabCatId + ", " + LabCatDesc;
                    u.insertAtrail("PaymemtPattern", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    getDataView();
                    lblMessage.Text = "Record has been removed from the database.";
                    string Message = lblMessage.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SettingPage.aspx';</script>");
                }
                else
                {
                    lblMessage.Text = "Unable to delete selected Setting from the database, please try again.";
                    lblMessage.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Unable to delete selected laboratory category.";
            lblMessage.Focus();
        }
    }
}