using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Report_CustomerPaymentReport : System.Web.UI.Page
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    //SqlConnection conn = new SqlConnection(ConfigurationManager.Connect private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat;
    private int StaffCatID;
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat;
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                staffCat = CookieValue.Values["StaffCatDescr"];
                staffID = CookieValue.Values["StaffId"];
                StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);

                if (!IsPostBack)
                {
                    getData();
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        //}
        //catch(Exception ex)
        //{
        //    //
        //}
    }

    protected void getData()
    {
        //try
        //{
            MessageLabel.Text = "";
            var bp = (from u in db.BillingPayments
                      join i in db.PatientBillStatementDetails on u.PatientVisitRecordId equals i.PatientVisitRecordId
                      join p in db.Patients on u.PatientId equals p.PatientId
                      orderby u.BillPayId descending
                      select new
                      {
                          u.BillPayId,
                          Balance = string.Format("{0:N}", u.Balance).Trim(),
                          AmountPaid = string.Format("{0:N}", u.AmountPaid).Trim(),
                          TotalAmount = string.Format("{0:N}", u.TotalAmount).Trim(),
                          PatientName = getPatientName(u.Patient.PatientId),
                          u.ModeOfPayment,
                          u.CreatedBy,
                          u.CreatedDate,
                          u.PatientVisitRecordId,
                          i.Description
                      }).Take(100);
            if (bp.Count() > 0)
            {
                GridViewData.DataSource = bp;
                GridViewData.DataBind();
                grid2.Visible = true;
                PanelReport.Visible = true;
            }
            else
            {
                string Message = "No payment report found ";
                MessageLabel.Text = Message;
                grid2.Visible = false;
                PanelReport.Visible = false;
            }
        //}
        //catch(Exception ex)
        //{
        //    //
        //}
    }

    protected string getPatientName(int id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
        if (!string.IsNullOrEmpty(p.MidleName))
        {
            sname = p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else if (!string.IsNullOrEmpty(p.Title))
        {
            sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

    //protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        getData();
    //    }
    //    catch(Exception ex)
    //    {
    //        //
    //    }
    //}

    protected void btnExportXcel_Click(object sender, ImageClickEventArgs e)
    {
        ExportGridToExcel();
    }

    private void ExportGridToExcel()
    {
        try
        {
            Response.Clear();
            Response.Buffer = true;
            Response.ClearContent();
            Response.ClearHeaders();
            Response.Charset = "";
            string FileName = "BELLS CLINIC PAYMENT REPORT" + ".xls";
            StringWriter strwritter = new StringWriter();
            HtmlTextWriter htmltextwrtter = new HtmlTextWriter(strwritter);
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.ContentType = "application/ms-excel";
            Response.AddHeader("Content-Disposition", "attachment;filename=" + FileName);
            System.Web.UI.HtmlControls.HtmlForm form = new System.Web.UI.HtmlControls.HtmlForm();
            Controls.Add(form);
            form.RenderControl(htmltextwrtter);
            Response.Output.Write(strwritter.ToString());
            Response.Flush();
            Response.End();
        }
        catch(Exception ex)
        {
            //
        }

    }

    protected void PrintPayrollButton_Click(object sender, ImageClickEventArgs e)
    {
        //PrintHelper.PrintWebControl(PanelReport);
    }
}