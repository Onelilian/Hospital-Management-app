using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_ChildDeliveryListAdd : System.Web.UI.UserControl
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
            var b = (from a in db.ChildDeliveryTbls
                     join c in db.Patients on a.PatientID equals c.PatientId
                     join d in db.Staffs on a.StaffID equals d.StaffID
                     join dr in db.Drugs on a.DrugUseID equals dr.DrugId
                     orderby a.ChildDeliveryID descending
                     select new
                     {
                         a.ChildDeliveryID,
                         a.ChildWt,
                         a.Comment,
                         StaffID = d.FirstName + " " + d.LastName,
                         PatientID = c.FirstName + " " + c.LastName,
                         DrugUseID=dr.DrugDescription,
                         a.CRL,
                         a.HC,
                         a.SHC,
                         a.LengthChild,
                         a.BloodLoss,
                         a.DateDelivered,
                         a.Deformity,
                         a.TimeDelivered,
                         a.DurationFirstStage,
                         a.DurationSecondStage,
                         a.DurationThirdStage,
                         
                         
                     }).AsEnumerable().Select(p => new
                     {
                         p.PatientID,
                         p.StaffID,
                         p.ChildDeliveryID,
                         DateDelivered = getDate(p.DateDelivered),
                         p.ChildWt,
                         p.Comment,
                         p.CRL,
                         p.HC,
                         p.SHC,
                         p.LengthChild,
                         p.BloodLoss,
                         p.DurationThirdStage,
                         p.DurationSecondStage,
                         p.DurationFirstStage,
                         p.Deformity,
                         p.TimeDelivered,
                         p.DrugUseID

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
                    Response.Redirect("ChildDeliveryPage.aspx?id=" + id);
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