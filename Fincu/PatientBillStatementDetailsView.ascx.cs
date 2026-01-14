using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientBillStatementDetailsView : System.Web.UI.UserControl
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
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    ddlPatientCat.BackColor = System.Drawing.Color.White;
                    ddlPatientCat.CssClass = "form-control";
                }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../PatLogin';</script>");
                }
            
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error occured.";
            MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        try
        {           
            var p = (from i in db.PatientBillStatementDetails
                     join pt in db.Patients on i.PatientId equals pt.PatientId
                    orderby i.PatientBillStateDetailsId descending
                     select new
                     {
                         Name =  getPatientName(pt.PatientId),
                         Description = i.PatientVisitRecord.Description,
                         BillingDescription = i.Description,
                         Amount = string.Format("{0:c}", i.Amount),                        
                         i.BillDate,
                         BillType = i.BillingType.BillingTypeDesc,
                         i.PatientBillStateDetailsId,
                         i.CreatedDate                     
            
                     }).Distinct();
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;


            }
            else
            {
                string Message = "No Patient bill statement record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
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
        return sname;
    }

    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                var t = (from i in db.PatientBillStatementDetails
                        join pt in db.Patients on i.PatientId equals pt.PatientId
                    where i.Patient.PatientId == StaffID
                    select new
                    {
                        Name = getPatientName(pt.PatientId),
                        Description = i.PatientVisitRecord.Description,
                        Amount = string.Format("{0:c}", i.Amount),
                        BillingDescription = i.Description,
                        i.BillDate,
                        BillType = i.BillingType.BillingTypeDesc,
                        i.PatientBillStateDetailsId,
                        i.CreatedDate
                    }).Distinct();
            if (t.Count() > 0)
            {
                GridViewData.DataSource = t;
                GridViewData.DataBind();

                var cat = from j in db.PatientCategories
                          select new
                          {
                              j.Description,
                              j.PatientCatId
                          };
                if (cat.Count() > 0)
                {
                    ddlPatientCat.DataSource = cat;
                    ddlPatientCat.DataTextField = "Description";
                    ddlPatientCat.DataValueField = "PatientCatId";
                    ddlPatientCat.DataBind();

                    ddlPatientCat.Enabled = false;
                    ddlPatientCat.CssClass = "form-control";
                    ddlPatientCat.BackColor = System.Drawing.Color.White;
                }

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;

                    if (q.PatientCategoryId > 0)
                    {
                        ddlPatientCat.SelectedValue = Convert.ToString(q.PatientCategoryId);
                    }
                }
                MessageLabel.Text = "";
            }
            else
            {
                MessageLabel.Text = "No Billing Statement record for Patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}