using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_labTestRequest : System.Web.UI.UserControl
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
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    getdata();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error.";
            MessageLabel.Focus();
        }       
    }
    protected void getdata()
    {
        try
        {
            var p = from k in db.Patients
                    select new
                    {
                        Names = k.FirstName + " " + k.LastName,
                        k.PatientId
                    };
            if (p != null)
            {
                ddlPatientName.DataSource = p;
                ddlPatientName.DataTextField = "Names";
                ddlPatientName.DataValueField = "PatientId";
                ddlPatientName.DataBind();
            }

            var d = from i in db.Staffs
                    where i.StaffCatID == 1
                    select new
                    {
                        Name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                        i.StaffID
                    };
            if (d.Count() > 0)
            {
                ddlDoc.DataSource = d;
                ddlDoc.DataTextField = "Name";
                ddlDoc.DataValueField = "StaffID";
                ddlDoc.DataBind();
            }

            var lt = from j in db.Staffs
                     where j.StaffCatID == 4
                     select new
                     {
                         Name = j.FirstName + " " + j.LastName + "_" + j.StaffCategory.StaffCatDescr,
                         j.StaffID
                     };
            if (lt.Count() > 0)
            {
                ddlLabTechName.DataSource = lt;
                ddlLabTechName.DataTextField = "Name";
                ddlLabTechName.DataValueField = "StaffID";
                ddlLabTechName.DataBind();
            }

            var ln = from a in db.LaboratoryNames
                     select new
                     {
                         a.LaboratoryName1,
                         a.LaboratoryNameId
                     };
            if (ln.Count() > 0)
            {
                ddlLabCenterName.DataSource = ln;
                ddlLabCenterName.DataTextField = "a.LaboratoryName1";
                ddlLabCenterName.DataValueField = "LaboratoryNameId";
                ddlLabCenterName.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.LabTestRequests
                         where a.LabTestRequestId == Convert.ToInt32(id)
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtLabTechRemark.Text = o.LabTechnicianRemark;
                    txtResult.Text = o.UploadUrl2;
                    ddlDoc.SelectedValue = Convert.ToString(o.RequestedDoctorId);
                    ddlPatientName.SelectedValue = Convert.ToString(o.PatientId);
                    ddlLabCenterName.SelectedValue = Convert.ToString(o.LaboratoryNameId);
                    ddlLabTechName.SelectedValue = o.LabTechnicianName;

                    SubmitButton.Text = "Edit";
                    //txtItemName.ReadOnly = true;
                    //txtItemName.BackColor = Color.White;
                }
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (SubmitButton.Text == "Submit")
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    LabTestRequest ltr = new LabTestRequest();
                    ltr.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                    ltr.Doc = ddlDoc.SelectedValue;
                    //ltr.RequestedDoctorId = Convert.ToInt32(ddlDoc.SelectedValue);
                    ltr.LabCenterName = ddlLabCenterName.SelectedValue;
                    ltr.RequestDate = DateTime.Now.ToString("yyyy-MM-dd");
                    ltr.UploadUrl2 = txtResult.Text;
                    ltr.LabTechnicianName = ddlLabTechName.SelectedValue;
                    ltr.LabTechnicianRemark = txtLabTechRemark.Text;
                    ltr.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    db.LabTestRequests.InsertOnSubmit(ltr);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "LabTestRequestId, PatientId, LaboratoryNameId, PatientVisitRecordId, LabSpecimenId, LabTechnicianRemark, RequestDate, RequestedDoctorId, LabCenterName, TestResult, LabTechnicianName, ResultOutDate, Doc, SpecimenDescr";
                    newvalue = ltr.LabTestRequestId.ToString() + ", " + ltr.PatientId.ToString() + ", " + ltr.LaboratoryNameId.ToString() + ", " + ltr.PatientVisitRecordId.ToString() + ", " + ltr.LabSpecimenId.ToString() + ", " + ltr.LabTechnicianRemark + ", " + ltr.RequestDate + ", " + ltr.RequestedDoctorId.ToString() + ", " + ltr.LabCenterName + ", " + ltr.UploadUrl2 + ", " + ltr.LabTechnicianName + ", " + ltr.ResultOutDate + ", " + ltr.Doc  + ", "  + ltr.SpecimenDescr;
                    u.insertAtrail("LabTestRequest", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here
                }

            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to insert lab test request into the database, please try again.";
            MessageLabel.Focus();
        }
       
    }
}