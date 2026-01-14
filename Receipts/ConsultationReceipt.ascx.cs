using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Reciepts_ConsultationReceipt : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, edate, staffCat;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                staffCat = CookieValue.Values["StaffCatDescr"];
                staffID = CookieValue.Values["StaffId"];
                StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
            }
        }
        catch (Exception ex)
        {
            //
        }
    }
    // Reciept
    private DataTable GetReciept()
    {
        int patId = Convert.ToInt32(CustomerDropDownList.SelectedValue);

        string constr = ConfigurationManager.ConnectionStrings["HMHDBConnectionString"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            string sqlQuery = string.Empty;

            int bTypeId = 101;

            var p = (from i in db.PatientBillStatementDetails
                     where i.PatientId == patId && i.BillingTypeId == bTypeId
                     && i.CreatedDate.Replace("/", "-") == txtDate.Text
                     orderby i.PatientBillStateDetailsId descending
                     select i).Take(1).SingleOrDefault();

            if(p != null)
            {
                if (p.PatientVisitRecordId > 0)
                {
                    sqlQuery = @"SELECT cs.Description as [Payment Description] , cs.Amount AS [Amount]  
	           FROM PatientBillStatementDetails AS cs
	           where cs.BillingTypeId = " + bTypeId + " AND cs.PatientId = " + patId + " AND cs.CreatedDate = '" + txtDate.Text + "'";
                }
                else
                {
            //        sqlQuery = @"SELECT cs.Description as [Payment Description] , cs.Amount AS [Amount]  
	           //FROM PatientBillStatementDetails AS cs
	           //INNER JOIN BillingPayment AS p ON cs.PatientId = p.PatientId
	           //where cs.CreatedDate = p.CreatedDate AND cs.PatientId = " + patId + " AND cs.CreatedDate = '" + txtDate.Text + "'";
                }
            }
            

            using (SqlCommand cmd = new SqlCommand(sqlQuery))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    using (DataTable dt = new DataTable())
                    {
                        sda.Fill(dt);
                        Panel1.Visible = true;
                        return dt;
                    }
                }
            }
        }
    }

    protected string getStaffName(string StaffNumber)
    {
        string name;

        var s = (from i in db.Staffs
                 where i.StaffNumber == StaffNumber
                 select i).SingleOrDefault();

        name = s.FirstName + " " + s.LastName;

        return name;
    }
    protected void dataReceipt()
    {
        //Populating a DataTable from database.
        DataTable dt = this.GetReciept();
        if (dt.Rows.Count > 0)
        {
            //Building an HTML string.
            StringBuilder html = new StringBuilder();
            //Table start.
            html.Append("<table width='100%'; style='font-weight:12' >");
            html.Append("<tr>");

            html.Append("<td color='black' >");

            html.Append("</td>");
            html.Append("</tr>");

            //Building the Header row.
            html.Append("<tr style='border-bottom:dashed; border-top:dashed; border-bottom-width:thin; border-top-width:thin'>");
            foreach (DataColumn column in dt.Columns)
            {
                html.Append("<th color='black'>");
                html.Append(column.ColumnName);
                html.Append("</th>");
            }
            html.Append("</tr>");

            //Building the Data rows.
            foreach (DataRow row in dt.Rows)
            {
                html.Append("<tr>");
                foreach (DataColumn column in dt.Columns)
                {
                    html.Append("<td>");

                    html.Append(row[column.ColumnName]);
                    html.Append("</td>");
                }
                html.Append("</tr>");
            }

            html.Append("<br/>");

            html.Append("<tr style='border-bottom:dashed; border-bottom-width:thin;'>");

            html.Append("<td colspan= '5'>");

            html.Append("</td>");
            html.Append("</tr>");
            //Table end.
            html.Append("</table> <br>");

            //Append the HTML string to Placeholder.
            PlaceHolder2.Controls.Add(new Literal { Text = html.ToString() });
        }
    }
    protected void PrintPayrollButton_Click(object sender, EventArgs e)
    {
        // PrintHelper.PrintWebControl(Panel1);         
        string sdate = txtDate.Text;
        int PatId = Convert.ToInt32(CustomerDropDownList.SelectedValue);

        var w = (from u in db.PatientBillStatementDetails
                 where u.PatientId == PatId && u.CreatedDate.Replace("/", "-") == txtDate.Text
                 && u.BillingTypeId == 101
                 select u).SingleOrDefault();
        if (w != null)
        {
            string ICID = Convert.ToString(w.PatientBillStateDetailsId);
            string ssDate = Convert.ToDateTime(w.CreatedDate.Replace("/", "-")).ToString("yyyy-MM-dd");
            Response.Redirect("PrintConsultationReceipt.aspx?ICID=" + ICID + "&sdate=" + ssDate);
        }
    }

    protected void txtDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            MessageLabel.Text = "";
            Panel1.Visible = false;
            PrintPayrollButton.Visible = false;

            if (StaffCatID == 1 || StaffCatID == 2)
            {
                var sal = (from u in db.PatientBillStatementDetails
                           join s in db.Patients on u.PatientId equals s.PatientId
                           where u.PatientId == s.PatientId
                           && u.CreatedDate.Replace("/", "-") == txtDate.Text
                           && u.BillingTypeId == 101
                           select new
                           {
                               u.PatientBillStateDetailsId,
                               Name = s.FirstName.ToUpper() + " " + s.LastName.ToUpper(),
                               u.PatientId
                           }).Distinct();

                if (sal.Count() > 0)
                {
                    CustomerDropDownList.DataSource = sal;
                    CustomerDropDownList.DataTextField = "Name";
                    CustomerDropDownList.DataValueField = "PatientId";
                    CustomerDropDownList.DataBind();

                    CustomerDropDownList.Visible = true;
                    infoLabel1.Visible = true;
                    searchButton.Visible = true;
                }
                else
                {
                    CustomerDropDownList.Visible = false;
                    infoLabel1.Visible = false;
                    searchButton.Visible = false;
                    MessageLabel.Text = "No consultation payment record found for " + txtDate.Text;
                }
            }
            else if (StaffCatID == 3 || StaffCatID == 5 || StaffCatID == 7)
            {
                var sal = (from u in db.PatientBillStatementDetails
                           join s in db.Patients on u.PatientId equals s.PatientId
                           where u.PatientId == s.PatientId
                           && u.CreatedDate.Replace("/", "-") == txtDate.Text
                            && u.BillingTypeId == 101
                           select new
                           {
                               u.PatientBillStateDetailsId,
                               Name = s.FirstName.ToUpper() + " " + s.LastName.ToUpper(),
                               u.PatientId
                           }).Distinct();

                if (sal.Count() > 0)
                {
                    CustomerDropDownList.DataSource = sal;
                    CustomerDropDownList.DataTextField = "Name";
                    CustomerDropDownList.DataValueField = "PatientId";
                    CustomerDropDownList.DataBind();

                    CustomerDropDownList.Visible = true;
                    infoLabel1.Visible = true;
                    searchButton.Visible = true;
                }
                else
                {
                    CustomerDropDownList.Visible = false;
                    infoLabel1.Visible = false;
                    searchButton.Visible = false;
                    MessageLabel.Text = "No consultation payment record found for " + txtDate.Text;
                }
            }
            else
            {
                MessageLabel.Text = "You do not have the capacity to view payment record.";
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
        }
    }
    protected void searchButton_Click(object sender, EventArgs e)
    {
        try
        {
            decimal SDiscount = 0;
            decimal Gtotal = 0;
            decimal STotal = 0;
            decimal bal = 0;
            var sal = (from u in db.PatientBillStatementDetails
                       where u.PatientId == Convert.ToInt32(CustomerDropDownList.SelectedValue)
                       && u.BillingTypeId == 101
                       select u).Take(1).SingleOrDefault();
            if (sal != null)
            {

                //Bind data to Datatable
                dataReceipt();

                CompanyNameLabel.Text = "E. M. A. E.M.A. HILTON HOSPITAL";
                AddressLabel.Text = "1 Itohan omo close by Berger suya Bus -stop Olodi Apapa, Lagos. ";
                TelephoneLabel.Text = "TEL: +234 706 800 7870, +234 810 507 7780.";

                StafNamelabel.Text = getPatientName(sal.Patient.PatientId);
                invoiceNoLabel.Text = Convert.ToString(sal.PatientBillStateDetailsId);

                transDateLabel.Text = sal.CreatedDate.Replace("/", "-");
                Totallabel.Text = string.Format("{0:c}", sal.Amount);
                CashPayLabel.Text = string.Format("{0:c}", sal.Amount);

                Panel1.Visible = true;
                PrintPayrollButton.Visible = true;
                MessageLabel.Text = "";
            }
            else
            {
                Panel1.Visible = false;
                string Message = "No data found for this date chosen";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
        }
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
}