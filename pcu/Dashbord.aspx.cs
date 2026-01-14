using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_MyAccount : System.Web.UI.Page
{
    BCMSDataClassesDataContext sd = new BCMSDataClassesDataContext();
   // String strConnString = ConfigurationManager.ConnectionStrings["LMSDBConnectionString"].ConnectionString;

    DataSet ds = new DataSet();
    DataTable dt;
    DataTable dat;
    StringBuilder sta = new StringBuilder();
    private decimal bill;
    private int lab, visit;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue == null)
            {
                Response.Write("<script language='javascript'>window.alert('You do not have the capacity to view this page. Please contact the administrator..');window.location='../Patlogin.aspx';</script>");
            }
            else
            {
                var o = (from k in sd.PatientParents
                         where k.ParentPinNum == CookieValue.Values["PinNumber"]
                         select k).SingleOrDefault();

                var p = (from i in sd.PatientBillStatementDetails
                         where i.PatientId == o.Patientid
                         select i).SingleOrDefault();
                if (p != null)
                {
                    bill = Convert.ToDecimal(sd.GetPatientBillAmountbyDate(p.PatientId));
                    lab = (int)sd.GetLabTest();
                    visit = (int)sd.GetVisitRecord();

                    txtLab.Text = Convert.ToString(lab);
                    txtVisit.Text = Convert.ToString(visit);
                    txtBill.Text = Convert.ToString(bill);

                    FetchStaff();
                }
                else
                {

                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = ex.Message;

        }
    }
    protected void FetchStaff()
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            var o = (from k in sd.PatientParents
                     where k.ParentPinNum == CookieValue.Values["PinNumber"]
                     select k).SingleOrDefault();                    

            var p = from i in sd.PatientBillStatementDetails
                    where i.PatientId == o.Patientid
                    select new
                    {
                        Name = i.Patient.FirstName + i.Patient.LastName,
                        i.Description,
                        BillingType = i.BillingType.BillingTypeDesc,
                        i.Amount,
                                             
                        i.BillDate
                    };
            if (p != null)
            {
                gridCart.DataSource = p;
                gridCart.DataBind();
                grid1.Visible = true;
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = ex.Message;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
       // DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        FetchStaff();
    }
}