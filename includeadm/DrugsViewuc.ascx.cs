using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_DrugsView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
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

                if (!IsPostBack)
                {
                    getData();
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
            }
    }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error.";
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.Drugs
                     orderby i.DrugDescription descending
                     select new
                     {
                         i.DrugId,
                         DrugDescription = i.DrugDescription.ToUpper(),
                         HospPrice = string.Format("{0:N}", i.HospPrice),
                         i.CreatedDate
                     }).Take(100).ToList();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;

                foreach (ListViewItem lv in GridViewData.Items)
                {
                    LinkButton imgBtnEdit = (LinkButton)lv.FindControl("imgBtnEdit");
                    ImageButton imgBtnDelete = (ImageButton)lv.FindControl("imgBtnDelete");

                    if (Convert.ToInt32(RoleId) > 1)
                    {
                        imgBtnEdit.Enabled = false;
                        imgBtnDelete.Enabled = false;
                    }
                }
            }
            else
            {
                string Message = "No drug record found in the database, you will be redirected to the add drug page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DrugsAdd.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server at this moment.";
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
                Response.Redirect("DrugsAdd.aspx?id=" + id);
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
               from details in db.Drugs
               where details.DrugId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.Drugs.DeleteOnSubmit(detail);
                }

                var au = (from i in db.Drugs
                          where i.DrugId == id
                          select i).SingleOrDefault();
                if (au != null)
                {
                    string DrugId = au.DrugId.ToString();
                    string DrugDescription = au.DrugDescription;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "DrugId, DrugDescription";
                    oldvalue = DrugId + ", " + DrugDescription;
                    u.insertAtrail("Drug", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    string Message = "Record has been removed from the database.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DrugsView.aspx';</script>");
                }
                getData();
            }

        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected drug record, please try again.";
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            string StaffID = Request.Form[hfStaffId.UniqueID];

            var p = (from i in db.Drugs
                     where i.DrugId == Int32.Parse(StaffID)
                     select new
                     {
                         i.DrugId,
                         DrugDescription = i.DrugDescription.ToUpper(),
                         HospPrice = string.Format("{0:N}", i.HospPrice),
                         i.CreatedDate
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;

                foreach (ListViewItem lv in GridViewData.Items)
                {
                    LinkButton imgBtnEdit = (LinkButton)lv.FindControl("imgBtnEdit");
                    ImageButton imgBtnDelete = (ImageButton)lv.FindControl("imgBtnDelete");

                    if (Convert.ToInt32(RoleId) > 1)
                    {
                        imgBtnEdit.Enabled = false;
                        imgBtnDelete.Enabled = false;
                    }
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
        }
    }
}