using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_patientView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, Patid, photourl, ext, Val;
    protected void Page_Load(object sender, EventArgs e)
    {
        try {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    //DeletePatient();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='/Login.aspx';</script>");
                }
            }
        }
        catch(Exception s)
        {
            string Message = "Server encountered an error while loading page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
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
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

    protected void getData()
    {
        try {
            var p = (from i in db.Patients
                     join m in db.PatientTPAHMOs on i.PatientId equals m.PatientId
                     join k in db.HMOs  on m.HMOID equals k.HMOID
                     where i.PatientId == m.PatientId && m.HMOID == k.HMOID
                     orderby i.PatientId descending                     
                     select new
                     {
                         Name = getPatientName(i.PatientId),
                         Phone = i.Mobile,
                         i.Religion,
                         i.ReferenceCardNumber,
                         i.BloodGroup,
                        SchemeName =  k.HMOName,
                        FileNumber =  i.IDProof,
                         i.Address,
                         i.Gender,
                         i.PatientId,
                         i.Occupation,
                         i.DOB,
                         i.CreatedDate
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No patient record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch(Exception s)
        {
            //MessageLabel.Text = "";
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
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                var deleteStudentDetails =
               from details in db.Patients
               where details.PatientId == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.Patients.DeleteOnSubmit(detail);
                }

                var au = (from a in db.Patients
                          where a.PatientId == id
                          select a).SingleOrDefault();

                string PatientId = au.PatientId.ToString();
                string ReferenceCardNo = au.ReferenceCardNumber;
                string AssignedNumber = au.AssignedNumber.ToString();
                string MaritalStatus = au.MaritalStatus;
                string LastName = au.LastName;
                string FirstName = au.FirstName;
                string MiddleName = au.MidleName;
                string Gender = au.Gender;
                string PatientCategoryId = au.PatientCategoryId.ToString();
                string BloodGroup = au.BloodGroup;
                string Genotype = au.GenoType;
                string Occupation = au.Occupation;
                string Mobile = au.Mobile;
                string Address = au.Address;
                string Religion = au.Religion;
                string NextOfKin = au.NextOfKin;
                string NextOfKinMobile = au.NextOfKinMobile;
                string AdmissionDate = au.AdmissionDate;
                string Title = au.Title;
                string Relationship = au.Relationship;
                string DOB = au.DOB;
                string StaffNum = au.StaffNumber;
                string NextOfKinAddr = au.NextofKinAddress;
                string Photo = au.Photo;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "PatientId, ReferenceCardNo, AssignedNumber, MaritalStatus, LastName, FirstName, MiddleName, Gender, PatientCategoryId, BloodGroup, Genotype, Occupation, Mobile, Address, Religion, NextOfKin, NextOfKinMobile, AdmissionDate, Title, Relationship, DOB, StaffNum, NextOfKinAddr, Photo";
                oldvalue = PatientId + ", " + ReferenceCardNo + ", " + AssignedNumber + ", " + MaritalStatus + ", " + LastName + ", " + FirstName + ", " + MiddleName + ", " + Gender + ", " + PatientCategoryId + ", " + BloodGroup + ", " + Genotype + ", " + Occupation + ", " + Mobile + ", " + Address + ", " + Religion + ", " + NextOfKin + ", " + NextOfKinMobile + ", " + AdmissionDate + ", " + Title + ", " + Relationship + ", " + DOB + ", " + StaffNum + ", " + NextOfKinAddr + ", " + Photo;
                u.insertAtrail("Patient", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Patient record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete patient record, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try {
           
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var t = (from i in db.Patients             
                    join m in db.PatientTPAHMOs on i.PatientId equals m.PatientId
                     join k in db.HMOs  on m.HMOID equals k.HMOID
                     where i.PatientId == StaffID && i.PatientId == m.PatientId && m.HMOID == k.HMOID
                     orderby i.PatientId descending                     
                     select new
                     {
                         Name = getPatientName(i.PatientId),
                         Phone = i.Mobile,
                         i.Religion,
                         i.ReferenceCardNumber,
                         i.BloodGroup,
                        SchemeName =  k.HMOName,
                        FileNumber =  i.IDProof,
                         i.Address,
                         i.Gender,
                         i.PatientId,
                         i.Occupation,
                         i.DOB,
                         i.CreatedDate
                     });
            if (t.Count() > 0)
            {
                GridViewData.DataSource = t;
                GridViewData.DataBind();
                MessageLabel.Text = "";
                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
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
                    MessageLabel.Text = "Patient record doesn't exist.";
                    MessageLabel.Focus();
                }
            }
        }
        catch(Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }


    protected void DeletePatient()
    {
        HttpCookie loginCookie = Request.Cookies["UserInfo"];
        if (loginCookie != null)
        {
            int rid = Convert.ToInt32(loginCookie.Values["RoleId"]);
           // int roleid;
            string username = loginCookie.Values["EmployeeNumber"];
            //var role = (from k in db.Roles where k.Roleid == rid select k).SingleOrDefault();
            //if (role != null)
            //{
            //     roleid = Convert.ToInt32(loginCookie.Values["RoleId"]);
            //    string Rolename = loginCookie.Values["Rolename"];
            //}

            if (username != null)
            {
                foreach (ListViewItem item in GridViewData.Items)
                {
                    ImageButton imgBtnDelete = (ImageButton)item.FindControl("imgBtnDelete");
                    if (rid == 7) // Admin
                    {

                        imgBtnDelete.Enabled = true;
                    }
                    else if (rid != 7) // Admin
                    {

                        imgBtnDelete.Enabled = false;
                    }

                }
                
                

            }
        }
    }
}