using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientServiceChargeView : System.Web.UI.UserControl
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
            string mssg = s.Message;
        }
    }
    void getData()
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        var s = from a in db.PatientServiceCharges
                join q in db.PatientParents on a.PatientID equals q.ParentId
                where q.ParentPinNum == CookieValue.Values["PinNumber"]
                select new
                {
                    a.PatientID,
                    a.Description,
                    a.ServiceChargeListID,
                    a.Price,
                    a.ServiceDate
                    };

        ListViewData.DataSource = s;
        ListViewData.DataBind();
    }
   
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {

    }
}
