using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_SupplierView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId;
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
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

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
            string Message = "Error encountered while loading page, you will be redirected to add stock item page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SupplierAdd.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.Suppliers
                     orderby i.SupplierId descending
                     select new
                     {
                         Name = i.SupplierName,
                         Phone = i.SupplierMobile,
                         i.SupplierAddress,
                         i.RegDate,       
                         i.SupplierId,                
                         i.CreatedDate
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No supplier record found, you will be redirected to add supplier page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SupplierAdd.aspx';</script>");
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
        try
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
                    Response.Redirect("SupplierAdd.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch(Exception ex)
        {
            //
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
               from details in db.Suppliers
               where details.SupplierId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.Suppliers.DeleteOnSubmit(detail);
                }

                var au = (from a in db.Suppliers
                          where a.SupplierId == id
                          select a).SingleOrDefault();

                string SupplierId = au.SupplierId.ToString();
                string SupplierName = au.SupplierName;
                string SupplierAddress = au.SupplierAddress;
                string SupplierMobile = au.SupplierMobile;
                string RegDate = au.RegDate;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "SupplierId, SupplierName, SupplierAddress, SupplierMobile, RegDate";
                oldvalue = SupplierId + ", " + SupplierName + ", " + SupplierAddress + ", " + SupplierMobile + ", " + RegDate;
                u.insertAtrail("Supplier", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SupplierView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete supplier record, please try again.";
            MessageLabel.Focus();
        }
    }
}