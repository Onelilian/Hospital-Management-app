using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ClearanceView : System.Web.UI.UserControl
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
                    getdata();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    txtname.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error, please try again later.";
        }
    }
    protected void getdata()
    {
        try
        {
            var y = from i in db.PatientClearances
                    orderby i.PatientClearanceId descending
                    select new
                    {
                        i.PatientClearanceId,
                        i.ClearanceReason1,
                        i.ClearanceReason2,
                        i.DateCleared,
                        PatientId = i.Patient.FirstName + " " + i.Patient.LastName,
                        i.Status,
                        staff = i.Staff.FirstName + " " + i.Staff.LastName
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No clearance record found! You will be redirected to clearance add page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ClearanceAdd.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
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
                Response.Redirect("ClearanceAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getdata();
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

                var deleteItemDetails =
              from details in db.PatientClearances
              where details.PatientClearanceId == (id)
              select details;
                foreach (var detail in deleteItemDetails)
                {
                    db.PatientClearances.DeleteOnSubmit(detail);
                }

                var au = (from i in db.PatientClearances
                          where i.PatientClearanceId == id
                          select i).SingleOrDefault();

                if (au != null)
                {
                    string PatientClearanceId = au.PatientClearanceId.ToString();
                    string Status = au.Status;
                    string ClearanceReason1 = au.ClearanceReason1;
                    string ClearanceReason2 = au.ClearanceReason2;
                    string ClearedBy = au.ClearedBy.ToString();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "PatientClearanceId, Status, ClearanceReason1, ClearanceReason2, ClearedBy";
                    oldvalue = PatientClearanceId + ", " + Status + ", " + ClearanceReason1 + ", " + ClearanceReason2 + ", " + ClearedBy;
                    u.insertAtrail("PatientClearance", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ClearanceView.aspx';</script>");
                }

                getdata();
            }

        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to deleted selected clearance record, please try again later.";
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var y = from i in db.PatientClearances
                    where i.Patient.PatientId == StaffID
                    select new
                    {
                        i.PatientClearanceId,
                        i.ClearanceReason1,
                        i.ClearanceReason2,
                        i.DateCleared,
                        PatientId = i.Patient.FirstName + " " + i.Patient.LastName,
                        i.Status,
                        staff = i.Staff.FirstName + " " + i.Staff.LastName
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
                MessageLabel.Text = "";
                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                    txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
                else
                {
                    MessageLabel.Text = "No patient found with the supplied name, please verify that the name exist.";
                }
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
        }
    }
}