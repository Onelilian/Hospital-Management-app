using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ItemView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    string EmployeeNumber;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                getData();
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error!";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var y = (from i in db.Items
                     orderby i.ItemName ascending
                     select new
                     {
                         ItemName = i.ItemName.ToUpper(),
                         i.ItemNameId,
                         i.ItemType
                     }).Take(100).Distinct().ToList();
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No item record found! You will be redirected to add item page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ItemAdd.aspx';</script>");
            }
        }
        catch (Exception e)
        {
            //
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

                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("ItemAdd.aspx?id=" + id);

                if (!IsPostBack)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        string sname = CookieValue.Values["sname"];
                        //sname = "Joseph";
                        string RoleDesc = CookieValue.Values["Rolename"];
                        string RoleId = Convert.ToString(CookieValue.Values["RoleId"]);

                        var s = (from a in db.Items
                                 where a.ItemNameId == Convert.ToInt32(id)
                                 select a).SingleOrDefault();
                        var au = (from a in db.Items
                                  where a.ItemNameId == Convert.ToInt32(id)
                                  select a).SingleOrDefault();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ItemNameId, ItemName";
                        newvalue = s.ItemNameId.ToString() + ", " + s.ItemName;
                        oldvalue = au.ItemNameId.ToString() + ", " + au.ItemName;
                        u.insertAtrail("Item", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                    }
                    else
                    {
                        Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                    }

                    //audit trail ends here
                    //=== we will store id into hiddenfield so that we can use it later during update process.

                }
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
    void deleteEmployee(int id)
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            string sname = CookieValue.Values["sname"];
            //sname = "Joseph";
            string RoleDesc = CookieValue.Values["Rolename"];
            string RoleId = Convert.ToString(CookieValue.Values["RoleId"]);

            try
            {
                var deleteItemDetails =
                   from details in db.Items
                   where details.ItemNameId == (id)
                   select details;

                foreach (var detail in deleteItemDetails)
                {

                    db.Items.DeleteOnSubmit(detail);
                }

                var au = (from i in db.Items
                          where i.ItemNameId == id
                          select i).SingleOrDefault();

                if (au != null)
                {
                    string itemNameId = au.ItemNameId.ToString();
                    string itemName = au.ItemName;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "ItemNameId, ItemName";
                    oldvalue = itemNameId + ", " + itemName;
                    u.insertAtrail("Item", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ItemView.aspx';</script>");
                }
                getData();
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to delete item record at the moment, please try again later.";
                MessageLabel.Focus();
            }
        }

    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string itmNameId = Request.Form[hfStaffId.UniqueID];

            var p = (from i in db.Items
                     where i.ItemNameId == Int32.Parse(itmNameId)
                     select new
                     {
                         ItemName = i.ItemName.ToUpper(),
                         i.ItemNameId,
                         i.ItemType
                     }).Distinct().ToList();

            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
        }
    }
}