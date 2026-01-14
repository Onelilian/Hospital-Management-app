using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class include_StaffAttendanceAnalysis : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    //String myconnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;

    SqlConnection con;
    SqlDataAdapter adapter;
    SqlCommand cmd;
    private string passid;
    string logtime;
    public string getname(string id)
    {
        string fl = "";
        if (id == null)
        {
            fl = null;
        }
        else
        {
            var u = (from i in db.Staffs
                     where i.StaffNumber == id
                     select i).SingleOrDefault();
            if (u != null)
            {
                fl = u.FirstName + " " + u.LastName;
            }

        }
        return fl;
    }

    public string getStatus(int id)
    {
        string status = "";
                 var u = (from i in db.StaffAttendances
                     where i.AttendanceStatus == id
                     select i).SingleOrDefault();
            if (u != null)
            {
                if (id == 1)
                {
                    status = "Present";
                }
                else
                {
                    status = "Absent";
                }
            }

       
        return status;
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        
        try
        {
            if (!IsPostBack)
            {
                getData();
                
            }
        }
        catch (Exception c)
        {
            
        }

    }


    //========= Edit,Delete buttons inside ListView.
    protected void StaffAttendanceGridView_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        //====== Here we use switch state to distinguish which link button is clicked based 
        //====== on command name supplied to the link button.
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
            Response.Redirect("Attendancemark.aspx?passid=" + id);

                //=== we will store id into hiddenfield so that we can use it later during update process.
                hfSelectedRecord.Value = id.ToString();

                break;
        }
    }

    //===== Method to delete employee from database.
    void deleteEmployee(int id)
    {
        try
        {
            var deleteStudentDetails =
               from details in db.StaffAttendances
               where details.StaffAttendanceId == (id)
               select details;
            foreach (var detail in deleteStudentDetails)
            {
                db.StaffAttendances.DeleteOnSubmit(detail);
            }

            db.SubmitChanges();
            //string MessageLabel = StaffAttendanceGridView.Items.DataItem.ToString() + " has been removed from the database.";
            //Response.Redirect("StaffDelegationView.aspx");


        }
        catch (Exception ex)
        {
           // string MessageLabel = ex.Message.ToString();
        }
    }


    protected void studentGridViewProfile_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getData(); 
        grid1.Visible = true;
        //rebind List View

    }

  

    protected void Submit(object sender, EventArgs e)
    {
        string StaffName = Request.Form[txtSearch.UniqueID];
        string StaffID = Request.Form[hfStaffId.UniqueID];

        StaffAttendanceGridView.DataSource = null;
        StaffAttendanceGridView.DataBind();

        try
        {
                var ds = from s in db.Staffs
                        from i in db.StaffAttendances
                        where s.StaffNumber == i.ICNO && 
                              s.StaffID == Int32.Parse(StaffID)
                        orderby i.AttendanceDate ascending
                        select new
                       {
                           i.StaffAttendanceId,
                           StaffName = s.FirstName + " " + s.LastName,
                           AttendanceDate = i.AttendanceDate,
                           i.AttendanceDay,
                           i.TimeIn,
                           i.StaffID,
                           i.TimeOut, //Evening Time - Signout
                          // AttendanceStatus = getStatus(Convert.ToInt32(i.AttendanceStatus)),
                           i.AttendanceStatus,
                           i.Comment,
                           //AfternoonCheckBy = getname(i.PassAfterNoonCheckPerson),
                          
                          // Location = i.Location.LocationName

                       };

                if (ds.Count() > 0)
                {
                    StaffAttendanceGridView.DataSource = ds;
                    StaffAttendanceGridView.DataBind();

                    //gettotal();

                    grid1.Visible = true;

                }
                else
                {
                    //

                }

            
        }
        catch (Exception c)
        {
           
        }

    }

    protected void getData()
    {
        var ds = (from i in db.StaffAttendances
                 join u in db.Staffs on i.ICNO equals u.StaffNumber
                 where Convert.ToDateTime(i.AttendanceDate).Month == DateTime.Today.Month &&
           Convert.ToDateTime(i.AttendanceDate).Year == DateTime.Today.Year 
                 orderby i.AttendanceDate descending
                select new
                {
                    i.StaffAttendanceId,
                    StaffName = u.FirstName + " " + u.LastName,
                    AttendanceDate = i.AttendanceDate,
                    i.AttendanceDay,
                    i.StaffID,
                    i.TimeIn,
                    i.TimeOut,
                   i.AttendanceStatus,
                   i.Comment
                }).ToList();

        if (ds.Count() > 0)
        {
            StaffAttendanceGridView.DataSource = ds;
            StaffAttendanceGridView.DataBind();
            grid1.Visible = true;

        }
        else
        {
            //

        }

    }
   
    protected void PrintPayrollButton_Click(object sender, EventArgs e)
    {
        PrintHelper.PrintWebControl(grid1);
    }

    protected void Datetxt_TextChanged(object sender, EventArgs e)
    {
        Daytxt.Text = Convert.ToDateTime(Datetxt.Text).DayOfWeek.ToString();
        DateTime edate = Convert.ToDateTime(Datetxt.Text).Date;

        StaffAttendanceGridView.DataSource = null;
        StaffAttendanceGridView.DataBind();

        var ds = (from i in db.StaffAttendances
                 join u in db.Staffs on i.ICNO equals u.StaffNumber
                 where i.AttendanceDate == edate
                 orderby i.AttendanceDate descending
                 select new
                 {
                     i.StaffAttendanceId,
                     StaffName = u.FirstName + " " + u.LastName,
                     AttendanceDate = i.AttendanceDate,
                     i.AttendanceDay,
                     i.StaffID,
                     i.TimeIn,
                     i.TimeOut, 
                     i.AttendanceStatus,
                     i.Comment
                 }).ToList();
        if (ds.Count() > 0)
        {
            StaffAttendanceGridView.DataSource = ds;
            StaffAttendanceGridView.DataBind();
            grid1.Visible = true;

        }
        else
        {
            StaffAttendanceGridView.DataSource = null;
            StaffAttendanceGridView.DataBind();

            var da = (from i in db.StaffAttendances
                     join u in db.Staffs on i.ICNO equals u.StaffNumber
                     where Convert.ToDateTime(i.AttendanceDate).Month == DateTime.Today.Month &&
               Convert.ToDateTime(i.AttendanceDate).Year == DateTime.Today.Year
                     orderby i.AttendanceDate descending
                     select new
                     {
                         i.StaffAttendanceId,
                         StaffName = u.FirstName + " " + u.LastName,
                         AttendanceDate = i.AttendanceDate,
                         i.AttendanceDay,
                         i.StaffID,
                         i.TimeIn,
                         i.TimeOut, 
                         i.AttendanceStatus,
                         i.Comment
                     }).ToList();

            if (ds.Count() > 0)
            {
                StaffAttendanceGridView.DataSource = ds;
                StaffAttendanceGridView.DataBind();
                grid1.Visible = true;

            }

        }
    }
}