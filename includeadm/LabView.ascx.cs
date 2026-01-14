using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_LabNameView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
    {
        try {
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
        catch(Exception s)
        {
            lblMessage.Text = "Server error encountered";
            lblMessage.Focus();
        }
    }
 protected void getData()
    {
        try {
            var q = from o in db.LaboratoryNameSubDetails
                    join l in db.LaboratoryNames on o.LaboratoryNameId equals l.LaboratoryNameId
                    orderby o.LaboratoryNameId descending
                    select new
                    {
                        l.LaboratoryName1,
                        o.LaboratoryNameId,
                        l.LaboratoryCategory.LaboratoryCategoryDesc,
                        o.LaboratoryNameSubDetail1,
                        o.MaleRefValue,
                        o.FemaleRefValue,
                        o.ChildRefValue,
                        o.BabyRefValue
                    };
            if (q.Count() > 0)
            {
                ListViewData.DataSource = q;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No Laboratory record found. You will be redirected to Add Lab page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddLab.aspx';</script>");
            }
        }
        catch(Exception c)
        {
            lblMessage.Text = "Unable to contact database server, please try again later";
            lblMessage.Focus();
        }
    }

    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Del" is clicked.

            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteLab(id);
                
                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("LabSubDetailAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    void deleteLab(int id)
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

                var deleteLabtDetails = from details in db.LaboratoryNames
                                        where details.LaboratoryNameId == (id)
                                        select details;
                foreach (var detail in deleteLabtDetails)
                {
                    db.LaboratoryNames.DeleteOnSubmit(detail);
                }

                var au = (from y in db.LaboratoryNames
                          where y.LaboratoryNameId == id
                          select y).SingleOrDefault();

                string LabCatId = au.LaboratoryCategoryId.ToString();
                string LabName = au.LaboratoryName1;
                string LabNameId = au.LaboratoryNameId.ToString();

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "LaboratoryCategoryId, LaboratoryName, LaboratoryNameId";
                oldvalue = LabCatId + ", " + LabName + ", " + LabNameId;
                u.insertAtrail("LaboratoryName", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here

                db.SubmitChanges();
                lblMessage.Text = "Record has been removed from the database.";
                string Message = lblMessage.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Unable to delete selected laboratory record from the database, please try again.";
            lblMessage.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);      
        //rebind List View
        getData();
    }
}