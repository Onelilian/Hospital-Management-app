using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_SupplierAdd : System.Web.UI.UserControl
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
                        var o = (from a in db.Suppliers
                                 where a.SupplierId.ToString() == id
                                 select a).SingleOrDefault();

                        txtAdd.Text = o.SupplierAddress;
                        txtSupM.Text = o.SupplierMobile;
                        txtsupN.Text = o.SupplierName;
                        txtReg.Text = o.RegDate;

                        SubmitButton.Text = "Edit";
                        Readonly();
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
            string Message = "Server encountered an error while loading page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SupplierView.aspx';</script>");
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

                    Supplier s = new Supplier();
                    s.SupplierAddress = txtAdd.Text;
                    s.SupplierMobile = txtSupM.Text;
                    s.SupplierName = txtsupN.Text;
                    s.RegDate = txtReg.Text;
                    s.CreatedBy = sname;
                    s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    var m = (from i in db.Suppliers
                             where i.SupplierName == txtsupN.Text
                             && i.SupplierMobile == txtSupM.Text
                             select i).SingleOrDefault();
                    if (m != null)
                    {
                        MessageLabel.Text = "Supplier with the same name and phone number record exist!";
                        MessageLabel.Focus();
                    }
                    else
                    { 
                        db.Suppliers.InsertOnSubmit(s);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "SupplierId, SupplierName, SupplierAddress, SupplierMobile, RegDate";
                        newvalue = s.SupplierId.ToString() + ", " + s.SupplierName + ", " + s.SupplierAddress + ", " + s.SupplierMobile + ", " + s.RegDate;
                        u.insertAtrail("Supplier", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtsupN.Text + " record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SupplierView.aspx';</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to save supplier record, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
            SubmitButton.CausesValidation = true;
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
                        var s = (from a in db.Suppliers
                                 where a.SupplierId.ToString() == id
                                 select a).SingleOrDefault();

                        var au = (from a in db.Suppliers
                                  where a.SupplierId.ToString() == id
                                  select a).SingleOrDefault();

                        string SupplierId = au.SupplierId.ToString();
                        string SupplierName = au.SupplierName;
                        string SupplierAddress = au.SupplierAddress;
                        string SupplierMobile = au.SupplierMobile;
                        string RegDate = au.RegDate;

                        s.SupplierAddress = txtAdd.Text;
                        s.SupplierMobile = txtSupM.Text;
                        s.SupplierName = txtsupN.Text;
                        s.RegDate = txtReg.Text;
                        s.ModifiedBy = sname;
                        s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        var m = (from i in db.Suppliers
                                 where i.SupplierName == txtsupN.Text
                                 && i.SupplierMobile == txtSupM.Text
                                 select i).SingleOrDefault();
                        if (m != null)
                        {
                            MessageLabel.Text = "Supplier with the same name and phone number record exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "SupplierId, SupplierName, SupplierAddress, SupplierMobile, RegDate";
                            newvalue = s.SupplierId.ToString() + ", " + s.SupplierName + ", " + s.SupplierAddress + ", " + s.SupplierMobile + ", " + s.RegDate;
                            oldvalue = SupplierId + ", " + SupplierName + ", " + SupplierAddress + ", " + SupplierMobile + ", " + RegDate;
                            u.insertAtrail("Supplier", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = txtsupN.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='SupplierView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update supplier record, please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected void Readonly()
    {
        txtAdd.ReadOnly = true;
        txtAdd.CssClass = "form-control";
        txtAdd.BackColor = Color.White;

        txtReg.ReadOnly = true;
        txtReg.CssClass = "form-control";
        txtReg.BackColor = Color.White;

        txtsupN.ReadOnly = true;
        txtsupN.CssClass = "form-control";
        txtsupN.BackColor = Color.White;

        txtSupM.ReadOnly = true;
        txtSupM.CssClass = "form-control";
        txtSupM.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtAdd.ReadOnly = false;
        txtReg.ReadOnly = false;
        txtsupN.ReadOnly = false;
        txtSupM.ReadOnly = false;
    }
}