using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientVistRecordView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, visitId, Patid;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    // txtname.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error which was not handled by the application.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var s = (from a in db.PatientVisitRecords
                     where (a.ConsultationPayStatus == "Paid" || a.ConsultationPayStatus == "HMO Cleared" || a.ConsultationPayStatus == "Not Billable")
                     orderby a.PatientVisitRecordId descending
                     select new
                     {
                         PatientId = a.Patient.FirstName + " " + a.Patient.LastName,
                         PatientBp = a.PatientBP,
                         PatientTemp = a.PatientTemperature,
                         a.PatientWeight,
                         a.PatientHeight,
                         a.VisitDate,
                         a.PulseRate,
                         a.RespiratoryRate,
                         VisitationTime = getTime(a.VisitTme),
                        // a.VisitTme,
                         a.Description,
                         a.CreatedDate,
                         VistRecordId = a.PatientVisitRecordId
                     }).Distinct();
            if (s.Count() > 0)
            {
                var myAsc = s.OrderByDescending(p => p.VistRecordId);
                ListViewData.DataSource = myAsc;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No patient visit record found, you will be redirected to add patient visit page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordAdd.aspx';</script>");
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
                Response.Redirect("PatientVistRecordAdd.aspx?visitId=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;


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

                var deleteWard = from details in db.PatientVisitRecords
                                 where details.PatientVisitRecordId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.PatientVisitRecords.DeleteOnSubmit(detail);
                }

                visitId = (string)this.Page.Request["visitId"];
                var au = (from a in db.PatientVisitRecords
                          where a.PatientVisitRecordId == id
                          select a).SingleOrDefault();

                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                string PatientId = au.PatientId.ToString();
                string VisitDate = au.VisitDate;
                string PatientWeight = au.PatientWeight;
                string PatientHeight = au.PatientHeight;
                string VisitTime = au.VisitTme;
                string PatientBP = au.PatientBP;
                string PatientTemperature = au.PatientTemperature;
                string Description = au.Description;
                string StaffRemark = au.StaffRemark;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "PatientVisitRecordId, PatientId, VisitDate, PatientWeight, PatientHeight, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                oldvalue = PatientVisitRecordId + ", " + PatientId + ", " + VisitDate + ", " + PatientWeight + ", " + PatientHeight + ", " + VisitTime + ", " + PatientBP + ", " + PatientTemperature + ", " + Description + ", " + StaffRemark;
                u.insertAtrail("PatientVisitRecord", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete patient visit record, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }
    protected string getTime(string time)
    {
        string tm = "N/A";

        if (!string.IsNullOrEmpty(time))
        {
            tm = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd") + " " + time;
            tm = Convert.ToDateTime(tm).ToString("hh:mm tt");
        }

        return tm;
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var t = (from a in db.PatientVisitRecords
                     where a.PatientId == StaffID
                     && (a.ConsultationPayStatus == "Paid" || a.ConsultationPayStatus == "HMO Cleared" || a.ConsultationPayStatus == "Not Billable")
                     orderby a.PatientVisitRecordId descending
                     select new
                     {
                         PatientId = a.Patient.FirstName + " " + a.Patient.LastName,
                         PatientBp = a.PatientBP,
                         PatientTemp = a.PatientTemperature,
                         a.PatientWeight,
                         a.PatientHeight,
                         a.RespiratoryRate,
                         a.PulseRate,
                         a.VisitDate,
                         VistTime = a.VisitTme,
                         a.Description,
                         a.CreatedDate,
                         VistRecordId = a.PatientVisitRecordId
                     });
            if (t.Count() > 0)
            {
                var myAsc = t.OrderByDescending(p => p.VistRecordId);
                ListViewData.DataSource = myAsc;
                ListViewData.DataBind();

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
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
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}