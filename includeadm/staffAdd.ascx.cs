using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_staffAddx : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];
    private string EmployeeNumber, sname, RoleDesc;
    private int RoleId = 0;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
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
                    getData();
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = s.Message;
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        try
        {
            string password = GetRandomPassword();
           // txtPassword.Text = password;
            txtPassword.Text = "staff";

            txtDOB.BackColor = Color.White;
            txtPassword.BackColor = Color.White;
            txtPassword.CssClass = "form-control";

            var rd = (from a in db.Roles
                      orderby a.RoleName ascending
                      select new
                      {
                          a.RoleName,
                          a.Roleid
                      }).ToList();
            if (rd.Count() > 0)
            {
                StaffDropDownList.DataSource = rd;
                StaffDropDownList.DataTextField = "RoleName";
                StaffDropDownList.DataValueField = "Roleid";
                StaffDropDownList.DataBind();
                StaffDropDownList.Items.Insert(0, "Select Delegation");
            }

            var sc = (from a in db.StaffCategories
                      orderby a.StaffCatDescr ascending
                      select new
                      {
                          a.StaffCatDescr,
                          a.StaffCategoryID,
                          Name = a.StaffCatDescr
                      }).ToList();
            if (sc.Count() > 0)
            {
                ddlStaffCat.DataSource = sc;
                ddlStaffCat.DataTextField = "Name";
                ddlStaffCat.DataValueField = "StaffCategoryID";
                ddlStaffCat.DataBind();
                ddlStaffCat.Items.Insert(0, "Select Category");
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('No valid staff category defined yet, please define a category before adding a staff.');window.location='StaffcatAdd.aspx';</script>");
            }

            if (this.Page.Request["id"] != null)
            {
                int pkId = Convert.ToInt32(this.Page.Request["id"]);

                var o = (from a in db.Staffs
                         where a.StaffID == pkId
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtFName.Text = o.FirstName;
                    txtLName.Text = o.LastName;
                    txtPhone.Text = o.Mobile;
                    txtDOB.Text = o.DOB;
                    txtMail.Text = o.Email;
                    txtPassword.Text = " ******** ";
                    txtNum.Text = o.StaffNumber;
                    ddlGender.SelectedValue = o.Gender;
                    ddlStaffCat.SelectedValue = Convert.ToString(o.StaffCatID);
                    txtAddress.Text = o.Address;
                    ddlstat.SelectedValue = o.Status;
                    StaffDropDownList.SelectedValue = o.RoleId.ToString();
                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                    CancelButton.CausesValidation = false;
                }
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void generateStaffNo()
    {
        var appN = (from i in db.tblApplications select i).SingleOrDefault();
        string appInit = "";

        var pa = (from k in db.Staffs where (k.StaffNumber != "fma" || k.StaffNumber == "AAdmin") orderby k.StaffNumber descending select k).Take(1).SingleOrDefault();
        if (pa != null)
        {
            int stid = Convert.ToInt32(pa.StaffID), newStaffNum = 0, lastStaffNo = 0;

            var us = (from u in db.Staffs
                      where u.StaffID == stid
                      select u).SingleOrDefault();
            if (us != null)
            {
                appInit = appN.Initials;

                if (us.StaffNumber.Contains(appInit))
                {
                    lastStaffNo = Convert.ToInt32(us.StaffNumber.Replace(appInit, ""));
                    newStaffNum = lastStaffNo + 1;
                    txtNum.Text = appInit + newStaffNum;
                }
                else
                {
                    txtNum.Text = appInit + "10001";
                }
            }
            else
            {
                txtNum.Text = appInit + "10001";
            }
        }
        else
        {
            txtNum.Text = appInit + "10001";
        }
    }

    private static string GetRandomPassword(int length = 8)
    {
        // Create a string of characters, numbers, special characters that allowed in the password  
        string validChars = "!@#GHJK$%^&*?012GH!@#JK34A56!@#789BCD!@#$%^&*?EF567!@#89GHJKLM!@#$%^&*?N56GHabcdJK78abcd9OPQRabcdS01234T567GHJK89U!@#$%^&*?VWXYZ!@#$%^&*?abcd!@#efghijklmnopGHJKq01234rstuvwxyz0123456789!@#$%^&*?abcdef01234ghijklm@#nopq01abcd234rst@#uvwxyz0123@#456@#789abcd";
        Random random = new Random();

        // Select one random character at a time from the string  
        // and create an array of chars  
        char[] chars = new char[length];
        for (int i = 0; i < length; i++)
        {
            chars[i] = validChars[random.Next(0, validChars.Length)];
        }
        return new string(chars);
    }

    protected string GetNewID()
    {
        Random p = new Random();
        int id = p.Next(1, 80000);
        string str = id.ToString("D4");
        string sid = "U" + str;
        return sid;
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (this.Page.IsValid)
        {
            if (SubmitButton.Text == "Submit")
            {
                try
               {
                    generateStaffNo();

                    string userencryptedpass;

                    Staff st = new Staff();
                    st.FirstName = txtFName.Text.ToUpper();
                    st.LastName = txtLName.Text.ToUpper();
                    st.DOB = txtDOB.Text;
                    st.StaffNumber = txtNum.Text;
                    st.Email = txtMail.Text;

                    txtPwd.Value = txtPassword.Text;
                    if (txtPassword.Text != "")
                    {
                        userencryptedpass = HshClass.ComputeHash(txtPassword.Text, "SHA512", null);
                        st.Password = userencryptedpass;
                    }

                    st.RoleId = Convert.ToInt32(StaffDropDownList.SelectedValue);
                    st.Mobile = txtPhone.Text;
                    st.Gender = ddlGender.SelectedValue;
                    st.Address = txtAddress.Text;
                    st.Status = ddlstat.SelectedValue;
                    st.CreatedBy = EmployeeNumber;
                    st.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    if ((ddlStaffCat.SelectedItem.Text) != "Select Category")
                    {
                        st.StaffCatID = Convert.ToInt32(ddlStaffCat.SelectedValue);


                        if (txtFName.Text == string.Empty || txtLName.Text == string.Empty || txtDOB.Text == string.Empty || ddlGender.SelectedValue == null ||
                            txtPhone.Text == string.Empty || txtPassword.Text == string.Empty)
                        {
                            MessageLabel.Text = "Fill in the necessary details";
                            string mssg = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                        }
                        else
                        {
                            var q = (from w in db.Staffs
                                     where w.FirstName == txtFName.Text && w.LastName == txtLName.Text && w.Mobile == txtPhone.Text
                                     select w).SingleOrDefault();

                            if (q != null)
                            {
                                MessageLabel.Text = "Staff with the same name already exist!";
                                string mssg = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                            }
                            else
                            {
                                db.Staffs.InsertOnSubmit(st);
                                db.SubmitChanges();

                                try
                                {
                                    //go and update audit trail 
                                    UserAuditClass u = new UserAuditClass();
                                    string fieldname, oldvalue, newvalue;
                                    fieldname = oldvalue = newvalue = "";
                                    //name & concatinate all the fields here
                                    fieldname = "StaffId, FirstName, LastName, Email, Gender, DOB, StaffNumber, StaffCatId, Mobile, Address, Password, RoleId, Status";
                                    newvalue = st.StaffID.ToString() + ", " + st.FirstName + ", " + st.LastName + ", " + st.Email + ", " + st.Gender + ", " + st.DOB + ", " + st.StaffNumber + ", " + st.StaffCatID.ToString() + ", " + st.Mobile + ", " + st.Address + ", " + st.Password + ", " + st.RoleId.ToString() + ", " + st.Status;
                                    u.insertAtrail("Staff", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                    //audit trail ends here
                                }
                                catch (Exception ex) { }

                                MessageLabel.Text = txtFName.Text + " " + txtLName.Text + " " + " record is saved.";
                                string Message = MessageLabel.Text;

                                if (st.StaffID > 0)
                                {
                                    try
                                    {
                                        //Send HTML Email to notify user of their login details
                                        //SendUserDetails();
                                    }
                                    catch (Exception ex)
                                    {

                                    }

                                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffView.aspx';</script>");
                                }
                            }
                        }
                    }
                    else
                    {
                        string mssg = "Please select a Staff Category";
                        Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                        ddlStaffCat.Focus();
                    }
                }
                catch (Exception ex)
                {
                    string Message = "An error which was not handled by the application code occurred. Please try again later.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                NoReadOnly();
            }
            else if (SubmitButton.Text == "Save")
            {
                try
                {
                    if (this.Page.Request["id"] != null)
                    {
                        int pkId = Convert.ToInt32(this.Page.Request["id"]);
                        var st = (from a in db.Staffs
                                  where a.StaffID == pkId
                                  select a).SingleOrDefault();

                        var au = (from a in db.Staffs
                                  where a.StaffID == pkId
                                  select a).SingleOrDefault();

                        string StaffId = au.StaffID.ToString();
                        string FirstName = au.FirstName;
                        string LastName = au.LastName;
                        string Email = au.Email;
                        string Gender = au.Gender;
                        string DOB = au.DOB;
                        string StaffNumber = au.StaffNumber;
                        string StaffCatId = au.StaffCatID.ToString();
                        string Mobile = au.Mobile;
                        string Address = au.Address;
                        string Password = au.Password;
                        string RoleID = au.RoleId.ToString();
                        string Status = au.Status;
                        string position = au.Position;

                        st.FirstName = txtFName.Text.ToUpper();
                        st.LastName = txtLName.Text.ToUpper();
                        st.DOB = txtDOB.Text;
                        st.StaffNumber = txtNum.Text;
                        st.Email = txtMail.Text;
                        st.StaffCatID = Convert.ToInt32(ddlStaffCat.SelectedValue);
                        // st.Password = txtPassword.Text;
                        st.Mobile = txtPhone.Text;
                        st.Gender = ddlGender.SelectedValue;
                        st.Address = txtAddress.Text;
                        st.Status = ddlstat.SelectedValue;
                        st.ModifiedBy = EmployeeNumber;
                        st.ModiefiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                        st.RoleId = Convert.ToInt32(StaffDropDownList.SelectedValue);
                        db.SubmitChanges();

                        try
                        {
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "StaffId, FirstName, LastName, Email, Gender, DOB, StaffNumber, StaffCatId, Mobile, Address, Password, RoleId, Status";
                            newvalue = st.StaffID.ToString() + ", " + st.FirstName + ", " + st.LastName + ", " + st.Email + ", " + st.Gender + ", " + st.DOB + ", " + st.StaffNumber + ", " + st.StaffCatID.ToString() + ", " + st.Mobile + ", " + st.Address + ", " + st.Password + ", " + st.RoleId.ToString() + ", " + st.Status;
                            oldvalue = StaffId + ", " + FirstName + ", " + LastName + ", " + Email + ", " + Gender + ", " + DOB + ", " + StaffNumber + ", " + StaffCatId + ", " + Mobile + ", " + Address + ", " + Password + ", " + RoleID + ", " + Status;
                            u.insertAtrail("Staff", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here
                        }
                        catch (Exception ex) { }

                        MessageLabel.Text = txtFName.Text + " " + txtLName.Text + " " + " record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='StaffView.aspx';</script>");
                    }
                }
                catch (Exception ex)
                {
                    string Message = "An error which was not handled by the application code occurred. Please try again later.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
        }
        else
        {
            string Message = "Please fill in required fields and ensure the data supplied is valid.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void ReadOnly()
    {
        txtFName.ReadOnly = true;
        txtFName.BackColor = Color.White;

        txtLName.ReadOnly = true;
        txtLName.BackColor = Color.White;

        txtDOB.Enabled = false;
        txtDOB.BackColor = Color.White;
        txtDOB.CssClass = "form-control";

        txtMail.ReadOnly = true;
        txtMail.BackColor = Color.White;

        ddlStaffCat.Enabled = false;
        ddlStaffCat.BackColor = Color.White;
        ddlStaffCat.CssClass = "form-control";

        ddlstat.Enabled = false;
        ddlstat.BackColor = Color.White;
        ddlstat.CssClass = "form-control";

        txtPassword.ReadOnly = true;
        txtPassword.BackColor = Color.White;
        txtPassword.CssClass = "form-control";

        txtPhone.ReadOnly = true;
        txtPhone.BackColor = Color.White;

        ddlGender.Enabled = false;
        ddlGender.BackColor = Color.White;

        txtAddress.ReadOnly = true;
        txtAddress.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtFName.ReadOnly = false;
        txtLName.ReadOnly = false;
        txtDOB.Enabled = true;
        txtMail.ReadOnly = false;
        ddlStaffCat.Enabled = true;
        txtPassword.ReadOnly = true;
        txtPhone.ReadOnly = false;
        ddlGender.Enabled = true;
        txtAddress.ReadOnly = false;
    }

    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("StaffView.aspx");
        }
        catch (Exception)
        {
            //
        }
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        Response.Redirect("StaffView");
    }


    protected void SendUserDetails()
    {
        var m = (from p in db.Staffs
                 where p.StaffNumber == txtNum.Text
                 select p).Take(1).SingleOrDefault();
        if (m != null)
        {
            //Send email to vendor and save a copy to database
            string StaffEmail = m.Email;
            string StaffPhone = m.Mobile;
            string StaffName = m.FirstName + " " + m.LastName;

            var appN = (from i in db.tblApplications select i).SingleOrDefault();

            string AppName = appN.ApplicationName;
            string Title = "STAFF ACCOUNT CREATION NOTIFICATION.";
            string Password = txtPwd.Value;
            string StaffNumber = txtNum.Text;
            string StaffTitle = "Dear " + StaffName;

            if (m.StaffID > 0)
            {
                string body = this.PopulateVendorBody(StaffTitle, AppName + " - " + Title, StaffName, StaffEmail, StaffPhone, Password, AppName, StaffNumber);
                SendHtmlFormattedVendorEmail(StaffEmail, AppName + " - " + Title, body);
            }
        }

    }


    private string PopulateVendorBody(string StaffTitle, string Title, string StaffName, string StaffEmail, string StaffPhone, string password, string AppName, string StaffNumber)
    {
        string body = string.Empty;
        using (StreamReader reader = new StreamReader(Server.MapPath("~/EmailUser.htm")))
        {
            body = reader.ReadToEnd();
        }

        body = body.Replace("{StaffTitle}", StaffTitle);
        body = body.Replace("{Title}", Title);
        body = body.Replace("{StaffName}", StaffName);
        body = body.Replace("{StaffEmail}", StaffEmail);
        body = body.Replace("{StaffPhone}", StaffPhone);
        body = body.Replace("{Password}", password);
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
    protected void HidePassword_CheckedChanged(object sender, EventArgs e)
    {
        if (chkShowPassword.Checked == true)
        {
            txtPassword.Text = txtPwd.Value;
            txtPassword.TextMode = TextBoxMode.Password;

        }
        else
        {
            txtPassword.Text = txtPwd.Value;
            txtPassword.TextMode = TextBoxMode.SingleLine;

        }
    }

    protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlOptions.SelectedValue == "Add Staff Category")
            Response.Redirect("/bcu/StaffcatAdd");
        else if (ddlOptions.SelectedValue == "View Staff Record")
            Response.Redirect("/bcu/StaffView");
    }
}