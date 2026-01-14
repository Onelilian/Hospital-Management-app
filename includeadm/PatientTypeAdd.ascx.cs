using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientTypeAdd : System.Web.UI.UserControl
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
                FormsAuthentication.RedirectToLoginPage();
            }
            if (!IsPostBack)
            {
                getData();
            }
        }
        catch (Exception s)
        {
            string Message = "Server error while attempting to load page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void getData()
    {
        try
        {
            var pt = (from i in db.PatientTypes
                      orderby i.PatientTypeID ascending
                      select new
                      {
                          i.PatientTypeID,
                          i.TypeDescription
                      });
            if(pt.Count() > 0)
            {
                GridViewData.DataSource = pt;
                GridViewData.DataBind();
                hidePatTypeList.Visible = true;
            }
            else
            {
                GridViewData.DataSource = null;
                GridViewData.DataBind();
                hidePatTypeList.Visible = false;
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.PatientTypes
                         where a.PatientTypeID == Convert.ToInt32(id)
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtTypeDesc.Text = Convert.ToString(o.TypeDescription);

                    SubmitButton.Text = "Edit";
                    process.InnerText = "EDIT";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch(Exception ex)
        {
            //
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            try
            {
                PatientType l = new PatientType();
                l.TypeDescription = txtTypeDesc.Text.ToUpper();
                l.CreatedBy = EmployeeNumber;
                l.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                db.PatientTypes.InsertOnSubmit(l);
                db.SubmitChanges();

                string Message = txtTypeDesc.Text + " patient type submitted successfully.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientTypeAdd.aspx';</script>");
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to save " + txtTypeDesc.Text + " record, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            noReadOnly();
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                if (this.Page.Request["id"] != null)
                {
                    id = (string)this.Page.Request["id"];
                    var l = (from a in db.PatientTypes
                             where a.PatientTypeID == Convert.ToInt32(id)
                             select a).SingleOrDefault();

                    l.TypeDescription = txtTypeDesc.Text.ToUpper();
                    l.ModifiedBy = EmployeeNumber;
                    l.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    db.SubmitChanges();

                    string Message = "Type description successfully updated to " + txtTypeDesc.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientTypeAdd.aspx';</script>");

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update record to " + txtTypeDesc.Text;
                MessageLabel.Focus();
            }
        }
    }

    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.
            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                string id = Convert.ToString(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteEmployee(id);

                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToString(e.CommandArgument);
                Response.Redirect("PatientTypeAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }

    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }

    protected void ReadOnly()
    {
        txtTypeDesc.ReadOnly = true;
        txtTypeDesc.CssClass = "form-control";
        txtTypeDesc.BackColor = System.Drawing.Color.White;
    }
    protected void noReadOnly()
    {
        txtTypeDesc.ReadOnly = false;
    }

    void deleteEmployee(string id)
    {
        try
        {
            var deleteStudentDetails =
             from details in db.PatientTypes
             where details.PatientTypeID == Convert.ToInt32(id)
             select details;
            foreach (var detail in deleteStudentDetails)
            {
                db.PatientTypes.DeleteOnSubmit(detail);
            }

            db.SubmitChanges();

            string Message = "Patient type successfully removed from the database.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientTypeAdd.aspx';</script>");

        }
        catch (Exception ex)
        {
            string Message = "Unable to delete patient type record, please try again.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientTypeAdd.aspx';</script>");
        }
    }
}