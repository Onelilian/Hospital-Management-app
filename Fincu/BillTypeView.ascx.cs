using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_BillTypeView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    string EmployeeNumber;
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
            MessageLabel.Text = "Unable to contact server, please try again later.";
        }
    }
    void getData()
    {
        try
        {
            var y = from i in db.BillingTypes
                    select new
                    {
                        i.BillingTypeDesc,
                        i.BillingTypeId,
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                MessageLabel.Text = "No billing type record found!";
            }
        }
        catch(Exception ex)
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
                Response.Redirect("BillingTypeAdd.aspx?id=" + id);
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
            var deleteItemDetails =
               from details in db.BillingTypes
               where details.BillingTypeId == (id)
               select details;

            var au = (from a in db.BillingTypes
                          where a.BillingTypeId == id
                          select a).SingleOrDefault();
            if (au != null)
            { 
                string prevValue = au.BillingTypeDesc;
            }
            foreach (var detail in deleteItemDetails)
            {
                db.BillingTypes.DeleteOnSubmit(detail);
            }

            //go and update audit trail 
            UserAuditClass u = new UserAuditClass();
            string fieldname, oldvalue, newvalue;
            fieldname = oldvalue = newvalue = "";
            //name & concatinate all the fields here

                fieldname = "BillingTypeDesc";
                oldvalue = au.BillingTypeDesc;
                u.insertAtrail("BillingType", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
            //audit trail ends here

            db.SubmitChanges();
            MessageLabel.Text = "Record has been removed from the database.";
            string Message = MessageLabel.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BillTypeView.aspx';</script>");
            getData();
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete bill type record, please try again.";
        }
    }
}