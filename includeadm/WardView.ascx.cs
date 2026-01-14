using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_WardView : System.Web.UI.UserControl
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
            string Message = "Error encountered while loading page, you will be redirected to add ward page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWard.aspx';</script>");
        }
    }

    void getData()
    {
        try
        {
            var b = from a in db.Wards
                    orderby a.WardId descending
                    select new
                    {
                        a.WardName,
                        a.WardId
                    };
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No ward record found, you will be redirected to add ward page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWard.aspx';</script>");
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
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
                    Response.Redirect("AddWard.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch(Exception ex)
        {
            //
        }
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

                var deleteWard = from details in db.Wards
                                 where details.WardId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.Wards.DeleteOnSubmit(detail);
                }

                var au = (from y in db.Wards
                          where y.WardId == id
                          select y).SingleOrDefault();

                string WardId = au.WardId.ToString();
                string WardName = au.WardName;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "WardId, WardName";
                oldvalue = WardId + ", " + WardName;
                u.insertAtrail("Ward", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete ward record from the database, please try again.";
            MessageLabel.Focus();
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
}