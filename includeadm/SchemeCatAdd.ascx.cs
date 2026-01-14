using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_SchemeCatAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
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
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
            }

            if (!IsPostBack)
            {
                getdata();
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
            var sch = (from i in db.SchemePriceCategories
                       orderby i.SchemePriceCategoryId descending
                       select new
                       {
                           i.SchemePriceCategoryId,
                           i.SchemeName,
                           i.SchemePricePercent,
                           i.CreatedDate
                       });
            if (sch.Count() > 0)
            {
                ListViewData.DataSource = sch;
                ListViewData.DataBind();
                hideCatList.Visible = true;
            }
            else
            {
                ListViewData.DataSource = null;
                ListViewData.DataBind();
                hideCatList.Visible = false;
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from y in db.SchemePriceCategories
                         where y.SchemePriceCategoryId == Convert.ToInt32(id)
                         select y).SingleOrDefault();
                if (o != null)
                {
                    txtSchemeDesc.Text = o.SchemeName;
                    txtPercentage.Text = Convert.ToString(o.SchemePricePercent);
                    spanAddEdit.InnerText = "EDIT";

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch (Exception ex)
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

                    SchemePriceCategory ln = new SchemePriceCategory();
                    ln.SchemeName = txtSchemeDesc.Text;
                    ln.SchemePricePercent = Convert.ToDecimal(txtPercentage.Text);
                    ln.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                    ln.CreatedBy = EmployeeNumber;

                    var la = (from i in db.SchemePriceCategories
                              where i.SchemeName == txtSchemeDesc.Text
                              select i.SchemeName).SingleOrDefault();
                    if (la != null)
                    {
                        MessageLabel.Text = "Same scheme category exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.SchemePriceCategories.InsertOnSubmit(ln);
                        db.SubmitChanges();

                        if (ln.SchemePriceCategoryId > 0)
                        {
                            HMO s = new HMO();
                            s.HMOName = ln.SchemeName;
                            s.HMORegNumber = "000";
                            s.CreatedBy = sname;
                            s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                            db.HMOs.InsertOnSubmit(s);
                            db.SubmitChanges();
                        }

                        try
                        { 
                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "SchemeName, SchemePercentage";
                        newvalue = ln.SchemeName + ", " + ln.SchemePricePercent.ToString();
                        u.insertAtrail("SchemePriceCategories", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here
                        }
                        catch (Exception ex)
                        {

                        }

                        MessageLabel.Text = txtSchemeDesc.Text + " scheme record has been saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SchemeCatAdd.aspx';</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to insert record into the database, please try again.";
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

                        id = this.Page.Request["id"];
                        var o = (from y in db.SchemePriceCategories
                                 where y.SchemePriceCategoryId == Convert.ToInt32(id)
                                 select y).SingleOrDefault();
                        var au = (from y in db.SchemePriceCategories
                                  where y.SchemePriceCategoryId == Convert.ToInt32(id)
                                  select y).SingleOrDefault();

                        string SchemeCatID = au.SchemePriceCategoryId.ToString();
                        string SchemeName = au.SchemeName;
                        string SchemePercentage = au.SchemePricePercent.ToString();


                        o.SchemeName = txtSchemeDesc.Text;
                        o.SchemePricePercent = Convert.ToDecimal(txtPercentage.Text);
                        o.ModifiedBy = EmployeeNumber;
                        o.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "SchemeCategoryID, SchemeCatName, SchemePercentage";
                        newvalue = o.SchemePriceCategoryId.ToString() + ", " + o.SchemeName + ", " + o.SchemePricePercent.ToString();
                        oldvalue = SchemeCatID + ", " + SchemeName + ", " + SchemePercentage;
                        u.insertAtrail("SchemePriceCategory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtSchemeDesc.Text + " record has been updated";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SchemeCatAdd.aspx';</script>");

                    }

                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to update scheme record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void ReadOnly()
    {
        txtSchemeDesc.Enabled = false;
        txtSchemeDesc.CssClass = "form-control";
        txtSchemeDesc.BackColor = Color.White;

        txtPercentage.Enabled = false;
        txtPercentage.CssClass = "form-control";
        txtPercentage.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtSchemeDesc.Enabled = true;
        txtPercentage.Enabled = true;
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("SchemeCatAdd.aspx");
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to reach page at this moment, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getdata();
    }

    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
        {
            switch (e.CommandName)
            {
                case ("Del"):
                    string id = Convert.ToString(e.CommandArgument);
                    deleteEmployee(id);

                    break;

                case ("Edt"):
                    id = Convert.ToString(e.CommandArgument);
                    Response.Redirect("SchemeCatAdd.aspx?id=" + id);
                    break;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    void deleteEmployee(string id)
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

                var deleteScheme = from details in db.SchemePriceCategories
                                 where details.SchemePriceCategoryId == Convert.ToInt32(id)
                                 select details;
                foreach (var detail in deleteScheme)
                {
                    db.SchemePriceCategories.DeleteOnSubmit(detail);
                }

                db.SubmitChanges();
                string Message = "Record has been removed from the database.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SchemeCatAdd.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete scheme record from the database, please try again.";
            MessageLabel.Focus();
        }
    }
}