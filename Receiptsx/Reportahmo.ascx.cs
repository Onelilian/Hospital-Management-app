using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_Reportahmo : System.Web.UI.UserControl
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
                        StartDateTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");
                        EndDateTextBox.Text = DateTime.Now.AddDays(30).ToString("yyyy-MM-dd");

                        var sch = (from f in db.SchemePriceCategories
                                   select new
                                   {
                                       f.SchemeName,
                                       f.SchemePriceCategoryId
                                   });
                        if (sch.Count() > 0)
                        {
                            ddlSchemeName.DataSource = sch;
                            ddlSchemeName.DataTextField = "SchemeName";
                            ddlSchemeName.DataValueField = "SchemePriceCategoryId";
                            ddlSchemeName.DataBind();
                            ddlSchemeName.Items.Add(new ListItem("All TPA/HMO", "1"));
                            ddlSchemeName.Items.Add(new ListItem("Select TPA/HMO", "0"));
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
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            string Startdate = StartDateTextBox.Text;
            string EndDate = EndDateTextBox.Text;

            if (ddlSchemeName.SelectedValue == "1")
                {            
            var p = (from i in db.BillingPayments
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId // into b
                     where //i.PatientId == Convert.ToInt32(hfStaffId.Value) &&
                    Convert.ToDateTime(i.CreatedDate.Replace("/", "-")) >= Convert.ToDateTime(Startdate)
                     && (Convert.ToDateTime(i.CreatedDate.Replace("/","-")) <= Convert.ToDateTime(EndDate))
                     && pt.PatientSchemeId > 0
                     //from a in b.DefaultIfEmpty()
                     select new
                     {
                         Name = getPatientName(i.Patient.PatientId),
                         PatientScheme = j.SchemeName,
                         //PatientTypes = getPatientType(pt.PatientId),
                         Description = i.PatientVisitRecord.Description,
                         i.AmountPaid,
                         i.TotalAmount,
                         i.ModeOfPayment,
                         i.Balance,
                       CreatedDate =  i.CreatedDate.Replace("/", "-")

                     });
            if (p.Count() > 0)
            {
                PatientPatmentGridView.DataSource = p;
                PatientPatmentGridView.DataBind();

                titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;
            }
            else
            {
                string Message = "No payment record found for " + ddlSchemeName.SelectedItem.Text + "!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
                }
            else if (ddlSchemeName.SelectedValue != "1" && ddlSchemeName.SelectedValue == "0")
            {

                var p = (from i in db.BillingPayments
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId // into b
                         where //i.PatientId == Convert.ToInt32(hfStaffId.Value) &&
                        Convert.ToDateTime(i.CreatedDate.Replace("/", "-")) >= Convert.ToDateTime(Startdate)
                         && (Convert.ToDateTime(i.CreatedDate.Replace("/", "-")) <= Convert.ToDateTime(EndDate))
                         && pt.PatientSchemeId == Convert.ToInt32(ddlSchemeName.SelectedValue)
                         //from a in b.DefaultIfEmpty()
                         select new
                         {
                             Name = getPatientName(i.Patient.PatientId),
                             PatientScheme = j.SchemeName,
                             //PatientTypes = getPatientType(pt.PatientId),
                             Description = i.PatientVisitRecord.Description,
                             i.AmountPaid,
                             i.TotalAmount,
                             i.ModeOfPayment,
                             i.Balance,
                             CreatedDate = i.CreatedDate.Replace("/", "-")

                         });
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                    titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;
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
                    string Message = "No payment record found for " + ddlSchemeName.SelectedItem.Text + "!";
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
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
            DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);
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

            var sch = (from f in db.SchemePriceCategories
                       select new
                       {
                           f.SchemeName,
                           f.SchemePriceCategoryId
                       });
            if(sch.Count() > 0)
            {
                ddlSchemeName.DataSource = sch;
                ddlSchemeName.DataTextField = "SchemeName";
                ddlSchemeName.DataValueField = "SchemePriceCategoryId";
                ddlSchemeName.DataBind();
                ddlSchemeName.Items.Insert(0, "Select TPA/HMO");
            }

            var p = (from i in db.BillingPayments
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId // into b
                     where //i.PatientId == Convert.ToInt32(hfStaffId.Value) &&
                      Convert.ToDateTime(i.CreatedDate) >= Startdate 
                     && (Convert.ToDateTime(i.CreatedDate) <= EndDate)
                     && j.SchemePriceCategoryId == Convert.ToInt32(ddlSchemeName.SelectedValue)
                     //from a in b.DefaultIfEmpty()
                     select new
                     {
                         Name = getPatientName(i.Patient.PatientId),
                         PatientScheme = j.SchemeName,
                        // PatientTypes = getPatientType(pt.PatientId),
                         Description = i.PatientVisitRecord.Description,
                         i.AmountPaid,
                         i.TotalAmount,
                         i.ModeOfPayment,
                         i.Balance,
                         i.CreatedDate

                     });
            if (p.Count() > 0)
            {
                PatientPatmentGridView.DataSource = p;
                PatientPatmentGridView.DataBind();
               
            }
            else
            {
                string Message = "No payment record found for " + ddlSchemeName.SelectedItem.Text + "!";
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