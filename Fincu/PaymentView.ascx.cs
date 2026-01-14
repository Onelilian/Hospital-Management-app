using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_paymentview : System.Web.UI.UserControl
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
            var p = (from i in db.BillingPayments
                     //join q in db.PatientParents on i.PatientId equals q.Patientid
                     //where q.ParentPinNum == CookieValue.Values["PinNumber"]
                     orderby i.BillPayId descending
                     select new
                     {
                         i.BillPayId,
                         Name = getPatientName(i.Patient.PatientId),
                         Description = i.Description,
                         i.AmountPaid,
                         i.TotalAmount,
                         i.ModeOfPayment,
                         i.Balance, 
                         i.CreatedDate

                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No payment record found!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again. ";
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
        return sname.ToUpper();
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