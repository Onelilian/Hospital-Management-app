using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_WorkHourView : System.Web.UI.UserControl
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
            string Message = "Error encountered while loading page, you will be redirected to add work hour page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWorkHours.aspx';</script>");
        }
    }
     void getData()
    {
        try
        {
            var s = from a in db.WorkHours
                    orderby a.WorkHourId descending
                    select new
                    {
                        Name = a.Staff.FirstName + " " + a.Staff.LastName,
                        a.ResumptionTime,
                        a.ClosingTime,
                        a.WorkHourDescription,
                        a.WorkHourDate,
                        a.WorkHourId
                    };
            if (s.Count() > 0)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No work hour record found, you will be redirected to add work hour record page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWorkHours.aspx';</script>");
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
                Response.Redirect("AddWorkHours.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;

                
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

                var deleteWard = from details in db.WorkHours
                                 where details.WorkHourId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.WorkHours.DeleteOnSubmit(detail);
                }

                var au = (from a in db.WorkHours
                          where a.WorkHourId == id
                          select a).SingleOrDefault();

                string WorkHourId = au.WorkHourId.ToString();
                string StaffId = au.StaffId.ToString();
                string ResumptionTime = au.ResumptionTime;
                string ClosingTime = au.ClosingTime;
                string WorkHourDescription = au.WorkHourDescription;
                string WorkHourDate = au.WorkHourDate;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "WorkHourId, StaffId, ResumptionTime, ClosingTime, WorkHourDescription, WorkHourDate";
                oldvalue = WorkHourId + ", " + StaffId + ", " + ResumptionTime + ", " + ClosingTime + ", " + WorkHourDescription + ", " + WorkHourDate;
                u.insertAtrail("WorkHour", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WorkHourView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete work hour record, please try again.";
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