using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_patientView : System.Web.UI.UserControl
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
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
    }
    protected void getData()
    {
        try
        {
            //var w = (from q in db.PatientClearances)
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            var p = (from i in db.PatientParents
                     where i.ParentPinNum == CookieValue.Values["PinNumber"]
                     select new
                     {
                         Name = i.Patient.Title + " " + i.Patient.FirstName + " " + i.Patient.LastName,
                         Phone = i.Patient.Mobile,
                         i.Patient.Photo,
                         i.Patient.GenoType,
                         //i.Patient.DiagnosDescr,
                         i.Patient.Religion,
                         i.Patient.ReferenceCardNumber,
                         //i.Patient.DischargeDate,
                         i.Patient.BloodGroup,
                         i.Patient.Address,
                         i.Patient.Gender,
                         i.Patient.AdmissionDate,
                         i.Patient.PatientId,
                         i.Patient.CreatedDate
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
    }
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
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
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("AddPatient.aspx?id=" + id);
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
    void deleteEmployee(int id)
    {
        try
        {
            var deleteStudentDetails =
               from details in db.Patients
               where details.PatientId == (id)
               select details;
            foreach (var detail in deleteStudentDetails)
            {
                db.Patients.DeleteOnSubmit(detail);
            }
            db.SubmitChanges();
            getData();
        }
        catch (Exception ex)
        {
            MessageLabel.Text = ex.Message.ToString();
        }
    }
}