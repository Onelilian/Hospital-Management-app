using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_DrugsAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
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
                    if (this.Page.Request["id"] != null)
                    {
                        id = this.Page.Request["id"];
                        var o = (from a in db.Drugs
                                 where a.DrugId.ToString() == id
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtItemName.Text = o.DrugDescription;
                            txtHospPrice.Text = Convert.ToString(o.HospPrice);
                            txtQuantity.Text = Convert.ToString(o.Qty);
                            txtUType.Text = o.UnitType;

                            SubmitButton.Text = "Edit";
                            SubmitButton.CausesValidation = false;
                            ReadOnly();
                        }
                        else
                        {
                            string Message = "Drug record not found in the database, please try again.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                        }
                        
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "The server returned an error.";
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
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

                    Drug d = new Drug();
                    d.DrugDescription = txtItemName.Text.ToUpper();
                    d.HospPrice = Convert.ToDecimal(txtHospPrice.Text);
                    d.Qty = Convert.ToInt32(txtQuantity.Text);
                    d.UnitType = txtUType.Text;
                    d.CreatedBy = EmployeeNumber;
                    d.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var dg = (from i in db.Drugs
                              where i.DrugDescription == txtItemName.Text
                              select i.DrugDescription).SingleOrDefault();
                    if (dg != null)
                    {
                        MessageLabel.Text = "A drug with the same name already exist in the database.";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        db.Drugs.InsertOnSubmit(d);
                        db.SubmitChanges();

                        //Insert Item in the Drugs table if type is Drug  
                        Item i = new Item();

                            var it = (from k in db.Items where k.ItemName == d.DrugDescription select k).SingleOrDefault();
                            if (dg == null)
                            {

                                i.ItemName = d.DrugDescription;
                                i.ItemType = "Drug";

                                if (d.DrugId > 0)
                                {
                                    db.Items.InsertOnSubmit(i);
                                    db.SubmitChanges();
                                }
                            }
                        

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "DrugId, DrugDescription";
                        newvalue = d.DrugId + ", " + d.DrugDescription;
                        u.insertAtrail("Drug", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtItemName.Text + " " + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DrugsView.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert drug record into the database, please try again.";
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            SubmitButton.CausesValidation = true;
            NoReadOnly();
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                if (this.Page.Request["id"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = (string)this.Page.Request["id"];
                        var d = (from a in db.Drugs
                                 where a.DrugId.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.Drugs
                                  where a.DrugId.ToString() == id
                                  select a).SingleOrDefault();

                        string DrugId = au.DrugId.ToString();
                        string DrugDescription = au.DrugDescription;

                        var dg = (from i in db.Drugs
                                  where i.DrugDescription == txtItemName.Text
                                  && i.DrugId != Convert.ToInt32(id)
                                  select i.DrugDescription).SingleOrDefault();
                        if (dg != null)
                        {
                            MessageLabel.Text = "A drug with the same name already exist in the database.";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            d.DrugDescription = txtItemName.Text.ToUpper();
                            d.HospPrice = Convert.ToDecimal(txtHospPrice.Text);
                            d.Qty = Convert.ToInt32(txtQuantity.Text);
                            d.UnitType = txtUType.Text;
                            d.ModifiedBy = EmployeeNumber;
                            d.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                            db.SubmitChanges();

                            //Save Item in the Drugs table if type is Drug  

                            var it = (from k in db.Items where k.ItemName == d.DrugDescription select k).SingleOrDefault();
                            if (dg != null)
                            {

                                it.ItemName = d.DrugDescription;
                                it.ItemType = "Drug";

                                if (d.DrugId > 0)
                                {
                                    db.SubmitChanges();
                                }
                            }

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "DrugId, DrugDescription";
                            newvalue = d.DrugId + ", " + d.DrugDescription;
                            oldvalue = DrugId + ", " + DrugDescription;
                            u.insertAtrail("Drug", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtItemName.Text + " " + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DrugsView.aspx';</script>");
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                MessageLabel.Text = "Unable to update drug record in the database, please try again.";
            }
        }
    }
    protected void ReadOnly()
    {
        txtItemName.Enabled = false;
        txtItemName.CssClass = "form-control";
        txtItemName.BackColor = Color.White;

        txtHospPrice.Enabled = false;
        txtHospPrice.CssClass = "form-control";
        txtHospPrice.BackColor = Color.White;

        txtUType.Enabled = false;
        txtUType.CssClass = "form-control";
        txtUType.BackColor = Color.White;

        txtQuantity.Enabled = false;
        txtQuantity.CssClass = "form-control";
        txtQuantity.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtItemName.Enabled = true;
        txtHospPrice.Enabled = true;
        txtQuantity.Enabled = true;
        txtUType.Enabled = true;
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("DrugsView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Drugsview page not found on the server, please check back later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
}