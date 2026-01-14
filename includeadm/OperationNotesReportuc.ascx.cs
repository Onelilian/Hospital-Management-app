using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class include_OperationNotesReportuc : System.Web.UI.UserControl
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

            if (!string.IsNullOrEmpty(hfPatientId.Value))
            {
                int patId = Convert.ToInt32(hfPatientId.Value);
                var org = (from i in db.tblApplications
                           orderby i.ApplicationId descending
                           select i).Take(1).SingleOrDefault();

                if (org != null)
                {
                    lblAppName.InnerText = org.ApplicationName.ToUpper();
                    lblAddress.InnerText = org.Address;
                    lblEmailWebsite.InnerText = "Website URL: " + org.WebsiteURL + ". Email Address: " + org.EmailAddress;
                    lblTelephone.InnerText = org.Telephone;
                }

                var rec = (from i in db.tblOperationNotes
                               where i.PatientId == patId
                               select i).SingleOrDefault();

                    if (rec != null)
                    {
                        Div1.Visible = true;
                        getOperationInOutPutData(patId);
                    }
                
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(hfPatientId.Value))
        {
            int patId = Convert.ToInt32(hfPatientId.Value);

            var org = (from i in db.tblApplications
                       orderby i.ApplicationId descending
                       select i).Take(1).SingleOrDefault();

            if (org != null)
            {
                lblAppName.InnerText = org.ApplicationName.ToUpper();
                lblAddress.InnerText = org.Address;
                lblEmailWebsite.InnerText = "Website URL: " + org.WebsiteURL + ". Email Address: " + org.EmailAddress;
                lblTelephone.InnerText = org.Telephone;
            }

            var rec = (from i in db.tblOperationNotes
                       where i.PatientId == patId
                       select i).ToList();
            if (rec.Count() > 0)
            {
                Div1.Visible = true;
                getOperationInOutPutData(patId);
            }

        }
    }

    protected void getOperationInOutPutData(int? patId)
    {

        if (!string.IsNullOrEmpty(hfPatientId.Value))
        {
            patId = Convert.ToInt32(hfPatientId.Value);

            var stu = (from u in db.tblOperationNotes
                       where u.PatientId == patId
                       orderby u.OperationNotesId ascending
                       select new
                       {
                           u.OperationNotesId,
                           u.OperationDate,
                           u.OperationRemark,
                           u.NotesAndPrescriptions,
                           u.CreatedBy,
                           u.ModifiedBy,
                           u.ProcedureID,
                           u.PatientId
                       }).Distinct().ToList();
            if (stu.Count() > 0)
            {
                grdPatientOperationRecords.DataSource = stu;
                grdPatientOperationRecords.DataBind();

                grdPatientOperationRecords.Visible = true;
                
                foreach (ListViewItem lv in grdPatientOperationRecords.Items)
                {
                    HiddenField OperationNotesId = (HiddenField)lv.FindControl("OperationNotesId");
                    HtmlGenericControl OperationDate = (HtmlGenericControl)lv.FindControl("OperationDate");
                    HtmlGenericControl OperationRemark = (HtmlGenericControl)lv.FindControl("OperationRemark");
                    HtmlGenericControl NotesAndPrescriptions = (HtmlGenericControl)lv.FindControl("NotesAndPrescriptions");

                    int InputOutputId = 0;

                    if (!string.IsNullOrEmpty(OperationNotesId.Value))
                        InputOutputId = Convert.ToInt32(OperationNotesId.Value);

                    var existGrd = (from i in db.tblOperationNotes
                                    where i.OperationNotesId == InputOutputId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        OperationDate.InnerText = Convert.ToString(existGrd.OperationDate);
                        OperationRemark.InnerText = Convert.ToString(existGrd.OperationRemark);
                        NotesAndPrescriptions.InnerText = Convert.ToString(existGrd.NotesAndPrescriptions);
                    }
                }

            }
            else
            {
                grdPatientOperationRecords.Visible = false;
            }
        }
        else
        {
            grdPatientOperationRecords.Visible = false;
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