using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;

public partial class include_dashboarduc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, edate;
    private string VisitId, VisitationDesc;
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
                        getItemOrderData();
                    }
                }
                else
                {
                    string MessageLabel = "Your session has expired, we are redirecting you back to re-login.";
                    Response.Write("<script language='javascript'>window.alert('" + MessageLabel + "');window.location='/Login'</script>");
                }
        }
        catch (Exception ex)
        {

        }
    }

    protected void getItemOrderData()
    {
        try
        {
            edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");

            //Pull record from CustomerItemOrder Details.
            var ord = (from pc in db.PatientVisitRecords
                       join cu in db.Patients on pc.PatientId equals cu.PatientId
                       join patc in db.PatientCategories on cu.PatientCategoryId equals patc.PatientCatId
                       join pt in db.PatientTypes on cu.PatientTypeId equals pt.PatientTypeID
                       join hmo in db.PatientTPAHMOs on pc.PatientId equals hmo.PatientId
                       where pc.PatientId == cu.PatientId 
                       && pc.PatientId == hmo.PatientId
                       && (pc.ConsultationPayStatus == "Billed" || pc.ConsultationPayStatus == "HMO Uncleared")
                      // && pc.VisitDate == edate
                       && cu.PatientCategoryId == 3 // HMO
                       && cu.PatientSchemeId != null
                       orderby pc.PatientVisitRecordId ascending
                       select new
                       {
                           pc.PatientVisitRecordId,
                           pt.TypeDescription,
                           CategoryDescription = patc.Description,
                           pc.VisitDate,
                           CustomerName = cu.FirstName + " " + cu.LastName,
                           pc.Description,
                           pc.ConsultationVisitType,
                           pc.FrontDeskRemark,
                           pc.ConsultationPayStatus,
                           pc.CreatedDate,
                           TotalAmount = ""
                       }).AsEnumerable()
                                      .Select(p => new
                                      {
                                          p.PatientVisitRecordId,
                                          p.VisitDate,
                                          p.TypeDescription,
                                          p.CategoryDescription,
                                          p.CustomerName,
                                          p.Description,
                                          p.ConsultationPayStatus,
                                          TotalAmount = string.Format("{0:N}", getPayment(p.PatientVisitRecordId, 101)),
                                          p.ConsultationVisitType,
                                          p.FrontDeskRemark,
                                          p.CreatedDate
                                      }).ToList();

            if (ord.Count() > 0)
            {
                OrderListView.DataSource = ord;
                OrderListView.DataBind();
                hideVisitationRecord.Visible = true;

                int PatientVisitRecordId = 0;

                foreach (ListViewItem lv in OrderListView.Items)
                {
                    RadioButtonList rdbtnStat = (RadioButtonList)lv.FindControl("rdbtnStat");
                    HiddenField hfPatientVisitRecordId = (HiddenField)lv.FindControl("hfPatientVisitRecordId");
                    HtmlControl greenlight = (HtmlControl)lv.FindControl("greenlight");
                    HtmlControl redlight = (HtmlControl)lv.FindControl("redlight");

                    if (!string.IsNullOrEmpty(hfPatientVisitRecordId.Value))
                        PatientVisitRecordId = Convert.ToInt32(hfPatientVisitRecordId.Value);
                    var chk = (from i in db.PatientVisitRecords
                               where i.PatientVisitRecordId == PatientVisitRecordId
                                   select i).ToList().SingleOrDefault();

                    if (chk != null)
                    {
                        rdbtnStat.SelectedValue = chk.ConsultationPayStatus;
                        if (chk.ConsultationPayStatus == "HMO Cleared")
                        {
                            rdbtnStat.Enabled = false;
                        }
                        else if (chk.ConsultationPayStatus == "HMO Uncleared")
                        {
                            redlight.Visible = true;
                        }
                        else if (chk.ConsultationPayStatus == "HMO Cleared")
                        {
                            greenlight.Visible = true;
                        }
                    }
                }
            HidePanel.Visible = true;
            }
            else
            {
                hideNoRecord.Visible = true;            
                hideVisitationRecord.Visible = false;
                HidePanel.Visible = false;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected string getPayment(int VisitId, int billingtypeId)
    {
        string stat = string.Empty;

        //Check CustomerItemOrder table to know if Guest has confirmed the order or not.
        var pay = (from i in db.PatientBillStatementDetails
                   where i.PatientVisitRecordId == VisitId && i.BillingTypeId == billingtypeId
                   select i).ToList().SingleOrDefault();

        if (pay != null)
        {
            stat = Convert.ToString(pay.Amount);
        }

        return stat;
    }

    protected void OrderListView_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("View"):
                int id = Convert.ToInt32(e.CommandArgument);
                getPatientHistoryModal(id);
                break;
        }
    }

    protected void OrderListView_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //lvDataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        //getData();
        //hideOrderRecord.Visible = true;
    }

    protected void rdbtnStat_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            int PatientVisitRecordId = 0;

            RadioButtonList rdbtnStat = (RadioButtonList)sender;
            ListViewItem row = (ListViewItem)rdbtnStat.NamingContainer;
            HiddenField hfPatientVisitRecordId = (HiddenField)row.FindControl("hfPatientVisitRecordId");

            if (!string.IsNullOrEmpty(hfPatientVisitRecordId.Value))
            {
                PatientVisitRecordId = Convert.ToInt32(hfPatientVisitRecordId.Value);

                //Update CustomerItemOrder table with new status
                var Patv = (from i in db.PatientVisitRecords
                                 where i.PatientVisitRecordId == PatientVisitRecordId
                                 select i).ToList().SingleOrDefault();
                if (Patv != null)
                {
                    if (Patv.ConsultationPayStatus != "HMO Cleared")
                    {
                        Patv.ConsultationPayStatus = rdbtnStat.SelectedValue;
                        Patv.FrontDeskRemark = "HMO Cleared. Okay for vitals.";
                        db.SubmitChanges();

                        var bill = (from i in db.PatientBillStatementDetails
                                    where i.PatientId == Patv.PatientId
                                    && i.PatientVisitRecordId == Patv.PatientVisitRecordId
                                      && i.BillingTypeId == 101
                                      && i.CreatedDate == i.BillDate
                                    select i).SingleOrDefault();
                        if (bill != null)
                        {
                            bill.PaymentStatus = rdbtnStat.SelectedValue;
                            db.SubmitChanges();
                        }
                    }
                    //else
                    //{
                    //    string Message = "Selected Patient Visitation has already been updated.";
                    //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    //}


                   

                    getItemOrderData();
                }
            }

        }
        catch (Exception ex)
        {
            //
        }
    }

              

 protected string getPatientName(int? id)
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
        return sname.ToUpper();
    }

 void getPatientHistoryModal(int? vid)
 {
     
     var itm = (from i in db.PatientVisitRecords
                join pt in db.Patients on i.PatientId equals pt.PatientId
                join h in db.PatientTPAHMOs on pt.PatientId equals h.PatientId
                join j in db.SchemePriceCategories on pt.PatientSchemeId equals j.SchemePriceCategoryId
                where pt.PatientId == h.PatientId
                && i.PatientId == pt.PatientId && i.PatientVisitRecordId == vid
                 && pt.PatientSchemeId > 0 && pt.PatientSchemeId == j.SchemePriceCategoryId
                orderby i.PatientVisitRecordId ascending
                select new
                {
                    i.PatientVisitRecordId,
                    Name = getPatientName(i.PatientId),
                    PatientScheme = j.SchemeName,
                    i.PatientId,
                    i.VisitDate,
                    i.HMOTreatmentCode,
                }).Distinct();
     if (itm.Count() > 0)
     {
         Repeater1.DataSource = itm;
         Repeater1.DataBind();
         hideDetails.Visible = true;

         foreach (RepeaterItem ri in Repeater1.Items)
         {
             LinkButton lblPatient = (LinkButton)ri.FindControl("lblPatient");
             int id = Convert.ToInt32(lblPatient.CommandArgument);
             HiddenField PatientVisitRecordIdx = (HiddenField)ri.FindControl("PatientVisitRecordIdx");
             int pvId = Convert.ToInt32(PatientVisitRecordIdx.Value);

             DataList dlComplaintPatientHistory = (DataList)ri.FindControl("dlComplaintPatientHistory");
             HtmlGenericControl ComplaintHisDiv = (HtmlGenericControl)ri.FindControl("ComplaintHisDiv");

             DataList dlTreatmentPatientHistory = (DataList)ri.FindControl("dlTreatmentPatientHistory");
             HtmlGenericControl TreatmentHisDiv = (HtmlGenericControl)ri.FindControl("TreatmentHisDiv");


             ListView dlLabPatientHistory = (ListView)ri.FindControl("dlLabPatientHistory");
             HtmlGenericControl LabHisDiv = (HtmlGenericControl)ri.FindControl("LabHisDiv");
             HtmlGenericControl titleLaboratory = (HtmlGenericControl)ri.FindControl("titleLaboratory");

             ListView dlPrescriptionPatientHistory = (ListView)ri.FindControl("dlPrescriptionPatientHistory");
             HtmlGenericControl PrescriptionHisDiv = (HtmlGenericControl)ri.FindControl("PrescriptionHisDiv");

             try
             {

                 var s = (from a in db.PatientComplains
                          join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                          where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                        && a.PatientVisitRecordId == pvId
                          orderby a.ComplainId descending
                          select new
                          {
                              PatientName = getPatientName(a.PatientId),
                              StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                              PatientVisitDesc = vs.Description.Replace("_", " ") + " - Seen by  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                              a.ComplainDate,
                              Complaints = a.ComplainsDesc,
                              a.ComplainsDescSecond,
                              vs.VisitDate,
                              a.CreatedDate,
                              a.ComplainId,

                          }).Distinct().ToList();
                 if (s.Count() > 0)
                 {
                     dlComplaintPatientHistory.DataSource = s;
                     dlComplaintPatientHistory.DataBind();
                     ComplaintHisDiv.Visible = true;
                 }
                 else
                 {
                     dlComplaintPatientHistory.DataSource = null;
                     dlComplaintPatientHistory.DataBind();
                     ComplaintHisDiv.Visible = false;
                 }
             }
             catch (Exception p)
             {

             }

             try
             {
                 var tm = (from a in db.Treatments
                           join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId                          
                           where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                        && a.PatientVisitRecordId == pvId
                           orderby a.TreatmentId descending
                           select new
                           {
                               PatientName = getPatientName(a.PatientId),
                               StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                               PatientVisitDesc = vs.Description.Replace("_", " ") + " - Seen by Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                               TreatmentDesc = a.TreatmentDescr,
                               a.TreatmentDescrSecond,
                               Doctor = getStaffName(a.TreatedBy),
                               vs.VisitDate,
                               a.CreatedDate,
                               a.TreatmentId,

                           }).Distinct().ToList();
                 if (tm.Count() > 0)
                 {
                     dlTreatmentPatientHistory.DataSource = tm;
                     dlTreatmentPatientHistory.DataBind();
                     TreatmentHisDiv.Visible = true;
                 }
                 else
                 {
                     dlTreatmentPatientHistory.DataSource = null;
                     dlTreatmentPatientHistory.DataBind();
                     TreatmentHisDiv.Visible = false;
                 }

             }
             catch (Exception p)
             {

             }

             try
             {
                 var lab = (from a in db.LabTestRequests
                            join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                            join c in db.LaboratoryNames on a.LaboratoryNameId equals c.LaboratoryNameId
                            where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                         && a.PatientVisitRecordId == pvId
                            orderby a.LabTestRequestId descending
                            select new
                            {
                                PatientName = getPatientName(a.PatientId),
                                StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                TreatmentDesc = a.SpecimenDescr,
                                Labtestname = a.LaboratoryNameId,
                                LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                                a.RequestedDoctorId,
                                Testresult = a.UploadUrl2,
                                Doctor = getStaffName(a.RequestedDoctorId),
                                vs.VisitDate,
                                a.CreatedDate,
                                a.LabTestRequestId,
                            }).Distinct().ToList();
                 if (lab.Count() > 0)
                 {
                     dlLabPatientHistory.DataSource = lab;
                     dlLabPatientHistory.DataBind();
                     LabHisDiv.Visible = true;
                 }
                 else
                 {
                     dlLabPatientHistory.DataSource = null;
                     dlLabPatientHistory.DataBind();
                     LabHisDiv.Visible = false;
                 }
             }
             catch (Exception p)
             {

             }

             try
             {
                 var pc = (from a in db.Prescriptions
                           join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId                           
                           where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                       && a.PatientVisitRecordId == pvId
                           orderby a.PrescriptionId descending
                           select new
                           {
                               PatientName = getPatientName(a.PatientId),
                               StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                               PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                               a.PrescriptionId,
                               a.PrescribedBy,
                               a.NoOfPrescription,
                               a.PrescriptionDate,
                               Prescription = a.Drugs,
                               DrusDescription = a.Drug.DrugDescription,
                               Doctor = getStaffName(a.PrescribedBy),
                               vs.VisitDate,
                               a.CreatedDate,
                           }).Distinct().ToList();
                 if (pc.Count() > 0)
                 {
                     dlPrescriptionPatientHistory.DataSource = pc;
                     dlPrescriptionPatientHistory.DataBind();
                     PrescriptionHisDiv.Visible = true;
                 }
                 else
                 {
                     dlPrescriptionPatientHistory.DataSource = null;
                     dlPrescriptionPatientHistory.DataBind();
                     PrescriptionHisDiv.Visible = false;
                 }
             }
             catch (Exception p)
             {

             }


         }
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