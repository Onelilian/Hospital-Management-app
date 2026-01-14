using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_LabTestNameAdd : System.Web.UI.UserControl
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
            var ln = (from i in db.LaboratoryCategories
                      select new
                      {
                          i.LaboratoryCategoryDesc,
                          i.LaboratoryCategoryId
                      }).ToList();
            if (ln.Count() > 0)
            {
                ddlLabCategory.DataSource = ln;
                ddlLabCategory.DataTextField = "LaboratoryCategoryDesc";
                ddlLabCategory.DataValueField = "LaboratoryCategoryId";
                ddlLabCategory.DataBind();
                ddlLabCategory.Items.Insert(0, "Select Category");
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from y in db.LaboratoryNames
                         where y.LaboratoryNameId.ToString() == id
                         select y).SingleOrDefault();
                if (o != null)
                {
                    ddlLabCategory.SelectedValue = Convert.ToString(o.LaboratoryCategoryId);
                    txtLaboratoryTestName.Text = o.LaboratoryName1;
                    txtLabTestFee.Text = string.Format("{0:N}", o.TestFee);
                    try
                    {
                        txtLabTestFee.Text = string.Format("{0:N}", Convert.ToDecimal(o.TestFee));
                    }
                    catch (Exception es){ }

                    spanAddEdit.InnerText = "EDIT";

                    SubmitButton.Text = "Edit";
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
                if (ddlLabCategory.SelectedItem.Text != "Select Category")
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        LaboratoryName ln = new LaboratoryName();
                        ln.LaboratoryCategoryId = Convert.ToInt32(ddlLabCategory.SelectedValue);
                        ln.LaboratoryName1 = txtLaboratoryTestName.Text;
                        ln.TestFee = Convert.ToDecimal(txtLabTestFee.Text);
                        ln.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                        var la = (from i in db.LaboratoryNames
                                  where i.LaboratoryName1 == txtLaboratoryTestName.Text
                                   && i.LaboratoryCategoryId == Convert.ToInt32(ddlLabCategory.SelectedValue)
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

                            MessageLabel.Text = txtLaboratoryTestName.Text + " lab test record has been saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabTestNamesView.aspx';</script>");
                        }
                    }
                }
                else
                {
                    MessageLabel.Text = "Please select a laboratory category";
                    MessageLabel.Focus();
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
                                  where i.LaboratoryName1 == txtLaboratoryTestName.Text
                                  && i.LaboratoryCategoryId == Convert.ToInt32(ddlLabCategory.SelectedValue)
                                  && i.LaboratoryNameId != Convert.ToInt32(id)
                                  select i).SingleOrDefault();
                        if (la != null)
                        {
                            MessageLabel.Text = "Laboratory investigation exist in the database.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            o.LaboratoryName1 = txtLaboratoryTestName.Text;
                            o.LaboratoryCategoryId = Convert.ToInt32(ddlLabCategory.SelectedValue);
                            o.TestFee = Convert.ToDecimal(txtLabTestFee.Text);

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

                            MessageLabel.Text = txtLaboratoryTestName.Text + " investigation test record has been updated";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabTestNamesView.aspx';</script>");
                        }
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to update laboratory record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
}