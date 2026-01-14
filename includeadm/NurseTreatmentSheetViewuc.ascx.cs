using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_NurseTreatmentSheetViewuc : System.Web.UI.UserControl
{
    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, StaffId, NurseId, edate;
    private int count = 0, existingRec = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (user != null)
            {
                EmployeeNumber = user.Values["EmployeeNumber"];
                sname = user.Values["sname"];
                RoleDesc = user.Values["Rolename"];
                RoleId = user.Values["RoleId"];
                StaffId = user.Values["StaffId"];

                if (!IsPostBack)
                {
                    DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
                    txtTreatmentDate.Text = currDate.ToString("yyyy-MM-dd");
                    getAllPatientTreatmentData(currDate);
                }
                else
                {
                    //
                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected string getPatientName(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();

        if (!string.IsNullOrEmpty(p.MidleName))
        {
            sname = p.FirstName + " " + p.MidleName + " " + p.LastName + " - " + p.ReferenceCardNumber;
        }
        else if (!string.IsNullOrEmpty(p.Title))
        {
            sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName + " - " + p.ReferenceCardNumber;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName + " - " + p.ReferenceCardNumber;
        }

        return sname;
    }

    protected void getPrevTreatmentData(DateTime? selDate)
    {
        MessageLabel.Text = string.Empty;
        int patId = 0;

        if (!string.IsNullOrEmpty(hfPatientId.Value))
        {
            patId = Convert.ToInt32(hfPatientId.Value);

            var stu = (from u in db.tblTreatmentSheets
                       where u.PatientId == patId
                       && u.TreatmentDate == selDate
                       orderby u.TreatmentSheetId descending
                       select new
                       {
                           u.TreatmentSheetId,
                           TreatmentTime = getTime(u.TreatmentTime),
                           u.Dosage,
                           u.TreatmentType,
                           u.TreatmentRoute,
                           u.TreatmentName,
                           PatientName = getPatientName(u.PatientId)
                       }).Distinct().ToList();
            if (stu.Count() > 0)
            {
                var desc = stu.OrderByDescending(p => p.TreatmentSheetId);
                grdSiblingRecords.DataSource = desc;
                grdSiblingRecords.DataBind();

                grdSiblingRecords.Visible = true;
                hideGrid.Visible = true;
            }
            else
            {
                grdSiblingRecords.Visible = false;
            }
        }
        else
        {
            MessageLabel.Text = "";
            MessageLabel.Focus();
            grdSiblingRecords.Visible = false;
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
    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
        if (!string.IsNullOrEmpty(txtTreatmentDate.Text))
            currDate = Convert.ToDateTime(txtTreatmentDate.Text).Date;
        txtTreatmentDate.Text = currDate.ToString("yyyy-MM-dd");
        getPrevTreatmentData(currDate);
    }

    protected void txtTreatmentDate_TextChanged(object sender, EventArgs e)
    {
        DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
        if (!string.IsNullOrEmpty(txtTreatmentDate.Text))
            currDate = Convert.ToDateTime(txtTreatmentDate.Text).Date;
        getAllPatientTreatmentData(currDate);
    }

    protected void getAllPatientTreatmentData(DateTime? selDate)
    {
        MessageLabel.Text = string.Empty;

        var stu = (from u in db.tblTreatmentSheets
                   where u.TreatmentDate == selDate
                   orderby u.TreatmentSheetId descending
                   select new
                   {
                       u.TreatmentSheetId,
                       u.TreatmentTime,
                       u.Dosage,
                       u.TreatmentType,
                       u.TreatmentRoute,
                       u.TreatmentName,
                       PatientName = getPatientName(u.PatientId)
                   }).Distinct().ToList();
        if (stu.Count() > 0)
        {
            var desc = stu.OrderByDescending(p => p.TreatmentSheetId);
            grdSiblingRecords.DataSource = desc;
            grdSiblingRecords.DataBind();

            grdSiblingRecords.Visible = true;
            hideGrid.Visible = true;
        }
        else
        {
            grdSiblingRecords.Visible = false;
        }
    }
}