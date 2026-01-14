using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientParentView : System.Web.UI.UserControl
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
        var s = from a in db.PatientParents
                where a.ParentPinNum == CookieValue.Values["PinNumber"]
                select new
                {
                  patientFirstName=  a.Patient.FirstName + " " + a.Patient.LastName,
                    ParentID =  a.ParentId,
                    ParentName = a.ParentsName,
                   a.Email,
                   a.ParentPinNum,
                    MobileNo2 = a.Mobile2,
                    MobileNo1 = a.Mobile1,
                   a.Address
                 //  a.LastName
                };
        ListViewData.DataSource = s;
        ListViewData.DataBind();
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
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientParentView.aspx';</script>");
                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("AddPatientParent.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;


        }
    }

    void deleteEmployee(int id)
    {
        try
        {
            var deleteWard = from details in db.PatientParents
                             where details.ParentId == (id)
                             select details;
            foreach (var detail in deleteWard)
            {
                db.PatientParents.DeleteOnSubmit(detail);
            }
            db.SubmitChanges();
            getData();
        }
        catch (Exception ex)
        {
            MessageLabel.Text = ex.Message.ToString();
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
    //protected void Submit(object sender, EventArgs e)
    //{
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
