using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Data.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

public partial class includeadm_StockItemAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId;
    private string id;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                getData();
            }
        }
        catch(Exception s)
        {
            string Message = "Server returned an error.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StockOnHandV.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var p = from i in db.Items
                    select new
                    {
                        i.ItemName,
                        i.ItemNameId
                    };
            if (p.Count() > 0)
            {
                ddlItem.DataSource = p;
                ddlItem.DataTextField = "ItemName";
                ddlItem.DataValueField = "ItemNameId";
                ddlItem.DataBind();
            }

            var s = from k in db.Suppliers
                    select new
                    {
                        k.SupplierName,
                        k.SupplierId
                    };
            if (s.Count() > 0)
            {
                ddlSup.DataSource = s;
                ddlSup.DataTextField = "SupplierName";
                ddlSup.DataValueField = "SupplierId";
                ddlSup.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.StockItems
                         where a.StockItemId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtInV.Text = o.InvoiceNumber;
                    txtInD.Text = o.InDate;
                    txtPackSize.Text = Convert.ToString(o.PackSize);
                    txtQuan.Text = Convert.ToString(o.Qty);
                    txtStockRemark.Text = o.StockManagerRemark;
                    ddlUnitM.SelectedValue = o.UnitofMeasurement;
                    txtUnitCost.Text = Convert.ToString(o.UnitCostfromSupplier);
                    ddlSup.SelectedValue = Convert.ToString(o.CompanySupplierId);
                    txtBal.Text = Convert.ToString(o.BalanceStockQty);
                    ddlItem.SelectedValue = Convert.ToString(o.ItemNameId);
                    txtMax.Text = Convert.ToString(o.MAxStock);
                    txtSize.Text = o.Size;

                    SubmitButton.Text = "Edit";
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch(Exception ex)
        {
            lblMessage.Text = "Unable to contact database server.";
            lblMessage.Focus();
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if(SubmitButton.Text == "Submit")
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

                    StockItem s = new StockItem();
                    s.InvoiceNumber = txtInV.Text;
                    s.InDate = txtInD.Text;
                    s.PackSize = Convert.ToInt32(txtPackSize.Text);
                    s.Qty = Convert.ToInt32(txtQuan.Text);
                    s.StockManagerRemark = txtStockRemark.Text;
                    s.UnitofMeasurement = ddlUnitM.SelectedValue;
                    s.UnitCostfromSupplier = Convert.ToInt32(txtUnitCost.Text);
                    s.CompanySupplierId = Convert.ToInt32(ddlSup.SelectedValue);
                    s.BalanceStockQty = Convert.ToInt32(txtBal.Text);
                    s.ItemNameId = Convert.ToInt32(ddlItem.SelectedValue);
                    s.MAxStock = Convert.ToInt32(txtMax.Text);
                    s.Size = txtSize.Text;
                    // s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    db.StockItems.InsertOnSubmit(s);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "StockItemId, ItemNameId, Size, PackSize, MinStock, MaxStock, InDate, CompanySupplierId, Qty, InvoiceNumber, UnitCostFromSupplier, BalanceStockQty, StockManagerRemark, UnitOfMeasurement";
                    newvalue = s.StockItemId.ToString() + ", " + s.ItemNameId.ToString() + ", " + s.Size + ", " + s.PackSize.ToString() + ", " + s.MinSckock.ToString() + ", " + s.MAxStock.ToString() + ", " + s.InDate + ", " + s.CompanySupplierId.ToString() + ", " + s.Qty.ToString() + ", " + s.InvoiceNumber + ", " + s.UnitCostfromSupplier.ToString() + ", " + s.BalanceStockQty.ToString() + ", " + s.StockManagerRemark + ", " + s.UnitofMeasurement;
                    u.insertAtrail("StockItem", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    lblMessage.Text = " Record has been saved.";
                    string Message = lblMessage.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StockItemView.aspx';</script>");
                }
            }
            catch(Exception ex)
            {
                lblMessage.Text = "Unable to save record, please try again.";
                lblMessage.Focus();
            }
        }
    }
}