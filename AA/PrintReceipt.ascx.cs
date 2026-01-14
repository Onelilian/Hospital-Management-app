using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Receiptsx_PrintReceipt : System.Web.UI.UserControl
{
    private string passNumber, passid, SubjectCodex;
    SMSDataClassDataContext db = new SMSDataClassDataContext();
    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    private string UserName, sname, RoleDesc, staffPosition, ICNO;
    private int RoleId, StaffID, TeacherLevelId, SchoolId, AcademicSessionId = 0, TermId = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (user != null)
            {
                RoleId = Convert.ToInt32(user.Values["RoleId"]);
                sname = user.Values["sname"];
                UserName = user.Values["UserName"];
                ICNO = user.Values["ICNO"];
                RoleDesc = user.Values["RoleDesc"];
                staffPosition = user.Values["staffPosition"];
                StaffID = Convert.ToInt32(user.Values["StaffID"]);
                SchoolId = Convert.ToInt32(user.Values["SchoolId"]);
                AcademicSessionId = Convert.ToInt32(user.Values["AcademicSessionId"]);
                TermId = Convert.ToInt32(user.Values["TermId"]);

                if (!IsPostBack)
                {
                    //
                }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
            }

            if (this.Page.Request["RecID"] != null || Request.QueryString["RecID"] != null)
            {
                string ssdate = Convert.ToString(Page.Request.QueryString["sdate"]);
                DateTime edate = Convert.ToDateTime(ssdate);

                string recID = Convert.ToString(Page.Request.QueryString["RecID"]);

                string sdate = ssdate;

                var sal = (from u in db.tblReceipts
                           where u.ReceiptID == Convert.ToInt32(recID)
                           && u.ReceiptDate == edate
                           select u).SingleOrDefault();
                if (sal != null)
                {
                    var lo = (from i in db.Schools
                              where i.SchoolId == SchoolId
                              select i).Take(1).SingleOrDefault();

                    SchoolName.Text = lo.SchoolName;
                    SchoolNameSch.Text = lo.SchoolName;
                    AddressLabel.Text = lo.Address;
                    AddressLabelSch.Text = lo.Address;
                    TelephoneLabel.Text = lo.Telephone;
                    TelephoneLabelSch.Text = lo.Telephone;
                    EmailLabel.Text = lo.Email;
                    EmailLabelSch.Text = lo.Email;

                    var rep = (from i in db.tblReceipts
                               where i.ReceiptID == Convert.ToInt32(recID)
                               && i.ReceiptDate == edate
                               select i).SingleOrDefault();

                    RecpNolabel.InnerText = Convert.ToString(rep.ReceiptNumber);
                    RecpNolabelSch.InnerText = Convert.ToString(rep.ReceiptNumber);
                    lblReceiptComment.InnerHtml = "<b>Comment: </b>" + rep.Comment;
                    lblReceiptCommentSch.InnerHtml = "<b>Comment: </b>" + rep.Comment;
                    lblClassName.Text = rep.StudentPaymentSummary.ClassDefinition.ClassdefDescription;
                    lblClassNameSch.Text = rep.StudentPaymentSummary.ClassDefinition.ClassdefDescription;
                    lblTerm.Text = getTermDesc(rep.StudentPaymentSummary.TermId, rep.StudentPaymentSummary.Academictermid);
                    lblTermSch.Text = getTermDesc(rep.StudentPaymentSummary.TermId, rep.StudentPaymentSummary.Academictermid);
                    lblDate.Text = Convert.ToDateTime(rep.ReceiptDate).ToString("MMM-dd-yyyy");
                    lblDateSch.Text = Convert.ToDateTime(rep.ReceiptDate).ToString("MMM-dd-yyyy");
                    lblFrom.Text = getStudName(rep.StudentNumber);
                    lblFromSch.Text = getStudName(rep.StudentNumber);
                    lblAmtPaid.Text = string.Format("{0:N}", rep.ReceiptAmount);
                    lblAmtPaidSch.Text = string.Format("{0:N}", rep.ReceiptAmount);
                    lblAmtInWords.Text = ConvertToWords(Convert.ToString(rep.ReceiptAmount));
                    lblAmtInWordsSch.Text = ConvertToWords(Convert.ToString(rep.ReceiptAmount));

                    var ps = (from i in db.StudentPaymentSummaries
                              where i.StudentPaymentSummaryID == rep.StudentPaymentSummaryId
                                && i.SchoolId == SchoolId
                                && i.StudentNumber == rep.StudentNumber
                              select i).SingleOrDefault();

                    ModepayLabel.Text = ps.ModeOfPayment;
                    ModepayLabelSch.Text = ps.ModeOfPayment;
                    lblTotalFee.Text = string.Format("{0:N}", rep.TotalAmountPayable);
                    lblTotalFeeSch.Text = string.Format("{0:N}", rep.TotalAmountPayable);

                    if (ps.BalanceOutstanding != null)
                    {
                        lblBal.Text = string.Format("{0:N}", rep.BalanceOutstanding);
                        lblBalSch.Text = string.Format("{0:N}", rep.BalanceOutstanding);
                    }
                    else
                    {
                        lblBal.Text = "0.00";
                        lblBalSch.Text = "0.00";
                    }

                    var stf = (from i in db.Staffs 
                               where i.StaffID == rep.ReceiptStaffID
                               select i).SingleOrDefault();
                    if (stf != null)
                    {
                        loggedInPerson.InnerText = stf.FirstName + " " + stf.LastName;
                        loggedInPersonSch.InnerText = stf.FirstName + " " + stf.LastName;
                    }

                    BalanceOrFullPayment.InnerText = rep.PaymentStatus;
                    BalanceOrFullPaymentSch.InnerText = rep.PaymentStatus;

                    int count = 1;

                    if (!string.IsNullOrEmpty(rep.BeingPaymentFor))
                    {
                        lblBeingPaymentFor.Text = rep.BeingPaymentFor;
                        lblBeingPaymentForSch.Text = rep.BeingPaymentFor;
                    }
                    //else
                    //{
                    //    //Read Payment Types from StudentPayment
                    //    var ptd = (from sp in db.StudentPayments
                    //               join rcp in db.tblReceipts on sp.StudentPaymentSummaryId equals rcp.StudentPaymentSummaryId
                    //               join sps in db.StudentPaymentSummaries on sp.StudentPaymentSummaryId equals sps.StudentPaymentSummaryID
                    //               where sp.StudentPaymentSummaryId == rcp.StudentPaymentSummaryId
                    //               && sp.StudentPaymentSummaryId == sps.StudentPaymentSummaryID
                    //               && rcp.ReceiptID == Convert.ToInt32(recID)
                    //               select sp.PaymentId).ToList();

                    //    if (ptd.Count() > 0)
                    //    {
                    //        foreach (var pt in ptd)
                    //        {
                    //            var payT = (from i in db.Payments
                    //                        where i.PaymentId == pt
                    //                        select i).SingleOrDefault();
                    //            if (payT != null)
                    //            {
                    //                if (ptd.Count() > 1)
                    //                {
                    //                    if (count == (ptd.Count() - 1))
                    //                    {
                    //                        lblBeingPaymentFor.Text = lblBeingPaymentFor.Text + payT.PaymentDescription + " and ";
                    //                        lblBeingPaymentForSch.Text = lblBeingPaymentForSch.Text + payT.PaymentDescription + " and ";
                    //                        count += 1;
                    //                    }
                    //                    else if ((ptd.Count() - count) == 0)//The last payment description
                    //                    {
                    //                        lblBeingPaymentFor.Text = lblBeingPaymentFor.Text + payT.PaymentDescription;
                    //                        lblBeingPaymentForSch.Text = lblBeingPaymentForSch.Text + payT.PaymentDescription;
                    //                        count += 1;
                    //                    }
                    //                    else
                    //                    {
                    //                        lblBeingPaymentFor.Text = lblBeingPaymentFor.Text + payT.PaymentDescription + ", ";
                    //                        lblBeingPaymentForSch.Text = lblBeingPaymentForSch.Text + payT.PaymentDescription + " and ";
                    //                        count += 1;
                    //                    }
                    //                }
                    //                else if (ptd.Count() == 1)//Payment description is just 1
                    //                {
                    //                    lblBeingPaymentFor.Text = payT.PaymentDescription;
                    //                    lblBeingPaymentForSch.Text = payT.PaymentDescription;
                    //                }
                    //            }
                    //        }
                    //    }
                    //}

                    //Get Student Name to Use as Title of Page.
                    Page.Title = getStudName(ps.StudentNumber) + "'S " + getTermDesc(ps.TermId, ps.Academictermid) + " PAYMENT RECEIPT-" + DateTime.Now.Date.ToString("MMM dd, yyyy");

                    Panel1.Visible = true;
                    Panel1Sch.Visible = true;
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "receiptscript", "javascript:window.print();", true);
                }
                else
                {
                    Panel1.Visible = false;
                    Panel1Sch.Visible = false;
                    string Message = "No data found for this date chosen.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
            }
            else
            {
                //
            }
        }
        catch (Exception c)
        {
            string mssg = c.Message;
        }
        //}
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
            PlaceHolderPatient.Controls.Add(new Literal { Text = html.ToString() });
        }
    }

    // Reciept
    private DataTable GetReciept()
    {
        int patId = Convert.ToInt32(CustomerDropDownList.SelectedValue);

        string constr = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
        using (SqlConnection con = new SqlConnection(constr))
        {
            string sqlQuery = string.Empty;

            int bTypeId = 101;

            var p = (from i in db.PatientBillStatementDetails
                     where i.PatientId == patId && i.BillingTypeId == bTypeId
                     && i.CreatedDate.Replace("/", "-") == txtDate.Text
                     orderby i.PatientBillStateDetailsId descending
                     select i).Take(1).SingleOrDefault();

            if (p != null)
            {
                if (p.PatientVisitRecordId > 0)
                {
                    sqlQuery = @"SELECT cs.Description as [Payment Description] , cs.Amount AS [Amount]  
	           FROM PatientBillStatementDetails AS cs
	           where cs.BillingTypeId = " + bTypeId + " AND cs.PatientId = " + patId + " AND cs.CreatedDate = '" + txtDate.Text + "'";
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

    protected string getStudName(string studNo)
    {
        string sname = string.Empty;

        var p = (from i in db.Students
                 where i.StudentNumber == studNo
                 select i).SingleOrDefault();

        if (!string.IsNullOrEmpty(p.OtherName) && !string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.Surname))
        {
            sname = p.FirstName + " " + p.OtherName + " " + p.Surname;
        }
        else if (string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.OtherName) && !string.IsNullOrEmpty(p.Surname))
        {
            sname = p.OtherName + " " + p.Surname;
        }
        else if (!string.IsNullOrEmpty(p.FirstName) && string.IsNullOrEmpty(p.OtherName) && !string.IsNullOrEmpty(p.Surname))
        {
            sname = p.FirstName + " " + p.Surname;
        }
        else
        {
            sname = p.Surname;
        }

        return sname;
    }

    private static String ones(String Number)
    {
        int _Number = Convert.ToInt32(Number);
        String name = "";
        switch (_Number)
        {

            case 1:
                name = "One";
                break;
            case 2:
                name = "Two";
                break;
            case 3:
                name = "Three";
                break;
            case 4:
                name = "Four";
                break;
            case 5:
                name = "Five";
                break;
            case 6:
                name = "Six";
                break;
            case 7:
                name = "Seven";
                break;
            case 8:
                name = "Eight";
                break;
            case 9:
                name = "Nine";
                break;
        }
        return name;
    }
    private static String tens(String Number)
    {
        int _Number = Convert.ToInt32(Number);
        String name = null;
        switch (_Number)
        {
            case 10:
                name = "Ten";
                break;
            case 11:
                name = "Eleven";
                break;
            case 12:
                name = "Twelve";
                break;
            case 13:
                name = "Thirteen";
                break;
            case 14:
                name = "Fourteen";
                break;
            case 15:
                name = "Fifteen";
                break;
            case 16:
                name = "Sixteen";
                break;
            case 17:
                name = "Seventeen";
                break;
            case 18:
                name = "Eighteen";
                break;
            case 19:
                name = "Nineteen";
                break;
            case 20:
                name = "Twenty";
                break;
            case 30:
                name = "Thirty";
                break;
            case 40:
                name = "Fourty";
                break;
            case 50:
                name = "Fifty";
                break;
            case 60:
                name = "Sixty";
                break;
            case 70:
                name = "Seventy";
                break;
            case 80:
                name = "Eighty";
                break;
            case 90:
                name = "Ninety";
                break;
            default:
                if (_Number > 0)
                {
                    name = tens(Number.Substring(0, 1) + "0") + " " + ones(Number.Substring(1));
                }
                break;
        }
        return name;
    }
    private static String ConvertWholeNumber(String Number)
    {
        string word = "";
        try
        {
            bool beginsZero = false;//tests for 0XX    
            bool isDone = false;//test if already translated    
            double dblAmt = (Convert.ToDouble(Number));
            //if ((dblAmt > 0) && number.StartsWith("0"))    
            if (dblAmt > 0)
            {//test for zero or digit zero in a nuemric    
                beginsZero = Number.StartsWith("0");

                int numDigits = Number.Length;
                int pos = 0;//store digit grouping    
                String place = "";//digit grouping name:hundres,thousand,etc...    
                switch (numDigits)
                {
                    case 1://ones' range    

                        word = ones(Number);
                        isDone = true;
                        break;
                    case 2://tens' range    
                        word = tens(Number);
                        isDone = true;
                        break;
                    case 3://hundreds' range    
                        pos = (numDigits % 3) + 1;
                        place = " Hundred ";
                        break;
                    case 4://thousands' range    
                    case 5:
                    case 6:
                        pos = (numDigits % 4) + 1;
                        place = " Thousand ";
                        break;
                    case 7://millions' range    
                    case 8:
                    case 9:
                        pos = (numDigits % 7) + 1;
                        place = " Million ";
                        break;
                    case 10://Billions's range    
                    case 11:
                    case 12:

                        pos = (numDigits % 10) + 1;
                        place = " Billion ";
                        break;
                    //add extra case options for anything above Billion...    
                    default:
                        isDone = true;
                        break;
                }
                if (!isDone)
                {//if transalation is not done, continue...(Recursion comes in now!!)    
                    if (Number.Substring(0, pos) != "0" && Number.Substring(pos) != "0")
                    {
                        try
                        {
                            word = ConvertWholeNumber(Number.Substring(0, pos)) + place + ConvertWholeNumber(Number.Substring(pos));
                        }
                        catch { }
                    }
                    else
                    {
                        word = ConvertWholeNumber(Number.Substring(0, pos)) + ConvertWholeNumber(Number.Substring(pos));
                    }

                    //check for trailing zeros    
                    //if (beginsZero) word = " and " + word.Trim();    
                }
                //ignore digit grouping names    
                if (word.Trim().Equals(place.Trim())) word = "";
            }
        }
        catch { }
        return word.Trim();
    }
    private static String ConvertToWords(String numb)
    {
        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
        String endStr = "Naira Only";
        try
        {
            int decimalPlace = numb.IndexOf(".");
            if (decimalPlace > 0)
            {
                wholeNo = numb.Substring(0, decimalPlace);
                points = numb.Substring(decimalPlace + 1);
                if (Convert.ToInt32(points) > 0)
                {
                    andStr = "and";// just to separate whole numbers from points/cents    
                    endStr = "Paisa " + endStr;//Cents    
                    pointStr = Convert.ToString(points);
                }
            }
            val = String.Format("{0} {1}{2} {3}", ConvertWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);
        }
        catch { }
        return val;
    }
    private static String ConvertDecimals(String number)
    {
        String cd = "", digit = "", engOne = "";
        for (int i = 0; i < number.Length; i++)
        {
            digit = number[i].ToString();
            if (digit.Equals("0"))
            {
                engOne = "Zero";
            }
            else
            {
                engOne = ones(digit);
            }
            cd += " " + engOne;
        }
        return cd;
    }
}