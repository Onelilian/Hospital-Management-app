using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ServiceChargeListView : System.Web.UI.UserControl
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
        catch (Exception k)
        {
            string Message = "Server error, you will be redirected to view payment page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PaymentView.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.ServiceChargeLists
                     orderby i.ServiceChargeListId descending
                     select new
                     {                        
                         i.ServiceChargeDesc,
                         i.ServiceChargeAmount,   
                         i.ServiceChargeListId,                     
                         i.CreatedDate
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
            }
            else
            {
                string Message = "No service charge record found, you will be redirected to add service charge list page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ServiceChargeListAdd.aspx';</script>");
            }
        }
        catch (Exception s)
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
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteEmployee(id);
                
                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("ServiceChargeListAdd.aspx?id=" + id);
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

                var deleteStudentDetails =
               from details in db.ServiceChargeLists
               where details.ServiceChargeListId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.ServiceChargeLists.DeleteOnSubmit(detail);
                }

                var au = (from a in db.ServiceChargeLists
                          where a.ServiceChargeListId == id
                          select a).SingleOrDefault();

                string ServiceChargeListId = au.ServiceChargeListId.ToString();
                string ServiceChargeDesc = au.ServiceChargeDesc;
                string ServiceChargeAmount = au.ServiceChargeAmount.ToString();

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "ServiceChargeListId, ServiceChargeDesc, ServiceChargeAmount";
                oldvalue = ServiceChargeListId + ", " + ServiceChargeDesc + ", " + ServiceChargeAmount;
                u.insertAtrail("ServiceChargeList", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ServiceChargeListView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected service charge list record.";
            MessageLabel.Focus();
        }
    }
}