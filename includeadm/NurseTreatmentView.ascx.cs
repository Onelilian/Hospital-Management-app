using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_NurseTreatmentView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, NurseId;
    protected void Page_Load(object sender, EventArgs e)
    {
        try {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Server returned an error.";
            MessageLabel.Focus(); 
        }
    }
    void getData()
    {
        try
        {
            var s = from a in db.NurseTreatments
                    join pt in db.Patients on a.PatientId equals pt.PatientId
                    orderby a.NurseTreatId descending
                    select new
                    {
                        PatientId = getPatientName(pt.PatientId),
                        Nurse = a.Staff.FirstName + " " + a.Staff.LastName,
                        a.NurseRemark,
                        a.TreatmentGiven,
                        TreatmentTime = getTime(a.TreatmentTime),
                        a.CreatedDate,
                        a.NurseTreatId
                    };
            if (s.Count() > 0)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No nurse treatment record found.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch(Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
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

    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
        {
            var pad = (from m in db.NurseTreatments
                       where m.NurseTreatId == Convert.ToInt32(e.CommandArgument.ToString())
                       select m).SingleOrDefault();

            switch (e.CommandName)
            {
                case ("Del"):
                    int id = Convert.ToInt32(e.CommandArgument);
                    deleteEmployee(id);
                    break;

                case ("Edt"):
                    if (pad != null)
                    {
                        id = Convert.ToInt32(e.CommandArgument);
                        Response.Redirect("AddNurseTreatment.aspx?NurseId=" + id + "&id=" + pad.PatientId);
                    }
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

                var deleteWard = from details in db.NurseTreatments
                                 where details.NurseTreatId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.NurseTreatments.DeleteOnSubmit(detail);
                }

                NurseId = (string)this.Page.Request["NurseId"];
                var au = (from a in db.NurseTreatments
                          where a.NurseTreatId == id
                          select a).SingleOrDefault();

                string NurseTreatId = au.NurseTreatId.ToString();
                string NurseRemark = au.NurseRemark;
                string PatientId = au.PatientId.ToString();
                string NurId = au.NurseId.ToString();
                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                string TreatmentDate = au.TreatmentDate;
                string TreatmentTime = au.TreatmentTime;
                string TreatmentGiven = au.TreatmentGiven;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "NurseTreatId, NurseRemark, PatientId, NurseId, PatientVisitRecordId, TreatmentDate, TreatmentTime, TreatmentGiven";
                oldvalue = NurseTreatId + ", " + NurseRemark + ", " + PatientId + ", " + NurseId + ", " + PatientVisitRecordId + ", " + TreatmentDate + ", " + TreatmentTime + ", " + TreatmentGiven;
                u.insertAtrail("NurseTreatment", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here

                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='NurseTreatmentView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected record.";
            MessageLabel.Focus();
        }
    }
    protected string getTime(string time)
    {
        string tm = "N/A";

        if (!string.IsNullOrEmpty(time))
        {
            tm = Convert.ToDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd") + " " + time;
            tm = Convert.ToDateTime(tm).ToString("hh:mm tt");
        }

        return tm;
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    } 
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var w = from a in db.NurseTreatments
                    where a.Patient.PatientId == StaffID
                    select new
                    {
                        PatientId = a.Patient.FirstName + " " + a.Patient.LastName,
                        Nurse = a.Staff.FirstName + " " + a.Staff.LastName,
                        a.NurseRemark,
                        a.TreatmentGiven,
                        a.TreatmentTime,
                        a.CreatedDate,
                        a.NurseTreatId
                    };
            if (w.Count() > 0)
            {
                ListViewData.DataSource = w;
                ListViewData.DataBind();

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                    //txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
                MessageLabel.Text = "";
            }
            else
            {
                MessageLabel.Text = "No Treatment record for Patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }  
    }
}