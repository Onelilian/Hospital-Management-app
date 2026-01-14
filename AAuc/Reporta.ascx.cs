using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_Reporta : System.Web.UI.UserControl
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
                        StartDateTextBox.Text = DateTime.Now.AddDays(-60).ToString("yyyy-MM-dd");
                        EndDateTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");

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

            var p = (from i in db.BillingPayments
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     where i.PatientId == Convert.ToInt32(hfStaffId.Value)
                     && (Convert.ToDateTime(i.CreatedDate) >= Convert.ToDateTime(Startdate)
                     && Convert.ToDateTime(i.CreatedDate) <= Convert.ToDateTime(EndDate))
                     select new
                     {
                         Name = getPatientName(i.Patient.PatientId),
                         //PatientScheme = pt.SchemePriceCategory.SchemeName,
                         //PatientTypes = getPatientType(pt.PatientId),
                         Description = i.PatientVisitRecord.Description,
                         i.AmountPaid,
                         i.TotalAmount,
                         i.ModeOfPayment,
                         i.Balance,
                         i.CreatedDate

                     }).Distinct();
            if (p.Count() > 0)
            {
                PatientPatmentGridView.DataSource = p;
                PatientPatmentGridView.DataBind();
                PrintReport.Visible = true;
            }
            else
            {
                string Message = "No payment record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                PrintReport.Visible = false;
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
            string Startdate = StartDateTextBox.Text;
            string EndDate = EndDateTextBox.Text;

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

            var p = (from i in db.BillingPayments
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     where i.PatientId == Convert.ToInt32(hfStaffId.Value)
                     && (Convert.ToDateTime(i.CreatedDate) >= Convert.ToDateTime(Startdate)
                     && Convert.ToDateTime(i.CreatedDate) <= Convert.ToDateTime(EndDate))
                     select new
                     {
                         Name = getPatientName(i.Patient.PatientId),
                         //PatientScheme = pt.SchemePriceCategory.SchemeName,
                        // PatientTypes = getPatientType(pt.PatientId),
                         Description = i.PatientVisitRecord.Description,
                         i.AmountPaid,
                         i.TotalAmount,
                         i.ModeOfPayment,
                         i.Balance,
                         i.CreatedDate

                     }).Distinct();
            if (p.Count() > 0)
            {
                PatientPatmentGridView.DataSource = p;
                PatientPatmentGridView.DataBind();
                PrintReport.Visible = true;
            }
            else
            {
                string Message = "No payment record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                PrintReport.Visible = false;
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