using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ItemAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            //sname = "Joseph";
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];

            if (!IsPostBack)
            {
                //checkDrugs();
                getData();
            }
        }
        else
        {
            Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
        }
        //}
        //catch (Exception s)
        //{
        //    MessageLabel.Text = "Server returned an error.";
        //    MessageLabel.Focus();
        //}
    }

    protected void checkDrugs()
    {
        var d = (from i in db.Drugs
                 select i).ToList();
        foreach (var m in d)
        {
            //Insert Item in the Drugs table if type is Drug  
            Item i = new Item();

            var it = (from k in db.Items
                      where k.ItemName == m.DrugDescription
                      select k).SingleOrDefault();
            if (it == null)
            {
                i.ItemName = m.DrugDescription;
                i.ItemType = "Drug";

                db.Items.InsertOnSubmit(i);
                db.SubmitChanges();
            }
        }
    }

    protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.Items
                         where a.ItemNameId == Convert.ToInt32(id)
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtItemName.Text = o.ItemName;
                    ddlType.SelectedValue = o.ItemType;
                    SubmitButton.Text = "Edit";
                    txtItemName.Enabled = false;
                    txtItemName.BackColor = Color.White;
                    txtItemName.CssClass = "form-control";
                    ddlType.Enabled = false;
                    ddlType.BackColor = Color.White;
                    ddlType.CssClass = "form-control";
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact server, please try again.";
            MessageLabel.Focus();
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (SubmitButton.Text == "Submit")
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    Item s = new Item();
                    s.ItemName = txtItemName.Text;
                    s.ItemType = ddlType.SelectedValue;
                    s.CreatedBy = sname;
                    s.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                    var chk = (from i in db.Items
                               where i.ItemName.Trim() == txtItemName.Text.Trim()
                               select i.ItemName).SingleOrDefault();
                    if (chk != null)
                    {
                        MessageLabel.Text = "Item with the same name exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.Items.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //Insert Item in the Drugs table if type is Drug  
                        Drug d = new Drug();

                        if (ddlType.SelectedValue == "Drug")
                        {
                            var dg = (from k in db.Drugs 
                                      where k.DrugDescription == s.ItemName
                                      select k).SingleOrDefault();

                            if (dg == null)
                            {
                                d.DrugDescription = s.ItemName;

                                if (s.ItemNameId > 0)
                                {
                                    db.Drugs.InsertOnSubmit(d);
                                    db.SubmitChanges();
                                }
                            }
                        }

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ItemNameId, ItemName, ItemType";
                        newvalue = s.ItemNameId.ToString() + ", " + s.ItemName + ", " + s.ItemType;
                        u.insertAtrail("Item", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "";
                        if (d.DrugId > 0)
                        {
                            Message = txtItemName.Text + " record is saved and has also been added to drug list.";
                        }
                        else
                        {
                            Message = txtItemName.Text + " record is saved.";
                        }

                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='Itemview.aspx';</script>");
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }

            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                txtItemName.Enabled = true;
                ddlType.Enabled = true;
                SubmitButton.CausesValidation = true;
            }
            else if (SubmitButton.Text == "Save")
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

                        id = this.Page.Request["id"];
                        var s = (from a in db.Items
                                 where a.ItemNameId == Convert.ToInt32(id)
                                 select a).SingleOrDefault();
                        var au = (from a in db.Items
                                  where a.ItemNameId == Convert.ToInt32(id)
                                  select a).SingleOrDefault();

                        string itemNameId = au.ItemNameId.ToString();
                        string itemName = au.ItemName;
                        string itemType = au.ItemType;

                        s.ItemName = txtItemName.Text;
                        s.ItemType = ddlType.SelectedValue;

                        var chk = (from i in db.Items
                                   where i.ItemName == txtItemName.Text
                                   select i.ItemName).SingleOrDefault();
                        if (chk != null)
                        {
                            MessageLabel.Text = "Item with the same name exist in the database.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            db.SubmitChanges();

                            //Save Item in the Drugs table if type is Drug  

                            if (ddlType.SelectedValue == "Drug")
                            {
                                var dg = (from k in db.Drugs 
                                          where k.DrugDescription == s.ItemName
                                          select k).SingleOrDefault();
                                if (dg != null)
                                {
                                    dg.DrugDescription = s.ItemName;

                                    if (s.ItemNameId > 0)
                                    {
                                        db.SubmitChanges();
                                    }
                                }
                            }
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            if (itemName != au.ItemName)
                            {
                                fieldname = "ItemNameId, ItemName";
                                newvalue = s.ItemNameId.ToString() + ", " + s.ItemName + ", " + s.ItemType;
                                oldvalue = itemNameId + ", " + itemName + ", " + itemType;
                                u.insertAtrail("Item", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here
                            }

                            MessageLabel.Text = txtItemName.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ItemView.aspx';</script>");
                        }
                    }
                }
                catch (Exception s)
                {
                    MessageLabel.Text = "Unable to update item record, please try again.";
                    MessageLabel.Focus();
                }

            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = s.Message;
        }
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {

        //if (SubmitButton.Text == "Save" || SubmitButton.Text == "Edit")
        //{
        try
        {
            Response.Redirect("ItemView.aspx");
        }
        catch (Exception ex)
        {
            string Message = "Page not found on the server at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
        //}
    }
}
