using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using System.IO;
using System.Net;
using System.Data.SqlClient;
using System.Data;
using System.Net.Mail;
using System.Configuration;
using System.Activities;
using System.Net.NetworkInformation;

public partial class login : System.Web.UI.Page
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    // UserAuditClass uac = new UserAuditClass();
    private const string AntiXsrfTokenKey = "__AntiXsrfToken";
    private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
    private string _antiXsrfTokenValue;
    protected void Page_Init(object sender, EventArgs e)
    {
        try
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
        catch (Exception)
        {
            //
        }
    }
    protected void master_Page_PreLoad(object sender, EventArgs e)
    {
        try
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
        catch (Exception)
        {
            //
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        var rec = (from i in db.tblApplications
                   select i).ToList().SingleOrDefault();
        if (rec != null)
        {
            Page.Title = rec.ApplicationName.ToUpper() + " :: LOGIN";
            appName.InnerText = rec.ApplicationName.ToUpper();
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            string user = txtStaffNo.Text.Replace("'", "''");
            string password = txtPass.Text.Replace("'", "''");

            int Timeout = 1440;

            FormsAuthenticationTicket authTicket = new FormsAuthenticationTicket(user, true, Timeout);

            string encryptedTicket = FormsAuthentication.Encrypt(authTicket);
            HttpCookie cookie = new HttpCookie("UserInfo");

            if (user == string.Empty || password == string.Empty)
            {
                lblMessage.Text = "Username and Password Must Not Be Empty!";
                lblMessage.Visible = true;
            }
            else
            {
                var au1 = (from k in db.Staffs
                           where k.StaffNumber == user
                           select k).SingleOrDefault();

                if (au1 == null)
                {
                    lblMessage.Text = "Invalid username or password.";
                    lblMessage.Visible = true;
                }
                else
                {
                    string hsvalue = au1.Password;
                    bool flag = HshClass.VerifyHash(password, "SHA512", hsvalue);
                    string stat = au1.Status;
                    if (flag == true)
                    {
                        if (stat == "Active")
                        {
                            cookie.Values.Add("sname", au1.FirstName + " " + au1.LastName);//firstname and lastname
                            cookie.Values.Add("StaffId", Convert.ToString(au1.StaffID));
                            cookie.Values.Add("EmployeeNumber", Convert.ToString(au1.StaffNumber));
                            var role = (from k in db.Roles where k.Roleid == au1.RoleId select k).SingleOrDefault();
                            if (role != null)
                            {
                                cookie.Values.Add("RoleId", Convert.ToString(role.Roleid));
                                cookie.Values.Add("Rolename", role.RoleName);
                            }
                            cookie.Values.Add("StaffCatID", Convert.ToString(au1.StaffCatID));
                            cookie.Values.Add("StaffCatDescr", au1.StaffCategory.StaffCatDescr);
                            cookie.Expires = DateTime.Now.AddDays(1); // --------> cookie.Expires is the property you can set timeout
                            HttpContext.Current.Response.AppendCookie(cookie);
                            if (au1.RoleId <= 3)
                            {
                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "UserName & Password";
                                newvalue = au1.FirstName + " " + au1.LastName;
                                oldvalue = au1.FirstName + " " + au1.LastName;
                                u.insertAtrail("Staff", "Login", au1.StaffNumber, fieldname, oldvalue, newvalue);
                                // audit trail ends here
                                //if(au1.RoleId == 4)
                                //{
                                //    Response.Redirect("/bcu/LabtestRequestView.aspx");
                                //}
                                if (au1.RoleId == 3)
                                {

                                    if (au1.StaffCatID == 2)
                                        Response.Redirect("/bcu/NurseTreatmentDashboard.aspx");
                                    else if (au1.StaffCatID == 3)
                                        Response.Redirect("/bcu/PrescriptionsPending.aspx");
                                    else if (au1.StaffCatID == 4)
                                        Response.Redirect("/bcu/LabtestRequestView.aspx");


                                }
                                else if (au1.RoleId == 2)
                                {
                                    Response.Redirect("/bcu/MedicalDirectorP.aspx");
                                }
                                else if (au1.RoleId == 1)
                                {
                                    Response.Redirect("/bcu/dashboard.aspx");
                                }
                                else
                                {
                                    Response.Redirect("/bcu/PatientView.aspx");
                                }

                            }
                            else if (au1.RoleId == 4)
                            {
                                Response.Redirect("/fcu/PatientVisitationReasonAdd.aspx");
                            }
                            else if (au1.RoleId == 5)
                            {
                                Response.Redirect("/Fincu/PatientBillStatementDetailsView.aspx"); // Finance/Account
                            }
                            else if (au1.RoleId == 6)
                            {
                                Response.Redirect("/HMOStaff/HMoPatientVisitationRecord.aspx"); // HMO Staff for Confirmation
                            }
                            else if (au1.RoleId == 7)
                            {
                                Response.Redirect("/HMOStaff/PatientBillStatementDetailsReportHMO.aspx"); // Billing Dept
                            }
                            else if (au1.RoleId == 8)
                            {
                                Response.Redirect("/Fincu/BillPaymentAdd.aspx"); // Cash Point
                            }

                        }
                        else
                        {
                            lblMessage.Text = "You are not allowed to access this system. Please contact the administrator.";
                            lblMessage.Visible = true;
                        }
                    }
                    else
                    {
                        lblMessage.Text = "Invalid username or password.";
                        lblMessage.Visible = true;
                    }

                }
            }
        }
        catch (Exception c)
        {
            lblMessage.Text = c.Message;
        }
        //End /End of catch
    }
}