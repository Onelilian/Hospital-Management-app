using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientVaccinationview : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                if (!IsPostBack)
                {
                    getData();
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../PatLogin';</script>");
            }

        }
        catch (Exception s)
        {
            string Message = "Unable to load page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void getData()
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];

            StartDateTextBox.Text = DateTime.Now.AddDays(-30).ToString("yyyy-MM-dd");
            EndDateTextBox.Text = DateTime.Now.ToString("yyyy-MM-dd");

            DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
            DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

            var pay = (from i in db.PatientVaccinations
                       join vac in db.Vaccination1s on i.VaccinationNameId equals vac.VaccinationId
                       join t in db.PatientTypes on i.Patient.PatientTypeId equals t.PatientTypeID
                       join sc in db.PatientCategories on i.PatientCategoryId equals sc.PatientCatId
                       where (i.VaccineDate >= Startdate && i.VaccineDate <= EndDate)
                       orderby i.PatientVaccineId descending
                       select new
                       {
                           i.PatientVaccineId,
                           Name = getPatientName(i.PatientId),
                           Category = sc.Description,
                           Types = t.TypeDescription,
                           Description = vac.VaccinationName,
                           AmountPaid = string.Format("{0:N}", i.VaccinePrice),
                           TotalAmount = string.Format("{0:N}", i.VaccinePrice),
                           i.VaccineDate

                       }).AsEnumerable()
                                         .Select(p => new
                                         {
                                             p.PatientVaccineId,
                                             p.Name,
                                             Description = p.Description,
                                             p.AmountPaid,
                                             p.TotalAmount,
                                             p.Types,
                                             p.Category,
                                             VaccineDate = getDate(p.VaccineDate)
                                         }).ToList();
            if (pay.Count() > 0)
            {
                GridViewData.DataSource = pay;
                GridViewData.DataBind();
                grid1.Visible = true;

                title.InnerText = "PATIENT VACCINATION RECORDS BETWEEN " + Startdate + " AND " + EndDate;
            }
            else
            {
                string Message = "No vaccination record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again. ";
            MessageLabel.Focus();
        }
    }


    protected void Submit(object sender, EventArgs e)
    {
        try
        {

            if (!string.IsNullOrEmpty(StartDateTextBox.Text) && !string.IsNullOrEmpty(EndDateTextBox.Text))
            {

                DateTime Startdate = Convert.ToDateTime(StartDateTextBox.Text);
                DateTime EndDate = Convert.ToDateTime(EndDateTextBox.Text);

                var pay = (from i in db.PatientVaccinations
                           join vac in db.Vaccination1s on i.VaccinationNameId equals vac.VaccinationId
                           join t in db.PatientTypes on i.Patient.PatientTypeId equals t.PatientTypeID
                           join sc in db.PatientCategories on i.PatientCategoryId equals sc.PatientCatId
                           where (i.VaccineDate >= Startdate && i.VaccineDate <= EndDate)
                           orderby i.PatientVaccineId descending
                           select new
                           {
                               i.PatientVaccineId,
                               Name = getPatientName(i.PatientId),
                               Category = sc.Description,
                               Types = t.TypeDescription,
                               Description = vac.VaccinationName,
                               AmountPaid = string.Format("{0:N}", i.VaccinePrice),
                               TotalAmount = string.Format("{0:N}", i.VaccinePrice),
                               i.VaccineDate
                           }).AsEnumerable()
                                     .Select(p => new
                                     {
                                         p.PatientVaccineId,
                                         p.Name,
                                         Description = p.Description,
                                         p.AmountPaid,
                                         p.TotalAmount,
                                         p.Types,
                                         p.Category,
                                         VaccineDate = getDate(p.VaccineDate)
                                     }).ToList();
                if (pay.Count() > 0)
                {
                    GridViewData.DataSource = pay;
                    GridViewData.DataBind();
                    grid1.Visible = true;

                    title.InnerText = "PATIENT VACCINATION RECORDS BETWEEN " + Startdate + " AND " + EndDate;
                }
                else
                {
                    string Message = "No vaccination record found!";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }


        }
        catch (Exception s)
        {

        }
    }

    protected string getPatientName(int? id)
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

    protected string getDate(DateTime? dt)
    {
        string dat = string.Empty;

        if (dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("MMM-dd-yyyy");
        }

        return dat;
    }


    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }
}