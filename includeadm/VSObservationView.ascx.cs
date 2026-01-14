using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_VSObservationView : System.Web.UI.UserControl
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
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Error encountered while loading page, you will be redirected to add VS observation page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VSObservationAdd.aspx';</script>");
        }
    }
    void getData()
    {
        try
        {
            var s = (from a in db.VSObservationCharts
                    orderby a.ObservationChartId descending
                    select new
                    {
                        PatientId = getPatientName(a.ObservationChartId),
                        a.T,
                        a.R,
                        a.P,
                        a.BP,
                        a.ObserveDate,
                        a.ObserveTime,
                        a.ObserveDesr,
                        a.CreatedDate,
                        VistRecordId = a.PatientVisitRecordId,
                        a.ObservationChartId,
                        a.Remark,
                        Staff = a.Staff.FirstName + " " + a.Staff.LastName
                    }).Distinct();
            if (s.Count() > 0)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No VS Observation record found, you will be redirected to add observation page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VSObservationAdd.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            //lblMessage.Text = "Unable to contact database server, please try again.";
            //lblMessage.Focus();
        }
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 join k in db.VSObservationCharts on i.PatientId equals k.PatientId
                 where k.ObservationChartId == id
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
                Response.Redirect("VSObservationAdd.aspx?id=" + id);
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

                var deleteWard = from details in db.VSObservationCharts
                                 where details.ObservationChartId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.VSObservationCharts.DeleteOnSubmit(detail);
                }

                var au = (from a in db.VSObservationCharts
                          where a.ObservationChartId == id
                          select a).SingleOrDefault();

                string ObservationChartId = au.ObservationChartId.ToString();
                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                string PatientID = au.PatientId.ToString();
                string ObserverDescr = au.ObserveDesr;
                string ObserveBy = au.ObserveBy.ToString();
                string BP = au.BP;
                string Remark = au.Remark;
                string ObserveDate = au.ObserveDate;
                string ObserveTime = au.ObserveTime;
                string T = au.T;
                string R = au.R;
                string P = au.P;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "ObservationChartId, PatientVisitRecordId, PatientID, ObserverDescr, ObserveBy, BP, Remark, ObserveDate, ObserveTime, T, R, P";
                oldvalue = ObservationChartId + ", " + PatientVisitRecordId + ", " + PatientID + ", " + ObserverDescr + ", " + ObserveBy + ", " + BP + ", " + Remark + ", " + ObserveDate + ", " + ObserveTime + ", " + T + ", " + R + ", " + P;
                u.insertAtrail("VSObservationChart", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                lblMessage.Text = "Record has been removed from the database.";
                string Message = lblMessage.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VSObservationView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Unable to delete selected record, please try again.";
            lblMessage.Focus();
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
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var w = from a in db.VSObservationCharts
                    where a.Patient.PatientId == StaffID
                    select new
                    {
                        PatientId = getPatientName(a.Patient.PatientId),
                        a.BP,
                        a.T,
                        a.R,
                        a.P,
                        a.ObserveDate,
                        a.ObservationChartId,
                        a.ObserveTime,
                        a.ObserveDesr,
                        a.CreatedDate,
                        VistRecordId = a.PatientVisitRecordId,
                        a.Remark,
                        Staff = a.Staff.FirstName + " " + a.Staff.LastName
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
                lblMessage.Text = "";
            }
            else
            {
                lblMessage.Text = "No VSObservation record for patient.";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            lblMessage.Focus();
        }
    }
}