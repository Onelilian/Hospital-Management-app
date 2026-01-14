using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientHistoryView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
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
                    txtGender.BackColor = System.Drawing.Color.White;
                    txtAge.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error, please try again later.";
            MessageLabel.Focus();
        }
    }
    void getData()
    {
        try
        {
            var y = from i in db.PatientPastHistories
                    join p in db.Patients on i.PatientId equals p.PatientId
                    orderby i.PatientPastMedicationId descending
                    select new
                    {
                        ContactName = getPatientName(p.PatientId),
                        i.PatientPastMedicationId,
                        i.PastHospitalAdmission,
                        i.Alcohol,
                        i.Asthma,
                        i.COPD,
                        i.Epilepsy,
                        i.HBP,
                        i.KnownAlergy,
                        i.OperationSurgery,
                        i.Others
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No patient history found, you will be redirected to add patient history page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddPatientHistory';</script>");
            }
        }
        catch(Exception ex)
        {
            //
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

    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.

            //case ("Del"):
            //    //==== Getting id of the selelected record(We have passed on link button's command argument property).
            //    int id = Convert.ToInt32(e.CommandArgument);
            //    //==== Call delete method and pass id as argument.
            //    deleteEmployee(id);
            //    MessageLabel.Text = "Record has been removed from the database.";
            //    string Message = MessageLabel.Text;
            //    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='EmergencyContactView.aspx';</script>");
            //    break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("AddPatientHistory.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }
    protected void Submit(object sender, EventArgs e)
    {
        try {

            MessageLabel.Text = "";
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
            int passid;

            //use linq to get PatientPastMedicationId to be passed to PatientHistoryAdd page
            var p = (from i in db.PatientPastHistories
                     where i.PatientId == StaffID
                     select new
                     {
                         i.PatientPastMedicationId
                     }).SingleOrDefault();

            passid = Convert.ToInt32(p.PatientPastMedicationId);


            var y = from i in db.PatientPastHistories
                    where i.PatientId == StaffID
                    orderby i.CreatedDate descending
                    select new
                    {
                        ContactName = i.Patient.Title + " " + i.Patient.FirstName + " " + i.Patient.LastName,
                        i.PatientPastMedicationId,
                        i.PastHospitalAdmission,
                        i.Alcohol,
                        i.Asthma,
                        i.COPD,
                        i.Epilepsy,
                        i.HBP,
                        i.KnownAlergy,
                        i.OperationSurgery,
                        i.Others
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;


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
                
            }
            else
            {
                string Message = "No patient history found for " + txtSearch.Text + ", you will be redirected to add patient history page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                Response.Redirect("AddPatientHistory.aspx?passid=" +passid);
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}