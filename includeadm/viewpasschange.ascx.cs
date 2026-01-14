using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Config_viewpasschange : System.Web.UI.UserControl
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
                    var sf = from s in db.ResetPasses
                             from k in db.Staffs
                             where s.PassChangeStaffID == k.StaffID
                             orderby s.ChangeDate descending
                             select new
                             {
                                 StaffName = k.LastName + " " + k.FirstName,
                                 s.PassChangeReason,
                                 s.HRcomment,
                                 s.CreatedBy,
                                 ChangeDate = getDate(s.ChangeDate)
                             };
                    if (sf.Count() > 0)
                    {
                        GridView1.DataSource = sf;
                        GridView1.DataBind();
                        grid1.Visible = true;
                    }
                    else
                    {
                        string Message = "No password change record found, you will be redirected to password change page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='pschange.aspx';</script>");
                    }
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected string getDate(DateTime? recDate)
    {
        string dat = "";

        if (recDate != null)
        {
            dat = Convert.ToDateTime(recDate).ToString("MMM-dd-yyyy");
        }

        return dat;
    }
}