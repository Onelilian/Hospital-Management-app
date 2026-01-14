using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_EmergecyContactView : System.Web.UI.UserControl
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
            MessageLabel.Text = "Server not reachable at this moment.";
        }
    }
    void getData()
    {
        try
        {
            var y = from i in db.EmergencyContacts
                    select new
                    {
                        i.ContactName,
                        i.ContactId,
                        i.ContactMobile
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No emergency contact record found in the database, you will be redirected to add emergency contact page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='EmergencyContactAdd.aspx';</script>");
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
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
                Response.Redirect("EmergencyContactAdd.aspx?id=" + id);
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

                 var deleteItemDetails =
               from details in db.EmergencyContacts
               where details.ContactId == (id)
               select details;
                 foreach (var detail in deleteItemDetails)
                 {
                     db.EmergencyContacts.DeleteOnSubmit(detail);
                 }

                 var au = (from i in db.EmergencyContacts
                           where i.ContactId == id
                           select i).SingleOrDefault();

                 if (au != null)
                 {
                     string ContactId = au.ContactId.ToString();
                     string ContactMobile = au.ContactMobile;
                     string ContactName = au.ContactName;
                     string CreatedBy = au.CreatedBy;

                     //go and update audit trail 
                     UserAuditClass u = new UserAuditClass();
                     string fieldname, oldvalue, newvalue;
                     fieldname = oldvalue = newvalue = "";
                     //name & concatinate all the fields here
                     fieldname = "ContactId, ContactMobile, ContactName, CreatedBy";
                     oldvalue = ContactId + ", " + ContactMobile + ", " + ContactName + ", " + CreatedBy;
                     u.insertAtrail("EmergencyContact", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                     //audit trail ends here

                     db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='EmergencyContactView.aspx';</script>");
                    getData();
                 }
             }
            
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete Emergency Contact record from the database, plese try again.";
        }
    }
}