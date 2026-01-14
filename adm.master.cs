using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class adm : System.Web.UI.MasterPage
{
	private const string AntiXsrfTokenKey = "__AntiXsrfToken";
	private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
	private string _antiXsrfTokenValue;

	BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
	HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];
	private string EmployeeNumber, sname, RoleDesc;
	private int RoleId = 0;

	protected void Page_Init(object sender, EventArgs e)
	{
		// The code below helps to protect against XSRF attacks
		var requestCookie = Request.Cookies[AntiXsrfTokenKey];
		Guid requestCookieGuidValue;
		if (requestCookie != null && Guid.TryParse(requestCookie.Value, out requestCookieGuidValue))
		{
			// Use the Anti-XSRF token from the cookie
			_antiXsrfTokenValue = requestCookie.Value;
			Page.ViewStateUserKey = _antiXsrfTokenValue;
		}
		else
		{
			// Generate a new Anti-XSRF token and save to the cookie
			_antiXsrfTokenValue = Guid.NewGuid().ToString("N");
			Page.ViewStateUserKey = _antiXsrfTokenValue;

			var responseCookie = new HttpCookie(AntiXsrfTokenKey)
			{
				HttpOnly = true,
				Value = _antiXsrfTokenValue
			};
			if (FormsAuthentication.RequireSSL && Request.IsSecureConnection)
			{
				responseCookie.Secure = true;
			}
			Response.Cookies.Set(responseCookie);
		}

		Page.PreLoad += master_Page_PreLoad;
	}

	protected void master_Page_PreLoad(object sender, EventArgs e)
	{
		if (!IsPostBack)
		{
			// Set Anti-XSRF token
			ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;
			ViewState[AntiXsrfUserNameKey] = Context.User.Identity.Name ?? String.Empty;
		}
		else
		{
			// Validate the Anti-XSRF token
			if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
				|| (string)ViewState[AntiXsrfUserNameKey] != (Context.User.Identity.Name ?? String.Empty))
			{
				throw new InvalidOperationException("Validation of Anti-XSRF token failed.");
			}
		}
	}

	protected void Page_Load(object sender, EventArgs e)
	{
		if (CookieValue != null)
		{
			EmployeeNumber = CookieValue.Values["EmployeeNumber"];
			sname = CookieValue.Values["sname"];
			RoleDesc = CookieValue.Values["Rolename"];
			if (CookieValue.Values["RoleId"] != null)
				RoleId = Convert.ToInt32(CookieValue.Values["RoleId"]);

			if (!IsPostBack)
			{
				if (RoleId > 0)
				{
					var lo = (from u in db.Staffs
							  where u.StaffNumber == EmployeeNumber
							  select u).SingleOrDefault();

					var app = (from u in db.tblApplications
							   select u).Take(1).SingleOrDefault();

					var role = (from k in db.Roles where k.Roleid == lo.RoleId select k).SingleOrDefault();
					
					if (role != null)
					{
						string rolename = "You are logged in as:  " + lo.StaffCategory.StaffCatDescr + "-" + role.RoleName;
						lblRoleName.Text = rolename;

						if (!string.IsNullOrEmpty(lo.FirstName) && !string.IsNullOrEmpty(lo.LastName))
							lblFullName.InnerText = lo.FirstName + " " + lo.LastName;
						else if (string.IsNullOrEmpty(lo.FirstName) && !string.IsNullOrEmpty(lo.LastName))
							lblFullName.InnerText = lo.LastName;
						else if (!string.IsNullOrEmpty(lo.FirstName) && string.IsNullOrEmpty(lo.LastName))
							lblFullName.InnerText = lo.FirstName;
					}

					if (app != null)
					{
						txtTitle.Text = app.ApplicationName.ToUpper();
						lblCompanyName.InnerText = app.ApplicationName.ToUpper();
					}
				}
			}
		}
		else
		{
			FormsAuthentication.RedirectToLoginPage();
		}
	}

	protected void Unnamed_LoggingOut(object sender, LoginCancelEventArgs e)
	{
		Context.GetOwinContext().Authentication.SignOut();
	}
    protected void Unnamed_ServerClick(object sender, EventArgs e)
    {
        HttpCookie user = Request.Cookies["UserInfo"];
        user.Expires = DateTime.UtcNow.AddMinutes(-1);
        Response.Cookies.Add(user);

        FormsAuthentication.RedirectToLoginPage();
    }
}