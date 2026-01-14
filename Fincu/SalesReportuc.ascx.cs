using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Fincu_SalesReportuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DateTime dt = DateTime.UtcNow.AddHours(1).Date;
            txtStartDate.Text = dt.ToString("yyyy-MM-dd");
            getData(dt);
        }
    }

    protected void getData(DateTime? dt)
    {
        MessageLabel.Text = string.Empty;
        lblOverallTot.Text = string.Empty;
        lblTotCash.Text = string.Empty;
        lblTotPOS.Text = string.Empty;
        lblTotDeposit.Text = string.Empty;
        lblTotTransfer.Text = string.Empty;

        var billP = (from i in db.BillingPayments
                     where Convert.ToDateTime(i.CreatedDate) == dt
                     orderby i.BillPayId descending
                     select new
                     {
                         i.BillPayId,
                         PatientName = getPatName(i.PatientId),
                         CashAmount = "",
                         POSAmount = "",
                         ChequeAmount = "",
                         BankTellerAmount = "",
                         TransferAmount = "",
                         DepositAmount = "",
                         HMOAmount = "",
                         i.AmountPaid,
                         i.ModeOfPayment
                     }).Distinct().ToList();

        if (billP.Count() > 0)
        {
            hideReport.Visible = true;
            lvData.DataSource = billP;
            lvData.DataBind();

            string formattedDate = Convert.ToDateTime(dt).ToString("dddd dd, MMMM yyyy");
            lblReportTitle.Text = formattedDate.ToUpper() + " INCOME REPORT";

            foreach (ListViewItem lv in lvData.Items)
            {
                int bpayId = 0;
                decimal amt = 0;

                HiddenField hfBillPayId = (HiddenField)lv.FindControl("hfBillPayId");
                HiddenField hfPayMode = (HiddenField)lv.FindControl("hfPayMode");
                HiddenField hfAmount = (HiddenField)lv.FindControl("hfAmount");
                Label lblCashAmt = (Label)lv.FindControl("lblCashAmt");
                Label lblPOSAmt = (Label)lv.FindControl("lblPOSAmt");
                Label lblTransferAmt = (Label)lv.FindControl("lblTransferAmt");
                Label lblDeposit = (Label)lv.FindControl("lblDeposit");
                Label lblCheque = (Label)lv.FindControl("lblCheque");
                Label lblBankTeller = (Label)lv.FindControl("lblBankTeller");
                Label lblHMO = (Label)lv.FindControl("lblHMO");

                if (!string.IsNullOrEmpty(hfBillPayId.Value))
                    bpayId = Convert.ToInt32(hfBillPayId.Value);

                if (hfPayMode.Value.Trim() == "Cash")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblCashAmt.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblDeposit.Text = "";
                    lblCheque.Text = "";
                    lblBankTeller.Text = "";
                    lblHMO.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "POS")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblPOSAmt.Text = string.Format("{0:N}", amt);
                    lblCashAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblDeposit.Text = "";
                    lblCheque.Text = "";
                    lblBankTeller.Text = "";
                    lblHMO.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Deposit")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblDeposit.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblCheque.Text = "";
                    lblBankTeller.Text = "";
                    lblHMO.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Internet/Mobile Transfer")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblTransferAmt.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblDeposit.Text = "";
                    lblCheque.Text = "";
                    lblBankTeller.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Bank Teller")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblBankTeller.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblDeposit.Text = "";
                    lblCheque.Text = "";
                    lblTransferAmt.Text = "";
                    lblHMO.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Cheque")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblCheque.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblDeposit.Text = "";
                    lblBankTeller.Text = "";
                    lblTransferAmt.Text = "";
                    lblHMO.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "HMO")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblHMO.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblDeposit.Text = "";
                    lblBankTeller.Text = "";
                    lblTransferAmt.Text = "";
                    lblCheque.Text = "";
                }
            }

            //Set Total For Each Mode of Payment At This Point.
            var totCash = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate) == dt
                           && i.ModeOfPayment == "Cash"
                           select i.AmountPaid).Sum();

            if (totCash > 0)
                lblTotCash.Text = string.Format("{0:N}", totCash);
            else
                lblTotCash.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totPOS = (from i in db.BillingPayments
                          where Convert.ToDateTime(i.CreatedDate) == dt
                          && i.ModeOfPayment == "POS"
                          select i.AmountPaid).Sum();

            if (totPOS > 0)
                lblTotPOS.Text = string.Format("{0:N}", totPOS);
            else
                lblTotPOS.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totTeller = (from i in db.BillingPayments
                             where Convert.ToDateTime(i.CreatedDate) == dt
                             && i.ModeOfPayment == "Deposit"
                             select i.AmountPaid).Sum();

            if (totTeller > 0)
                lblTotDeposit.Text = string.Format("{0:N}", totTeller);
            else
                lblTotDeposit.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totTrsf = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate) == dt
                           && i.ModeOfPayment == "Internet/Mobile Transfer"
                           select i.AmountPaid).Sum();

            if (totTrsf > 0)
                lblTotTransfer.Text = string.Format("{0:N}", totTrsf);
            else
                lblTotTransfer.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totChq = (from i in db.BillingPayments
                          where Convert.ToDateTime(i.CreatedDate) == dt
                          && i.ModeOfPayment == "Cheque"
                          select i.AmountPaid).Sum();

            if (totChq > 0)
                lblTotCheque.Text = string.Format("{0:N}", totChq);
            else
                lblTotCheque.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totBnkTel = (from i in db.BillingPayments
                             where Convert.ToDateTime(i.CreatedDate) == dt
                             && i.ModeOfPayment == "Bank Teller"
                             select i.AmountPaid).Sum();

            if (totBnkTel > 0)
                lblTotBankTeller.Text = string.Format("{0:N}", totBnkTel);
            else
                lblTotBankTeller.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totHMO = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate) == dt
                           && i.ModeOfPayment == "HMO"
                           select i.AmountPaid).Sum();

            if (totHMO > 0)
                lblTotHMO.Text = string.Format("{0:N}", totHMO);
            else
                lblTotHMO.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totOvPay = (from i in db.BillingPayments
                            where Convert.ToDateTime(i.CreatedDate) == dt
                            select i.AmountPaid).Sum();

            if (totOvPay > 0)
                lblOverallTot.Text = string.Format("{0:N}", totOvPay);
            else
                lblOverallTot.Text = "0.00";
        }
        else
        {
            MessageLabel.Text = "No income record found for the selected date.";
            MessageLabel.Focus();
            hideReport.Visible = false;
            lvData.DataSource = null;
            lvData.DataBind();
            lblOverallTot.Text = string.Empty;
            lblTotCash.Text = string.Empty;
            lblTotPOS.Text = string.Empty;
            lblTotDeposit.Text = string.Empty;
            lblTotTransfer.Text = string.Empty;
        }
    }

    protected void txtStartDate_TextChanged(object sender, EventArgs e)
    {
        if (txtStartDate.Text != "")
        {
            DateTime searchDate = Convert.ToDateTime(txtStartDate.Text);
            getData(searchDate);
        }
    }

    protected void ddlFilterMonth_SelectedIndexChanged(object sender, EventArgs e)
    {
        int mnt = 0;
        if (ddlFilterMonth.SelectedItem.Text != "Select Month")
            mnt = Convert.ToInt32(ddlFilterMonth.SelectedValue);
        getDataByMonth(mnt);
    }

    protected void ddlFilterYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        int yr = 0;
        if (ddlFilterYear.SelectedItem.Text != "Select Year")
            yr = Convert.ToInt32(ddlFilterYear.SelectedValue);
        getDataByYear(yr);
    }

    protected void getDataByMonth(int mnth)
    {
        MessageLabel.Text = string.Empty;
        lblOverallTot.Text = string.Empty;
        lblTotCash.Text = string.Empty;
        lblTotPOS.Text = string.Empty;
        lblTotDeposit.Text = string.Empty;
        lblTotTransfer.Text = string.Empty;

        int currYear = DateTime.UtcNow.AddHours(1).Year;

        var billP = (from i in db.BillingPayments
                     where Convert.ToDateTime(i.CreatedDate).Month == mnth
                     && Convert.ToDateTime(i.CreatedDate).Year == currYear
                     orderby i.BillPayId descending
                     select new
                     {
                         i.BillPayId,
                         PatientName = getPatName(i.PatientId),
                         CashAmount = i.AmountPaid,
                         POSAmount = i.AmountPaid,
                         TransferAmount = i.AmountPaid,
                         DepositAmount = i.AmountPaid,
                         i.AmountPaid,
                         i.ModeOfPayment
                     }).Distinct().ToList();

        if (billP.Count() > 0)
        {
            hideReport.Visible = true;
            lvData.DataSource = billP;
            lvData.DataBind();

            string formattedDate = getMonth(mnth) + " " + currYear;
            lblReportTitle.Text = formattedDate.ToUpper() + " INCOME REPORT";

            foreach (ListViewItem lv in lvData.Items)
            {
                int bpayId = 0;
                decimal amt = 0;

                HiddenField hfBillPayId = (HiddenField)lv.FindControl("hfBillPayId");
                HiddenField hfPayMode = (HiddenField)lv.FindControl("hfPayMode");
                HiddenField hfAmount = (HiddenField)lv.FindControl("hfAmount");
                Label lblCashAmt = (Label)lv.FindControl("lblCashAmt");
                Label lblPOSAmt = (Label)lv.FindControl("lblPOSAmt");
                Label lblTransferAmt = (Label)lv.FindControl("lblTransferAmt");
                Label lblDeposit = (Label)lv.FindControl("lblDeposit");

                if (!string.IsNullOrEmpty(hfBillPayId.Value))
                    bpayId = Convert.ToInt32(hfBillPayId.Value);

                if (hfPayMode.Value.Trim() == "Cash")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblCashAmt.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblDeposit.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "POS")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblPOSAmt.Text = string.Format("{0:N}", amt);
                    lblCashAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblDeposit.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Deposit")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblDeposit.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblTransferAmt.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Internet/Mobile Transfer")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblTransferAmt.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblDeposit.Text = "";
                }
            }

            //Set Total For Each Mode of Payment At This Point.
            var totCash = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate).Month == mnth
                          && Convert.ToDateTime(i.CreatedDate).Year == currYear
                           && i.ModeOfPayment == "Cash"
                           select i.AmountPaid).Sum();

            if (totCash > 0)
                lblTotCash.Text = string.Format("{0:N}", totCash);
            else
                lblTotCash.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totPOS = (from i in db.BillingPayments
                          where Convert.ToDateTime(i.CreatedDate).Month == mnth
                          && Convert.ToDateTime(i.CreatedDate).Year == currYear
                          && i.ModeOfPayment == "POS"
                          select i.AmountPaid).Sum();

            if (totPOS > 0)
                lblTotPOS.Text = string.Format("{0:N}", totPOS);
            else
                lblTotPOS.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totTeller = (from i in db.BillingPayments
                             where Convert.ToDateTime(i.CreatedDate).Month == mnth
                          && Convert.ToDateTime(i.CreatedDate).Year == currYear
                             && i.ModeOfPayment == "Deposit"
                             select i.AmountPaid).Sum();

            if (totTeller > 0)
                lblTotDeposit.Text = string.Format("{0:N}", totTeller);
            else
                lblTotDeposit.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totTrsf = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate).Month == mnth
                          && Convert.ToDateTime(i.CreatedDate).Year == currYear
                           && i.ModeOfPayment == "Internet/Mobile Transfer"
                           select i.AmountPaid).Sum();

            if (totTrsf > 0)
                lblTotTransfer.Text = string.Format("{0:N}", totTrsf);
            else
                lblTotTransfer.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totOvPay = (from i in db.BillingPayments
                            where Convert.ToDateTime(i.CreatedDate).Month == mnth
                          && Convert.ToDateTime(i.CreatedDate).Year == currYear
                            select i.AmountPaid).Sum();

            if (totOvPay > 0)
                lblOverallTot.Text = string.Format("{0:N}", totOvPay);
            else
                lblOverallTot.Text = "0.00";
        }
        else
        {
            MessageLabel.Text = "No income record found for the selected date.";
            MessageLabel.Focus();
            hideReport.Visible = false;
            lvData.DataSource = null;
            lvData.DataBind();
            lblOverallTot.Text = string.Empty;
            lblTotCash.Text = string.Empty;
            lblTotPOS.Text = string.Empty;
            lblTotDeposit.Text = string.Empty;
            lblTotTransfer.Text = string.Empty;
        }
    }

    protected void getDataByYear(int yr)
    {
        MessageLabel.Text = string.Empty;
        lblOverallTot.Text = string.Empty;
        lblTotCash.Text = string.Empty;
        lblTotPOS.Text = string.Empty;
        lblTotDeposit.Text = string.Empty;
        lblTotTransfer.Text = string.Empty;

        var billP = (from i in db.BillingPayments
                     where Convert.ToDateTime(i.CreatedDate).Year == yr
                     orderby i.BillPayId descending
                     select new
                     {
                         i.BillPayId,
                         PatientName = getPatName(i.PatientId),
                         CashAmount = i.AmountPaid,
                         POSAmount = i.AmountPaid,
                         TransferAmount = i.AmountPaid,
                         DepositAmount = i.AmountPaid,
                         i.AmountPaid,
                         i.ModeOfPayment
                     }).Distinct().ToList();

        if (billP.Count() > 0)
        {
            hideReport.Visible = true;
            lvData.DataSource = billP;
            lvData.DataBind();

            string formattedDate = ddlFilterYear.SelectedItem.Text;
            lblReportTitle.Text = formattedDate.ToUpper() + " INCOME REPORT";

            foreach (ListViewItem lv in lvData.Items)
            {
                int bpayId = 0;
                decimal amt = 0;

                HiddenField hfBillPayId = (HiddenField)lv.FindControl("hfBillPayId");
                HiddenField hfPayMode = (HiddenField)lv.FindControl("hfPayMode");
                HiddenField hfAmount = (HiddenField)lv.FindControl("hfAmount");
                Label lblCashAmt = (Label)lv.FindControl("lblCashAmt");
                Label lblPOSAmt = (Label)lv.FindControl("lblPOSAmt");
                Label lblTransferAmt = (Label)lv.FindControl("lblTransferAmt");
                Label lblDeposit = (Label)lv.FindControl("lblDeposit");

                if (!string.IsNullOrEmpty(hfBillPayId.Value))
                    bpayId = Convert.ToInt32(hfBillPayId.Value);

                if (hfPayMode.Value.Trim() == "Cash")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblCashAmt.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblDeposit.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "POS")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblPOSAmt.Text = string.Format("{0:N}", amt);
                    lblCashAmt.Text = "";
                    lblTransferAmt.Text = "";
                    lblDeposit.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Deposit")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblDeposit.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblTransferAmt.Text = "";
                }
                else if (hfPayMode.Value.Trim() == "Internet/Mobile Transfer")
                {
                    amt = Convert.ToDecimal(hfAmount.Value);
                    lblTransferAmt.Text = string.Format("{0:N}", amt);
                    lblPOSAmt.Text = "";
                    lblCashAmt.Text = "";
                    lblDeposit.Text = "";
                }
            }

            //Set Total For Each Mode of Payment At This Point.
            var totCash = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate).Year == yr
                           && i.ModeOfPayment == "Cash"
                           select i.AmountPaid).Sum();

            if (totCash > 0)
                lblTotCash.Text = string.Format("{0:N}", totCash);
            else
                lblTotCash.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totPOS = (from i in db.BillingPayments
                          where Convert.ToDateTime(i.CreatedDate).Year == yr
                          && i.ModeOfPayment == "POS"
                          select i.AmountPaid).Sum();

            if (totPOS > 0)
                lblTotPOS.Text = string.Format("{0:N}", totPOS);
            else
                lblTotPOS.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totTeller = (from i in db.BillingPayments
                             where Convert.ToDateTime(i.CreatedDate).Year == yr
                             && i.ModeOfPayment == "Deposit"
                             select i.AmountPaid).Sum();

            if (totTeller > 0)
                lblTotDeposit.Text = string.Format("{0:N}", totTeller);
            else
                lblTotDeposit.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totTrsf = (from i in db.BillingPayments
                           where Convert.ToDateTime(i.CreatedDate).Year == yr
                           && i.ModeOfPayment == "Internet/Mobile Transfer"
                           select i.AmountPaid).Sum();

            if (totTrsf > 0)
                lblTotTransfer.Text = string.Format("{0:N}", totTrsf);
            else
                lblTotTransfer.Text = "0.00";

            //Set Total For Each Mode of Payment At This Point.
            var totOvPay = (from i in db.BillingPayments
                            where Convert.ToDateTime(i.CreatedDate).Year == yr
                            select i.AmountPaid).Sum();

            if (totOvPay > 0)
                lblOverallTot.Text = string.Format("{0:N}", totOvPay);
            else
                lblOverallTot.Text = "0.00";
        }
        else
        {
            MessageLabel.Text = "No income record found for the selected date.";
            MessageLabel.Focus();
            hideReport.Visible = false;
            lvData.DataSource = null;
            lvData.DataBind();
            lblOverallTot.Text = string.Empty;
            lblTotCash.Text = string.Empty;
            lblTotPOS.Text = string.Empty;
            lblTotDeposit.Text = string.Empty;
            lblTotTransfer.Text = string.Empty;
        }
    }

    protected string getMonth(int month)
    {
        string mnthName = string.Empty;

        if (month == 1)
            mnthName = "JANUARY";
        else if (month == 2)
            mnthName = "FEBRUARY";
        else if (month == 3)
            mnthName = "MARCH";
        else if (month == 4)
            mnthName = "APRIL";
        else if (month == 5)
            mnthName = "MAY";
        else if (month == 6)
            mnthName = "JUNE";
        else if (month == 7)
            mnthName = "JULY";
        else if (month == 8)
            mnthName = "AUGUST";
        else if (month == 9)
            mnthName = "SEPTEMBER";
        else if (month == 10)
            mnthName = "OCTOBER";
        else if (month == 11)
            mnthName = "NOVEMBER";
        else
            mnthName = "DECEMBER";

        return mnthName;
    }

    protected string getPatName(int? patId)
    {
        string name = "";

        var pt = (from i in db.Patients
                  where i.PatientId == patId
                  select i).ToList().SingleOrDefault();

        if (pt != null)
        {
            if (!string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.FirstName + " " + pt.MidleName + " " + pt.LastName;
            }
            else if (string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.FirstName + " " + pt.MidleName + " " + pt.LastName;
            }
            else if (!string.IsNullOrEmpty(pt.Title) && string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.MidleName + " " + pt.LastName;
            }
            else if (!string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && string.IsNullOrEmpty(pt.MidleName) && !string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.FirstName + " " + pt.LastName;
            }
            else if (!string.IsNullOrEmpty(pt.Title) && !string.IsNullOrEmpty(pt.FirstName) && !string.IsNullOrEmpty(pt.MidleName) && string.IsNullOrEmpty(pt.LastName))
            {
                name = pt.Title + " " + pt.FirstName + " " + pt.MidleName;
            }
            else
            {
                name = pt.Title + " " + pt.FirstName;
            }
        }

        name = name.ToUpper();

        return name;
    }
}