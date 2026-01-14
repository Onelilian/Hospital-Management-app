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

public partial class scu_stockitemlistAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, StaffCatID, id;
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
                StaffCatID = CookieValue.Values["StaffCatID"];
                
                if (!IsPostBack)
                {
                    if (StaffCatID != "3" && StaffCatID != "7")
                    {
                        string Message = "You do not have the capacity to view this page, you will be redirected to view stock on hand page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StockOnHandV.aspx';</script>");
                    }
                    else
                    {
                        getData();
                    }
                }
            }

        }
        catch(Exception ex)
        {
            //
        }        
    }
    protected void getData()
    {
        var d = from i in db.Staffs
                where i.StaffCatID == 3
                select new
                {
                    Name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                    i.StaffID
                };
        if (d.Count() > 0)
        {
            ddlDoct.DataSource = d;
            ddlDoct.DataTextField = "Name";
            ddlDoct.DataValueField = "StaffID";
            ddlDoct.DataBind();
        }

        if (this.Page.Request["id"] != null)
        {
            //id = this.Page.Request["id"];
            //var o = (from a in db.StockItems
            //         where a.StockItemId.ToString() == id
            //         select a).SingleOrDefault();

            //txtInV.Text = o.InvoiceNumber;
            //txtInD.Text = o.InDate;
            //txtPackSize.Text = Convert.ToString(o.PackSize);
            //txtQuan.Text = Convert.ToString(o.Qty);
            //txtStockRemark.Text = o.StockManagerRemark;
            //ddlUnitM.SelectedValue = o.UnitofMeasurement;
            //txtUnitCost.Text = Convert.ToString(o.UnitCostfromSupplier);
            //ddlSup.SelectedValue = Convert.ToString(o.CompanySupplierId);
            //txtBal.Text = Convert.ToString(o.BalanceStockQty);
            //ddlItem.SelectedValue = Convert.ToString(o.ItemNameId);
            //txtMax.Text = Convert.ToString(o.MAxStock);
            //txtSize.Text = o.Size;

            //SubmitButton.Text = "Edit";
        }
    }
    protected void ContinueButton_Click(object sender, EventArgs e)
    {
        cloth.Visible = true;
        GenerateRows(Convert.ToInt32(ddlclothcat.SelectedValue));
    }

    void GenerateRows(int intRowCout)
    {
        try
        {
            DataRow workRow;
            DataTable workTable = new DataTable();
            workTable.Columns.Add("ddllabcat", typeof(System.String));
            workTable.Columns.Add("ddllabname", typeof(System.String));
            workTable.Columns.Add("ddllabcenter", typeof(System.String));
            workTable.Columns.Add("txtresult", typeof(System.String));
            workTable.Columns.Add("txtremark", typeof(System.String));
            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["ddllabcat"] = string.Empty;
                workRow["ddllabname"] = string.Empty;
                workRow["ddllabcenter"] = string.Empty;
                workRow["txtresult"] = string.Empty;
                workRow["txtremark"] = string.Empty;
                workTable.Rows.Add(workRow);
            }
            gvRecord.DataSource = workTable;
            gvRecord.DataBind();
        }
        catch (Exception a)
        {
            MessageLabel.Text = "Unable to generate rows at this momement, please try again later.";
        }
    }
    protected void gvClotheReceived_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {

            var p = from i in db.Items
                    orderby i.ItemName ascending
                    select new
                    {
                        i.ItemName,
                        i.ItemNameId
                    };
            if (p.Count() > 0)
            {
                DropDownList ddlitem = (e.Item.FindControl("ddlitem") as DropDownList);
                ddlitem.DataSource = p;
                ddlitem.DataTextField = "ItemName";
                ddlitem.DataValueField = "ItemNameId";
                ddlitem.DataBind();
                ddlitem.Items.Insert(0, new ListItem("Please select"));
            }


            var s = from k in db.Suppliers
                    orderby k.SupplierName ascending
                    select new
                    {
                        k.SupplierName,
                        k.SupplierId
                    };

            if (p.Count() > 0)
            {
                DropDownList ddlsuplier = (e.Item.FindControl("ddlsuplier") as DropDownList);
                ddlsuplier.DataSource = s;
                ddlsuplier.DataTextField = "SupplierName";
                ddlsuplier.DataValueField = "SupplierId";
                ddlsuplier.DataBind();
                ddlsuplier.Items.Insert(0, new ListItem("Please select"));
            }
        }
        catch(Exception ex)
        {

        }

    }
    protected void gvRecord_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddlitem = (DropDownList)sender;
        ListViewItem item = (ListViewItem)ddlitem.NamingContainer;

        TextBox txtHospPrice = (TextBox)item.FindControl("txtHospPrice");

        txtHospPrice.ReadOnly = false;

        if (ddlitem.SelectedItem.Text != "Select Item")
        {
            var p = (from d in db.Drugs
                     join i in db.Items on d.DrugDescription equals i.ItemName //used the drug name to fetch the price from drug table
                     where d.DrugDescription == ddlitem.SelectedItem.Text
                     && d.DrugDescription == i.ItemName
                     && i.ItemType == "Drug"
                     select d).SingleOrDefault();

            if (p != null)
            {
                txtHospPrice.Text = Convert.ToString(p.HospPrice);
                txtHospPrice.ReadOnly = true;
                txtHospPrice.BackColor = Color.White;
                txtHospPrice.CssClass = "form-control";
            }
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {

            foreach (ListViewItem gv in gvRecord.Items)
            {
                int itemid = 0;
                DropDownList ddlitem = (DropDownList)gv.FindControl("ddlitem");
                itemid = Convert.ToInt32(ddlitem.SelectedValue);
                int supid = 0;
                DropDownList ddlsuplier = (DropDownList)gv.FindControl("ddlsuplier");
                supid = Convert.ToInt32(ddlsuplier.SelectedValue);

                TextBox ddlmeasure = (TextBox)gv.FindControl("ddlmeasure");
                string measuretype = "";
                measuretype = ddlmeasure.Text;

                TextBox txtinvoice = (TextBox)gv.FindControl("txtinvoice");
                string inv = "";
                inv = txtinvoice.Text;

                TextBox txtHospPrice = (TextBox)gv.FindControl("txtHospPrice");
                string hospPrice = "";
                hospPrice = txtHospPrice.Text;

                TextBox txtsize = (TextBox)gv.FindControl("txtsize");
                string siz = "";
                siz = txtsize.Text;

                TextBox txtpacksize = (TextBox)gv.FindControl("txtpacksize");
                string psiz = "";
                psiz = txtpacksize.Text;

                TextBox txtqty = (TextBox)gv.FindControl("txtqty");
                string qty = "";
                qty = txtqty.Text;

                TextBox txtunitcost = (TextBox)gv.FindControl("txtunitcost");
                string ucost = "";
                ucost = txtunitcost.Text;


                InsertData(itemid, supid, inv, measuretype, siz, psiz, qty, ucost, hospPrice);
            }
            //Response.Redirect("LabtestRequestView.aspx");
        }
        catch (Exception c)
        {

        }
    }

    protected void InsertData(int itemid, int supid, string inv, string measuretype, string siz, string psiz, string qty, string ucost, string hPrice)
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];
            if (SubmitButton.Text == "Submit")
            {
                StockItem s = new StockItem();
                s.InvoiceNumber = inv;
                s.InDate = DateTime.Today.ToString("yyyy-MM-dd");
                s.PackSize = Convert.ToInt32(psiz);
                s.Qty = Convert.ToInt32(qty);
                s.UnitCostfromSupplier = Convert.ToDecimal(ucost);
                s.HospPrice = Convert.ToDecimal(hPrice);
                //  s.StockManagerRemark = txtStockRemark.Text;
                 var ha = (from i in db.StockOnHands
                           where i.ItemId == itemid
                         select i).SingleOrDefault();
                if (ha != null)
                {
                    if (ha.QtyOnHand > 0)
                s.BalanceStockQty = Convert.ToInt32(ha.QtyOnHand);
                }
                s.UnitofMeasurement = measuretype;
                // s.UnitCostfromSupplier = Convert.ToInt32(txtUnitCost.Text);
                s.CompanySupplierId = Convert.ToInt32(supid);
                s.ItemNameId = itemid; // Convert.ToInt32(ddlItem.SelectedValue);
                //s.MAxStock = Convert.ToInt32(txtMax.Text);
                s.Size = siz; // txtSize.Text;
                s.CreatedBy = Convert.ToInt32(ddlDoct.SelectedValue);
                s.StockManagerRemark = ddlDoct.SelectedItem.Text;
                s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");


                db.StockItems.InsertOnSubmit(s);
                db.SubmitChanges();
                //go and update stockonHand record
                var h = (from i in db.StockOnHands
                         where i.ItemId == s.ItemNameId
                         select i).SingleOrDefault();
                if (h != null)
                {
                    int qtyonhan = Convert.ToInt32(h.QtyOnHand);

                    h.QtyOnHand = qtyonhan  + s.Qty;
                    h.LastModifieDate = s.CreatedDate;
                    h.StaffUpdatedLast = s.CreatedBy;
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "StockOnHandId, ItemId, QtyOnHand, LastModifiedDate, ReOrderLevel, StaffUpdatedLast";
                    newvalue = h.StockOnHandId.ToString() + ", " + h.ItemId.ToString() + ", " + h.QtyOnHand.ToString() + ", " + h.LastModifieDate + ", " + h.ReOrderLevel.ToString() + ", " + h.StaffUpdatedLast.ToString();
                    u.insertAtrail("StockOnHand", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    if (s.StockItemId > 0)
                    {
                        string Message = "Item inserted with invoice number: " + inv;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/StockOnHandV.aspx';</script>");
                    }
                }
                else
                {
                    StockOnHand o = new StockOnHand();
                    o.ItemId = s.ItemNameId;
                    o.QtyOnHand = s.Qty;
                    o.ReOrderLevel = 5;
                    o.LastModifieDate = s.CreatedDate;
                    o.StaffUpdatedLast = s.CreatedBy;
                    db.StockOnHands.InsertOnSubmit(o);
                    db.SubmitChanges();
                    if (s.StockItemId > 0)
                    {
                        string Message = "Item inserted with invoice number: " + inv;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/StockOnHandV.aspx';</script>");
                    }
                }

            }
        }
    }
}