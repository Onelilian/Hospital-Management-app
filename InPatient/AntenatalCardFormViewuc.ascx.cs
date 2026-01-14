using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_AntenatalPageViewuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    private int StaffId, count = 0;
    HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];
            if (!string.IsNullOrEmpty(CookieValue.Values["StaffId"]))
                StaffId = Convert.ToInt32(CookieValue.Values["StaffId"]);

            if (!IsPostBack)
            {
                getData();
            }
        }
        else
        {
            Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
        }
    }

    protected void getData()
    {
        MessageLabel.Text = string.Empty;

        var billP = (from i in db.tblAntenatals
                     orderby i.AntenatalId descending
                     select new
                     {
                         i.AntenatalId,
                         PatientName = getPatName(i.PatientId),
                         DateRegistered = getDate(i.CreatedDate),
                         i.AntenatalStatus
                     }).Distinct().ToList();

        if (billP.Count() > 0)
        {
            var desc = billP.OrderByDescending(p => p.AntenatalId);
            lvData.DataSource = desc;
            lvData.DataBind();
            hideReport.Visible = true;

            lblReportTitle.Text = "REGISTERED ANTENATAL PATIENT REPORT";
        }
        else
        {
            MessageLabel.Text = "No patient was found registered for antenatal.";
            MessageLabel.Focus();
            hideReport.Visible = false;
            lvData.DataSource = null;
            lvData.DataBind();
        }
    }

    protected string getDate(DateTime? dt)
    {
        string dat = string.Empty;

        if (dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("MMM-dd-yyyy");
        }

        return dat;
    }

    protected string getPatName(int? patId)
    {
        string name = "";

        var pt = (from i in db.Patients
                  where i.PatientId == patId
                  select i).ToList().SingleOrDefault();

        if (pt != null)
        {
            if (!string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.FirstName + " " + pt.MidleName + " " + pt.LastName;
            }
            else if (string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.FirstName + " " + pt.MidleName + " " + pt.LastName;
            }
            else if (!string.IsNullOrEmpty(pt.Title) && string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.MidleName + " " + pt.LastName;
            }
            else if (!string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.FirstName + " " + pt.LastName;
            }
            else if (!string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.FirstName + " " + pt.MidleName;
            }
            else
            {
                name = pt.Title + " " + pt.FirstName;
            }

            name = name + " " + pt.ReferenceCardNumber;
        }

        name = name.ToUpper();

        return name;
    }

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

        if (!string.IsNullOrEmpty(hfSearchId.Value))
        {
            int patId = Convert.ToInt32(hfSearchId.Value);

            var billP = (from i in db.tblAntenatals
                         where i.PatientId == patId
                         orderby i.AntenatalId descending
                         select new
                         {
                             i.AntenatalId,
                             PatientName = getPatName(i.PatientId),
                             DateRegistered = getDate(i.CreatedDate),
                             i.AntenatalStatus
                         }).Distinct().ToList();

            if (billP.Count() > 0)
            {
                var desc = billP.OrderByDescending(p => p.AntenatalId);
                lvData.DataSource = desc;
                lvData.DataBind();
                hideReport.Visible = true;

                lblReportTitle.Text = txtSearch.Text.ToUpper() + " ANTENATAL RECORD";
            }
            else
            {
                MessageLabel.Text = "The selected patient did not register for antenatal.";
                MessageLabel.Focus();
                hideReport.Visible = false;
                lvData.DataSource = null;
                lvData.DataBind();
            }
        }
        else
        {
            MessageLabel.Text = "Please click on the patient from the list of patients displayed to filter record";
            MessageLabel.Focus();
        }
    }

    protected void lvData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("/InPatientV/AntenatalCardForm.aspx?id=" + id);
                break;
        }
    }
}