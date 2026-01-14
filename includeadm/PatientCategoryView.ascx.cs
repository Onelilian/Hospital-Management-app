using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PateintCategoryView : System.Web.UI.UserControl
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
        catch(Exception ex)
        {
            MessageLabel.Text = "Server returned an error.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var y = from i in db.PatientCategories
                    select new
                    {
                        i.Description,
                        i.PatientCatId
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No patient category record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch(Exception s)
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
                Response.Redirect("PatientCategoryAdd.aspx?id=" + id);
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
               from details in db.PatientCategories
               where details.PatientCatId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.PatientCategories.DeleteOnSubmit(detail);
                }

                var au = (from a in db.PatientCategories
                          where a.PatientCatId == id
                          select a).SingleOrDefault();

                string PatientCatId = au.PatientCatId.ToString();
                string Description = au.Description;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "PatientCatId, Description";
                oldvalue = PatientCatId + ", " + Description;
                u.insertAtrail("PatientCategory", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here

                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientCategoryView.aspx';</script>");
                getData();
            }

        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected patient category record, please try again later.";
            MessageLabel.Focus();
        }
    }
   
}