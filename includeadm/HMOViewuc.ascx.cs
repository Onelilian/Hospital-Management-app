using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_HMOView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Server returned an error.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var y = from i in db.HMOs
                    select new
                    {
                        i.HMOName,
                        i.HMOID,
                        i.HMORegNumber
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No HMO record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server.";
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
                Response.Redirect("HMOAdd.aspx?id=" + id);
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
               from details in db.HMOs
               where details.HMOID == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.HMOs.DeleteOnSubmit(detail);
                }

                var au = (from a in db.HMOs
                          where a.HMOID == id
                          select a).SingleOrDefault();

                string HMOID = au.HMOID.ToString();
                string HMOName = au.HMOName;
                string HMORegNumber = au.HMORegNumber;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "HMOID, HMOName, HMORegNumber";
                oldvalue = HMOID + ", " + HMOName + ", " + HMORegNumber;
                u.insertAtrail("HMO", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here

                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='HMOView.aspx';</script>");
                getData();
            }

        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected patient category record, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            MessageLabel.Text = string.Empty;

            string StaffName = Request.Form[txtSearch.UniqueID];
            string StafId = Request.Form[hfStaffId.UniqueID];

            if (!string.IsNullOrEmpty(StafId))
            {
                var p = (from i in db.HMOs
                         where i.HMOID.ToString() == StafId
                         select new
                         {
                             i.HMOName,
                             i.HMOID,
                             i.HMORegNumber
                         });
                if (p.Count() > 0)
                {
                    GridViewData.DataSource = p;
                    GridViewData.DataBind();
                }
                else
                {
                    MessageLabel.Text = "HMO with the supplied name does not exist in the database, please try another name.";
                    MessageLabel.Focus();
                }
            }
            else
            {
                if(!string.IsNullOrEmpty(txtSearch.Text))
                {
                    MessageLabel.Text = "Invalid search paramater.";
                    MessageLabel.Focus();
                }
                else
                {
                    MessageLabel.Text = "Search term cannot be empty. To search, please type in a search parameter.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Please verify that the name entered is a valid HMO name.";
            MessageLabel.Focus();
        }
    }
}