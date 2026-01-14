using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_WardRoomAddUC : System.Web.UI.UserControl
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
                    txtWardCatDesc.Text = getUserName();
                    txtWardCatDesc.ReadOnly = false;
                    loadingDropData();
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
                    var o = (from a in db.wardrooms
                             where a.WardRoomID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtWardCatDesc.Text = o.RoomNumber.ToUpper();
                        ddlWardCategory.SelectedValue = Convert.ToString(o.WardCategoryID);

                        SubmitButton.Text = "Edit";
                        txtWardCatDesc.Enabled = false;
                        txtWardCatDesc.BackColor = Color.White;
                        txtWardCatDesc.CssClass = "form-control";

                        txtWardCatDesc.Enabled = false;
                        txtWardCatDesc.BackColor = Color.White;
                        txtWardCatDesc.CssClass = "form-control";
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

                    wardroom lc = new wardroom();
                    lc.RoomNumber = txtWardCatDesc.Text.ToUpper();
                    lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                    lc.WardCategoryID = Convert.ToInt32(ddlWardCategory.SelectedValue);

                    var q = (from w in db.wardrooms
                             where w.RoomNumber == lc.RoomNumber
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Ward Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.wardrooms.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.WardRoomID.ToString() + ", " + lc.RoomNumber;
                        u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Ward category record has been saved, you will be redirected to view Ward category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WardRoomView.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtWardCatDesc.Text + " laboratory category into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtWardCatDesc.Enabled = true;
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
                        var s = (from a in db.wardrooms
                                 where a.WardRoomID == Convert.ToInt32(id)
                                 select a).SingleOrDefault();

                        var au = (from a in db.wardrooms
                                  where a.WardRoomID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.WardRoomID.ToString();
                        string LabCatDesc = au.RoomNumber;

                        if (s != null)
                        {
                            s.RoomNumber = txtWardCatDesc.Text.ToUpper();
                            s.WardCategoryID = Convert.ToInt32(ddlWardCategory.SelectedValue);
                            s.ModifiedDate = DateTime.UtcNow.AddDays(1);

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = s.WardRoomID.ToString() + ", " + s.RoomNumber;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("Ward Category", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Ward category record has been updated, you will be redirected to view Ward category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WardRoomView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Ward record with " + txtWardCatDesc.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }

    void loadingDropData()
    {
        var a = (from i in db.wardcategories
                 select new
                 {
                     i.WardCategoryDesc,
                     i.WardCategoryid,

                 }).ToList();
        if (a != null)
        {
            ddlWardCategory.DataSource = a;
            ddlWardCategory.DataTextField = "WardCategoryDesc";
            ddlWardCategory.DataValueField = "WardCategoryid";
            ddlWardCategory.DataBind();
            ddlWardCategory.Items.Insert(0, "Select Ward");
        }
    }

    void getDataView()
    {
        try
        {
            var b = from a in db.wardrooms
                    join c in db.wardcategories on a.WardCategoryID equals c.WardCategoryid
                    orderby a.WardRoomID descending
                    select new
                    {
                        a.WardRoomID,
                        WardCategoryID = c.WardCategoryDesc,
                        a.RoomNumber
                    };
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
            }
            else
            {
                //string Message = "No ward Room record found, you will be redirected to add ward page.";
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WardRoomView.aspx';</script>");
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
        //try
        //{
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
                Response.Redirect("WardRoomView.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
        //}
        //catch (Exception ex)
        //{
        //    //
        //}
    }
    void deleteEmployee(int id)
    {
        //try
        //{
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];

            var deleteWard = from details in db.wardrooms
                             where details.WardRoomID == (id)
                             select details;
            foreach (var detail in deleteWard)
            {
                db.wardrooms.DeleteOnSubmit(detail);
                db.SubmitChanges();
            }

            getDataView();

            //var au = (from y in db.wardrooms
            //          where y.WardRoomID == id
            //          select y).SingleOrDefault();

            //string WardId = au.WardRoomID.ToString();
            //string WardName = au.RoomNumber;

            ////go and update audit trail 
            //UserAuditClass u = new UserAuditClass();
            //string fieldname, oldvalue, newvalue;
            //fieldname = oldvalue = newvalue = "";
            ////name & concatinate all the fields here
            //fieldname = "WardId, WardName";
            //oldvalue = WardId + ", " + WardName;
            //u.insertAtrail("Ward", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
            ////audit trail ends here
            //db.SubmitChanges();
            //MessageLabel.Text = "Record has been removed from the database.";
            //string Message = MessageLabel.Text;
            //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='WardRoomView.aspx';</script>");
            //getDataView();
        }
        //}
        //catch (Exception ex)
        //{
        //    MessageLabel.Text = "Unable to delete ward record from the database, please try again.";
        //    MessageLabel.Focus();
        //}
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getDataView();
    }

    protected string getUserName()
    {
        string userNum = string.Empty;

        string AppInitials = "HRN";

        var pa = (from k in db.wardrooms
                  orderby k.WardRoomID descending
                  select k).Take(1).SingleOrDefault();

        if (pa != null)
        {
            //Pull Staff with the highest StaffID Number.
            int stid = db.wardrooms.Max(u => u.WardRoomID);

            int id = 1;
            var us = (from u in db.wardrooms
                      where u.WardRoomID == stid
                      select u).SingleOrDefault();
            if (us != null)
            {
                if (us.RoomNumber.Contains(AppInitials))
                {
                    string SubStringmid = GetLast(us.RoomNumber, 5);
                    int submid = (Convert.ToInt32(SubStringmid) + id);

                    userNum = AppInitials + submid;
                }
            }
        }
        else
        {
            userNum = AppInitials + "10001";
        }

        return userNum;
    }

    public string GetLast(string source, int length)
    {
        if (length >= source.Length)
            return source;
        return source.Substring(source.Length - length);
    }
}