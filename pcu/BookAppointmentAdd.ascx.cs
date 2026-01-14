using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_BookAppointmentAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseId;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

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
        if (!IsPostBack)
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.PatientCategories
                         where a.PatientCatId.ToString() == id
                         select a).SingleOrDefault();

                txtDesc.Text = o.Description;
                SubmitButton.Text = "Edit";
            }
        }
    }
}