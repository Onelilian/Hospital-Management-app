using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_BillingTypeAdd : System.Web.UI.UserControl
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

                    getData();
                    getRecord();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
    }
    protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.BillingTypes
                         where a.BillingTypeId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtFDesc.Text = o.BillingTypeDesc;

                    SubmitButton.Text = "Edit";

                    txtFDesc.ReadOnly = true;
                    txtFDesc.BackColor = Color.White;
                }
                else
                {
                    MessageLabel.Text = "Selected billing type record does not exist in the database.";
                }
            }
        }
        catch(Exception s)
        {
            //MessageLabel.Text = "A server error occured that wasn't handled by the application.";
        }
    }

    void getRecord()
    {
        try
        {
            var y = from i in db.BillingTypes
                    select new
                    {
                        i.BillingTypeDesc,
                        i.BillingTypeId,
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                MessageLabel.Text = "No billing type record found!";
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            BillingType s = new BillingType();
            s.BillingTypeDesc = txtFDesc.Text;
            //  s.CreatedBy = sname;
            //  s.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
            try
            {
                var b = (from bt in db.BillingTypes
                         where bt.BillingTypeDesc == txtFDesc.Text
                         select bt).SingleOrDefault();
                if (b != null)
                {
                    MessageLabel.Text = txtFDesc.Text + " billing type record already exist in the database";
                    MessageLabel.Focus();
                }
                else
                {
                    db.BillingTypes.InsertOnSubmit(s);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "BillingTypeId, BillingTypeDesc";
                    newvalue = s.BillingTypeId.ToString() + "  " + s.BillingTypeDesc;
                    u.insertAtrail("BillingType", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    MessageLabel.Text = txtFDesc.Text + " record is saved.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BillingTypeAdd.aspx';</script>");
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Billing type record NOT inserted into the database, please try again.";
                MessageLabel.Focus();
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtFDesc.ReadOnly = false;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                if (this.Page.Request["id"] != null)
                {
                    id = (string)this.Page.Request["id"];
                    var s = (from a in db.BillingTypes
                             where a.BillingTypeId.ToString() == id
                             select a).SingleOrDefault();
                    var au = (from a in db.BillingTypes
                              where a.BillingTypeId.ToString() == id
                              select a).SingleOrDefault();
                    string prevValue = au.BillingTypeDesc;

                    //check if the entered billing type desc exist in the database
                    var b = (from bt in db.BillingTypes
                             where bt.BillingTypeDesc == txtFDesc.Text
                             select bt).SingleOrDefault();
                    if (b != null)
                    {
                        MessageLabel.Text = txtFDesc.Text + " billing type record already exist in the database";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        //desc does not exist in the databse, hence update
                        s.BillingTypeDesc = txtFDesc.Text;
                        //s.ModifiedBy = sname;
                        //s.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        if (prevValue != s.BillingTypeDesc)
                        {
                            fieldname = "BillingTypeDesc";
                            newvalue = s.BillingTypeDesc;
                            oldvalue = au.BillingTypeDesc;
                        }
                        u.insertAtrail("BillingType", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = txtFDesc.Text + " record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BillingTypeAdd.aspx';</script>");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Billing type record NOT updated, please try again.";
                MessageLabel.Focus();
            }
        }

    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("BillingTypeAdd.aspx");
        }
        catch(Exception s)
        {
            string Message = "BillingTypeAdd page not found.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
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
                Response.Redirect("BillingTypeAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }

    void deleteEmployee(int id)
    {
        try
        {
            var deleteItemDetails =
               from details in db.BillingTypes
               where details.BillingTypeId == (id)
               select details;

            var au = (from a in db.BillingTypes
                      where a.BillingTypeId == id
                      select a).SingleOrDefault();
            if (au != null)
            {
                string prevValue = au.BillingTypeDesc;
            }
            foreach (var detail in deleteItemDetails)
            {
                db.BillingTypes.DeleteOnSubmit(detail);
            }

            //go and update audit trail 
            UserAuditClass u = new UserAuditClass();
            string fieldname, oldvalue, newvalue;
            fieldname = oldvalue = newvalue = "";
            //name & concatinate all the fields here

            fieldname = "BillingTypeDesc";
            oldvalue = au.BillingTypeDesc;
            u.insertAtrail("BillingType", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
            //audit trail ends here

            db.SubmitChanges();
            MessageLabel.Text = "Record has been removed from the database.";
            string Message = MessageLabel.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BillingTypeAdd.aspx';</script>");
            getData();
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete bill type record, please try again.";
        }
    }
}