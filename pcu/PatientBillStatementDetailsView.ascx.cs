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
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    getData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../PatLogin';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
    }
    protected void getData()
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            var p = (from i in db.PatientBillStatementDetails
                     join q in db.PatientParents on i.PatientId equals q.Patientid
                       where q.ParentPinNum == CookieValue.Values["PinNumber"]
                     select new
                     {
                         Name = i.Patient.Title + " " + i.Patient.FirstName + " "
                         + i.Patient.LastName,
                         Description = i.PatientVisitRecord.Description,
                         i.Amount,
                         i.BillDate,
                         BillType = i.BillingType.BillingTypeDesc,
                         i.PatientBillStateDetailsId,
                         i.CreatedDate                        
            
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = s.Message;
        }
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