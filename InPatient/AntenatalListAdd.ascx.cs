using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_AntenatalListAdd : System.Web.UI.UserControl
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
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    //getdata();
                    getDataView();
                    loadingDropData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error";
            MessageLabel.Focus();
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
    void getDataView()
    {
        try
        {
            var b = (from a in db.AnteNatalTbls
                     join c in db.Patients on a.PatientID equals c.PatientId
                     orderby a.AnteNatalID descending
                     select new
                     {
                         a.AnteNatalID,
                         a.PatientID,
                         a.DurationOfPregnancy,
                         FileNumber = c.ReferenceCardNumber,
                         a.DateOfLabour,
                         a.LMPDate,
                         a.StaffID,
                         a.NoDead,
                         a.NoAlive,
                         a.BirthWeight,
                         a.FamilyHistory,
                         a.PregnancyLabourPuerpeum,
                         a.PreviousHistory,
                         a.PreviousPregnancies,

                     }).AsEnumerable().Select(p => new
                     {
                         p.PatientID,
                         p.AnteNatalID,
                         DateOfLabour = getDate(p.DateOfLabour),
                         RegisteredBy = getStfName(p.StaffID),
                         PatientName = getPatientName(p.PatientID),
                         p.DurationOfPregnancy,
                         p.NoDead,
                         p.NoAlive,
                         p.BirthWeight,
                         p.FamilyHistory,
                         p.PregnancyLabourPuerpeum,
                         p.PreviousHistory,
                         p.PreviousPregnancies,
                         LMPDate = getDate(p.LMPDate),
                     }).ToList();
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
            }
            else
            {
                //string Message = "No ward record found, you will be redirected to add ward page.";
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWard.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }

    protected string getStfName(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Staffs
                 where i.StaffID == id
                 select i).SingleOrDefault();
        if (p != null)
        {
            if (!string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
            {
                sname = p.FirstName + " " + p.LastName;
            }
            else if (string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
            {
                sname = p.LastName;
            }
            else
            {
                sname = p.FirstName;
            }
        }

        return sname.ToUpper();
    }

    protected string getPatientName(int? id)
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
        return sname.ToUpper() + "-" + p.ReferenceCardNumber;
    }

    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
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
                    Response.Redirect("AntenatalPage.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    void loadingDropData()
    {
        var a = (from i in db.doctors
                 select new
                 {
                     i.Doctorid,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        //if (a != null)
        //{
        //    ddlDoctorName.DataSource = a;
        //    ddlDoctorName.DataTextField = "FullName";
        //    ddlDoctorName.DataValueField = "Doctorid";
        //    ddlDoctorName.DataBind();
        //    ddlDoctorName.Items.Insert(0, "Select Doctor");
        //}

        var b = (from i in db.Patients
                 select new
                 {
                     i.PatientId,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        //if (b != null)
        //{
        //    ddlPatientNumber.DataSource = b;
        //    ddlPatientNumber.DataTextField = "FullName";
        //    ddlPatientNumber.DataValueField = "PatientId";
        //    ddlPatientNumber.DataBind();
        //    ddlPatientNumber.Items.Insert(0, "Select Patient");
        //}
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

                var deleteWard = from details in db.AnteNatalTbls
                                 where details.AnteNatalID == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.AnteNatalTbls.DeleteOnSubmit(detail);
                }

                var au = (from y in db.AnteNatalTbls
                          where y.AnteNatalID == id
                          select y).SingleOrDefault();

                string WardId = au.AnteNatalID.ToString();
                string WardName = au.PatientID.ToString();

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "WardId, WardName";
                oldvalue = WardId + ", " + WardName;
                u.insertAtrail("Ward", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
                getDataView();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete ward record from the database, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getDataView();
    }
}