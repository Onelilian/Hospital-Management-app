using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class scu_labrequestView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, visitId, VisitId, Patid, edate;
    private int PatId;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    getWaitingListData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server returned an error while loading page.";
            MessageLabel.Focus();
        }
    }


  
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                string newReqId = Convert.ToString(e.CommandArgument);
                Response.Redirect("LabRequestUpdate.aspx?" + newReqId);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
            case ("view"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                string newReqvId = Convert.ToString(e.CommandArgument);
                Response.Redirect("LabResult.aspx?" + newReqvId);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    

    protected void getWaitingListData()
    {
        //try
        //{
        edate = DateTime.Now.ToString("yyyy-MM-dd");
         var setting = (from k in db.tblSettings
                           select k).Take(1).ToList().SingleOrDefault();
         if (setting.PaymentPattern == "Before Service")
         {
             var c = (from s in db.PatientInWaits
                      join pt in db.Patients on s.PatientID equals pt.PatientId
                      join bil in db.PatientBillStatementDetails on s.PatientVisitRecordId equals bil.PatientVisitRecordId
                      join lab in db.LabTestRequests on s.PatientID equals lab.PatientId
                      where s.CreatedDate.Replace("/", "-") == edate &&
                      lab.RequestDate.Replace("/", "-") == edate
                      && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared" || bil.PaymentStatus == "Not Billable")
                     && bil.BillingTypeId == 100
                     //&& (lab.ResultOutDate != null && lab.ResultOutDate != "")
                     && (s.Status == "Waiting to see Doctor" || s.Status == "Waiting For Lab Test")
                      orderby s.PatientInWaitID ascending
                      select new
                      {
                          s.PatientInWaitID,
                          Name = pt.FirstName + " " + pt.LastName,
                          s.RoomNo,
                          pt.UHIDNo,
                          s.PatientID,
                          PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                          s.PatientVisitRecord.Description,
                          DoctorName = lab.Staff.FirstName + " " + lab.Staff.LastName,
                          s.Mobile,
                          WaitingDate = edate,
                          WaitingTime = s.DateAdmitted,
                          Status = getLabTestStatus(lab.LabTestRequestId),
                          Age = CalculateYourAge(pt.DOB),

                          PatientType = getPatTypeDesc(Convert.ToInt32(pt.PatientTypeId))
                      }).Distinct();
             if (c.Count() > 0)
             {
                 GridWaitingPat.DataSource = c;
                 GridWaitingPat.DataBind();
                 MessageLabel.Text = "";
                 WaitingListId.Visible = true;
             }
             else
             {
                 MessageLabel.Text = "No waiting patient found!";
                 Page.Focus();
             }
         }
         else if (setting.PaymentPattern == "After Service")
         {
             var c = (from s in db.PatientInWaits
                      join pt in db.Patients on s.PatientID equals pt.PatientId
                      join bil in db.PatientBillStatementDetails on s.PatientVisitRecordId equals bil.PatientVisitRecordId
                      join lab in db.LabTestRequests on s.PatientID equals lab.PatientId
                      where s.CreatedDate.Replace("/", "-") == edate &&
                      lab.RequestDate.Replace("/", "-") == edate
                      && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared" || bil.PaymentStatus == "Not Billable" || bil.PaymentStatus == "Billed")
                     && bil.BillingTypeId == 100
                          //&& (lab.ResultOutDate != null && lab.ResultOutDate != "")
                     && (s.Status == "Waiting to see Doctor" || s.Status == "Waiting For Lab Test")
                      orderby s.PatientInWaitID ascending
                      select new
                      {
                          s.PatientInWaitID,
                          Name = pt.FirstName + " " + pt.LastName,
                          s.RoomNo,
                          pt.UHIDNo,
                          s.PatientID,
                          PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                          s.PatientVisitRecord.Description,
                          DoctorName = lab.Staff.FirstName + " " + lab.Staff.LastName,
                          s.Mobile,
                          WaitingDate = edate,
                          WaitingTime = s.DateAdmitted,
                          Status = getLabTestStatus(lab.LabTestRequestId),
                          Age = CalculateYourAge(pt.DOB),

                          PatientType = getPatTypeDesc(Convert.ToInt32(pt.PatientTypeId))
                      }).Distinct();
             if (c.Count() > 0)
             {
                 GridWaitingPat.DataSource = c;
                 GridWaitingPat.DataBind();
                 MessageLabel.Text = "";
                 WaitingListId.Visible = true;
             }
             else
             {
                 MessageLabel.Text = "No waiting patient found!";
                 Page.Focus();
             }
         }
        //}
        //catch (Exception ex)
        //{

        //}
    }

    protected string getLabTestStatus(int? id)
    {
        string Status = "Not Ready";

        var p = (from i in db.LabTestRequests
                 where i.LabTestRequestId == id
                 select i).SingleOrDefault();
        if (p != null)
        {
            if (!string.IsNullOrEmpty(p.ResultOutDate))
            {
                Status = "Ready";
            }
            else
            {
                Status = "Not Ready";
            }
        }

        return Status;
    }

    protected string getCatDesc(int? patCat)
    {
        string catDesc = string.Empty;

        var cd = (from i in db.PatientCategories
                  where i.PatientCatId == patCat
                  select i).SingleOrDefault();
        if (cd != null)
        {
            catDesc = cd.Description;
        }
        return catDesc;
    }
    protected string getPatTypeDesc(int? id)
    {
        string desc;

        var p = (from i in db.PatientTypes
                 where i.PatientTypeID == id
                 select i).SingleOrDefault();

        desc = p.TypeDescription;

        return desc;
    }

    private string CalculateYourAge(string DOBx)
    {
        DateTime Dob = Convert.ToDateTime(DOBx);

        DateTime Now = DateTime.Now;
        int Years = new DateTime(DateTime.Now.Subtract(Dob).Ticks).Year - 1;
        DateTime PastYearDate = Dob.AddYears(Years);
        int Months = 0;
        for (int i = 1; i <= 12; i++)
        {
            if (PastYearDate.AddMonths(i) == Now)
            {
                Months = i;
                break;
            }
            else if (PastYearDate.AddMonths(i) >= Now)
            {
                Months = i - 1;
                break;
            }
        }
        int Days = Now.Subtract(PastYearDate.AddMonths(Months)).Days;
        string patAge = string.Empty;
        if (!string.IsNullOrEmpty(DOBx))
        {
            patAge = String.Format("{0}Yr(s), {1}Mon(s), {2}Day(s)",
           Years, Months, Days);
        }
        else
        {
            patAge = "DOB is undefined";
        }
        return patAge;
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

    protected void GridWaitingPat_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Edt":

                edate = DateTime.Now.ToString("yyyy-MM-dd");

                int PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                var stat = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId && i.CreatedDate == edate
                            select i).SingleOrDefault();
                if (stat != null)
                {
                    PatId = Convert.ToInt32(stat.PatientID);

                    HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);


                    try
                    {

                    }
                    catch (Exception ex)
                    {
                        string Message = "No laboratory request record found, you will be redirected to view lab page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
                    }

                }

                
                
                          
                break;

        }
    }
}