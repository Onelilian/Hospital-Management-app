using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_staffcategoryView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];
    private string EmployeeNumber, sname, RoleDesc, RoleId;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                if (!IsPostBack)
                    getData();
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
            MessageLabel.Visible = false;
        }
    }

    protected void getData()
    {
        try
        {
            var y = (from i in db.StaffCategories
                     orderby i.StaffCategoryID descending
                     select new
                     {
                         i.StaffCategoryID,
                         i.StaffCatDescr
                     }).ToList();
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
            }
            else
            {
                string Message = "No staff category record found, you will be redirected to Add Staff Category page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffcatAdd.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to fetch staff category record, please try again later.";
            MessageLabel.Visible = true;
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
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.               
                deleteEmployee(id);
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='staffcategoryView.aspx';</script>");

                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("StaffcatAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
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
               from details in db.StaffCategories
               where details.StaffCategoryID == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    try
                    {
                        db.StaffCategories.DeleteOnSubmit(detail);
                    }
                    catch (Exception d)
                    {
                        //
                    }
                }

                var au = (from a in db.StaffCategories
                          where a.StaffCategoryID == id
                          select a).SingleOrDefault();
                if (au != null)
                {
                    string StaffCatId = au.StaffCategoryID.ToString();
                    string StaffCatDescr = au.StaffCatDescr;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "StaffCategoryID, StaffCatDescr";
                    oldvalue = StaffCatId + ", " + StaffCatDescr;
                    u.insertAtrail("StaffCategory", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here
                }

            }

            db.SubmitChanges();
            getData();
        }
        catch (Exception ex)
        {
            //MessageLabel.Text = ex.Message.ToString();
            MessageLabel.Text = "Unable to delete selected staff category, please try again.";
        }
    }

    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("StaffcatAdd.aspx");
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact add staff page, please try again later.";
        }
    }

    protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlOptions.SelectedValue == "Add Staff Category")
            Response.Redirect("/bcu/StaffcatAdd");
        else if (ddlOptions.SelectedValue == "Create New Staff")
            Response.Redirect("/bcu/StaffAdd");
    }
}