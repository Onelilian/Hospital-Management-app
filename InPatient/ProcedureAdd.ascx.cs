using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_ProcedureAdd : System.Web.UI.UserControl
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

                    getdata();
                    getDataView();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error";
            MessageLabel.Focus();
        }
    }
    protected void getdata()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                if (id != null)
                {
                    var o = (from a in db.tblProcedures
                             where a.ProcedureID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtProcedureName.Text = o.ProcedureName.ToUpper();
                        txtProcedureAmount.Text = Convert.ToString(o.ProcedureAmount);

                        SubmitButton.Text = "Edit";
                        txtProcedureName.Enabled = false;
                        txtProcedureName.BackColor = Color.White;
                        txtProcedureName.CssClass = "form-control";

                        txtProcedureAmount.Enabled = false;
                        txtProcedureAmount.BackColor = Color.White;
                        txtProcedureAmount.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Ward category record not found.";
                        MessageLabel.Focus();
                    }

                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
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

                    tblProcedure lc = new tblProcedure();
                    lc.ProcedureName = txtProcedureName.Text.ToUpper();
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                    lc.ProcedureAmount = Convert.ToDecimal(txtProcedureAmount.Text);

                    var q = (from w in db.tblProcedures
                             where w.ProcedureName == txtProcedureName.Text
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Procedure Name with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.tblProcedures.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.ProcedureID.ToString() + ", " + lc.ProcedureName;
                        u.insertAtrail("Procedure Name", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Procedure Name record has been saved, you will be redirected to view Ward category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ProcedureView.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtProcedureName.Text + " laboratory category into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtProcedureName.Enabled = true;
            txtProcedureAmount.Enabled = true;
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
                        var s = (from a in db.tblProcedures
                                 where a.ProcedureID.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.tblProcedures
                                  where a.ProcedureID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.ProcedureID.ToString();
                        string LabCatDesc = au.ProcedureName;

                        var q = (from w in db.tblProcedures
                                 where w.ProcedureName == txtProcedureName.Text
                                 && w.ProcedureID != Convert.ToInt32(id)
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Ward Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {

                            s.ProcedureName = txtProcedureName.Text.ToUpper();
                            s.CreatedDate = DateTime.UtcNow.AddDays(1);
                            s.ProcedureAmount = Convert.ToDecimal(txtProcedureAmount.Text);


                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = s.ProcedureID.ToString() + ", " + s.ProcedureName;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("Procedure Name", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Procedure Name record has been updated, you will be redirected to view Ward category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ProcedureView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Procedure record with " + txtProcedureName.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }

    void getDataView()
    {
        try
        {
            var b = (from a in db.tblProcedures
                     orderby a.ProcedureID descending
                     select new
                     {
                         a.ProcedureID,
                         a.ProcedureName,
                         ProcedureAmount = string.Format("{0:N}", a.ProcedureAmount)
                     }).ToList();
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No ward record found, you will be redirected to add ward page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWard.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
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
                    Response.Redirect("ProcedureView.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch (Exception ex)
        {
            //
        }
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

                var deleteWard = from details in db.tblProcedures
                                 where details.ProcedureID == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.tblProcedures.DeleteOnSubmit(detail);
                }

                var au = (from y in db.tblProcedures
                          where y.ProcedureID == id
                          select y).SingleOrDefault();

                string WardId = au.ProcedureID.ToString();
                string WardName = au.ProcedureName;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "ProcedureID, ProcedureName";
                oldvalue = WardId + ", " + WardName;
                u.insertAtrail("Ward", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ProcedureView.aspx';</script>");
                getDataView();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete Procedure record from the database, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getDataView();
    }
}