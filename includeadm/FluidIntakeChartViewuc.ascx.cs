using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_FluidIntakeChartView : System.Web.UI.UserControl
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
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error.";
            MessageLabel.Focus();
        }
    }
    protected void getdata()
    {
        try
        {
            var y = from i in db.FluidIntakeCharts
                    join pt in db.Patients on i.PatientId equals pt.PatientId
                    orderby i.FluidId descending
                    select new
                    {
                        i.FluidId,
                        FluidTypeId = i.FluidType.Description,
                        i.FluidTime,
                        PatientId = getPatientName(pt.PatientId),
                        i.VolumeInTake,
                        i.VolumeInOutput,
                        i.Remark
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No fluid intake record found, you will be redirected to add fluid intake record.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidIntakeChartAdd.aspx';</script>");
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Unable to contact database, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 join k in db.FluidIntakeCharts on i.PatientId equals k.PatientId
                 where k.FluidId == id
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(p.MidleName))
        {
            sname = p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else if (!string.IsNullOrEmpty(p.Title))
        {
            sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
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
                Response.Redirect("FluidIntakeChartAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        try
        {
            //set current page startindex, max rows and rebind to false
            DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
            grid1.Visible = true;
            //rebind List View
            getdata();
        }
        catch(Exception ex)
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

                 var deleteItemDetails =
               from details in db.FluidIntakeCharts
               where details.FluidId == (id)
               select details;
                 foreach (var detail in deleteItemDetails)
                 {
                     db.FluidIntakeCharts.DeleteOnSubmit(detail);
                 }

                 var au = (from i in db.FluidIntakeCharts
                           where i.FluidId == id
                           select i).SingleOrDefault();

                 if (au != null)
                 {
                     string FluidId = au.FluidId.ToString();
                     string FluidTypeId = au.FluidTypeId.ToString();
                     string FluidTime = au.FluidTime;
                     string NurseId = au.NurseId.ToString();
                     string PatientId = au.PatientId.ToString();
                     string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                     string VolumeInTake = au.VolumeInTake;
                     string VolumeInOutput = au.VolumeInOutput;
                     string Remark = au.Remark;

                     //go and update audit trail 
                     UserAuditClass u = new UserAuditClass();
                     string fieldname, oldvalue, newvalue;
                     fieldname = oldvalue = newvalue = "";
                     //name & concatinate all the fields here
                     fieldname = "FluidId, FluidTypeId, FluidTime, NurseId, PatientId, PatientVisitRecordId, VolumeInTake, VolumeInOutput, Remark";
                     oldvalue = FluidId + ", " + FluidTypeId + ", " + FluidTime + ", " + NurseId + ", " + PatientId + ", " + PatientVisitRecordId + ", " + VolumeInTake + ", " + VolumeInOutput + ", " + Remark;
                     u.insertAtrail("FluidIntakeChart", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                     //audit trail ends here
                 }
                 db.SubmitChanges();
                 getdata();
             }
            
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected record. ";
            MessageLabel.Focus();
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var y = from i in db.FluidIntakeCharts
                    join pt in db.Patients on i.PatientId equals pt.PatientId
                    where i.PatientId == StaffID
                    orderby i.FluidId descending
                    select new
                    {
                        i.FluidId,
                        FluidTypeId = i.FluidType.Description,
                        i.FluidTime,
                        PatientId = getPatientName(pt.PatientId),
                        i.VolumeInTake,
                        i.VolumeInOutput,
                        i.Remark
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
                    //txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                GridViewData.DataSource = null;
                GridViewData.DataBind();
                grid1.Visible = false;
                MessageLabel.Text = "No record found matching your search.";
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
        }
    }
}