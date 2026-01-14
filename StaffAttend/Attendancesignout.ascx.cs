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
        return DateTime.UtcNow.AddHours(1);
    }
    protected void Page_Load(object sender, EventArgs e)
    {
      if (!IsPostBack)
        {
          //try
          //  {  
        
                DateTime t1 = Convert.ToDateTime(GetMyTime());
                DateTime t2 = Convert.ToDateTime("14:00:00");
                DateTime t3 = Convert.ToDateTime("21:00:00");
                MessageLabel.Text = "Time-in: " + t1 + ", " + "Time-Out: " + t2 + ", " + "Latest-Time: " + t3;

               // MessageLabel.Text = t1 + "-" + t2;
              //Check if the current time is upto 2pm but not more than 6pm
                        
           // string logtime = DateTime.Today("HH:mm:ss tt"); //Session["logtime"].ToString();

            DateTime datetime = DateTime.UtcNow.AddHours(1).Date;
                    //string time_UTC = datetime.TimeOfDay.ToString();
                    int AttendanceID = 0;

                if (Page.Request["id"] != null)
                {
                    AttendanceID = Convert.ToInt32((string)Page.Request["id"]);

                    var a = (from i in db.StaffAttendances
                             where i.StaffAttendanceId == AttendanceID
                             //&& i.AttendanceDate == datetime
                             select i).SingleOrDefault();
                    if (a != null)
                    {
                        //var d = from i in db.Staffs
                        //        where i.StaffID == Convert.ToInt32(a.StaffID)
                        //        select new
                        //        {
                        //            i.StaffID,
                        //            i.StaffNumber,
                        //            StaffName = i.FirstName + " " + i.LastName
                        //        };
                        //if (d != null)
                        //{
                        //    ddEmployeeNo.DataSource = d;
                        //    ddEmployeeNo.DataTextField = "StaffName";
                        //    ddEmployeeNo.DataValueField = "StaffID";
                        //    ddEmployeeNo.DataBind();
                        //}
                                                
                        if (!string.IsNullOrEmpty(a.TimeOut))
                        {
                            Response.Write("<script language='javascript'>window.alert('Our record shows you have already signed-out. Please contact the Admin..');window.location='../Login.aspx';</script>");
                        }
                        else
                        {
                            txtAttenDay.Text = a.AttendanceDay;
                            txtAttendDat.Text = Convert.ToDateTime(a.AttendanceDate).ToShortDateString();
                            ddEmployeeNo.SelectedValue = a.StaffID.ToString();
                            ddlattendance.SelectedValue = a.AttendanceStatus.ToString();
                            txtTimeIn.Text = GetMyTime().ToString("HH:mm") + ":00"; // GetMyTime().TimeOfDay.ToString();
                            submitButton.Text = "Edit";
                        }
                    }
                }
                //else
                //{
                //    Response.Write("<script language='javascript'>window.alert('Its not yet 1:00:00 PM, please check back Otherwise if its already 8:00 PM, Too Late..');window.location='StaffAttendanceAnalysis.aspx';</script>");
                //}
            //}
            //catch (Exception d)
            //{
            //    MessageLabel.Text = d.Message;
            //}
        }
        
        }
    

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
       
        try
        {
             if (submitButton.Text == "Submit")
            {

            }
            else if (submitButton.Text == "Edit")
            {
                submitButton.Text = "Save";
            }
             else if (submitButton.Text == "Save")
             {
                 DateTime datetime = get_UTCNow();
                if (Page.Request["id"] != null)
                {
                    int AttendanceID = Convert.ToInt32(Page.Request["id"]);
                    var a = (from i in db.StaffAttendances
                             where i.StaffAttendanceId == AttendanceID
                             //&& i.AttendanceDate == datetime
                             select i).SingleOrDefault();
                    if (a != null)
                    {

                        a.TimeOut = txtTimeIn.Text;

                        db.SubmitChanges();
                        Session["passid"] = Convert.ToString(a.StaffAttendanceId);
                        Response.Write("<script language='javascript'>window.alert('Record Successfully Saved. You will be redirected to confirmation page..');window.location='StaffAttendanceAnalysis.aspx';</script>");

                    }

                }

                

             }
        }
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
        } 
    }
   
  
    protected void CancelButton_Click(object sender, EventArgs e)
    {        
            //Response.Redirect("");        
    }
}