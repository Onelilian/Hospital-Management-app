using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_labCategoryView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId;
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
            lblMessage.Text = "Server encountered an error while loading page";
            lblMessage.Focus();
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.LaboratoryCategories
                     orderby i.LaboratoryCategoryId descending
                     select new
                     {                        
                         i.LaboratoryCategoryDesc,  
                         i.LaboratoryCategoryId,                       
                         i.CreatedDate
                     });
            if (p.Count() > 0)
            {
                ListViewData.DataSource = p;
                ListViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No laboratory category record found, you will be redirected to add laboratory category page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='labCategoryView.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            lblMessage.Text = "Record not found in the database.";
            lblMessage.Focus();
        }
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
                Response.Redirect("LabCategory.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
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
               from details in db.LaboratoryCategories
               where details.LaboratoryCategoryId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.LaboratoryCategories.DeleteOnSubmit(detail);
                }

                var au = (from a in db.LaboratoryCategories
                          where a.LaboratoryCategoryId == id
                          select a).SingleOrDefault();

                if (au != null)
                {
                    string LabCatId = au.LaboratoryCategoryId.ToString();
                    string LabCatDesc = au.LaboratoryCategoryDesc;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                    oldvalue = LabCatId + ", " + LabCatDesc;
                    u.insertAtrail("LaboratoryCategory", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    getData();
                    lblMessage.Text = "Record has been removed from the database.";
                    string Message = lblMessage.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='labCategoryView.aspx';</script>");
                }
                else
                {
                    lblMessage.Text = "Unable to delete selected laboratory category from the database, please try again.";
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