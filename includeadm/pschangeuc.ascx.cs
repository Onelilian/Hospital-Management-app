using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Config_pschangeuc : System.Web.UI.UserControl
{
    private string pwf = "ri"; //ris name
    private string pwl = "fo"; //head of school
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    private string spass, sencopass;
    private int passChangeStaffID = 0;

    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                //var sf = from s in db.Staffs
                //         select new
                //         {
                //             s.StaffID,
                //             name = s.LastName + " " + s.FirstName
                //         };
                //if (sf != null)
                //{
                //    staffDropDownList1.DataSource = sf;
                //    staffDropDownList1.DataTextField = "name";
                //    staffDropDownList1.DataValueField = "StaffID";
                //    staffDropDownList1.DataBind();
                //}
                resetpasstxLabel.Text = "staff";
            }
        }
        catch (Exception x)
        {
            string Message = "Server encountered an error while loading page, you will be redirected to view patient page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
        }
    }
    public static string EncodePasswordToBase64(string password)
    {
        try
        {
            byte[] encData_byte = new byte[password.Length];
            encData_byte = System.Text.Encoding.UTF8.GetBytes(password);
            string encodedData = Convert.ToBase64String(encData_byte);
            return encodedData;
        }
        catch (Exception ex)
        {
            throw new Exception("Error in base64Encode" + ex.Message);
        }
    }
    public static string GetUserPass(int PassLength)
    {
        string _allowedChars = "0123456789abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNOPQRSTUVWXYZ@#$&%!";
        Random randNum = new Random();
        char[] chars = new char[PassLength];
        int allowedCharCount = _allowedChars.Length;
        for (int i = 0; i < PassLength; i++)
        {
            chars[i] = _allowedChars[(int)((_allowedChars.Length) * randNum.NextDouble())];
        }
        return new string(chars);
    }
    protected void resetButton_Click(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (!string.IsNullOrEmpty(hfStaffId.Value))
            {
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];
                    //hfStaffId.Value = "51";
                    passChangeStaffID = Convert.ToInt32(hfStaffId.Value);

                    ResetPass r = new ResetPass();
                    string userencryptedpass;
                    if (resetpasstxLabel.Text != "")
                    {
                        //sencopass = pwf + resetpasTextBox3.Text + pwl; //added the extra code b4 encrypting
                        //sencopass = resetpasstxLabel.Text
                        sencopass = resetpasstxLabel.Text;
                        // sencopass = EncodePasswordToBase64(sencopass);
                        //userencryptedpass = sencopass;

                        userencryptedpass = HshClass.ComputeHash(sencopass, "SHA512", null);

                        //r.PassChangeReason = reasonDropDownList2.SelectedValue;
                        r.PassChangeReason = "Forgotten";
                        int staffid = Convert.ToInt32(hfStaffId.Value);
                        // r.PassChangeStaffID = Convert.ToInt32(staffDropDownList1.SelectedValue);
                        r.PassChangeStaffID = passChangeStaffID;
                        //r.HRcomment = hrcommentTextBox2.Text;
                        //r.StaffID = Convert.ToInt32(CookieValue.Values["StaffID"]);
                        r.StaffID = staffid;
                        r.ChangeDate = DateTime.Now;
                        r.CreatedBy = Convert.ToString(CookieValue.Values["sname"]);
                        r.ResetCode = userencryptedpass;

                        var user = (from i in db.Staffs
                                    where i.StaffID == r.PassChangeStaffID
                                    select i).SingleOrDefault();

                        if (user != null)
                        {
                            user.Password = r.ResetCode;
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PasswordChangeId, StaffId, PassChangeStaffId, PassChangeReason, ResetCode, HRComment, ChangeDate, CreatedBy";
                            newvalue = r.PasswordChangeID.ToString() + ", " + r.StaffID.ToString() + ", " + r.PassChangeStaffID.ToString() + ", " + r.PassChangeReason + ", " + r.ResetCode + ", " + r.HRcomment + ", " + r.ChangeDate + ", " + r.CreatedBy;
                            u.insertAtrail("ResetPass", "Update", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            db.ResetPasses.InsertOnSubmit(r);
                            db.SubmitChanges();
                            MessageLabel.Text = "Password Reset Successful, the selected staff can now login with the new Password";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/Addviewpasschange.aspx';</script>");
                        }
                    }

                    else
                    {
                        MessageLabel.Text = "Password Reset was not Successful";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }

                }
                else
                {
                    MessageLabel.Text = "Click on the Generate Password Button to Generate a New Password";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
            else
            {
                MessageLabel.Text = "Sorry, the system is unable to determine whose password is being changed. Please try again.";
                MessageLabel.Focus();
            }
        }
        catch (Exception x)
        {
            //MessageLabel.Text = "";
            //MessageLabel.Focus();
        }
    }
    //protected void GeneratePasswordButton_Click(object sender, EventArgs e)
    //{
    //    try
    //    {
    //       // spass = GetUserPass(8);// user pass b4 encrypting
    //        // sencopass = EncodePasswordToBase64(spass);
    //        resetpasstxLabel.Text = "staff";
    //        // resetpasTextBox3.ReadOnly = true;
    //        resetButton.Visible = true;
    //        GeneratePasswordButton.Visible = false;
    //    }
    //    catch(Exception s)
    //    {
    //        MessageLabel.Text = "Unable to generate password.";
    //        MessageLabel.Focus();
    //    }
    //}

    protected void ddlOptions_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlOptions.SelectedValue == "Add Staff Category")
            Response.Redirect("/bcu/StaffcatAdd");
        else if (ddlOptions.SelectedValue == "View Staff Record")
            Response.Redirect("/bcu/StaffView");
    }
}