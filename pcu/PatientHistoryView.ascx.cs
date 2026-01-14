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
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../PatLogin';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
    }
    void getData()
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        var o = (from k in db.PatientParents
                 where k.ParentPinNum == CookieValue.Values["PinNumber"]
                 select k).SingleOrDefault();

        var y = from i in db.PatientPastHistories
                where i.PatientId == o.Patientid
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
        }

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
    //protected void Submit(object sender, EventArgs e)
    //{
    //    var y = from i in db.PatientPastHistories
    //            where i.Patient.ReferenceCardNumber == txtSearch.Text
    //            orderby i.CreatedDate descending
    //            select new
    //            {
    //                ContactName = i.Patient.Title + " " + i.Patient.FirstName + " " + i.Patient.LastName,
    //                i.PatientPastMedicationId,
    //                i.PastHospitalAdmission,
    //                i.Alcohol,
    //                i.Asthma,
    //                i.COPD,
    //                i.Epilepsy,
    //                i.HBP,
    //                i.KnownAlergy,
    //                i.OperationSurgery,
    //                i.Others
    //            };
    //    if (y.Count() > 0)
    //        GridViewData.DataSource = y;
    //    GridViewData.DataBind();
    //    grid1.Visible = true;

    //    var q = (from s in db.Patients
    //             where s.ReferenceCardNumber == txtSearch.Text
    //             select s).SingleOrDefault();

    //    if (q != null)
    //    {
    //        txtname.Text = q.FirstName + " " + q.LastName;
    //        if (q.Gender == "F")
    //            txtGender.Text = "Female";
    //        else if (q.Gender == "M")
    //        {
    //            txtGender.Text = "Male";
    //        }
    //        txtAge.Text = q.DOB;
    //    }
    //}
}