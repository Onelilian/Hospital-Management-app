using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_VaccinationFeeReportuc : System.Web.UI.UserControl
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
                        StartDateTextBox.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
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
            PatientPatmentGridView.DataSource = null;
            PatientPatmentGridView.DataBind();
            PrintReport.Visible = false;
            if (!string.IsNullOrEmpty(ddlType.SelectedValue))
            {
                if(ddlType.SelectedValue == "Private")
                {
                    GetPrivatePatients();
                }
                else if(ddlType.SelectedValue == "HMO")
                {
                    GetHMOPatients();
                }
                else if (ddlType.SelectedValue == "All")
                {
                    GetAllVaccinatedPatients();
                }
                else
                {
                    string Message = "No vaccinated patient record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
            else
            {
                string Message = "Type is required. Please select one of the three.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                PrintReport.Visible = false;
            }

        }
        catch (Exception s)
        {
           
        }
    }

    void GetPrivatePatients()
    {
        if (!string.IsNullOrEmpty(txtSearch.Text))
        {
            int VaccineId = Convert.ToInt32(hfVaccineId.Value);
            string Type = ddlType.SelectedValue;

            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && (pt.PatientSchemeId >0)
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                        && Convert.ToDateTime(i.BillDate) >= Startdate
                            && (Convert.ToDateTime(i.BillDate) <= EndDate)
                            && vac.VaccinationId == VaccineId

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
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
                    PatientPatmentGridView.Visible = true;
                    PatientPatmentGridViewHMO.Visible = false;


                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
            else
            {
                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && (pt.PatientSchemeId >0)
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                            && vac.VaccinationId == VaccineId
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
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
                    PatientPatmentGridView.Visible = true;
                    PatientPatmentGridViewHMO.Visible = false;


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
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                //string Startdate = StartDateTextBox.Text;
                //string EndDate = EndDateTextBox.Text;
                string Type = ddlType.SelectedValue;

                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && (pt.PatientSchemeId >0)
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                         && Convert.ToDateTime(i.BillDate) >= Startdate
                            && (Convert.ToDateTime(i.BillDate) <= EndDate)

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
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
                    PatientPatmentGridView.Visible = true;
                    PatientPatmentGridViewHMO.Visible = false;


                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
        }
    }

    void GetHMOPatients()
    {
        if (!string.IsNullOrEmpty(txtSearch.Text))
        {
            int VaccineId = Convert.ToInt32(hfVaccineId.Value);
            string Type = ddlType.SelectedValue;

            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join hm in db.HMOs on pt.PatientSchemeId equals hm.HMOID
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && (pt.PatientSchemeId > 0)
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                        && Convert.ToDateTime(i.BillDate) >= Startdate
                            && (Convert.ToDateTime(i.BillDate) <= EndDate)
                            && vac.VaccinationId == VaccineId

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             SchemeName = hm.HMOName,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
                             i.BillDate,
                             BillType = i.BillingType.BillingTypeDesc,
                             i.PatientBillStateDetailsId,
                             i.CreatedDate
                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridViewHMO.DataSource = p;
                    PatientPatmentGridViewHMO.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridViewHMO.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridViewHMO.Rows[i].Cells[6].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridViewHMO.Rows[i].Cells[6].Text);
                    }
                    PatientPatmentGridViewHMO.Columns[6].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridViewHMO.DataBind();
                    PrintReport.Visible = true;
                    PatientPatmentGridViewHMO.Visible = true;
                    PatientPatmentGridView.Visible = false;



                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
            else
            {
                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId
                         join hm in db.HMOs on pt.PatientSchemeId equals hm.HMOID
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && (pt.PatientSchemeId > 0)
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                            && vac.VaccinationId == VaccineId
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             SchemeName = hm.HMOName,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
                             i.BillDate,
                             BillType = i.BillingType.BillingTypeDesc,
                             i.PatientBillStateDetailsId,
                             i.CreatedDate
                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridViewHMO.DataSource = p;
                    PatientPatmentGridViewHMO.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridViewHMO.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridViewHMO.Rows[i].Cells[6].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridViewHMO.Rows[i].Cells[6].Text);
                    }
                    PatientPatmentGridViewHMO.Columns[6].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridViewHMO.DataBind();
                    PrintReport.Visible = true;
                    PatientPatmentGridViewHMO.Visible = true;
                    PatientPatmentGridView.Visible = false;


                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                //string Startdate = StartDateTextBox.Text;
                //string EndDate = EndDateTextBox.Text;
                string Type = ddlType.SelectedValue;

                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId
                         join hm in db.HMOs on pt.PatientSchemeId equals hm.HMOID
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && (pt.PatientSchemeId > 0)
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                         && Convert.ToDateTime(i.BillDate) >= Startdate
                            && (Convert.ToDateTime(i.BillDate) <= EndDate)

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             SchemeName = hm.HMOName,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
                             i.BillDate,
                             BillType = i.BillingType.BillingTypeDesc,
                             i.PatientBillStateDetailsId,
                             i.CreatedDate
                         }).Distinct();
                if (p.Count() > 0)
                {
                    PatientPatmentGridViewHMO.DataSource = p;
                    PatientPatmentGridViewHMO.DataBind();

                    decimal sum = 0;
                    for (int i = 0; i < PatientPatmentGridViewHMO.Rows.Count; ++i)
                    {
                        if (!string.IsNullOrEmpty(PatientPatmentGridViewHMO.Rows[i].Cells[6].Text))
                            sum += Convert.ToDecimal(PatientPatmentGridViewHMO.Rows[i].Cells[6].Text);
                    }
                    PatientPatmentGridViewHMO.Columns[6].FooterText = string.Format("{0:c}", sum);

                    PatientPatmentGridViewHMO.DataBind();
                    PrintReport.Visible = true;
                    PatientPatmentGridViewHMO.Visible = true;
                    PatientPatmentGridView.Visible = false;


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
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
        }
    }

    void GetAllVaccinatedPatients()
    {
        if (!string.IsNullOrEmpty(txtSearch.Text))
        {
            int VaccineId = Convert.ToInt32(hfVaccineId.Value);
            string Type = ddlType.SelectedValue;

            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                        && Convert.ToDateTime(i.BillDate) >= Startdate
                            && (Convert.ToDateTime(i.BillDate) <= EndDate)
                            && vac.VaccinationId == VaccineId

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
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
                    PatientPatmentGridView.Visible = true;
                    PatientPatmentGridViewHMO.Visible = false;
                    


                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
            else
            {
                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                            && vac.VaccinationId == VaccineId
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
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
                    PatientPatmentGridView.Visible = true;
                    PatientPatmentGridViewHMO.Visible = false;


                }
                else
                {
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
        }
        else
        {
            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {
                //string Startdate = StartDateTextBox.Text;
                //string EndDate = EndDateTextBox.Text;
                string Type = ddlType.SelectedValue;

                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var p = (from i in db.PatientBillStatementDetails
                         join pt in db.Patients on i.PatientId equals pt.PatientId
                         join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                         join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                         join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                         join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                         where i.BillingTypeId == 106
                            && i.Amount > 0 && i.PaymentStatus == "Paid"
                         && Convert.ToDateTime(i.BillDate) >= Startdate
                            && (Convert.ToDateTime(i.BillDate) <= EndDate)

                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             //PatientScheme = pt.SchemePriceCategory.SchemeName,
                             // PatientTypes = getPatientType(pt.PatientId),
                             Doctor = dr.FirstName + " " + dr.LastName,
                             PatCategory = a.Description,
                             Description = vac.VaccinationName,
                             Amount = i.Amount,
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
                    PatientPatmentGridView.Visible = true;
                    PatientPatmentGridViewHMO.Visible = false;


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
                    string Message = "No payment record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    PrintReport.Visible = false;
                }
            }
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

            var p = (from i in db.PatientBillStatementDetails
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                     join con in db.PatientVaccinations on i.PatientId equals con.PatientId
                     join vac in db.Vaccination1s on con.VaccinationNameId equals vac.VaccinationId
                     join a in db.PatientCategories on i.Patient.PatientCategoryId equals a.PatientCatId //into b
                     join dr in db.Staffs on con.VaccineAdministeredBy equals dr.StaffID
                     where i.BillingTypeId == 106
                        && i.Amount > 0 && i.PaymentStatus == "Paid"
                         && (Convert.ToDateTime(i.BillDate) >= Convert.ToDateTime(Startdate)
                         && Convert.ToDateTime(i.BillDate) <= Convert.ToDateTime(EndDate))
                       
                     select new
                     {
                         Name = getPatientName(pt.PatientId),
                         //PatientScheme = pt.SchemePriceCategory.SchemeName,
                         // PatientTypes = getPatientType(pt.PatientId),
                         Doctor = dr.FirstName + " " + dr.LastName,
                         PatCategory = a.Description,
                         Description = vac.VaccinationName,
                         Amount = i.Amount,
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
                PatientPatmentGridView.Visible = true;
                PatientPatmentGridViewHMO.Visible = false;

               
                
                //lblTotalAmt.Text = string.Format("{0:c}", sum);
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