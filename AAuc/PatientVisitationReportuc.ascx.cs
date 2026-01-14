using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PatientVisitationReportuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];

        try
        {
            if (!IsPostBack)
            {
                if (CookieValue != null)
                {

                    var cat = (from j in db.PatientCategories
                               select new
                               {
                                   Description = j.Description,
                                   PatientCatId = j.PatientCatId
                               }).ToList();
                    if (cat.Count() > 0)
                    {
                        ddlPatientCategory.DataSource = cat;
                        ddlPatientCategory.DataTextField = "Description";
                        ddlPatientCategory.DataValueField = "PatientCatId";
                        ddlPatientCategory.DataBind();
                        PatCatDiv.Visible = true;

                        ddlPatientCategory.Enabled = true;
                        ddlPatientCategory.CssClass = "form-control";
                        ddlPatientCategory.BackColor = System.Drawing.Color.White;
                    }
                    
                    
                    

                    getData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='/Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Unable to load page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            int searchdate = 0 ;
            if (!string.IsNullOrEmpty(ddlPatientCategory.SelectedValue))
            {
                searchdate = Convert.ToInt32(ddlPatientCategory.SelectedValue);
            }

            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.Patients
                         join pt in db.PatientTypes on i.PatientTypeId equals pt.PatientTypeID
                         join vs in db.PatientVisitRecords on i.PatientId equals vs.PatientId
                         join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                         where i.PatientCategoryId == searchdate
                         && Convert.ToDateTime(vs.VisitDate) >= Startdate
                         && (Convert.ToDateTime(vs.VisitDate) <= EndDate)
                         from l in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(i.PatientId),
                             PatCategory = l.Description,
                             Phone = i.Mobile,
                             i.Photo,
                             i.GenoType,
                             i.Religion,
                             i.ReferenceCardNumber,
                             i.BloodGroup,
                             i.Address,
                             vs.VisitDate,
                             Gender = i.Gender,
                             i.CreatedDate
                         }).ToList().Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                    titlep.InnerText = "PATIENTS' HOSPITAL VISITATION REPORT BETWEEN " + StartDateTextBox.Text + " AND " + EndDateTextBox.Text;
                }
                else
                {
                    string Message = "No patient record found matching your search criteria!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }

            }
            else if (!string.IsNullOrEmpty(ddlPatientCategory.SelectedValue) && (string.IsNullOrEmpty(StartDateTextBox.Text) && string.IsNullOrEmpty(EndDateTextBox.Text)))
            {
                var p = (from i in db.Patients
                         join pt in db.PatientTypes on i.PatientTypeId equals pt.PatientTypeID
                         join vs in db.PatientVisitRecords on i.PatientId equals vs.PatientId
                         join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                         where i.PatientSchemeId == searchdate
                         from l in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(i.PatientId),
                             PatCategory = l.Description,
                             Phone = i.Mobile,
                             i.Photo,
                             i.GenoType,
                             i.Religion,
                             i.ReferenceCardNumber,
                             i.BloodGroup,
                             i.Address,
                             vs.VisitDate,
                             Gender = i.Gender,
                             i.CreatedDate
                         }).ToList().Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                }
                else
                {
                    string Message = "No patient record found matching your search criteria!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
            else
            {
                var p = (from i in db.Patients
                         join pt in db.PatientTypes on i.PatientTypeId equals pt.PatientTypeID
                         join vs in db.PatientVisitRecords on i.PatientId equals vs.PatientId
                         join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                         from l in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(i.PatientId),
                             PatCategory = l.Description,
                             Phone = i.Mobile,
                             i.Photo,
                             i.GenoType,
                             i.Religion,
                             i.ReferenceCardNumber,
                             i.BloodGroup,
                             i.Address,
                             vs.VisitDate,
                             Gender = i.Gender,
                             i.CreatedDate
                         }).ToList().Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                }

                var org = (from i in db.tblApplications
                           orderby i.ApplicationId descending
                           select i).Take(1).SingleOrDefault();

                if (org != null)
                {
                    lblAppName.InnerText = org.ApplicationName.ToUpper();
                    lblAddress.InnerText = org.Address;
                    lblEmailWebsite.InnerText = "Website URL: " + org.WebsiteURL + ". Email Address: " + org.EmailAddress;
                    lblTelephone.InnerText = org.Telephone;
                }
                else
                {
                    string Message = "No patient record found matching your search criteria!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
            
        }
        catch (Exception s)
        {

        }
    }

    protected void getData()
    {
        try
        {
            var org = (from i in db.tblApplications
                       orderby i.ApplicationId descending
                       select i).Take(1).SingleOrDefault();

            if (org != null)
            {
                lblAppName.InnerText = org.ApplicationName.ToUpper();
                lblAddress.InnerText = org.Address;
                lblEmailWebsite.InnerText = "Website URL: " + org.WebsiteURL + ". Email Address: " + org.EmailAddress;
                lblTelephone.InnerText = org.Telephone;
            }

            var p = (from i in db.Patients
                     join pt in db.PatientTypes on i.PatientTypeId equals pt.PatientTypeID
                     join vs in db.PatientVisitRecords on i.PatientId equals vs.PatientId
                     join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                     from l in b.DefaultIfEmpty()
                     select new
                     {
                         Name = getPatientName(i.PatientId),
                         PatCategory = l.Description,
                         Phone = i.Mobile,
                         i.Photo,
                         i.GenoType,
                         i.Religion,
                         i.ReferenceCardNumber,
                         i.BloodGroup,
                         i.Address,
                         vs.VisitDate,
                         Gender = i.Gender,
                         i.CreatedDate
                     }).ToList();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                }
                else
                {
                    string Message = "No patient record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            
        }
        catch (Exception s)
        {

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
        return sname.ToUpper();
    }

    protected string getPatientType(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.PatientTypes
                 join m in db.Patients on i.PatientTypeID equals m.PatientTypeId
                 where m.PatientId == id
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(p.TypeDescription))
        {
            sname = p.TypeDescription;
        }       
        else
        {
            sname = "UNDEFINED";
        }
        return sname.ToUpper();
    }

 
}