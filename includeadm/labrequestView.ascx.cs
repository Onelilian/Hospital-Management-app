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

                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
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


    protected void getData()
    {
        try
        {
            ddlPatientCat.Enabled = false;
            ddlPatientCat.CssClass = "form-control";
            ddlPatientCat.BackColor = System.Drawing.Color.White;

            var setting = (from k in db.tblSettings
                           select k).Take(1).ToList().SingleOrDefault();
            if (setting.PaymentPattern == "Before Service")
            {
                var p = (from f in db.LabTestRequests
                         join c in db.LaboratoryNames on f.LaboratoryNameId equals c.LaboratoryNameId
                         join k in db.LabBillingForms on f.LabTestRequestId equals k.LabTestRequestId
                         where k.PaymentStatus == "Paid"
                         orderby f.LabTestRequestId descending
                         select new
                         {
                             f.LabTestRequestId,
                             PatName = getPatientName(f.Patient.PatientId),
                             Doc = f.SpecimenDescr,
                             f.LabTechnicianName,
                             //f.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                             //f.TestResult,
                             f.RequestDate,
                             newReqId = "ReqId=" + f.LabTestRequestId + "&PatVId=" + f.PatientVisitRecordId + "&Pid=" + f.PatientId + "&Reqdate=" + f.RequestDate,
                             f.ResultOutDate,
                             f.RequestedDoctorId,
                             reqDoc = f.Staff.FirstName + " " + f.Staff.LastName,
                             f.LaboratoryNameId,
                             k.PaymentStatus,
                             f.LabTechnicianRemark,
                             c.LaboratoryName1
                         }).Distinct().ToList();
                if (p.Count() > 0)
                {
                    var asc = p.OrderByDescending(m => m.LabTestRequestId);
                    GridViewData.DataSource = asc;
                    GridViewData.DataBind();
                    // GridViewData.Visible = true;
                }
                else
                {
                    MessageLabel.Text = "No laboratory request found.";
                    MessageLabel.Focus();
                }
            }
            else if (setting.PaymentPattern == "After Service")
            {
                var p = (from f in db.LabTestRequests
                         join c in db.LaboratoryNames on f.LaboratoryNameId equals c.LaboratoryNameId
                         join k in db.LabBillingForms on f.LabTestRequestId equals k.LabTestRequestId
                         where (k.PaymentStatus == "Billed" || k.PaymentStatus == "Paid")
                         orderby f.LabTestRequestId descending
                         select new
                         {
                             f.LabTestRequestId,
                             PatName = getPatientName(f.Patient.PatientId),
                             Doc = f.SpecimenDescr,
                             f.LabTechnicianName,
                             //f.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                             //f.TestResult,
                             f.RequestDate,
                             newReqId = "ReqId=" + f.LabTestRequestId + "&PatVId=" + f.PatientVisitRecordId + "&Pid=" + f.PatientId + "&Reqdate=" + f.RequestDate,
                             f.ResultOutDate,
                             f.RequestedDoctorId,
                             reqDoc = f.Staff.FirstName + " " + f.Staff.LastName,
                             f.LaboratoryNameId,
                             k.PaymentStatus,
                             f.LabTechnicianRemark,
                             c.LaboratoryName1
                         }).Distinct();
                if (p.Count() > 0)
                {
                    var asc = p.OrderByDescending(m => m.LabTestRequestId);
                    GridViewData.DataSource = asc;
                    GridViewData.DataBind();
                    // GridViewData.Visible = true;
                }
                else
                {
                    MessageLabel.Text = "No laboratory request found.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            string Message = "No laboratory request record found, you will be redirected to view lab page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
        }
    }


    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.

            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteEmployee(id);

                break;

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
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
    }
    void deleteEmployee(int id)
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

                var deleteItemDetails =
               from details in db.LabTestRequests
               where details.LabTestRequestId == (id)
               select details;
                foreach (var detail in deleteItemDetails)
                {
                    db.LabTestRequests.DeleteOnSubmit(detail);
                }

                var au = (from f in db.LabTestRequestDetails
                          join i in db.LabTestRequests on f.LabTestRequestId equals i.LabTestRequestId
                          where f.LabTestRequestId == id
                          select f).SingleOrDefault();

                if (au != null)
                {
                    string LabTestRequestId = au.LabTestRequestId.ToString();
                    string PatientId = au.PatientId.ToString();
                    string LabNameId = au.LaboratoryNameId.ToString();
                    string PatientVisitRecordId = au.LabTestRequest.PatientVisitRecordId.ToString();
                    string LabSpecimenId = au.LabTestRequest.LabSpecimenId.ToString();
                    string LabTechnicianRemark = "";
                    string RequestDate = au.LabTestRequest.RequestDate;
                    string RequestedDoctorId = au.LabTestRequest.RequestedDoctorId.ToString();
                    string LabCenterName = au.LabTestRequest.LabCenterName;
                    string TestResult = au.TestResult;
                    string LabTechnicianName = "";
                    string ResultOutDate = au.LabTestRequest.ResultOutDate;
                    string Doc = au.LabTestRequest.Doc;
                    string Value = au.ResultValue;
                    string NormalRange = au.RefValue;
                    string SpecimenDescr = au.LabTestRequest.SpecimenDescr;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "LabTestRequestId, PatientId, LaboratoryNameId, PatientVisitRecordId, LabSpecimenId, LabTechnicianRemark, RequestDate, RequestedDoctorId, LabCenterName, TestResult, LabTechnicianName, ResultOutDate, Doc, Value, NormalRange, SpecimenDescr";
                    oldvalue = LabTestRequestId + ", " + PatientId + ", " + LabNameId + ", " + PatientVisitRecordId + ", " + LabSpecimenId + ", " + LabTechnicianRemark + ", " + RequestDate + ", " + RequestedDoctorId + ", " + LabCenterName + ", " + TestResult + ", " + LabTechnicianName + ", " + ResultOutDate + ", " + Doc + ", " + Value + ", " + NormalRange + ", " + SpecimenDescr;
                    u.insertAtrail("LabTestRequest", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here

                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabtestRequestView.aspx';</script>");
                    getData();
                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete laboratory test request.";
            MessageLabel.Focus();
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            try
            {
                ddlPatientCat.Enabled = false;
                ddlPatientCat.CssClass = "form-control";
                ddlPatientCat.BackColor = System.Drawing.Color.White;

                var setting = (from k in db.tblSettings
                               select k).Take(1).ToList().SingleOrDefault();
                if (setting.PaymentPattern == "Before Service")
                {
                    var p = (from f in db.LabTestRequests
                             join c in db.LaboratoryNames on f.LaboratoryNameId equals c.LaboratoryNameId
                             join k in db.LabBillingForms on f.LabTestRequestId equals k.LabTestRequestId
                             where k.PaymentStatus == "Paid"
                             && f.PatientId == PatId
                             orderby f.LabTestRequestId descending
                             select new
                             {
                                 f.LabTestRequestId,
                                 PatName = getPatientName(f.Patient.PatientId),
                                 Doc = f.SpecimenDescr,
                                 f.LabTechnicianName,
                                 //f.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                                 //f.TestResult,
                                 f.RequestDate,
                                 newReqId = "ReqId=" + f.LabTestRequestId + "&PatVId=" + f.PatientVisitRecordId + "&Pid=" + f.PatientId + "&Reqdate=" + f.RequestDate,
                                 f.ResultOutDate,
                                 f.RequestedDoctorId,
                                 reqDoc = f.Staff.FirstName + " " + f.Staff.LastName,
                                 f.LaboratoryNameId,
                                 k.PaymentStatus,
                                 f.LabTechnicianRemark,
                                 c.LaboratoryName1
                             }).Distinct().ToList();
                    if (p.Count() > 0)
                    {
                        var asc = p.OrderByDescending(m => m.LabTestRequestId);
                        GridViewData.DataSource = asc;
                        GridViewData.DataBind();
                        // GridViewData.Visible = true;
                    }
                    else
                    {
                        MessageLabel.Text = "No laboratory request found.";
                        MessageLabel.Focus();
                    }
                }
                else if (setting.PaymentPattern == "After Service")
                {
                    var p = (from f in db.LabTestRequests
                             join c in db.LaboratoryNames on f.LaboratoryNameId equals c.LaboratoryNameId
                             join k in db.LabBillingForms on f.LabTestRequestId equals k.LabTestRequestId
                             where (k.PaymentStatus == "Billed" || k.PaymentStatus == "Paid")
                             && f.PatientId == PatId
                             orderby f.LabTestRequestId descending
                             select new
                             {
                                 f.LabTestRequestId,
                                 PatName = getPatientName(f.Patient.PatientId),
                                 Doc = f.SpecimenDescr,
                                 f.LabTechnicianName,
                                 //f.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                                 //f.TestResult,
                                 f.RequestDate,
                                 newReqId = "ReqId=" + f.LabTestRequestId + "&PatVId=" + f.PatientVisitRecordId + "&Pid=" + f.PatientId + "&Reqdate=" + f.RequestDate,
                                 f.ResultOutDate,
                                 f.RequestedDoctorId,
                                 reqDoc = f.Staff.FirstName + " " + f.Staff.LastName,
                                 f.LaboratoryNameId,
                                 k.PaymentStatus,
                                 f.LabTechnicianRemark,
                                 c.LaboratoryName1
                             }).Distinct();
                    if (p.Count() > 0)
                    {
                        var asc = p.OrderByDescending(m => m.LabTestRequestId);
                        GridViewData.DataSource = asc;
                        GridViewData.DataBind();
                        // GridViewData.Visible = true;
                    }
                    else
                    {
                        MessageLabel.Text = "No laboratory request found.";
                        MessageLabel.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                string Message = "No laboratory request record found, you will be redirected to view lab page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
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
                     join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                     join lab in db.LabTestRequests on s.PatientID equals lab.PatientId
                     from k in u.DefaultIfEmpty()
                     where s.CreatedDate.Replace("/", "-") == edate &&
                     lab.RequestDate.Replace("/", "-") == edate
                     && lab.ResultOutDate == null
                     && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared" || bil.PaymentStatus == "Not Billable")
                    && bil.BillingTypeId == 100
                    && s.Status == "Waiting For Lab Test"
                     orderby s.PatientInWaitID ascending
                     select new
                     {
                         s.PatientInWaitID,
                         Name = pt.FirstName + " " + pt.LastName,
                         s.RoomNo,
                         pt.UHIDNo,
                         s.PatientID,
                         Ward = k.wardcategory.WardCategoryDesc,
                         PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                         s.PatientVisitRecord.Description,
                         DoctorName = lab.Staff.FirstName + " " + lab.Staff.LastName,
                         s.Mobile,
                         WaitingDate = edate,
                         WaitingTime = s.DateAdmitted,
                         Status = "Waiting For Lab Test",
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
                     join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                     join lab in db.LabTestRequests on s.PatientID equals lab.PatientId
                     from k in u.DefaultIfEmpty()
                     where s.CreatedDate.Replace("/", "-") == edate &&
                     lab.RequestDate.Replace("/", "-") == edate
                     && lab.ResultOutDate == null
                     && (bil.PaymentStatus == "Paid" || bil.PaymentStatus == "HMO Cleared" || bil.PaymentStatus == "Not Billable" || bil.PaymentStatus == "Billed")
                    && bil.BillingTypeId == 100
                    && s.Status == "Waiting For Lab Test"
                     orderby s.PatientInWaitID ascending
                     select new
                     {
                         s.PatientInWaitID,
                         Name = pt.FirstName + " " + pt.LastName,
                         s.RoomNo,
                         pt.UHIDNo,
                         s.PatientID,
                         Ward = k.wardcategory.WardCategoryDesc,
                         PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                         s.PatientVisitRecord.Description,
                         DoctorName = lab.Staff.FirstName + " " + lab.Staff.LastName,
                         s.Mobile,
                         WaitingDate = edate,
                         WaitingTime = s.DateAdmitted,
                         Status = "Waiting For Lab Test",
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

                // int patientID;          

                //LinkButton LinkButton = (LinkButton)e.Item.FindControl("LinkButton1");
                edate = DateTime.Now.ToString("yyyy-MM-dd");
                hfStaffId.Value = e.CommandArgument.ToString();

                int PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                var stat = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId && i.CreatedDate == edate
                            select i).SingleOrDefault();
                if (stat != null)
                {
                    hfStaffId.Value = stat.PatientID.ToString();
                    PatId = Convert.ToInt32(stat.PatientID);

                    HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);


                    try
                    {
                        //Bind data to upper textboxes
                        var pt = (from a in db.Patients
                                  where a.PatientId == PatId
                                  select new
                                  {
                                      Name = getPatientName(a.PatientId),
                                      a.PatientId,
                                      a.DOB,
                                      a.Gender,
                                      a.PatientCategoryId,
                                      a.UHIDNo
                                  }).SingleOrDefault();
                        if (pt != null)
                        {
                            if (pt.Gender == "M")
                            {
                                txtGender.Text = "MALE";
                            }
                            else if (pt.Gender == "F")
                            {
                                txtGender.Text = "FEMALE";
                            }

                            if (!string.IsNullOrEmpty(pt.DOB))
                            {
                                txtAge.Text = pt.DOB;

                                DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                                DateTime Currentdate = Convert.ToDateTime(DateTime.Now).Date;

                                //To get the number of days between two dates.
                                DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                                DateTime TodaysDate = Currentdate;
                                int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                                int NoDays = (daysDiff / 365);
                                txtAge.Text = Convert.ToString(NoDays);
                            }


                            if (pt.PatientCategoryId > 0)
                            {
                                try
                                {
                                    var pa = from a in db.PatientCategories
                                             join m in db.Patients on a.PatientCatId equals m.PatientCategoryId
                                             where m.PatientId == PatId
                                             select new
                                             {
                                                 Name = a.Description,
                                                 a.PatientCatId
                                             };
                                    if (pa.Count() > 0)
                                    {
                                        ddlPatientCat.DataSource = pa;
                                        ddlPatientCat.DataTextField = "Name";
                                        ddlPatientCat.DataValueField = "PatientCatId";
                                        ddlPatientCat.DataBind();

                                        ddlPatientCat.Enabled = false;
                                        ddlPatientCat.CssClass = "form-control";
                                        ddlPatientCat.BackColor = Color.White;

                                        ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);


                                     //   txtname.Text = pt.Name;

                                        var setting = (from k in db.tblSettings
                                                       select k).Take(1).ToList().SingleOrDefault();
                                        if (setting.PaymentPattern == "Before Service")
                                        {
                                            GridViewData.DataSource = null;
                                            GridViewData.DataBind();

                                            var p = (from f in db.LabTestRequests
                                                     join c in db.LaboratoryNames on f.LaboratoryNameId equals c.LaboratoryNameId
                                                     join k in db.LabBillingForms on f.LabTestRequestId equals k.LabTestRequestId
                                                     where f.PatientId == PatId && (k.PaymentStatus == "HMO Cleared" || k.PaymentStatus == "Paid" || k.PaymentStatus == "Not Billable") && f.RequestDate == edate
                                                     orderby f.LabTestRequestId descending
                                                     select new
                                                     {
                                                         PatName = getPatientName(f.Patient.PatientId),
                                                         Doc = f.SpecimenDescr,
                                                         f.LabTechnicianName,
                                                         //f.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                                                         //f.TestResult,
                                                         f.RequestDate,
                                                         newReqId = "ReqId=" + f.LabTestRequestId + "&PatVId=" + f.PatientVisitRecordId + "&Pid=" + f.PatientId + "&Reqdate=" + f.RequestDate,
                                                         f.ResultOutDate,
                                                         f.LabTestRequestId,
                                                         f.RequestedDoctorId,
                                                         reqDoc = f.Staff.FirstName + " " + f.Staff.LastName,
                                                         f.LaboratoryNameId,
                                                         k.PaymentStatus,
                                                         f.LabTechnicianRemark,
                                                         c.LaboratoryName1
                                                     }).Distinct();
                                            if (p.Count() > 0)
                                            {
                                                GridViewData.DataSource = p;
                                                GridViewData.DataBind();
                                                GridViewData.Visible = true;
                                            }
                                            else
                                            {
                                                MessageLabel.Text = "No payment record found for " + pt.Name + "! Please ask the patient to proceed to billing desk for payment.";
                                                MessageLabel.Focus();
                                            }

                                        }
                                        else if (setting.PaymentPattern == "After Service")
                                        {
                                            GridViewData.DataSource = null;
                                            GridViewData.DataBind();

                                            var p = (from f in db.LabTestRequests
                                                     join c in db.LaboratoryNames on f.LaboratoryNameId equals c.LaboratoryNameId
                                                     join k in db.LabBillingForms on f.LabTestRequestId equals k.LabTestRequestId
                                                     where f.PatientId == PatId && (k.PaymentStatus == "HMO Cleared" || k.PaymentStatus == "Paid" || k.PaymentStatus == "Not Billable" || k.PaymentStatus == "Billed") && f.RequestDate == edate
                                                     orderby f.LabTestRequestId descending
                                                     select new
                                                     {
                                                         PatName = getPatientName(f.Patient.PatientId),
                                                         Doc = f.SpecimenDescr,
                                                         f.LabTechnicianName,
                                                         //f.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                                                         //f.TestResult,
                                                         f.RequestDate,
                                                         newReqId = "ReqId=" + f.LabTestRequestId + "&PatVId=" + f.PatientVisitRecordId + "&Pid=" + f.PatientId + "&Reqdate=" + f.RequestDate,
                                                         f.ResultOutDate,
                                                         f.LabTestRequestId,
                                                         f.RequestedDoctorId,
                                                         reqDoc = f.Staff.FirstName + " " + f.Staff.LastName,
                                                         f.LaboratoryNameId,
                                                         k.PaymentStatus,
                                                         f.LabTechnicianRemark,
                                                         c.LaboratoryName1
                                                     }).Distinct();
                                            if (p.Count() > 0)
                                            {
                                                GridViewData.DataSource = p;
                                                GridViewData.DataBind();
                                                GridViewData.Visible = true;

                                                MessageLabel.Text = "No payment record found for " + pt.Name + "! However, the patient allowed to conduct the Lab Test.";
                                            }
                                            else
                                            {
                                                // MessageLabel.Text = "No payment record found for " + pt.Name + "! However, the patient allowed to conduct the Lab Test.";
                                                //MessageLabel.Focus();
                                            }
                                        }

                                    }

                                }
                                catch (Exception ex)
                                {

                                }

                            }
                        }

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