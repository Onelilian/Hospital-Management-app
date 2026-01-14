using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_StockItemView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string id;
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
                    getData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Error encountered while loading page, you will be redirected to add stock item page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StockItemListAdd.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from w in db.StockOnHands
                     orderby w.Item.ItemName ascending
                     select new
                     {
                         ItemName = w.Item.ItemName.ToUpper(),
                         Qty = w.QtyOnHand,
                         StaffName = w.Staff.FirstName + " " + w.Staff.LastName,
                         w.LastModifieDate,
                         w.ReOrderLevel
                     }).Take(100).ToList();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
            }
            else
            {
                string Message = "No stock on hand record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {

    }

    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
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
               from details in db.StockItems
               where details.StockItemId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.StockItems.DeleteOnSubmit(detail);
                }

                var au = (from i in db.StockOnHands
                          where i.StockOnHandId == id
                          select i).SingleOrDefault();

                if (au != null)
                {
                    string StockOnHandId = au.StockOnHandId.ToString();
                    string ItemId = au.ItemId.ToString();
                    string QtyOnHand = au.QtyOnHand.ToString();
                    string LastModifiedDate = au.LastModifieDate;
                    string ReOrderLevel = au.ReOrderLevel.ToString();
                    string StaffUpdatedLast = au.StaffUpdatedLast.ToString();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "StockOnHandId, ItemId, QtyOnHand, LastModifiedDate, ReOrderLevel, StaffUpdatedLast";
                    oldvalue = StockOnHandId + ", " + ItemId + ", " + QtyOnHand + ", " + LastModifiedDate + ", " + ReOrderLevel + ", " + StaffUpdatedLast;
                    u.insertAtrail("StockOnHand", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here
                    db.SubmitChanges();
                    getData();
                }
            }


        }
        catch (Exception ex)
        {
            MessageLabel.Text = ex.Message.ToString();
        }
    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string itmNameId = Request.Form[hfStaffId.UniqueID];

            var p = (from w in db.StockOnHands
                     where w.ItemId == Int32.Parse(itmNameId)
                     select new
                     {
                         ItemName = w.Item.ItemName.ToUpper(),
                         Qty = w.QtyOnHand,
                         StaffName = w.Staff.FirstName + " " + w.Staff.LastName,
                         w.LastModifieDate,
                         w.ReOrderLevel
                     }).Take(1).ToList();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
        }
    }
}