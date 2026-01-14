using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_treatmentAddView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string id, EmployeeNumber, sname, RoleDesc, RoleId;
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
        catch(Exception s)
        {
            string Message = "Server error encountered while loading page, you will be redirected to add treatment record page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='treatmentadd.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            var t = from i in db.Treatments
                    orderby i.TreatmentId descending
                     select new
                     {
                         i.TreatmentId,
                         i.TreatmentDescr,
                         Doc = i.Staff.FirstName + " " + i.Staff.LastName,
                         i.Remark,
                         i.CreatedDate,
                         i.CreatedBy,
                         Name = getPatientName(i.Patient.PatientId),
                     };
            if (t.Count() > 0)
            {
                ListViewData.DataSource = t;
                ListViewData.DataBind();
            }
            else
            {
                string Message = "No treatment record found, you will be redirected to add treatment record page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='treatmentadd.aspx';</script>");
            }
        }
        catch(Exception e)
        {
            lblMessage.Text = "Unable to contact database server, please try again.";
            lblMessage.Focus();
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
        try
        {
            var pad = (from m in db.Treatments where m.TreatmentId == Convert.ToInt32(e.CommandArgument.ToString())
                           select m).SingleOrDefault();

            switch (e.CommandName)
            {
                case ("Del"):
                    int id = Convert.ToInt32(e.CommandArgument);
                    deleteEmployee(id);

                    break;

                case ("Edt"):
                    if (pad != null)
                    {
                        id = Convert.ToInt32(e.CommandArgument);
                        Response.Redirect("TreatmentAdd.aspx?tid=" + id + "&id=" + pad.PatientId);
                    }
                    break;
            }
        }
        catch(Exception ex)
        {
            //
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = false;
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

                var deleteStudentDetails = from details in db.Treatments
                                           where details.TreatmentId == (id)
                                           select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.Treatments.DeleteOnSubmit(detail);
                }

                var au = (from i in db.Treatments
                          where i.TreatmentId == id
                          select i).SingleOrDefault();

                string TreatmentId = au.TreatmentId.ToString();
                string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                string ComplainId = au.ComplainId.ToString();
                string TreatmentDescr = au.TreatmentDescr;
                string PatientId = au.PatientId.ToString();
                string TreatedBy = au.TreatedBy.ToString();
                string Remark = au.Remark;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                oldvalue = TreatmentId + ", " + PatientVisitRecordId + ", " + ComplainId + ", " + TreatmentDescr + ", " + PatientId + ", " + TreatedBy + ", " + Remark;
                u.insertAtrail("Treatment", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                lblMessage.Text = "Record has been removed from the database.";
                string Message = lblMessage.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='treatmentView.aspx';</script>");
                getData();
            }
        }
        catch (Exception e)
        {
            lblMessage.Text = "Unable to delete treatment record, please try again.";
            lblMessage.Focus();
        }
    }
    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("treatmentadd.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Page not found at the moment, please try again later, you will be redirected to view treatment page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='TreatmentView.aspx';</script>");
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try {
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var t = from i in db.Treatments
                    where i.PatientId == StaffID
                    select new
                    {
                        i.TreatmentId,
                        i.TreatmentDescr,
                        Doc = i.Staff.FirstName + " " + i.Staff.LastName,
                        i.Remark,
                        i.CreatedDate,
                        i.CreatedBy,
                        Name = getPatientName(i.Patient.PatientId)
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
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
                else
                {
                    lblMessage.Text = "No Treatment record found for Patient";
                    Page.Focus();
                }
            }
        }
        catch (Exception)
        {
            lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            lblMessage.Focus();
        }
    }
}