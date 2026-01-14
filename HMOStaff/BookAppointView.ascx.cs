using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_BookAppointView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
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

                    if (!IsPostBack)
                    {
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;

                    getdata();
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error.";
        }
    }
    protected string getRes(bool res)
    {
        string resp = "";
        var q = (from s in db.BookAppointments
                 where s.Staff.StaffNumber == EmployeeNumber
                 select s).Take(1).SingleOrDefault();
        if(q != null)
        {
            if(res == true)
            {
                resp = "Yes";
            }
            else
            {
                resp = "No";
            }           
        }
        return resp;
    }
	protected string getDateTime(string val, string type)
	{
		string resp = "";

		if (!string.IsNullOrEmpty(val))
		{
			if(type == "Date")
            {
                resp = Convert.ToDateTime(val).ToString("MMM-dd-yyyy");
            }
            else
            {
				resp = Convert.ToDateTime(val).ToString("hh:mm tt");
                resp = resp.ToUpper();
			}
		}
		return resp;
	}
	protected void getdata()
    {
        try
        {
            var y = from i in db.BookAppointments
                    join s in db.Patients on i.PatientId equals s.PatientId
                    orderby i.BookAppointmentId descending
                    select new
                    {
                        AppointmentDate = getDateTime(i.AppointmentDate,"Date"),
                        i.BookAppointmentId,
                        i.Description,
                        AppointmentTime = getDateTime(i.AppointmentTime, "Time"),
                        i.Status,
                        i.RescheduleAppointmentDate,
                        RescheduleAppointment = getRes(Convert.ToBoolean(i.RescheduleAppointment)),
                        PatientName = getPatientName(s.PatientId),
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
                MessageLabel.Text = "No appoint record found!";
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact server.";
        }
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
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

                 MessageLabel.Text = "Record has been removed from the database.";
                 string Message = MessageLabel.Text;
                 Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='BookAppointView.aspx';</script>");
                break;

                 
            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("BookAppointmentadd.aspx?id=" + id);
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
               from details in db.BookAppointments
               where details.BookAppointmentId == (id)
               select details;
                foreach (var detail in deleteItemDetails)
                {
                    try
                    {
                        db.BookAppointments.DeleteOnSubmit(detail);
                    }
                    catch(Exception s)
                    {
                        MessageLabel.Text = "Selected appointment record not deleted from the database.";
                    }
                }

                var au = (from a in db.BookAppointments
                          where a.BookAppointmentId == id
                          select a).SingleOrDefault();
                if (au != null)
                {
                    string bookAptId = au.BookAppointmentId.ToString();
                    string descr = au.Description;
                    string staffID = au.StaffId.ToString();
                    string patientID = au.PatientId.ToString();
                    string aptDate = au.AppointmentDate;
                    string aptTime = au.AppointmentTime;
                    string status = au.Status;
                    string reschApt = au.RescheduleAppointment.ToString();
                    string reschAptDate = au.RescheduleAppointmentDate;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "BookAppointmentId, Description, StaffId, PatientId, AppointmentDate, AppointmentTime, RescheduleAppointment, Status, RescheduleAppointmentDate";
                    oldvalue = bookAptId + ", " + descr + ", " + staffID + ", " + patientID + ", " + aptDate + ", " + aptTime + ", " + reschApt + ", " + status + ", " + reschAptDate;
                    u.insertAtrail("BookAppointment", "Delete", EmployeeNumber, fieldname, oldvalue, "");
                    //audit trail ends here

                }
            
            }

            db.SubmitChanges();
            getdata();
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Selected appointment record not deleted from the database.";
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            string StafId = Request.Form[hfStaffId.UniqueID];

            var p = (from i in db.BookAppointments
                     where i.Patient.PatientId == Convert.ToInt32(StafId)
                     select new
                     {
						 AppointmentDate = getDateTime(i.AppointmentDate, "Date"),
						 i.BookAppointmentId,
						 i.Description,
						 AppointmentTime = getDateTime(i.AppointmentTime, "Time"),
						 i.Status,
						 i.RescheduleAppointmentDate,
						 RescheduleAppointment = getRes(Convert.ToBoolean(i.RescheduleAppointment)),
						 PatientName = getPatientName(i.Patient.PatientId),
						 staff = i.Staff.FirstName + " " + i.Staff.LastName
					 });

            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
                MessageLabel.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == Convert.ToInt32(StafId)
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                MessageLabel.Text = "Book appointment record for patient not found.";
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
        }
    }
}