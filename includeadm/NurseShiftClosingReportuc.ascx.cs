using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_NurseShiftClosingReportuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, NurseClosingReportId, edate;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {

            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                if (!IsPostBack)
                {
                    edate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");
                    txtReportDate.Text = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");
                    txtReportDate.Enabled = false;
                    txtReportDate.CssClass = "form-control";
                    txtReportDate.BackColor = System.Drawing.Color.White;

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
            MessageLabel.Text = "Server returned an error";
            MessageLabel.Focus();
        }
    }

    protected void getData()
    {

        var i = from a in db.Staffs
                where a.StaffCatID == 2
                && a.StaffNumber == EmployeeNumber
                select new
                {
                    Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                    a.StaffID
                };
        if (i.Count() > 0)
        {
            ddlNurse.DataSource = i;
            ddlNurse.DataTextField = "Name";
            ddlNurse.DataValueField = "StaffID";
            ddlNurse.DataBind();
        }


        if (this.Page.Request["NurseClosingReportId"] != null)
        {
            NurseClosingReportId = this.Page.Request["NurseClosingReportId"];
            int NId = Convert.ToInt32(NurseClosingReportId);

            var o = (from a in db.NurseClosingReports
                     where a.NurseClosingReportId == NId
                     select a).SingleOrDefault();
            if (o != null)
            {
                txtShiftClosingReport.Text = o.NurseDailyReport;
                txtReportDate.Text = Convert.ToDateTime(o.ReportDate).ToString("yyyy-MM-dd");
                ddlTimeShift.SelectedValue = o.NurseShift;
                ddlNurse.SelectedValue = Convert.ToString(o.NurseStaffId);

                SubmitButton.Text = "Edit";
                ReadOnly();
            }
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (SubmitButton.Text == "Submit")
            {
                try
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        var au = (from a in db.NurseClosingReports
                                  where a.ReportDate == Convert.ToDateTime(txtReportDate.Text).Date
                                  && a.NurseShift == ddlTimeShift.SelectedValue
                                  && a.NurseStaffId == Convert.ToInt32(ddlNurse.SelectedValue)
                                  select a).SingleOrDefault();
                        if (au == null)
                        {
                            NurseClosingReport nc = new NurseClosingReport();
                            nc.NurseDailyReport = txtShiftClosingReport.Text;
                            nc.NurseStaffId = Convert.ToInt32(ddlNurse.SelectedValue);
                            nc.ReportDate = Convert.ToDateTime(txtReportDate.Text).Date;
                            nc.NurseShift = ddlTimeShift.SelectedValue;
                            nc.CreatedBy = Convert.ToInt32(ddlNurse.SelectedValue);
                            nc.CreatedDate = DateTime.UtcNow.AddHours(1).Date;

                            if (!string.IsNullOrEmpty(txtReportDate.Text) && !string.IsNullOrEmpty(txtShiftClosingReport.Text))
                            {
                                db.NurseClosingReports.InsertOnSubmit(nc);
                                db.SubmitChanges();

                                if (nc.NurseClosingReportId > 0)
                                {
                                    //go and update audit trail 
                                    UserAuditClass u = new UserAuditClass();
                                    string fieldname, oldvalue, newvalue;
                                    fieldname = oldvalue = newvalue = "";
                                    //name & concatinate all the fields here
                                    fieldname = "NurseDailyReport, NurseStaffId, ReportDate, NurseShift, CreatedBy, CreatedDate";
                                    newvalue = nc.NurseDailyReport.ToString() + ", " + nc.NurseStaffId + ", " + nc.ReportDate.ToString() + ", " + nc.NurseShift.ToString() + ", " + nc.CreatedBy.ToString() + ", " + nc.CreatedDate;
                                    u.insertAtrail("NurseClosingReport", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                    //audit trail ends here

                                    MessageLabel.Text = "Nurse Daily End-of-Shift report for " + txtReportDate.Text + " is saved.";
                                    string Message = MessageLabel.Text;

                                    string url = "DailyShiftClosingReport.aspx?NurseClosingReportId=" + nc.NurseClosingReportId;
                                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='" + url + "';</script>");
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    MessageLabel.Text = "Unable to save " + txtReportDate.Text + " closing report, please try again.";
                    MessageLabel.Focus();
                }

            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                NoReadOnly();
                SubmitButton.CausesValidation = true;
            }
            else if (SubmitButton.Text == "Save")
            {
                try
                {
                    if (this.Page.Request["NurseClosingReportId"] != null)
                    {
                        HttpCookie CookieValue = Request.Cookies["UserInfo"];
                        if (CookieValue != null)
                        {
                            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                            sname = CookieValue.Values["sname"];
                            RoleDesc = CookieValue.Values["Rolename"];
                            RoleId = CookieValue.Values["RoleId"];

                            NurseClosingReportId = (string)this.Page.Request["NurseClosingReportId"];

                            var nc = (from a in db.NurseClosingReports
                                      where a.NurseClosingReportId.ToString() == NurseClosingReportId
                                      select a).SingleOrDefault();
                            if (nc != null)
                            {
                                var au = (from a in db.NurseClosingReports
                                          where a.NurseClosingReportId.ToString() == NurseClosingReportId
                                          select a).SingleOrDefault();

                                NurseClosingReportId = au.NurseClosingReportId.ToString();
                                string NurseDailyReport = au.NurseDailyReport;
                                string NurseShift = au.NurseShift.ToString();
                                string NurseStaffId = au.NurseStaffId.ToString();
                                string ReportDate = au.ReportDate.ToString();
                                string CreatedBy = au.CreatedBy.ToString();
                                string CreatedDate = au.CreatedDate.ToString();

                                nc.NurseDailyReport = txtShiftClosingReport.Text;
                                nc.ReportDate = Convert.ToDateTime(txtReportDate.Text).Date;
                                nc.NurseStaffId = Convert.ToInt32(ddlNurse.SelectedValue);
                                nc.NurseShift = ddlTimeShift.SelectedValue;
                                nc.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
                                nc.ModifiedBy = Convert.ToInt32(ddlNurse.SelectedValue);

                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "NurseDailyReport, NurseStaffId, ReportDate, NurseShift, CreatedBy, CreatedDate";
                                newvalue = nc.NurseDailyReport.ToString() + ", " + nc.NurseStaffId + ", " + nc.ReportDate.ToString() + ", " + nc.NurseShift.ToString() + ", " + nc.CreatedBy.ToString() + ", " + nc.CreatedDate;
                                oldvalue = NurseDailyReport + ", " + NurseStaffId + ", " + ReportDate + ", " + NurseShift + ", " + CreatedBy.ToString() + ", " + CreatedDate;
                                u.insertAtrail("NurseTreatment", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here

                                MessageLabel.Text = "Nurse Daily End-of-Shift report for " + txtReportDate.Text + " has been updated.";
                                string Message = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DailyEndofShiftReportView.aspx';</script>");
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageLabel.Text = "Unable to update treatment record to " + txtReportDate.Text + ", please try again.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
            //MessageLabel.Focus();
        }
    }

    protected void ReadOnly()
    {
        txtShiftClosingReport.ReadOnly = true;
        txtShiftClosingReport.CssClass = "form-control";
        txtShiftClosingReport.BackColor = Color.White;

        txtReportDate.ReadOnly = true;
        txtReportDate.CssClass = "form-control";
        txtReportDate.BackColor = Color.White;

        ddlTimeShift.Enabled = false;
        ddlTimeShift.CssClass = "form-control";
        ddlTimeShift.BackColor = Color.White;

        ddlNurse.Enabled = false;
        ddlNurse.CssClass = "form-control";
        ddlNurse.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtShiftClosingReport.ReadOnly = false;
        txtReportDate.ReadOnly = false;
        ddlTimeShift.Enabled = true;
        ddlNurse.Enabled = true;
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