using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PatientListReport : System.Web.UI.UserControl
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

            if (ddlCriteria.SelectedValue == "Patient Category")
            {
                var p = (from i in db.Patients
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                         where i.PatientCategoryId == searchdate
                         from l in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             PatCategory = l.Description,
                             Phone = i.Mobile,
                             i.Photo,
                             i.GenoType,
                             i.Religion,
                             i.ReferenceCardNumber,
                             i.BloodGroup,
                             i.Address,
                             Gender = i.Gender,
                             i.CreatedDate
                         });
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
            else if (ddlCriteria.SelectedValue == "Patient TPA/HMO")
            {
                var p = (from i in db.Patients
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                         where i.PatientSchemeId == searchdate
                         from l in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             PatCategory = l.Description,
                             Phone = i.Mobile,
                             i.Photo,
                             i.GenoType,
                             i.Religion,
                             i.ReferenceCardNumber,
                             i.BloodGroup,
                             i.Address,
                             Gender = i.Gender,
                             i.CreatedDate
                         });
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
                     join pt in db.PatientTypes on i.PatientId equals pt.PatientTypeID into k
                     join a in db.PatientCategories on i.PatientCategoryId equals a.PatientCatId into b
                     from l in b.DefaultIfEmpty()
                     from d in k.DefaultIfEmpty()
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
                         Gender = i.Gender,
                         i.CreatedDate
                     });
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();
                    PatientPatmentGridView.PageSize = 200;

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

    protected void ddlCriteria_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlCriteria.SelectedValue == "Patient Category")
        {
            var cat = from j in db.PatientCategories
                      select new
                      {
                          Description = j.Description,
                          PatientCatId = j.PatientCatId
                      };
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
            else
            {
                PatCatDiv.Visible = false;
            }
        }
        else if (ddlCriteria.SelectedValue == "Patient TPA/HMO")
        {
            var sch = from j in db.SchemePriceCategories
                      select new
                      {
                         Description = j.SchemeName,
                         PatientCatId = j.SchemePriceCategoryId
                      };
            if (sch.Count() > 0)
            {
                ddlPatientCategory.DataSource = sch;
                ddlPatientCategory.DataTextField = "Description";
                ddlPatientCategory.DataValueField = "PatientCatId";
                ddlPatientCategory.DataBind();
                PatCatDiv.Visible = true;

                ddlPatientCategory.Enabled = true;
                ddlPatientCategory.CssClass = "form-control";
                ddlPatientCategory.BackColor = System.Drawing.Color.White;
            }
            else
            {
                PatCatDiv.Visible = false;
            }
        }
    }
    protected void PatientPatmentGridView_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        getData();
        PatientPatmentGridView.PageIndex = e.NewPageIndex;
        PatientPatmentGridView.DataBind();
    }
}