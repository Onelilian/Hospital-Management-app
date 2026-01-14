using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientComplainView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId, patid;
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
            MessageLabel.Text = "Error encountered while loading page.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var s = from a in db.PatientComplains
                    orderby a.ComplainId descending
                    select new
                    {
                        PatientId = getPatientName(a.Patient.PatientId),
                        StaffId = a.Staff.FirstName + " " + a.Staff.LastName,
                       TreatmentDescription = a.TreatmentPlan,
                        a.ComplainDate,
                        a.ComplainsDesc,
                        a.CreatedDate,
                        a.ComplainId
                    };
            if (s.Count() > 0)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No patient complain record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database, please try again later.";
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
                var au = (from a in db.PatientComplains
                          where a.ComplainId == id
                          select a).SingleOrDefault();
                int patid = Convert.ToInt32(au.PatientId);
                Response.Redirect("AddPatientComplain.aspx?id=" + id + "&patid=" + patid);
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

                var deleteWard = from details in db.PatientComplains
                                 where details.ComplainId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.PatientComplains.DeleteOnSubmit(detail);
                }

                var au = (from a in db.PatientComplains
                          where a.ComplainId == id
                          select a).SingleOrDefault();

                string ComplainId = au.ComplainId.ToString();
                string PatientId = au.PatientId.ToString();
                string StaffId = au.StaffId.ToString();
                string TreatmentId = au.TreatmentId.ToString();
                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                string ComplainDesc = au.ComplainsDesc;
                string ComplainDate = au.ComplainDate;
                string DiagnosisNote = au.DiagnosisNote;
                string TreatmentPlan = au.TreatmentPlan;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "ComplainId, PatientId, StaffId, TreatmentId, PatientVisitRecordId, ComplainDesc, ComplainDate, DiagnosisNote, TreatmentPlan";
                oldvalue = ComplainId + ", " + PatientId + ", " + StaffId + ", " + TreatmentId + ", " + PatientVisitRecordId + ", " + ComplainDesc + ", " + ComplainDate + ", " + DiagnosisNote + ", " + TreatmentPlan;
                u.insertAtrail("PatientComplain", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here

                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientComplainView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete patient complain, please try again later.";
            MessageLabel.Focus();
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

            var r = from a in db.PatientComplains
                    where a.Patient.PatientId == StaffID
                    orderby a.ComplainId descending
                    select new
                    {
                        PatientId = getPatientName(a.Patient.PatientId),
                        StaffId = a.Staff.FirstName + " " + a.Staff.LastName,
                        TreatmentDescription = a.TreatmentPlan,
                        a.ComplainDate,
                        a.ComplainsDesc,
                        a.CreatedDate,
                        a.ComplainId
                    };
            if (r.Count() > 0)
            {
                ListViewData.DataSource = r;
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
                MessageLabel.Text = "No Complain record for Patient";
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