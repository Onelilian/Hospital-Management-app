using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reports_PatientDepositsDetails : System.Web.UI.UserControl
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
                    txtSearchDate.Text = DateTime.Now.AddDays(-61).ToString("yyyy-MM-dd");
                  EndDateTextBox.Text = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");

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
                      ddlSchemeName.Items.Insert(1, "All TPA/HMO");
                      ddlSchemeName.Items.Insert(0, "Select TPA/HMO");
                      ddlSchemeName.Visible = false;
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
            //int PatientVisitationId;
            string searchdate = string.Empty, EndDatex = string.Empty;
            DateTime Startdate = DateTime.Now.Date;
            DateTime EndDate = DateTime.Now.Date;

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
                searchdate = txtSearchDate.Text;
                EndDatex = EndDateTextBox.Text;

                 Startdate = Convert.ToDateTime(txtSearchDate.Text);
                 EndDate = Convert.ToDateTime(EndDateTextBox.Text);
            }

                //if (ddlSchemeName.SelectedItem.Text == "All TPA/HMO")
                //{
                //    var p = (from i in db.PatientDeposits
                //             join pt in db.Patients on i.PatientID equals pt.PatientId
                //             join ab in db.PatientCategories on i.Patient.PatientCategoryId equals ab.PatientCatId into ba
                //             join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId //into b
                //             where (db.GETDateConverted(i.DepositDate.ToString().Replace("/", "-")) >= db.GETDateConverted(searchdate)
                //                  && db.GETDateConverted(i.DepositDate.ToString().Replace("/", "-")) <= db.GETDateConverted(EndDatex))
                //                  && pt.PatientSchemeId > 0
                //             //from a in b.DefaultIfEmpty()
                //             from m in ba.DefaultIfEmpty()
                //             select new
                //             {
                //                 Name = getPatientName(pt.PatientId),
                //                 PatCategory = m.Description,
                //                 Description = "Patient Deposit",
                //                 Amount = string.Format("{0:c}", i.AmountDeposited),
                //                 BillDate = i.DepositDate,
                //                 BillType = "Deposit",
                //                 i.PatientDepositID,
                //                CreatedDate = i.CreatedDate
                //             });
                //    if (p.Count() > 0)
                //    {
                //        PatientPatmentGridView.DataSource = p;
                //        PatientPatmentGridView.DataBind();

                //        titleId.InnerText = titleId.InnerText + " " + ddlSchemeName.SelectedItem.Text;
                //    }
                //    else
                //    {
                //        string Message = "No payment record found!";
                //        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                //    }
                //}
                //else if (ddlSchemeName.SelectedItem.Text != "All TPA/HMO" && ddlSchemeName.SelectedItem.Text != "Select TPA/HMO")
                //{
                    var p = (from i in db.PatientDeposits
                             join pt in db.Patients on i.PatientID equals pt.PatientId
                             join ab in db.PatientCategories on i.Patient.PatientCategoryId equals ab.PatientCatId
                             //join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId //into b
                             where  Convert.ToDateTime(i.DepositDate) >= Startdate
                                && (Convert.ToDateTime(i.DepositDate) <= EndDate)
                             select new
                             {
                                 Name = getPatientName(pt.PatientId),
                                 PatCategory = ab.Description,
                                 Description = "Patient Deposit",
                                 Amount = string.Format("{0:c}", i.AmountDeposited),
                                 BillDate = i.DepositDate,
                                 BillType = "Deposit",
                                 i.PatientDepositID,
                                 CreatedDate = i.CreatedDate
                             });
                    if (p.Count() > 0)
                    {
                        PatientPatmentGridView.DataSource = p;
                        PatientPatmentGridView.DataBind();

                        titleId.InnerText = titleId.InnerText ;
                    }
                    else
                    {
                        string Message = "No payment record found!";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                //}
            //}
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
            DateTime searchdate = DateTime.Now.Date;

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
                searchdate = Convert.ToDateTime(txtSearchDate.Text);
            }

            var ca = (from s in db.PatientVisitRecords
                      where s.PatientId == Convert.ToInt32(StaffID)
                      && s.VisitDate.Replace("/", "-") == searchdate.ToString()
                      select s).SingleOrDefault();
            if (ca != null)
            {
                PatientVisitationId = Convert.ToInt32(ca.PatientVisitRecordId);              

                var p = (from i in db.PatientDeposits
                         join pt in db.Patients on i.PatientID equals pt.PatientId
                         join ab in db.PatientCategories on i.Patient.PatientCategoryId equals ab.PatientCatId 
                         //join j in db.SchemePriceCategories on i.Patient.PatientSchemeId equals j.SchemePriceCategoryId into b
                         where i.PatientID == StaffID
                            && i.DepositDate == searchdate
                            && i.PatientVisitRecordId == PatientVisitationId
                         select new
                         {
                             Name = getPatientName(pt.PatientId),
                             PatCategory = ab.Description,
                             Description = "Patient Deposit",
                             Amount = string.Format("{0:c}", i.AmountDeposited),
                             BillDate = i.DepositDate,
                             BillType = "Deposit",
                             i.PatientDepositID,
                             CreatedDate = i.CreatedDate

                         });
                if (p.Count() > 0)
                {
                    PatientPatmentGridView.DataSource = p;
                    PatientPatmentGridView.DataBind();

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

    protected void PatientPatmentGridView_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("PatientAdmissionDeposit.aspx?id=" + id);
                break;
        }
    }
}