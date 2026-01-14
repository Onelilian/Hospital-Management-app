using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PatientBillStatementDetails : System.Web.UI.UserControl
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
                  txtSearchDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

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
            
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
            int PatientVisitationId;
            string searchdate = string.Empty;
            if (!string.IsNullOrEmpty(txtSearchDate.Text))
            {
                searchdate = Convert.ToDateTime(txtSearchDate.Text).ToString("yyyy-MM-dd");
            }

            var ca = (from s in db.PatientVisitRecords
                      where s.PatientId == Convert.ToInt32(StaffID)
                      && s.VisitDate.Replace("/", "-") == searchdate
                      select s).SingleOrDefault();
            if (ca != null)
            {
                PatientVisitationId = Convert.ToInt32(ca.PatientVisitRecordId);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId 
                         where i.Patient.PatientId == StaffID
                            && i.BillDate.Replace("/", "-") == searchdate
                            && i.PatientVisitRecordId == PatientVisitationId

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             PatCategory = a.Description,
                             Description = i.Description,
                             Amount = string.Format("{0:c}", i.Amount),
                             i.BillDate,
                             BillType = i.BillingType.BillingTypeDesc,
                             i.PatientBillStateDetailsId,
                             i.CreatedDate
                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[5].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[5].Text);
                    }
                    PatientPatmentGridView.Columns[5].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridView.DataBind();
                    PrintReport.Visible = true;

                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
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
        }
        catch (Exception s)
        {

        }
    }

    protected void getData()
    {
        try
        {            
            string searchdate = string.Empty;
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
            if (!string.IsNullOrEmpty(txtSearchDate.Text))
            {
                searchdate = Convert.ToDateTime(txtSearchDate.Text).ToString("yyyy-MM-dd");
            }

          
                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId
                         where i.BillDate.Replace("/", "-") == searchdate
                           // && i.PatientVisitRecordId == PatientVisitationId
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                            // PatientTypes = getPatientType(pt.PatientId),
                            PatCategory = a.Description,
                             Description = i.Description,
                             Amount = string.Format("{0:c}", i.Amount),
                             i.BillDate,
                             BillType = i.BillingType.BillingTypeDesc,
                             i.PatientBillStateDetailsId,
                             i.CreatedDate

                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[5].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[5].Text);
                    }
                    PatientPatmentGridView.Columns[5].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridView.DataBind();
                    PrintReport.Visible = true;

                }
                else
                {
                    string Message = "No payment record found!";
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