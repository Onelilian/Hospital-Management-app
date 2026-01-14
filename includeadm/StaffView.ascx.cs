using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_StaffView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];
    private string EmployeeNumber, sname, RoleDesc, RoleId;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                if (!IsPostBack)
                    getData();
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = s.Message;
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.Staffs
                     orderby i.StaffID descending
                     select new
                     {
                         Name = i.LastName + " " + i.FirstName,
                         Phone = i.Mobile,
                         i.Address,
                         i.DOB,
                         i.StaffNumber,
                         i.Email,
                         i.StaffCategory.StaffCatDescr,
                         i.Gender,
                         i.StaffID,
                         i.Position
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();

                foreach (ListViewItem lv in GridViewData.Items)
                {
                    LinkButton imgBtnDelete = (LinkButton)lv.FindControl("imgBtnDelete");

                    if (EmployeeNumber == "fma" || EmployeeNumber == "AAdmin")
                        imgBtnDelete.Visible = true;
                    else
                        imgBtnDelete.Visible = false;
                }
            }
            else
            {
                string Message = "No staff record found, you will be redirected to add staff record.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffAdd.aspx';</script>");
            }

        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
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
                Response.Redirect("StaffAdd.aspx?id=" + id);

                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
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
               from details in db.Staffs
               where details.StaffID == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    try
                    {
                        db.Staffs.DeleteOnSubmit(detail);
                    }
                    catch (Exception)
                    {
                        MessageLabel.Text = "Unable to delete staff record from the database, please try again.";
                    }
                }

                var au = (from a in db.Staffs
                          where a.StaffID == id
                          select a).SingleOrDefault();

                string StaffId = au.StaffID.ToString();
                string FirstName = au.FirstName;
                string LastName = au.LastName;
                string Email = au.Email;
                string Gender = au.Gender;
                string DOB = au.DOB;
                string StaffNumber = au.StaffNumber;
                string StaffCatId = au.StaffCatID.ToString();
                string Mobile = au.Mobile;
                string Address = au.Address;
                string Password = au.Password;
                string RoleID = au.RoleId.ToString();
                string Status = au.Status;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "StaffId, FirstName, LastName, Email, Gender, DOB, StaffNumber, StaffCatId, Mobile, Address, Password, RoleId, Status";
                oldvalue = StaffId + ", " + FirstName + ", " + LastName + ", " + Email + ", " + Gender + ", " + DOB + ", " + StaffNumber + ", " + StaffCatId + ", " + Mobile + ", " + Address + ", " + Password + ", " + RoleID + ", " + Status;
                u.insertAtrail("Staff", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            //MessageLabel.Text = ex.Message.ToString();
            //MessageLabel.Text = "Unable to delete selected staff record";
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            string StafId = Request.Form[hfStaffId.UniqueID];

            var p = (from i in db.Staffs
                     where i.StaffID.ToString() == StafId
                     select new
                     {
                         Name = i.FirstName + " " + i.LastName,
                         Phone = i.Mobile,
                         i.Address,
                         i.DOB,
                         i.StaffNumber,
                         i.Email,
                         i.StaffCategory.StaffCatDescr,
                         i.Gender,
                         i.StaffID
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();

                foreach (ListViewItem lv in GridViewData.Items)
                {
                    LinkButton imgBtnDelete = (LinkButton)lv.FindControl("imgBtnDelete");

                    if (EmployeeNumber == "fma" || EmployeeNumber == "AAdmin")
                        imgBtnDelete.Visible = true;
                    else
                        imgBtnDelete.Visible = false;
                }
            }
            else
            {
                MessageLabel.Text = "Staff with the supplied name does not exist in the database, please try another name.";
                MessageLabel.Focus();
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Please verify that the name entered is a valid staff name.";
            MessageLabel.Focus();
        }
    }

    protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlOptions.SelectedValue == "Add Staff Category")
            Response.Redirect("/bcu/StaffcatAdd");
        else if (ddlOptions.SelectedValue == "Create New Staff")
            Response.Redirect("/bcu/StaffAdd");
    }
}