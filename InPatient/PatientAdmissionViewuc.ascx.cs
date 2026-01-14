using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientAdmissionViewuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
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
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error.";
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.PatientAdmissions
                     orderby i.AdmissionId descending
                     select new
                     {
                         i.AdmissionId,
                         i.PatientVisitRecordId,
                         PatientName = getPatName(i.PatientId),
                         i.PatientId,
                         WardName = getWardName(i.WardRoomID),
                         i.AdmissionStatus,
                         AdmissionDate = getDate(i.AdimissionDate)
                     }).Take(100).ToList();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                MessageLabel.Text = "No patient admission record found.";
                MessageLabel.Focus();
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server at this moment.";
            MessageLabel.Focus();
        }
    }
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("PatientAdmissionAdd.aspx?Id=" + id);
                break;

            case ("Chart"):
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("NurseTreatmentSheet.aspx?Id=" + id);
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        getData();
    }

    protected string getDate(DateTime? dt)
    {
        string dat = "";

        if (dt != null)
            dat = Convert.ToDateTime(dt).ToString("MMM-dd-yyyy");

        return dat;
    }

    protected string getWardName(int? WardRoomId)
    {
        string name = "";

        var wrdRoom = (from i in db.wardrooms
                       where i.WardRoomID == WardRoomId
                       select i).ToList().SingleOrDefault();

        if (wrdRoom != null)
        {
            name = wrdRoom.RoomNumber;
        }

        return name;
    }

    protected string getPatName(int? PatId)
    {
        string name = "";

        var pat = (from i in db.Patients
                   where i.PatientId == PatId
                   select i).ToList().SingleOrDefault();

        if (pat != null)
        {
            if (!string.IsNullOrEmpty(pat.Title) && !string.IsNullOrEmpty(pat.FirstName) && !string.IsNullOrEmpty(pat.LastName))
                name = pat.Title + " " + pat.FirstName + " " + pat.LastName;
            else if (string.IsNullOrEmpty(pat.Title) && !string.IsNullOrEmpty(pat.FirstName) && !string.IsNullOrEmpty(pat.LastName))
                name = pat.FirstName + " " + pat.LastName;
            else if (!string.IsNullOrEmpty(pat.Title) && string.IsNullOrEmpty(pat.FirstName) && !string.IsNullOrEmpty(pat.LastName))
                name = pat.Title + " " + pat.LastName;
            else if (!string.IsNullOrEmpty(pat.Title) && !string.IsNullOrEmpty(pat.FirstName) && string.IsNullOrEmpty(pat.LastName))
                name = pat.Title + " " + pat.FirstName;
            else
                name = pat.FirstName;
        }

        return name;
    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string SearchName = Request.Form[txtSearch.UniqueID];
            string SearchID = Request.Form[hfSearchId.UniqueID];

            var p = (from i in db.PatientAdmissions
                     where i.PatientId == Int32.Parse(SearchID)
                     orderby i.AdmissionId descending
                     select new
                     {
                         i.AdmissionId,
                         i.PatientVisitRecordId,
                         PatientName = getPatName(i.PatientId),
                         i.PatientId,
                         WardName = getWardName(i.WardRoomID),
                         i.AdmissionStatus,
                         AdmissionDate = getDate(i.AdimissionDate)
                     }).ToList();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
        }
    }
}