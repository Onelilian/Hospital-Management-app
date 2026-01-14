using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class CO_include_include_WebUserControl : System.Web.UI.UserControl
{
    private string passid;
    string logtime;
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, StaffID;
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
    private  DateTime GetMyTime()
    {
        return DateTime.UtcNow.AddHours(1);
    }
    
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
                    StaffID = CookieValue.Values["StaffID"];

                    getdata();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
               

            


        }
        

            
        }
        catch (Exception d)
            {
                MessageLabel.Text = d.Message;
            }

        }
    
protected void getdata()
    {
        //   txtAttenDay.Text = x.ToString() + y.ToString() + p.ToString();
        var d = (from i in db.Staffs
                 select new
                 {
                     i.StaffID,
                     i.StaffNumber,
                     StaffName = i.FirstName + " " + i.LastName
                 }).ToList();
        if (d != null)
        {
            ddEmployeeNo.DataSource = d;
            ddEmployeeNo.DataTextField = "StaffName";
            ddEmployeeNo.DataValueField = "StaffNumber";
            ddEmployeeNo.DataBind();
        }
        var pt = (from l in db.StaffAttendances
                  where l.StaffID == Convert.ToInt32(Session["StaffID"]) &&
                        l.AttendanceDate == DateTime.UtcNow.Date
                  select l).SingleOrDefault();
        if (pt != null)
        {
            txtAttenDay.Text = pt.AttendanceDay;
            txtAttendDat.Text = Convert.ToDateTime(pt.AttendanceDate).ToShortDateString();
            // txtDailyComment.Text = pt.;
            ddEmployeeNo.SelectedValue = pt.StaffID.ToString();
            ddlattendance.SelectedValue = pt.AttendanceStatus.ToString();
            ddlattendance.Enabled = false;
            txtTimeIn.Text = pt.TimeIn;
            submitButton.Visible = false;
        }
        else
        {
            DateTime datetime = get_UTCNow();
            txtTimeIn.Text = GetMyTime().ToString("HH:mm") + ":00"; //HttpContext.Current.Timestamp.ToString("HH:mm");
                                                                    // Image Name to be saved
            Session["TimeMinuteSeconds"] = DateTime.Now.ToString("dd-MM-yy") + "-" + GetMyTime().ToString("HH-mm-tt");
            // var CurDate= DateTime.Now;
            //int x =  CurDate.Hour;
            //int y = CurDate.Minute;
            //int p = CurDate.Millisecond;
            //DayOfWeek dow = datetime.DayOfWeek; //enum
            // string str = dow.ToString(); //string
            txtAttenDay.Text = GetMyTime().DayOfWeek.ToString(); //;;.ToString("YYYY-MM-DD");.ToString();
            txtAttendDat.Text = GetMyTime().ToString("yyyy-MM-dd"); //.ToShortDateString();

        }

        if (this.Page.Request["passid"] != null)
        {
            passid = (string)this.Page.Request["passid"];
            var a = (from i in db.StaffAttendances
                     where i.StaffAttendanceId == Convert.ToInt32(passid)
                     select i).SingleOrDefault();

            txtAttenDay.Text = a.AttendanceDay;
            txtAttendDat.Text = Convert.ToDateTime(pt.AttendanceDate).ToShortDateString();
            // txtDailyComment.Text = a.DailyAutoComment;
            ddEmployeeNo.SelectedValue = a.StaffID.ToString();
            ddlattendance.SelectedValue = a.AttendanceStatus.ToString();
            txtTimeIn.Text = a.TimeIn;
            submitButton.Text = "Edit";
            MessageLabel.Text = "Only attendance comment will be updated!";
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
       
        try
        {
            if (submitButton.Text == "Submit")
            {
                string names1, name2;
                name2 = names1 = "";
                StaffAttendance a = new StaffAttendance();
                a.AttendanceDate = Convert.ToDateTime(txtAttendDat.Text).Date;
                a.AttendanceDay = txtAttenDay.Text;
               // a.DailyAutoComment = txtDailyComment.Text;
                a.StaffID = Convert.ToInt32(ddEmployeeNo.SelectedValue);
                a.TimeIn = txtTimeIn.Text;
                //a.Processed = "No";
                a.TimeOut = "00:00:00"; //Evening Signout Time
                a.Comment = txtDailyComment.Text; // Comment field
               // a.LocationId = Convert.ToInt32(Session["LOCID"]);
                a.AttendanceStatus = Convert.ToInt32(ddlattendance.SelectedValue);
                //a.TermId = Convert.ToInt32(Session["TermId"]);
                //a.AcademicSessionId = Convert.ToInt32(Session["AcademicSessionId"]);
                //a.SchoolId = Convert.ToInt32(Session["SchoolId"]);
                //a.VerifiedBy1 = Convert.ToString(Session["ICNO"]);
                //a.PassAfterNoonCheckPerson = a.VerifiedBy1; //afternoon verified person
                if (ddlattendance.SelectedValue != "")
                {
                    var pt = (from l in db.StaffAttendances
                              where l.StaffID == Convert.ToInt32(Session["StaffID"]) &&
                                   Convert.ToDateTime(l.AttendanceDate).Date == DateTime.UtcNow.Date
                              select l).SingleOrDefault();
                    if (pt == null)
                    {
                        db.StaffAttendances.InsertOnSubmit(a);
                        db.SubmitChanges();

                        Session["name"] = names1;
                        Session["AttendanceId"] = a.StaffAttendanceId.ToString();
                        Session["passid"] = a.StaffAttendanceId.ToString();

                        Response.Write("<script language='javascript'>window.alert('Attendance is Recorded Successfully. You will be redirected away from this page!');window.location='StaffAttendanceAnalysis.aspx';</script>");
                        //Response.Write("<script language='javascript'>window.alert('Attendance is Recorded Successfully. Meet " + names1 + " for Your Attendance Confirmation!');window.location='Attendanceview.aspx?passid="+a.AttendanceId.ToString()+"';</script>");
                    }
                    else
                    {
                        Session["name"] = names1;
                        Session["AttendanceId"] = a.StaffAttendanceId.ToString();
                        Session["passid"] = a.StaffAttendanceId.ToString();

                        Response.Write("<script language='javascript'>window.alert('Attendance record is already saved. You will be redirected away from this page!');window.location='StaffAttendanceAnalysis.aspx';</script>");
                    }
                }
                }
                else if (submitButton.Text == "Edit")
                {
                    submitButton.Text = "Save";
                }
                else if (submitButton.Text == "Save")
                {
                    // only comment will be updated
                    passid = (string)this.Page.Request["passid"];
                    var ay = (from i in db.StaffAttendances
                              where i.StaffAttendanceId == Convert.ToInt32(passid)
                              select i).SingleOrDefault();

                    // a.AttendanceDate = DateTime.Now.Date;
                    // a.AttendanceDay = txtAttenDay.Text;
                    ay.Comment = txtDailyComment.Text; // Comment field
                    //ay.ICNO = ddEmployeeNo.SelectedValue;
                    // a.AttendanceStatus =Convert.ToInt32(ddlattendance.SelectedValue);
                    // a.TimeIn = txtTimeIn.Text; 
                    db.SubmitChanges();

                    Response.Write("<script language='javascript'>window.alert('Record Successfully Saved. You will be redirected away from this page..');window.location='Attendancemark.aspx?passid=" + ay.StaffAttendanceId.ToString() + "';</script>");

                }
                else
                {

                }
            }
        
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
        } 
    }
    protected void DeleteButton_Click(object sender, EventArgs e)
    {
        

        if (this.Page.Request["passid"] != null)
        {
            passid = (string)this.Page.Request["passid"];

            var ir = from i in db.StaffAttendances
                     where i.StaffAttendanceId.ToString() == passid
                     select i;

            foreach (var d in ir)
            {
                db.StaffAttendances.DeleteOnSubmit(d);
            }
            db.SubmitChanges();

            Response.Write("<script language='javascript'>window.alert('Record has been deleted from the database. You will be re-directed away from this page..');window.location='Attendanceview.aspx?passid=" + passid + "';</script>");

        }
    }

  
    protected void CancelButton_Click(object sender, EventArgs e)
    {        
            //Response.Redirect("");        
    }
}