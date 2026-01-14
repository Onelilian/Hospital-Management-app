using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientParentView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, Patid;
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
            //MessageLabel.Text = s.Message;
        }
    }

    void getData()
    {
        try
        {
            var s = from a in db.PatientParents
                    orderby a.ParentId descending
                    select new
                    {
                        patientFirstName = a.Patient.FirstName + " " + a.Patient.LastName,
                        ParentID = a.ParentId,
                        ParentName = a.ParentsName,
                        a.Email,
                        a.ParentPinNum,
                        MobileNo2 = a.Mobile2,
                        MobileNo1 = a.Mobile1,
                        a.Address
                        //  a.LastName
                    };
            if (s.Count() > 0)
            {
                ListViewData.DataSource = s;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No patient parent record found! You will be redirected to add patient parent page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddPatientParent.aspx';</script>");
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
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
                deleteEmployee(id);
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
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                var deleteWard = from details in db.PatientParents
                                 where details.ParentId == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                   db.PatientParents.DeleteOnSubmit(detail);
                }

                var au = (from a in db.PatientParents
                          where a.ParentId == id
                          select a).SingleOrDefault();

                if (au != null)
                {
                    string ParentId = au.ParentId.ToString();
                    string Email = au.Email;
                    string Mobile1 = au.Mobile1;
                    string Mobile2 = au.Mobile2;
                    string Address = au.Address;
                    string ParentsName = au.ParentsName;
                    string ParentPinNum = au.ParentPinNum;
                    string Patientid = au.Patientid.ToString();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue;
                    fieldname = oldvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "ParentId, Email, Mobile2, Mobile1, Address, ParentsName, ParentPinNum, PatientId";
                    oldvalue = ParentId + ", " + Email + ", " + Mobile1 + ", " + Mobile2 + ", " + Address + ", " + ParentsName + ", " + ParentPinNum + ", " + Patientid;

                    u.insertAtrail("PatientParent", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientParentView.aspx';</script>");
                    getData();
                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete patient parent record, please try again.";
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

            var t = from a in db.PatientParents
                    where a.Patient.PatientId == StaffID
                    select new
                    {
                        patientFirstName = a.Patient.FirstName + " " + a.Patient.LastName,
                        ParentID = a.ParentId,
                        ParentName = a.ParentsName,
                        a.Email,
                        a.ParentPinNum,
                        MobileNo2 = a.Mobile2,
                        MobileNo1 = a.Mobile1,
                        a.Address
                        //  a.LastName
                    };
            if (t.Count() > 0)
            {
                ListViewData.DataSource = t;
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
                else
                {
                    MessageLabel.Text = "No Parent record for Patient";
                    Page.Focus();
                }
            }
        }
        catch(Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}
