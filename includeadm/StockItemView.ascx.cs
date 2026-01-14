using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_StockItemView : System.Web.UI.UserControl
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
                if (!IsPostBack)
                {
                    getData();
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch(Exception ex)
        {
            string Message = "Error encountered while loading page, you will be redirected to add stock item page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StockItemListAdd.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var p = from w in db.StockItems
                    select new
                    {
                        w.InDate,
                        w.StockItemId,
                        w.Item.ItemName,
                        w.PackSize,
                        w.Qty,
                        w.ModifiedDate,
                        w.Supplier.SupplierName
                    };
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
            }
            else
            {
                string Message = "No stock item record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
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
                Response.Redirect("StockItemAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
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

                var au = (from i in db.StockItems
                          where i.StockItemId == id
                          select i).SingleOrDefault();

                if (au != null)
                {
                    string StockItemId = au.StockItemId.ToString();
                    string ItemNameId = au.ItemNameId.ToString();
                    string Size = au.Size;
                    string PackSize = au.PackSize.ToString();
                    string MinStock = au.MinSckock.ToString();
                    string MaxStock = au.MAxStock.ToString();
                    string InDate = au.InDate;
                    string CompanySupplierId = au.CompanySupplierId.ToString();
                    string Qty = au.Qty.ToString();
                    string InvoiceNumber = au.InvoiceNumber;
                    string UnitCostFromSupplier = au.UnitCostfromSupplier.ToString();
                    string BalanceStockQty = au.BalanceStockQty.ToString();
                    string StockManagerRemark = au.StockManagerRemark;
                    string UnitOfMeasurement = au.UnitofMeasurement;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "StockItemId, ItemNameId, Size, PackSize, MinStock, MaxStock, InDate, CompanySupplierId, Qty, InvoiceNumber, UnitCostFromSupplier, BalanceStockQty, StockManagerRemark, UnitOfMeasurement";
                    oldvalue = StockItemId + ", " + ItemNameId + ", " + Size + ", " + PackSize + ", " + MinStock + ", " + MaxStock + ", " + InDate + ", " + CompanySupplierId + ", " + Qty + ", " + InvoiceNumber + ", " + UnitCostFromSupplier + ", " + BalanceStockQty + ", " + StockManagerRemark + ", " + UnitOfMeasurement;
                    u.insertAtrail("StockItem", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here
                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='staffcategoryView.aspx';</script>");
                    getData();
                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected stock item, please try again.";
            MessageLabel.Focus();
        }
    }
}