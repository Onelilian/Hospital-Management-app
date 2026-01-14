using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PatientBillStatementDetailshmo : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];

        try
        {
            if (CookieValue != null)
            {
            if (!IsPostBack)
            {
                
                    txtSearchDate.Text = DateTime.Now.AddDays(-31).ToString("yyyy-MM-dd");
                    EndDateTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");
                    
                    var sch = (from f in db.SchemePriceCategories
                               join k in db.HMOs on f.SchemeName equals k.HMOName
                               orderby k.HMOName ascending
                               select new
                               {
                                   k.HMOName,
                                   k.HMOID,
                                   f.SchemeName
                                   
                               });
                    if (sch.Count() > 0)
                    {
                        ddlSchemeName.DataSource = sch;
                        ddlSchemeName.DataTextField = "SchemeName";
                        ddlSchemeName.DataValueField = "HMOID";
                        ddlSchemeName.DataBind();
                        //ddlSchemeName.Items.Add(new ListItem("Select TPA/HMO", "0"));
                        ddlSchemeName.Items.Add(new ListItem("All TPA/HMO", "0"));
                        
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

                    //getData();
                }
                
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='/Login';</script>");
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
            //int PatientVisitationId;
            string searchdate = string.Empty, EndDatex = string.Empty;


            if (!string.IsNullOrEmpty(txtSearchDate.Text))
            {
                searchdate = txtSearchDate.Text;
                EndDatex = EndDateTextBox.Text;

                DateTime Startdate = Convert.ToDateTime(txtSearchDate.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);
            

                if (ddlSchemeName.SelectedItem.Text == "All TPA/HMO")
                {
                    var p = (from i in db.PatientBillStatementDetails
                             join pt in db.Patients on i.PatientId equals pt.PatientId
                             join ab in db.PatientCategories on i.Patient.PatientCategoryId equals ab.PatientCatId
                             join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId //into b
                             where  (Convert.ToDateTime(i.BillDate) >= Startdate
                                && Convert.ToDateTime(i.BillDate) <= EndDate)
                                  && pt.PatientSchemeId > 0
                             select new
                             {
                                 Name = getPatientName(pt.PatientId),
                                 PatCategory = ab.Description,
                                 Description = i.Description,
                                 Amount = string.Format("{0:c}", i.Amount),
                                 i.BillDate,
                                 BillType = i.BillingType.BillingTypeDesc,
                                 i.PatientBillStateDetailsId,
                                 HMOName = j.SchemeName,
                                 PaymentDetails = getPrescriptionPaymentDetails(i.ID, i.BillingTypeId,i.PatientBillStateDetailsId),
                                CreatedDate = i.CreatedDate.Replace("/", "-")
                             }).Distinct();
                    if (p.Count() > 0)
                    {
                        PatientPatmentGridView.DataSource = p;
                        PatientPatmentGridView.DataBind();

                        decimal sum = 0;
                        for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                        {
                            if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[8].Text))
                                sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[8].Text);
                        }
                        PatientPatmentGridView.Columns[8].FooterText = string.Format("{0:c}", sum);

                        PatientPatmentGridView.DataBind();
                        PrintReport.Visible = true;
                        titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;
                    }
                    else
                    {
                        string Message = "No payment record found!";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                }
                else if (ddlSchemeName.SelectedItem.Text != "All TPA/HMO" && ddlSchemeName.SelectedItem.Text != "Select TPA/HMO")
                {
                    var p = (from i in db.PatientBillStatementDetails
                             join pt in db.Patients on i.PatientId equals pt.PatientId
                             join ab in db.PatientCategories on i.Patient.PatientCategoryId equals ab.PatientCatId 
                             join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId
                             where (Convert.ToDateTime(i.BillDate) >= Startdate
                                && Convert.ToDateTime(i.BillDate) <= EndDate)
                                && pt.PatientSchemeId == Convert.ToInt32(ddlSchemeName.SelectedValue)
                            
                             select new
                             {
                                 Name = getPatientName(pt.PatientId),
                                 PatCategory = ab.Description,
                                 Description = i.Description,
                                 Amount = string.Format("{0:c}", i.Amount),
                                 i.BillDate,
                                 BillType = i.BillingType.BillingTypeDesc,
                                 i.PatientBillStateDetailsId,
                                 HMOName = j.SchemeName,
                                 PaymentDetails = getPrescriptionPaymentDetails(i.ID, i.BillingTypeId, i.PatientBillStateDetailsId),
                                CreatedDate = i.CreatedDate.Replace("/", "-")
                             }).Distinct();
                    if (p.Count() > 0)
                    {
                        PatientPatmentGridView.DataSource = p;
                        PatientPatmentGridView.DataBind();

                        decimal sum = 0;
                        for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                        {
                            if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[8].Text))
                                sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[8].Text);
                        }
                        PatientPatmentGridView.Columns[8].FooterText = string.Format("{0:c}", sum);

                        PatientPatmentGridView.DataBind();
                        PrintReport.Visible = true;

                        titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;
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
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            int PatientVisitationId;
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

            var ca = (from s in db.PatientVisitRecords
                      where s.PatientId == Convert.ToInt32(StaffID)
                      && s.VisitDate.Replace("/", "-") == searchdate
                      select s).SingleOrDefault();
            if (ca != null)
            {
                PatientVisitationId = Convert.ToInt32(ca.PatientVisitRecordId);              

                var p = (from i in db.PatientBillStatementDetails
                         //join presc in db.Prescriptions on i.PatientVisitRecordId equals presc.PatientVisitRecordId into pr
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join ab in db.PatientCategories on i.Patient.PatientCategoryId equals ab.PatientCatId
                         join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId 
                         where i.PatientId == StaffID
                            && i.BillDate.Replace("/", "-") == searchdate
                            && i.PatientVisitRecordId == PatientVisitationId
                            && pt.PatientSchemeId > 0
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                            // PatientTypes = getPatientType(pt.PatientId),
                             PatCategory = ab.Description,
                            PatientScheme = j.SchemeName,
                             Description = i.Description,
                             Amount = string.Format("{0:c}", i.Amount),
                             i.BillDate,
                             BillType = i.BillingType.BillingTypeDesc,
                             i.PatientBillStateDetailsId,
                             HMOName = j.SchemeName,
                             PaymentDetails = getPrescriptionPaymentDetails(i.ID, i.BillingTypeId, i.PatientBillStateDetailsId),
                            CreatedDate = i.CreatedDate.Replace("/", "-")

                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridView.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridView.Rows[i].Cells[8].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridView.Rows[i].Cells[8].Text);
                    }
                    PatientPatmentGridView.Columns[8].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridView.DataBind();
                    PrintReport.Visible = true;
                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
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

    protected string getPrescriptionPaymentDetails(int? id, int? TypeId,int? pid)
    {
        string sname = string.Empty;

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
        var p = (from i in db.Prescriptions
                 join pm in db.PatientBillStatementDetails on i.PrescriptionId equals pm.ID
                 where i.PrescriptionId == id && pm.BillingTypeId == 102 && pm.BillingTypeId == TypeId
                 select i).SingleOrDefault();

        var lab = (from i in db.LabTestRequests
                   join pm in db.PatientBillStatementDetails on i.LaboratoryNameId equals pm.ID
                   where i.LaboratoryNameId == id && pm.BillingTypeId == 100 && pm.BillingTypeId == TypeId
                   select i).SingleOrDefault();
        

        if (p != null)
        {
            if (!string.IsNullOrEmpty(p.Drug.DrugDescription))
            {
                sname = p.Drug.DrugDescription + " - Quantity: " + p.Quantity + ". " + p.Drugs;
            }
           
        }
        else if (lab != null)
        {
            if (!string.IsNullOrEmpty(lab.LabCenterName))
            {
                sname = lab.LabCenterName;
            }
            
        }
        else
        {
            sname =  Convert.ToString(getPaymentDetails(pid));
        }
        return sname.ToUpper();
    }

    protected string getPaymentDetails(int? id)
    {
        string sname = string.Empty;

        var lab = (from i in db.PatientBillStatementDetails
                 where i.PatientBillStateDetailsId == id 
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(lab.Description))
        {
            sname = lab.Description;
        }
        
        return sname.ToUpper();
    }

}