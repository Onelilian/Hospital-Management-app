using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_FluidTypeView : System.Web.UI.UserControl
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
            MessageLabel.Text = "Server encountered an error while attempting to load page, please try again later.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var y = from i in db.FluidTypes
                    select new
                    {
                        i.Description,
                        i.FluidTypeId,
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "Fluid type record not found, you will be redirected to add fluid type page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidTypeAdd.aspx';</script>");
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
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
                Response.Redirect("FluidTypeAdd.aspx?id=" + id);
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

                var deleteItemDetails =
               from details in db.FluidTypes
               where details.FluidTypeId == Convert.ToInt32(id)
               select details;
                foreach (var detail in deleteItemDetails)
                {
                    db.FluidTypes.DeleteOnSubmit(detail);
                }

                var au = (from i in db.FluidTypes
                          where i.FluidTypeId == Convert.ToInt32(id)
                          select i).SingleOrDefault();

                if (au != null)
                {
                    string FluidTypeId = au.FluidTypeId.ToString();
                    string Description = au.Description;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "FluidTypeId, Description";
                    oldvalue = FluidTypeId + ", " + Description;
                    u.insertAtrail("FluidType", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidTypeView.aspx';</script>");
                    getData();
                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected fluid type, please try again later.";
            MessageLabel.Focus();
        }
    }
}