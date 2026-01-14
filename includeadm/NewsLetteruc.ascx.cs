using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class include_AdmissionLetteruc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();

    private string uname, upass;
    private decimal uninformed, booksrecord, performancerating, academics, overalrating;
    private string fname, lname, mobile, email, status, username, comname, passportno, appvname, appvemail, appvmobile;
    private string subacct, subacctpwd, ownermail, sendto, msgtype, message, senderid, apicommand;
    private string Name;
    private string emName, EmpType, type1, type2, type3, type4;
    private int finaltotal;
    private int schoolId, levelId, academicSessionId, termId, classDefId;
    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    private string UserName, sname, RoleDesc, staffPosition, ICNO, StudentNumber;
    private int RoleId, StaffID, SchoolId, TermId, AcademicSessionId;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (user != null)
            {
                RoleId = Convert.ToInt32(user.Values["RoleId"]);
                sname = user.Values["sname"];
                UserName = user.Values["UserName"];
                RoleDesc = user.Values["RoleDesc"];
                StaffID = Convert.ToInt32(user.Values["StaffID"]);

                if (!IsPostBack)
                {
                    execute();
                    hfCount.Value = "1";
                }
                else
                {
                    //Keep Student Subject Scores on Display after Printing/Saving as PDF
                    if (!string.IsNullOrEmpty(hfCount.Value) && hfCount.Value == "1")
                    {
                        execute();
                    }
                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();

            }
        }
        catch (Exception ex)
        {

        }

    }

    protected void execute()
    {
        try
        {
            //hidePrintButton.Visible = true;
            Div1.Visible = true;


            if (this.Page.Request["NurseClosingReportId"] != null)
            {
                    Page.Title = "NURSE DAILY END-OF-SHIFT REPORT";

                    txtTitle.InnerText = "E.M.A. HILTON HOSPITAL";
                    txtAddress.InnerText = "No. 1 Itohan Omo Close by Berger Suya Bus -stop, Olodi-Apapa Lagos.";
                    txtEmailAddress.InnerText = "info@hiltonhospital.com";
                    txtTelephone.InnerText = "+234 706 800 7870; +234 810 507 7780";
                    txtTitle.Attributes.CssStyle.Add("font-weight", "700");
                    txtAddress.Attributes.CssStyle.Add("font-weight", "400");
                    txtEmailAddress.Attributes.CssStyle.Add("font-weight", "400");
                    txtTelephone.Attributes.CssStyle.Add("font-weight", "400");


                    int calEvtId = Convert.ToInt32(Page.Request["NurseClosingReportId"]);

                var rec = (from i in db.NurseClosingReports
                           where i.NurseClosingReportId == calEvtId
                           select i).SingleOrDefault();

                if (rec != null)
                {
                    Div1.Visible = true;
                    lblEventTitle.InnerText = "END-OF-"+rec.NurseShift.ToUpper()+ " REPORT FOR " + Convert.ToDateTime(rec.ReportDate).ToString("dd-MMM-yyyy");

                    lblEventStartDate.InnerText = Convert.ToDateTime(rec.ReportDate).ToString("MMMM dd, yyyy");

                    if (!string.IsNullOrEmpty(lblEventStartDate.InnerText))
                        lblEventStartDate.InnerHtml = "<b>Date: </b>" + lblEventStartDate.InnerText.ToUpper();

                    if (rec.NurseStaffId > 0)
                        lblNurseName.InnerHtml = "<b>Reported by: </b>" + getStaffName(rec.NurseStaffId).ToUpper();

                    lblEventDesc.InnerHtml = rec.NurseDailyReport;
                }
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected string getStaffName(int? id)
    {
        string sname = string.Empty;
        int? CatId = 0; string CatDes = null;

        var p = (from i in db.Staffs
                 where i.StaffID == id
                 select i).SingleOrDefault();
        if (p.StaffCatID != null)
        {
            var stc = (from k in db.StaffCategories
                       where k.StaffCategoryID == p.StaffCatID
                       select k).SingleOrDefault();
            CatId = p.StaffCatID;
            CatDes = stc.StaffCatDescr;
        }

        if (!string.IsNullOrEmpty(CatDes))
        {
            sname = CatDes + " " + p.FirstName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }
}