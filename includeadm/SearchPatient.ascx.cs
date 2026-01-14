using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_SearchStaff : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {

        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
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
                getData();

                int totalPatients = db.Patients.Where(m => m.Status == "Active").Count();
                if (totalPatients > 0)
                {
                    totPatient.InnerText = string.Format("{0:N}", totalPatients).Replace(".00", "");
                }

                DateTime daily = DateTime.UtcNow.AddHours(1).Date;
                int totalAdmPatients = db.PatientAdmissions.Count(c => c.AdimissionDate == daily);
                if (totalAdmPatients > 0)
                {
                    AdmittedPatient.InnerText = totalAdmPatients.ToString();
                }

                string currDay = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                var Patients = (from i in db.PatientVisitRecords
                                where i.VisitDate == currDay
                                select i).ToList().Count();
                if (Patients > 0)
                    DailyDocPatient.InnerText = Patients.ToString();
            }

        }
    }

    protected void getData()
    {
        string currDay = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

        var ca = (from s in db.PatientVisitRecords
                  where s.VisitDate == currDay
                  orderby s.PatientVisitRecordId descending
                  select new
                  {
                      s.PatientVisitRecordId,
                      s.PatientId,
                      PatientName = getPatientName(s.PatientId),
                      ReferenceCardNumber = s.Patient.ReferenceCardNumber,
                      VisitationTime = getTime(s.VisitTme)
                  }).Take(10).Distinct();
        if (ca.Count() > 0)
        {
            var myAsc = ca.OrderByDescending(p => p.PatientVisitRecordId);
            patVisitRecord.DataSource = myAsc;
            patVisitRecord.DataBind();

            patVisitRecord.Visible = true;
            gridpat.Visible = true;
        }
        else
        {
            patVisitRecord.Visible = false;
            gridpat.Visible = false;
            MessageLabel.Text = "Patient name does not exist, You can add new patient";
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

    protected string getPatientName(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(p.MidleName) && !string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName) && !string.IsNullOrEmpty(p.Title))
        {
            sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else if (!string.IsNullOrEmpty(p.MidleName) && !string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName) && string.IsNullOrEmpty(p.Title))
        {
            sname = p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else if (string.IsNullOrEmpty(p.MidleName) && !string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
        {
            sname = p.FirstName + " " + p.LastName;
        }
        else if (!string.IsNullOrEmpty(p.MidleName) && string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
        {
            sname = p.MidleName + " " + p.LastName;
        }
        else
        {
            sname = p.MidleName + " " + p.FirstName;
        }

        return sname;
    }

    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
        {
            string Pid;
            if (e.CommandName == "Vitals")
            {

                Pid = e.CommandArgument.ToString();
                if (StaffCatID == 1)
                {
                    Response.Redirect("MedicalDirectorP.aspx?PatId=" + Pid);
                }
                else
                {
                    Response.Redirect("PatientVistRecordAdd.aspx?id=" + Pid);
                }
            }
            else if (e.CommandName == "EdtTreat")
            {
                Pid = e.CommandArgument.ToString();
                if (StaffCatID == 1)
                {
                    Response.Redirect("MedicalDirectorP.aspx?PatId=" + Pid);
                }
                else if (StaffCatID == 2)
                {
                    Response.Redirect("AddNurseTreatment.aspx?id=" + Pid);
                }
                else
                {
                    Response.Redirect("treatmentadd.aspx?id=" + Pid);
                }
            }
        }
        catch (Exception s)
        {

        }
    }
}