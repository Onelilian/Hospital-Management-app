using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_StockOnhandUpdateuc : System.Web.UI.UserControl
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
                     }).ToList();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                // GridViewData.Visible = true;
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
}