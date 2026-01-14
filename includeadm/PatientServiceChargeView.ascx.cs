using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientServiceChargeView : System.Web.UI.UserControl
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
            string Message = "Server error.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    void getData()
    {
        try
        {
            var s = from a in db.PatientServiceCharges
                    orderby a.PatientServiceChargeID descending
                    select new
                    {
                        a.PatientServiceChargeID,
                        PatientID = a.Patient.FirstName + " " + a.Patient.LastName,
                        a.Description,
                        a.ServiceChargeListID,                        
                        Price = "₦" + a.Price,
                        a.ServiceDate,
                        a.PaymentStatus
                    };
            if (s.Count() > 0)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No service charge record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch(Exception ex)
        {
            Label1.Text = "Unable to contact database server, please try again.";
            Label1.Focus();
        }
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
                deletePatientServiceCharge(id);
                
                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("AddPatientServiceCharge.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;


        }
    }
    void deletePatientServiceCharge(int id)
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

                var deletePSC = from details in db.PatientServiceCharges
                                where details.PatientServiceChargeID == (id)
                                select details;
                foreach (var detail in deletePSC)
                {
                    db.PatientServiceCharges.DeleteOnSubmit(detail);
                }

                var au = (from a in db.PatientServiceCharges
                          where a.PatientServiceChargeID == id
                          select a).SingleOrDefault();

                string PatientServiceChargeID = au.PatientServiceChargeID.ToString();
                string PatientVisitRecordID = au.PatientVisitRecordID.ToString();
                string PatientID = au.PatientID.ToString();
                string ServiceChargeListID = au.ServiceChargeListID.ToString();
                string ServiceDate = au.ServiceDate;
                string Price = au.Price.ToString();
                string Description = au.Description;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "PatientServiceChargeID, PatientVisitRecordID, PatientID, ServiceChargeListID, ServiceDate, Price, Description";
                oldvalue = PatientServiceChargeID + ", " + PatientVisitRecordID + ", " + PatientID + ", " + ServiceChargeListID + ", " + ServiceDate + ", " + Price + ", " + Description;
                u.insertAtrail("PatientServiceCharge", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here

                db.SubmitChanges();
                Label1.Text = "Record has been removed from the database.";
                string Message = Label1.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientServiceChargeView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            Label1.Text = "Unable to delete service charge record from the database.";
            Label1.Focus();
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

            var c = from a in db.PatientServiceCharges
                    where a.Patient.PatientId == StaffID
                    select new
                    {
                        PatientID = a.Patient.FirstName + " " + a.Patient.LastName,
                        a.Description,
                        a.ServiceChargeListID,
                        a.PatientServiceChargeID,
                        Price = "₦" + a.Price,
                        a.ServiceDate,
                        a.PaymentStatus
                    };
            if(c.Count() > 0)
            { 
               ListViewData.DataSource = c;
               ListViewData.DataBind();

               Label1.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                    txtname.Text = q.FirstName + " " + q.LastName;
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
                Label1.Text = "No service charge for the patient";
                Page.Focus();
            }
        }
        catch (Exception )
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }
    }
}
