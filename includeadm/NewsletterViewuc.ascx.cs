using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includes_EventsNoticeView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();

    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    private string EmployeeNumber, sname, RoleDesc;
    private int RoleId, StaffID;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (user != null)
            {
                RoleId = Convert.ToInt32(user.Values["RoleId"]);
                sname = user.Values["sname"];
                EmployeeNumber = user.Values["EmployeeNumber"];
                RoleDesc = user.Values["RoleDesc"];
                StaffID = Convert.ToInt32(user.Values["StaffID"]);

                if (!IsPostBack)
                {
                    getData();
                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        catch (Exception c)
        {
            //
        }
    }

    protected void getData()
    {
        var u = (from k in db.NurseClosingReports
                 orderby k.NurseClosingReportId descending
                 select new
                 {
                     k.NurseClosingReportId,
                     k.NurseDailyReport,
                     k.NurseShift,
                     k.NurseStaffId,
                     k.ReportDate,
                     ReportedBy = k.NurseStaffId
                 }).AsEnumerable()
                        .Select(p => new
                        {
                            p.NurseClosingReportId,
                            p.NurseDailyReport,
                            p.NurseShift,
                            p.NurseStaffId,
                            ReportDate = Convert.ToDateTime(p.ReportDate).ToString("dd-MMM-yyyy"),
                            ReportedBy = getSName(p.ReportedBy)
                        }).ToList();
        if (u.Count() > 0)
        {
            gvStaffEndofShiftReport.DataSource = u;
            gvStaffEndofShiftReport.DataBind();
            grid1.Visible = true;
        }
        else
        {
            //

        }
    }

    protected string getStatus(DateTime? mDate)
    {
        string stat = string.Empty;

        if (mDate != null)
        {
            if (mDate >= DateTime.Now.Date)
            {
                stat = "Not concluded";
            }
            else
            {
                stat = "Concluded";
            }
        }

        return stat;
    }

    protected string getSName(int? nurseStaffId)
    {
        string stfName = string.Empty;

        var stf = (from i in db.Staffs
                   where i.StaffID == nurseStaffId
                   select i).ToList().SingleOrDefault();

        if (stf != null)
        {
            if(!string.IsNullOrEmpty(stf.FirstName) && !string.IsNullOrEmpty(stf.LastName))
            {
                stfName = stf.FirstName + " " + stf.LastName;
            }
            else if(string.IsNullOrEmpty(stf.FirstName) && !string.IsNullOrEmpty(stf.LastName))
            {
                stfName = stf.LastName;
            }
            else
            {
                stfName = stf.FirstName;
            }

            stfName = stfName.ToUpper();
        }

        return stfName;
    }

    //========= Edit,Delete buttons inside ListView.
    protected void gvStaffEndofShiftReport_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Print"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("/bcu/DailyShiftClosingReport?NurseClosingReportId=" + id);
                break;

            case ("Edt"):
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("/bcu/NurseDailyShiftClosingReport?NurseClosingReportId=" + id);
                break;
        }
    }
}