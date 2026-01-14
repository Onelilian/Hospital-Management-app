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

public partial class JLS_add_Receipt2 : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, edate, staffCat, psId;
    private int StaffCatID;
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
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            try
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy/MM/dd");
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

                if (this.Page.Request["ICID"] != null)
                {                   
                    string ssdate = Page.Request["sdate"];
                    psId = (string)Page.Request["ICID"];
                    int patId = Convert.ToInt32((string)Page.Request["PID"]);
                    string sdate = ssdate;
                    decimal totalvourcher = 0;
                    decimal STotal = 0;
                    decimal bal = 0;
                    var sal = (from u in db.BillingPayments
                               where u.PatientId == Convert.ToInt32(patId) 
                               //&& u.CreatedDate == sdate
                               && u.PatientVisitRecordId == Convert.ToInt32(psId)
                               orderby u.BillPayId descending
                               select u).Take(1).SingleOrDefault();
                    if (sal != null)
                        {

                        //Bind data to Datatable
                        dataReceipt();

                        CompanyNameLabel.Text = "E. M. A. Hilton Hospital";
                        AddressLabel.Text = "1 Itohan omo close by Berger suya Bus -stop Olodi Apapa, Lagos. ";
                        TelephoneLabel.Text = "TEL: +234 706 800 7870, +234 810 507 7780.";

                        StafNamelabel.Text = getPatientName(sal.Patient.PatientId);
                        invoiceNoLabel.Text = Convert.ToString(sal.PatientBillStateDetailsId);

                        var q = (from w in db.BillingPayments
                         where w.PatientId == Convert.ToInt32(patId) 
                         //&& w.CreatedDate == sdate
                         && w.PatientVisitRecordId == Convert.ToInt32(psId)
                                 select w.AmountPaid).Sum();
                if (q != null)                
                        {
                            totalvourcher = Convert.ToDecimal(q); //make discount dynamic
                            Discountlabel.Text = string.Format("{0:c}", totalvourcher);
                           // Gtotal = Convert.ToDecimal(q);
                        }
                        transDateLabel.Text = sal.CreatedDate;
                        STotal = Convert.ToDecimal(q);
                        Totallabel.Text = string.Format("{0:c}", STotal);
                        CashPayLabel.Text = string.Format("{0:c}", q);
                        GrandTotalLabel.Text = string.Format("{0:c}", STotal);

                        decimal balance = 0;
                        var b = (from w in db.BillingPayments
                                 where w.PatientVisitRecordId == Convert.ToInt32(psId)
                                 select w.Balance).Sum();
                        if (b !=  null)
                        {
                            bal = Convert.ToDecimal(b.Value);
                            BalanceLabel.Text = string.Format("{0:c}", bal);
                        }
                        else
                        {
                            BalanceLabel.Text = string.Format("{0:c}", balance);
                        }

                        Panel1.Visible = true;   

                        Page.ClientScript.RegisterStartupScript(this.GetType(), "receiptscript", "javascript:window.print();", true);                        
                    }                                    
                    else
                    {
                        Panel1.Visible = false;                        
                        string Message = "No data found for this date chosen";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");                       
                    }
                }
            }
            catch (Exception c)
            {
                string mssg = c.Message;
            }
        }
    }   
    // Reciept
    private DataTable GetReciept()
    {       
            string ssdate = (string)Page.Request["sdate"];
            string ICID = (string)Page.Request["ICID"];
           int patId = Convert.ToInt32((string)Page.Request["PID"]);
        string sdate = ssdate;
        int payid = Convert.ToInt32(ICID);

        string constr = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            string sqlQuery = string.Empty;
        
            var bill = (from i in db.BillingPayments
                     where i.PatientVisitRecordId == payid
                     //&& i.CreatedDate == sdate
                     orderby i.BillPayId descending
                     select i).Take(1).SingleOrDefault();

            if (bill != null)
            {              

                if (bill.BillPayId > 0)
                {
                    sqlQuery = @"SELECT cs.Description as [Payment Description] , cs.Amount AS [Amount]  
	           FROM PatientBillStatementDetails AS cs
	           INNER JOIN BillingPayment AS p ON cs.PatientVisitRecordId = p.PatientVisitRecordId
	           where cs.PatientVisitRecordId = p.PatientVisitRecordId AND cs.PatientId = " + patId + " AND p.PatientVisitRecordId = " + payid + "";
                }
                else
                {
                    sqlQuery = @"SELECT cs.Description as [Payment Description] , cs.Amount AS [Amount]  
	           FROM PatientBillStatementDetails AS cs
	           INNER JOIN BillingPayment AS p ON cs.PatientId = p.PatientId
	           where cs.PatientId = " + patId + " AND p.PatientVisitRecordId = " + payid + "";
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
    protected void dataReceipt()
    {
        //Populating a DataTable from database.
        DataTable dt = this.GetReciept();
        if (dt.Rows.Count > 0)
        {
            //Building an HTML string.
            StringBuilder html = new StringBuilder();
            //Table start.
            html.Append("<table width='100%' >");
            html.Append("<tr>");

            html.Append("<td color='black' >");

            html.Append("</td>");
            html.Append("</tr>");

            //Building the Header row.
            html.Append("<tr style='border-bottom:dashed; border-top:dashed; border-bottom-width:thin; border-top-width:thin'>");
            foreach (DataColumn column in dt.Columns)
            {
                html.Append("<th color='black' style='font-size:10px;'>");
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
                    html.Append("<td style='font-size:10px;'>");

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
}