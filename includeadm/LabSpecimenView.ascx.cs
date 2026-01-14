using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_LabSpecimenView : System.Web.UI.UserControl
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
                    getdata();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error.";
            MessageLabel.Focus();
        }
    }

    void getdata()
    {
        try
        {
            var y = from i in db.LaboratorySpecimens
                    orderby i.LabSpecimenId descending
                    select new
                    {
                        i.LaboratorySpecimenDesc,
                        i.LabSpecimenId,
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                MessageLabel.Text = "Specimen record does not exist in the database";
                MessageLabel.Focus();
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Specimen record does not exist in the database";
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
                Response.Redirect("LabSpecimenAdd.aspx?id=" + id);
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
        getdata();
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
               from details in db.LaboratorySpecimens
               where details.LabSpecimenId == (id)
               select details;
                foreach (var detail in deleteItemDetails)
                {
                    db.LaboratorySpecimens.DeleteOnSubmit(detail);
                }

                var au = (from a in db.LaboratorySpecimens
                          where a.LabSpecimenId == id
                          select a).SingleOrDefault();

                string LabSpecimenId = au.LabSpecimenId.ToString();
                string LaboratorySpecimenDesc = au.LaboratorySpecimenDesc;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "LabSpecimenId & LaboratorySpecimenDesc";
                oldvalue = LabSpecimenId + ", " + LaboratorySpecimenDesc;
                u.insertAtrail("LaboratorySpecimen", "Delete", EmployeeNumber, fieldname, oldvalue, newvalue);
                //audit trail ends here

                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabSpecimenView.aspx';</script>");
                getdata();
            }
            
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected lab specimen";
            MessageLabel.Focus();
        }
    }
   
}