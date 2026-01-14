using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OperationsViewuc : System.Web.UI.UserControl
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
        var u = (from k in db.tblPatientProcedures
                 join h in db.tblProcedures on k.ProcedureID equals h.ProcedureID
                 join p in db.Patients on k.PatientId equals p.PatientId
                 orderby k.PatientProcedureID descending
                 select new
                 {
                     k.PatientProcedureID,
                     k.PatientId,
                     h.ProcedureName,
                     k.ProcedureDescription,
                     k.ProcedureID,
                     k.ProceedureDate,
                     k.ProceedureDoctorId,
                     PatientName = p.FirstName + " " + p.LastName

                 }).AsEnumerable()
                        .Select(p => new
                        {
                            p.PatientProcedureID,
                            p.PatientId,
                            p.ProcedureName,
                            p.ProcedureDescription,
                            p.ProcedureID,
                            p.ProceedureDoctorId,
                            p.PatientName,
                            ProceedureDate = Convert.ToDateTime(p.ProceedureDate).ToString("dd-MMM-yyyy")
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


    //========= Edit,Delete buttons inside ListView.
    protected void gvStaffEndofShiftReport_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Treatment"):
                int id = Convert.ToInt32(e.CommandArgument);
                var pp = (from k in db.tblPatientProcedures
                          where k.PatientProcedureID == id
                          select k).ToList().SingleOrDefault();
                if (pp != null)
                {
                    Response.Redirect("/bcu/OperationInPutOutPutTreatment?ProcedureID=" + id + "&PatientId=" + pp.PatientId);
                }
                break;


            case ("Notes"):
                id = Convert.ToInt32(e.CommandArgument);
                var p = (from k in db.tblPatientProcedures
                         where k.PatientProcedureID == id
                         select k).ToList().SingleOrDefault();
                if (p != null)
                {
                    Response.Redirect("/bcu/OperationNotesPrescription?ProcedureID=" + id + "&PatientId=" + p.PatientId);
                }
                break;
        }
    }
}