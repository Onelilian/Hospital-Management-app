using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class admin_changepwd : System.Web.UI.Page
{
    SqlConnection myConn = new SqlConnection(ConfigurationManager.ConnectionStrings["HMHDBConnectionString"].ToString());
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    HshClass ug = new HshClass();
    private string passwol, userencryptedpass;
   
    protected void btnLogin_Click1(object sender, EventArgs e)
    {
        try {
            string password = txtoldpwd.Text.Replace("'", "''");
            HttpCookie cookie = Request.Cookies["UserInfo"];
            var uus = (from k in db.Staffs
                       where k.StaffNumber == Convert.ToString(cookie.Values["EmployeeNumber"])
                       select k).SingleOrDefault();
            if (uus != null)
            {
                string hsvalue = uus.Password;
                bool flag = HshClass.VerifyHash(password, "SHA512", hsvalue);
                if (flag == true)
                {
                    userencryptedpass = HshClass.ComputeHash(txtnewpwd.Text.Trim(), "SHA512", null);
                    // select session staff
                    var a = (from k in db.Staffs
                             where k.StaffNumber == cookie.Values["EmployeeNumber"]
                             && k.Password == hsvalue
                             select k).SingleOrDefault();
                    if (a != null)
                    {
                    a.Password = userencryptedpass;
                    db.SubmitChanges();

                    this.errorcheck.Text = "";

                        var ab = (from k in db.Staffs
                                  where k.StaffNumber == cookie.Values["EmployeeNumber"]
                                  && k.Password == userencryptedpass
                                  select k).SingleOrDefault();
                        if (ab != null)
                        {
                            if (ab.StaffID > 0)
                            {
                                try
                                {
                                    //Send HTML Email to notify user of their login details
                                    SendUserPassword();
                                }
                                catch (Exception ex)
                                {

                                }
                            }
                            this.errorcheck.Text = "You have successfully changed your password.";
                            string Message = errorcheck.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='MyAccount.aspx';</script>");
                        }
                        else
                        {
                            this.errorcheck.Text = "<b>Error</b> Processing your Request.";
                            Response.Write("<script language='javascript'>window.alert('" + errorcheck.Text + "');</script>");
                        }
                    }
                }
                else
                {
                    this.errorcheck.Text = "Your <b>Old Password</b> Is Invalid.";
                    Response.Write("<script language='javascript'>window.alert('" + errorcheck.Text + "');</script>");
                }
            }
            else
            {
                errorcheck.Text = "User not found! Login to try again.";
                Response.Write("<script language='javascript'>window.alert('" + errorcheck.Text + "');</script>");
            }
        }
        catch (Exception ex)
        {
        errorcheck.Text = "Unable to validate your request. Please login and try again.";
            Response.Write("<script language='javascript'>window.alert('" + errorcheck.Text + "');</script>");
        }
    }

    protected void SendUserPassword()
    {
        string Oldpassword = txtoldpwd.Text.Replace("'", "''");
        string passwordnew = txtnewpwd.Text.Replace("'", "''");
        HttpCookie cookie = Request.Cookies["UserInfo"];
        var m = (from p in db.Staffs
                 where p.StaffNumber == Convert.ToString(cookie.Values["EmployeeNumber"])
                 select p).Take(1).SingleOrDefault();
        if (m != null)
        {
            //Send email to vendor and save a copy to database
            
            string StaffName = m.FirstName + " " + m.LastName;
            string AppName = "BELLS CLINIC MANAGEMENT SYSTEM";
            string Title = "STAFF ACCOUNT PASSWORD CHANGE NOTIFICATION.";
            string NewPassword = passwordnew;
            string OldPassword = Oldpassword;
            string StaffEmail = m.Email;
            string StaffNumber = m.StaffNumber;
            string StaffTitle = "Dear " + StaffName;

            if (m.StaffID > 0)
            {

                string body = this.PopulateVendorBody(StaffTitle, AppName + " - " + Title, StaffName, OldPassword, NewPassword, AppName, StaffNumber);

                SendHtmlFormattedVendorEmail(StaffEmail, AppName + " - " + Title, body);
            }
        }

    }


    private string PopulateVendorBody(string StaffTitle, string Title, string StaffName, string OldPassword, string NewPassword,  string AppName, string StaffNumber)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailPwdChange.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{StaffTitle}", StaffTitle);
        body = body.Replace("{Title}", Title);
        body = body.Replace("{StaffName}", StaffName);
        body = body.Replace("{OldPassword}", OldPassword);
        body = body.Replace("{NewPassword}", NewPassword);
        body = body.Replace("{AppName}", AppName);
        body = body.Replace("{StaffNumber}", StaffNumber);

        return body;
    }

    private void SendHtmlFormattedVendorEmail(string recepientEmail, string subject, string body)
    {
        using (MailMessage mailMessage = new MailMessage())
        {
            var u = (from m in db.NetworkInfos where m.NC_PK == 1 select m).SingleOrDefault();
            string uname, upass, uhost;
            int uport;
            bool ussl = false;
            uname = Convert.ToString(u.NC_UserName);
            upass = Convert.ToString(u.NC_NetworkPassword);
            uhost = Convert.ToString(u.NC_SMTPName);
            uport = Convert.ToInt32(u.NC_PortNumber);
            //ussl = Convert.ToBoolean(u.NC_SSL);


            mailMessage.From = new MailAddress(uname);
            mailMessage.Subject = subject;
            mailMessage.Body = body;
            mailMessage.IsBodyHtml = true;
            mailMessage.To.Add(new MailAddress(recepientEmail));
            SmtpClient smtp = new SmtpClient();
            smtp.Host = uhost; // "smtp.bizmail.yahoo.com";
            smtp.EnableSsl = ussl; // Convert.ToBoolean(ConfigurationManager.AppSettings["EnableSsl"]);
            System.Net.NetworkCredential NetworkCred = new System.Net.NetworkCredential();
            NetworkCred.UserName = uname; //  ConfigurationManager.AppSettings["UserName"];
            NetworkCred.Password = upass;  // ConfigurationManager.AppSettings["Password"];
            //smtp.UseDefaultCredentials = false;
            smtp.Credentials = NetworkCred;
            smtp.Port = uport; // int.Parse(ConfigurationManager.AppSettings["Port"]);
            //smtp.SendAsync(mailMessage, null);
            // smtp.SendCompleted += SentMessageTrigger;
            smtp.Send(mailMessage);
        }
    }
}