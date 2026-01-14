using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class StaffAttendancex : System.Web.UI.UserControl
{
    private string passNumber, passid;
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();

    HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, CompareDate, staffCat;
    private int StaffCatID, count, StaffID;

    protected void Page_Load(object sender, EventArgs e)
    {

        try
        {
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                staffCat = CookieValue.Values["StaffCatDescr"];
                staffID = CookieValue.Values["StaffId"];
                StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);


                if (!IsPostBack)
                {
                    Daytxt.Text = GetMyTime().DayOfWeek.ToString();
                    Datetxt.Text = GetMyTime().ToString("yyyy-MM-dd");
                    GetData();

                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        catch (Exception c)
        {
            string MessageLabel = c.Message;
            Response.Write("<script language='javascript'>window.alert('" + MessageLabel + "');</script>");

        }
    }

    public static DateTime get_UTCNow()
    {
        DateTime UTCNow = HttpContext.Current.Timestamp; // DateTime.Now;
        int year = UTCNow.Year;
        int month = UTCNow.Month;
        int day = UTCNow.Day;
        int hour = UTCNow.Hour;
        int min = UTCNow.Minute;
        int sec = UTCNow.Second;
        DateTime datetime = new DateTime(year, month, day, hour, min, sec);
        return datetime;
    }

    private DateTime GetMyTime()
    {
        return DateTime.UtcNow.AddHours(6);
    }

    protected void GetData()
    {
        try
        {
            DateTime AttendanceDate = Convert.ToDateTime(GetMyTime().ToString("yyyy-MM-dd")).Date;

            var AttendanceMarked = (from u in db.StaffAttendances
                                    join m in db.Staffs on u.ICNO equals m.StaffNumber
                                    where u.ICNO == m.StaffNumber
                                    && u.AttendanceDate == AttendanceDate
                                      && (m.Status == "ACTIVE" || m.Status == "Active")
                                    select new
                                    {
                                        u.ICNO,
                                        u.AttendanceDate,
                                        u.AttendanceDay,
                                        u.StaffAttendanceId,
                                        u.TimeIn,

                                        AttendanceStatus = u.AttendanceStatus,
                                        StudentName = getSName(u.ICNO),
                                    }).ToList().Distinct();
            if (AttendanceMarked.Count() > 0)
            {
                StaffGridView.DataSource = AttendanceMarked;
                StaffGridView.DataBind();
                Div1.Visible = true;
                itemgrid2.Visible = true;

                //MessageLabel.Text = "Attendance has been taken for the day and cannot be modified. Contact admin for help.";

                foreach (ListViewItem it in StaffGridView.Items)
                {
                    RadioButtonList ddlattendanceSignIn = (RadioButtonList)it.FindControl("ddlattendanceSignIn");
                    RadioButtonList ddlSignOut = (RadioButtonList)it.FindControl("ddlSignOut");
                    HiddenField attendancestat = (HiddenField)it.FindControl("HiddenField1");
                    HiddenField hfStaffAttendanceId = (HiddenField)it.FindControl("hfStaffAttendanceId");
                    DropDownList ddlTimeShift = (DropDownList)it.FindControl("ddlTimeShift");

                    var ats = (from i in db.StaffAttendances
                               where i.StaffAttendanceId == Convert.ToInt32(hfStaffAttendanceId.Value)
                               select i).SingleOrDefault();
                    if (ats != null)
                    {
                        ddlTimeShift.SelectedValue = Convert.ToString(ats.TimeSettingID);

                        if (!string.IsNullOrEmpty(ats.TimeIn))
                            ddlattendanceSignIn.SelectedValue = Convert.ToString(ats.AttendanceStatus);
                        if (!string.IsNullOrEmpty(ats.TimeOut))
                            ddlSignOut.SelectedValue = Convert.ToString(ats.AttendanceStatus);


                    }
                }

                MissingAttendance.Visible = true;
                int newRowCount = 0;
                int newrow = 0;
                newrow = StaffGridView.Items.Count;

                var processed = (from u in db.StaffAttendances
                                 join k in db.Staffs on u.ICNO equals k.StaffNumber
                                 where u.ICNO == k.StaffNumber
                                 && (k.Status == "Active" || k.Status == "ACTIVE")
                              && u.AttendanceDate == AttendanceDate
                                 select u.ICNO).ToList();

                //Missing Attendance Starts here
                var st = (from da in db.Staffs.Where(n => !processed.Contains(n.StaffNumber))
                          where (da.Status == "Active" || da.Status == "ACTIVE")
                          orderby da.StaffNumber ascending
                          select new
                          {
                              ICNO = da.StaffNumber,
                              AttendanceDate = "",
                              AttendanceDay = "",
                              StaffAttendanceId = "",
                              TimeIn = "08:00",
                              RowNumber = "",
                              StudentName = getSName(da.StaffNumber),
                          }).Distinct();

                if (st.Count() > 0)
                {
                    MissingAttendance.DataSource = st;
                    MissingAttendance.DataBind();

                    Div1.Visible = true;
                    itemgrid2.Visible = true;

                    foreach (ListViewItem it in MissingAttendance.Items)
                    {
                        Label SeqNumber = (Label)it.FindControl("SeqNumber");
                        RadioButtonList rdioBtn = (RadioButtonList)it.FindControl("ddlattendanceSignIn");
                        RadioButtonList ddlattendanceSignIn = (RadioButtonList)it.FindControl("ddlattendanceSignIn");
                        HiddenField attendancestat = (HiddenField)it.FindControl("HiddenField1");
                        HiddenField hfStaffAttendanceId = (HiddenField)it.FindControl("hfStaffAttendanceId");
                        DropDownList ddlTimeShift = (DropDownList)it.FindControl("ddlTimeShift");

                        if (StaffGridView.Items.Count > 0)
                        {
                            newRowCount += 1;
                            SeqNumber.Text = Convert.ToString(newrow + newRowCount);
                        }
                        else
                        {
                            // SeqNumber.Text = Convert.ToString(MissingAttendance.Items.Count + 1);
                        }
                    }
                }
            }
            else
            {

                MissingAttendance.Visible = false;
                //Pull Fresh Record.
                var st = (from da in db.Staffs
                          where (da.Status == "Active" || da.Status == "ACTIVE")

                          orderby da.StaffNumber ascending

                          select new
                          {
                              ICNO = da.StaffNumber,
                              AttendanceDate = "",
                              AttendanceDay = "",
                              StaffAttendanceId = "",
                              TimeIn = "08:00",

                              StudentName = getSName(da.StaffNumber),
                          }).Distinct();

                if (st.Count() > 0)
                {
                    StaffGridView.DataSource = st;
                    StaffGridView.DataBind();

                    Div1.Visible = true;
                    itemgrid2.Visible = true;
                }

            }
            //}


        }
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
            MessageLabel.Focus();
        }
    }

    protected string getSName(string id)
    {
        string sname = string.Empty;

        var p = (from i in db.Staffs
                 where i.StaffNumber == id
                 select i).SingleOrDefault();

        if (!string.IsNullOrEmpty(p.LastName))
        {
            sname = p.FirstName + " " + p.LastName;
        }
        else if (!string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
        {
            sname = p.FirstName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }

        return sname;
    }




    //========= Edit,Delete buttons inside ListView.
    protected void StaffGridView_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        //====== Here we use switch state to distinguish which link button is clicked based 
        //====== on command name supplied to the link button.
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
            int id = Convert.ToInt32(e.CommandArgument);
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                // id = Convert.ToInt32(e.CommandArgument);
                // Response.Redirect("Delegateuseruc.aspx?passid=" + id);
                //==== Call delete method and pass id as argument.
                // bindStudentDetailToEdit(id);

                //=== we will store id into hiddenfield so that we can use it later during update process.


                break;

            case ("EditView"):

                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                // Response.Redirect("Delegateuseruc.aspx?passid=" + id);
                //==== Call delete method and pass id as argument.
                // bindStudentDetailToEdit(id);

                //=== we will store id into hiddenfield so that we can use it later during update process.


                break;

        }
    }

    protected void Datetxt_TextChanged(object sender, EventArgs e)
    {
        Daytxt.Text = Convert.ToDateTime(Datetxt.Text).DayOfWeek.ToString();
        GetData();
    }

    protected void ddlclassid_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void Daytxt_TextChanged(object sender, EventArgs e)
    {
        GetData();
    }
    protected void insertRecord(string empNumber, string timein, DateTime datea, string dayx, int status, string punctual, int settingId, string comment)
    {
        //try
        //{
        var stt = (from k in db.Staffs
                   where k.StaffNumber == empNumber
                   select k).SingleOrDefault();

            StaffAttendance a = new StaffAttendance();
            a.ICNO = empNumber;
            a.StaffID = stt.StaffID;
            a.TimeIn = Convert.ToString(timein);
            a.AttendanceDate = Convert.ToDateTime(datea).Date;
            a.AttendanceDay = dayx;
            a.AttendanceStatus = status;
            a.Comment = comment;
            a.TimeSettingID = settingId;
            a.CreatedDate = HttpContext.Current.Timestamp.ToString();
            a.CreatedBy = Convert.ToString(StaffID);
            a.StaffID = StaffID;
            a.DistancetoOffice = punctual;//Use DistancetoOffice to store punctuality status.
        
            var chk = (from i in db.StaffAttendances
                       where i.ICNO == a.ICNO
                       && i.AttendanceDate == a.AttendanceDate
                       && i.AttendanceDay == a.AttendanceDay

                       select i).Take(1).SingleOrDefault();

            if (chk == null)
            {
                db.StaffAttendances.InsertOnSubmit(a);
                db.SubmitChanges();

                count += 1;
            }
        //}
        //catch (Exception ex)
        //{
        //    //
        //}
    }
    protected void ddlattendanceSignIn_SelectedIndexChanged(object sender, EventArgs e)
    {

        RadioButtonList ddlattendanceSignIn = (RadioButtonList)sender;
        ListViewItem lv = (ListViewItem)ddlattendanceSignIn.NamingContainer;
        HiddenField hfICNO = (HiddenField)lv.FindControl("HiddenField1");
        DropDownList ddlTimeShift = (DropDownList)lv.FindControl("ddlTimeShift");

        if (ddlTimeShift.SelectedItem.Text != "Select Shift")
        {
            if (!string.IsNullOrEmpty(ddlattendanceSignIn.SelectedValue))
            {
                string ICNO = hfICNO.Value;
                string timeinx = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("HH:mm");
                DateTime datex = Convert.ToDateTime(Datetxt.Text).Date;
                string dayx = Daytxt.Text;
                int stus = Convert.ToInt32(ddlattendanceSignIn.SelectedValue);
                int TimeSettingID = 0;
                string shift = Convert.ToString(ddlTimeShift.SelectedItem.Text);
                string gracePeriod = "";

                if (shift == "Morning Shift")
                {
                    TimeSettingID = 1;
                }
                else if (shift == "Afternoon Shift")
                {
                    TimeSettingID = 2;
                }
                else if (shift == "Night Shift")
                {
                    TimeSettingID = 3;
                }

                var st = (from i in db.tblTimeSettings
                          where i.TimeSettingId == TimeSettingID
                          select i).SingleOrDefault();
                if (st != null)
                {
                    gracePeriod = st.GracePeriod;
                }

                DateTime staffClockIn = Convert.ToDateTime(timeinx + ":00");
                DateTime resumpTime = Convert.ToDateTime(gracePeriod + ":00");

                string Comment = "";


                if (staffClockIn < resumpTime)
                {
                    Comment = "Puntual";
                }
                else
                {
                    Comment = "Late";
                }

                insertRecord(ICNO, timeinx, datex, dayx, stus, Comment, TimeSettingID, Comment);

            }
        }
        else
        {
            MessageLabel.Text = "Please Select Type of Duty Call";
        }



    }

    protected void TimeOuttxt_TextChanged(object sender, EventArgs e)
    {

    }

    protected void ddlSignOut_SelectedIndexChanged(object sender, EventArgs e)
    {
        RadioButtonList ddlSignOut = (RadioButtonList)sender;
        ListViewItem le = (ListViewItem)ddlSignOut.NamingContainer;
        HiddenField hfICNO = (HiddenField)le.FindControl("HiddenField1");
        DropDownList ddlTimeShift = (DropDownList)le.FindControl("ddlTimeShift");


        if (ddlTimeShift.SelectedItem.Text != "Select Shift")
        {
            if (!string.IsNullOrEmpty(ddlSignOut.SelectedValue))
            {
                string ICNO = hfICNO.Value;
                string dayx = Convert.ToString(DateTime.UtcNow.AddHours(1).Day);
                string signOutTime = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("HH:mm");
                int TimeSettingID = 0;

                string shift = Convert.ToString(ddlTimeShift.SelectedValue);
                string clockOut = "", ResumptionTime = "";
                DateTime attenddat = Convert.ToDateTime(Datetxt.Text);

                var s = (from i in db.StaffAttendances
                         where i.ICNO == ICNO
                         && i.AttendanceDate == attenddat
                         select i).SingleOrDefault();
                if (s != null)
                {
                    TimeSettingID = Convert.ToInt32(s.TimeSettingID);

                    var st = (from i in db.tblTimeSettings
                              where i.TimeSettingId == TimeSettingID
                              select i).SingleOrDefault();
                    if (st != null)
                    {
                        clockOut = st.ClosingTime;
                        ResumptionTime = st.Time;


                    }
                    DateTime PlusDay = DateTime.UtcNow.AddDays(1).Date;

                    DateTime closingTime = Convert.ToDateTime(clockOut + ":00");
                    DateTime NightclosingTime = Convert.ToDateTime(ResumptionTime + ":00").AddHours(12);
                    DateTime staffClockOut = Convert.ToDateTime(signOutTime + ":00");

                    string Comment = "";

                    if (TimeSettingID == 3)
                    {
                        if (staffClockOut >= NightclosingTime)
                        {
                            s.TimeOut = signOutTime;
                            s.EarlySignoutReason = "Thanks for working Well today. See you tommorrow";
                            db.SubmitChanges();

                        }
                        else
                        {
                            string URL = "Attendancesignout.aspx?id=" + s.StaffAttendanceId;
                            Response.Write("<script language='javascript'>window.alert('Please Provide the REASON why you are closing before time');window.location='" + URL + "';</script>");

                        }
                    }
                    else
                    {

                        if (staffClockOut >= closingTime)
                        {
                            s.TimeOut = signOutTime;
                            s.EarlySignoutReason = "Thanks for working Well today. See you tommorrow";
                            db.SubmitChanges();

                        }
                        else
                        {
                            string URL = "Attendancesignout.aspx?id=" + s.StaffAttendanceId;
                            Response.Write("<script language='javascript'>window.alert('Please Provide the REASON why you are closing before time');window.location='" + URL + "';</script>");

                        }
                    }
                }


            }



        }

        else
        {
            MessageLabel.Text = "What is your Duty Type?";
        }

    }
}