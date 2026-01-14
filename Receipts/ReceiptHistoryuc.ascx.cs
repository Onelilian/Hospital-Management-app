//using iTextSharp.text;
//using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class ReceiptHistoryuc : System.Web.UI.UserControl
{
    private string passNumber, passid, SubjectCodex;
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    private string UserName, sname, RoleDesc, staffPosition, ICNO;
    private int RoleId, PatId;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (user != null)
            {


                if (!IsPostBack)
                {

                    getdata();

                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        catch (Exception v)
        {
            // MessageLabel.Text = v.Message;
        }
    }

    protected void getdata()
    {
        Label1.Text = "";

        var ds = (from i in db.BillingPayments
                  join st in db.PatientBillStatementDetails on i.BillPayId equals st.BillPayId
                  where i.BillPayId == st.BillPayId                
                  orderby i.BillPayId descending
                  select new
                  {
                      i.BillPayId,
                      i.PatientId,
                      i.PatientBillStateDetailsId,
                      CreatedBy = i.CreatedBy,
                      PaymentDate = i.CreatedDate,
                      i.TotalAmount,
                      i.AmountPaid,
                      i.Balance,
                      PaymentStatus = ""

                  }).AsEnumerable()
                                         .Select(p => new
                                         {
                                             p.PatientBillStateDetailsId,
                                             Name = getSName(p.PatientId),
                                             p.PatientId,
                                             p.BillPayId,
                                             AmountPaid = string.Format("{0:N}", p.AmountPaid),
                                             p.CreatedBy,
                                             //CreatedBy = staffname(Convert.ToInt32(p.CreatedBy)),
                                             TotalFee = string.Format("{0:N}", p.TotalAmount),
                                             BalanceAmount = string.Format("{0:N}", p.Balance),
                                             PaymentDate = p.PaymentDate,
                                             PaymentStatus = getPayStatus(p.BillPayId)
                                         }).Take(100).ToList();
        if (ds.Count() > 0)
        {
            Panel1.Visible = true;
            GridView1.DataSource = ds;
            GridView1.DataBind();
            hideNoRecord.Visible = false;
            hideExportPrint.Visible = true;
        }
        else
        {
            Panel1.Visible = false;
            hideNoRecord.Visible = true;
            hideExportPrint.Visible = false;
        }
    }

    protected string getPayStatus(int? BillPayId)
    {
        string stat = "";

        var chk = (from i in db.BillingPayments
                   where i.BillPayId == BillPayId
                   select i).ToList().SingleOrDefault();

        if (chk != null)
        {
            if (chk.Balance > 0)
                stat = "Part Payment";
            else
                stat = "Full Payment";
        }

        return stat;
    }

    protected void grdViewPayment_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Print"):
                int receiptID = 0;
                    receiptID = Convert.ToInt32(e.CommandArgument);
                    //Get Payment Date         
                    HiddenField HiddenField1 = (HiddenField)e.Item.FindControl("HiddenField1");
                    PatId = Convert.ToInt32(HiddenField1.Value);

                    var w = (from u in db.BillingPayments
                             where u.PatientId == PatId && u.BillPayId == receiptID
                             select u).SingleOrDefault();
                    if (w != null)
                    {
                            string ICID = Convert.ToString(w.BillPayId);
                            string ssDate = Convert.ToDateTime(w.CreatedDate.Replace("/", "-")).ToString("yyyy-MM-dd");
                            Response.Redirect("PrintReceipt.aspx?ICID=" + ICID + "&sdate=" + ssDate + "&PID=" + PatId);
                    }

                break;
        }
    }

   

    protected string getSName(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();

        if (!string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
        {
            sname = p.LastName + " " + p.FirstName ;
        }        
        else if (string.IsNullOrEmpty(p.FirstName) && !string.IsNullOrEmpty(p.LastName))
        {
            sname = p.LastName;
        }
        else
        {
            sname = p.FirstName;
        }

        return sname;
    }

    protected string staffname(int? id)
    {
        var st = (from m in db.Staffs
                  where m.StaffID == id
                  select m).SingleOrDefault();

        return st.FirstName + " " + st.LastName;
    }
    
    protected void txtStartDate_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(txtStartDate.Text) && !string.IsNullOrEmpty(Request.Form[hfStudentId.UniqueID]))
            {
                 
                string PatientName = Request.Form[txtSearch.UniqueID];
                string PatientID = Request.Form[hfStudentId.UniqueID];
                int Pid = Convert.ToInt32(PatientID);

                string selDate = Convert.ToDateTime(txtStartDate.Text).ToString("yyyy-MM-dd");

                var ds = (from i in db.BillingPayments
                          join st in db.PatientBillStatementDetails on i.BillPayId equals st.BillPayId
                          where i.BillPayId == st.BillPayId
                              && i.CreatedDate == selDate
                              && i.PatientId == Pid
                              orderby i.BillPayId descending
                          select new
                          {
                              i.BillPayId,
                              i.PatientId,
                              i.PatientBillStateDetailsId,
                              CreatedBy = i.CreatedBy,
                              PaymentDate = i.CreatedDate,
                              i.TotalAmount,
                              i.AmountPaid,
                              i.Balance,
                              PaymentStatus = ""

                          }).AsEnumerable()
                                         .Select(p => new
                                         {
                                             p.PatientBillStateDetailsId,
                                             Name = getSName(p.PatientId),
                                             p.PatientId,
                                             p.BillPayId,
                                             AmountPaid = string.Format("{0:N}", p.AmountPaid),
                                             p.CreatedBy,
                                             //CreatedBy = staffname(Convert.ToInt32(p.CreatedBy)),
                                             TotalFee = string.Format("{0:N}", p.TotalAmount),
                                             BalanceAmount = string.Format("{0:N}", p.Balance),
                                             PaymentDate = p.PaymentDate,
                                             PaymentStatus = getPayStatus(p.BillPayId)
                                         }).ToList();
                if (ds.Count() > 0)
                    {
                        Panel1.Visible = true;
                        GridView1.DataSource = ds;
                        GridView1.DataBind();
                        hideNoRecord.Visible = false;
                        hideExportPrint.Visible = true;

                    }
                    else
                    {
                        Panel1.Visible = false;
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                        hideNoRecord.Visible = true;
                        hideExportPrint.Visible = false;
                    }
                
            }
        }
        catch (Exception v)
        {
            // MessageLabel.Text = v.Message;
        }
    }
    protected void txtStudent_TextChanged(object sender, EventArgs e)
    {
        try
        {
            GridView1.DataSource = null;
            GridView1.DataBind();

            if (!string.IsNullOrEmpty(Request.Form[hfStudentId.UniqueID]))
            {
                string PatientName = Request.Form[txtSearch.UniqueID];
                string PatientID = Request.Form[hfStudentId.UniqueID];
                int Pid = Convert.ToInt32(PatientID);
                string rdate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");

                    var dxs = (from i in db.BillingPayments
                          join st in db.PatientBillStatementDetails on i.BillPayId equals st.BillPayId
                          where i.BillPayId == st.BillPayId
                              && i.PatientId == Pid
                              && i.CreatedDate == rdate
                              orderby i.BillPayId descending
                          select new
                          {
                              i.BillPayId,
                              i.PatientId,
                              i.PatientBillStateDetailsId,
                              CreatedBy = i.CreatedBy,
                              PaymentDate = i.CreatedDate,
                              i.TotalAmount,
                              i.AmountPaid,
                              i.Balance,
                              PaymentStatus = ""

                          }).AsEnumerable()
                                         .Select(p => new
                                         {
                                             p.PatientBillStateDetailsId,
                                             Name = getSName(p.PatientId),
                                             p.PatientId,
                                             p.BillPayId,
                                             AmountPaid = string.Format("{0:N}", p.AmountPaid),
                                             p.CreatedBy,
                                             //CreatedBy = staffname(Convert.ToInt32(p.CreatedBy)),
                                             TotalFee = string.Format("{0:N}", p.TotalAmount),
                                             BalanceAmount = string.Format("{0:N}", p.Balance),
                                             PaymentDate = p.PaymentDate,
                                             PaymentStatus = getPayStatus(p.BillPayId)
                                         }).ToList();
                if (dxs.Count() > 0)
                    {
                        Panel1.Visible = true;
                        GridView1.DataSource = dxs;
                        GridView1.DataBind();
                        hideNoRecord.Visible = false;
                        hideExportPrint.Visible = true;

                      
                    }
                    else
                    {
                        Panel1.Visible = false;
                        GridView1.DataSource = null;
                        GridView1.DataBind();
                        hideNoRecord.Visible = true;
                        hideExportPrint.Visible = false;
                    }
                }
                
        }
        catch (Exception v)
        {
            // MessageLabel.Text = v.Message;
        }
    }


    protected void ReceiptListView_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        Label PayDate = (Label)e.Item.FindControl("PayDate");
        string rdate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");

        if (e.Item.ItemType == ListViewItemType.DataItem)
        {
            ListViewDataItem item = (ListViewDataItem)e.Item;

            if (PayDate.Text != rdate)
            {
                HtmlTableRow row = (HtmlTableRow)e.Item.FindControl("DataRowId");//your_table_row_id
                row.Attributes.Add("class", "myHighlightClass");
            }
        }



    }
    protected void GridView1_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        lvDataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getdata();
    }
}