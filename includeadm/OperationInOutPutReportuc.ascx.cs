using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class include_OperationInOutPutReportuc : System.Web.UI.UserControl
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

                Page.Title = "OPERATED PATIENT IN-PUT OUT-PUT REPORT SHEET";

                    txtTitle.InnerText = "E.M.A. HILTON HOSPITAL";
                    txtAddress.InnerText = "No. 1 Itohan Omo Close by Berger Suya Bus -stop, Olodi-Apapa Lagos.";
                    txtEmailAddress.InnerText = "info@hiltonhospital.com";
                    txtTelephone.InnerText = "+234 706 800 7870; +234 810 507 7780";
                    txtTitle.Attributes.CssStyle.Add("font-weight", "700");
                    txtAddress.Attributes.CssStyle.Add("font-weight", "400");
                    txtEmailAddress.Attributes.CssStyle.Add("font-weight", "400");
                    txtTelephone.Attributes.CssStyle.Add("font-weight", "400");


                    var rec = (from i in db.tblOperationInPutOutPuts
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

            Page.Title = "OPERATED PATIENT IN-PUT OUT-PUT REPORT SHEET";

            txtTitle.InnerText = "E.M.A. HILTON HOSPITAL";
            txtAddress.InnerText = "No. 1 Itohan Omo Close by Berger Suya Bus -stop, Olodi-Apapa Lagos.";
            txtEmailAddress.InnerText = "info@hiltonhospital.com";
            txtTelephone.InnerText = "+234 706 800 7870; +234 810 507 7780";
            txtTitle.Attributes.CssStyle.Add("font-weight", "700");
            txtAddress.Attributes.CssStyle.Add("font-weight", "400");
            txtEmailAddress.Attributes.CssStyle.Add("font-weight", "400");
            txtTelephone.Attributes.CssStyle.Add("font-weight", "400");

            var rec = (from i in db.tblOperationInPutOutPuts
                       where i.PatientId == patId
                       select i).Take(1).SingleOrDefault();
            if (rec != null)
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

            var stu = (from u in db.tblOperationInPutOutPuts
                       where u.PatientId == patId
                       orderby u.OperationInputOutputId ascending
                       select new
                       {
                           u.OperationInputOutputId,
                           u.InPutDate,
                           u.InPutTime,
                           u.InPutFluid,
                           u.InPutQty,

                           u.OutPutDate,
                           u.OutPutTime,
                           u.OutPutUrine,
                           u.OutPutQty,
                           u.CreatedBy,
                           u.ModifiedBy,
                           u.CNumber,
                           u.PatientId
                       }).Distinct().ToList();
            if (stu.Count() > 0)
            {
                grdPatientOperationRecords.DataSource = stu;
                grdPatientOperationRecords.DataBind();

                grdPatientOperationRecords.Visible = true;
                
                foreach (ListViewItem lv in grdPatientOperationRecords.Items)
                {
                    HiddenField OperationInputOutputId = (HiddenField)lv.FindControl("OperationInputOutputId");
                    Label InPutDate = (Label)lv.FindControl("InPutDate");
                    Label InPutTime = (Label)lv.FindControl("InPutTime");
                    Label InPutFluid = (Label)lv.FindControl("InPutFluid");
                    Label InPutQty = (Label)lv.FindControl("InPutQty");

                    Label OutPutDate = (Label)lv.FindControl("OutPutDate");
                    Label OutPutTime = (Label)lv.FindControl("OutPutTime");
                    Label OutPutUrine = (Label)lv.FindControl("OutPutUrine");
                    Label OutPutQty = (Label)lv.FindControl("OutPutQty");

                    int InputOutputId = 0;

                    if (!string.IsNullOrEmpty(OperationInputOutputId.Value))
                        InputOutputId = Convert.ToInt32(OperationInputOutputId.Value);

                    var existGrd = (from i in db.tblOperationInPutOutPuts
                                    where i.OperationInputOutputId == InputOutputId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        InPutDate.Text = Convert.ToString(existGrd.InPutDate);
                        InPutTime.Text = Convert.ToString(existGrd.InPutTime);
                        InPutFluid.Text = Convert.ToString(existGrd.InPutFluid);
                        InPutQty.Text = Convert.ToString(existGrd.InPutQty);

                        OutPutDate.Text = Convert.ToString(existGrd.OutPutDate);
                        OutPutTime.Text = Convert.ToString(existGrd.OutPutTime);
                        OutPutUrine.Text = Convert.ToString(existGrd.OutPutUrine);
                        OutPutQty.Text = Convert.ToString(existGrd.OutPutQty);
                    }

                    InPutDate.Enabled = false;
                    InPutDate.BackColor = System.Drawing.Color.White;
                    InPutDate.CssClass = "form-control";

                    InPutTime.Enabled = false;
                    InPutTime.BackColor = System.Drawing.Color.White;
                    InPutTime.CssClass = "form-control";

                    InPutFluid.Enabled = false;
                    InPutFluid.BackColor = System.Drawing.Color.White;
                    InPutFluid.CssClass = "form-control";

                    InPutQty.Enabled = false;
                    InPutQty.BackColor = System.Drawing.Color.White;
                    InPutQty.CssClass = "form-control";

                    //
                    OutPutDate.Enabled = false;
                    OutPutDate.BackColor = System.Drawing.Color.White;
                    OutPutDate.CssClass = "form-control";

                    OutPutTime.Enabled = false;
                    OutPutTime.BackColor = System.Drawing.Color.White;
                    OutPutTime.CssClass = "form-control";

                    OutPutUrine.Enabled = false;
                    OutPutUrine.BackColor = System.Drawing.Color.White;
                    OutPutUrine.CssClass = "form-control";

                    OutPutQty.Enabled = false;
                    OutPutQty.BackColor = System.Drawing.Color.White;
                    OutPutQty.CssClass = "form-control";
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