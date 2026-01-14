using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class scu_Labtestupdatexx : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, StaffCatID, id, patId, ext, photourl;
    private int StaffID;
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
            StaffCatID = CookieValue.Values["StaffCatID"];
            StaffID = Convert.ToInt32(CookieValue.Values["StaffId"]);
            if (!IsPostBack)
            {

                getdata();

                if (StaffCatID != "4")//Lab Scientist
                {
                    SubmitButton.Enabled = true;
                    //Response.Write("<script language='javascript'>window.alert('You are not authorized to view this page. Thank you');window.location='/bcu/LabtestRequestView.aspx';</script>");
                }
            }

        }
        else
        {
            Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
        }
        //}
        //catch (Exception s)
        //{
        //    MessageLabel.Text = "Server encountered an error while loading page, please try again later.";
        //    MessageLabel.Focus();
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

    protected string getPatNo(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();

        if (p != null)
        {
            sname = p.ReferenceCardNumber;
        }

        return sname;
    }

    protected void getdata()
    {
        try
        {
            var lt = from j in db.Staffs
                     where j.StaffCatID == 4 && j.StaffID == StaffID
                     select new
                     {
                         Name = j.FirstName + " " + j.LastName + "_" + j.StaffCategory.StaffCatDescr,
                         j.StaffID
                     };
            if (lt.Count() > 0)
            {
                ddlLabTechName.DataSource = lt;
                ddlLabTechName.DataTextField = "Name";
                ddlLabTechName.DataValueField = "StaffID";
                ddlLabTechName.DataBind();
            }

            var sp = from s in db.LaboratorySpecimens
                     orderby s.LaboratorySpecimenDesc ascending
                     select new
                     {
                         s.LabSpecimenId,
                         LaboratorySpecimenDesc = s.LaboratorySpecimenDesc.ToUpper()
                     };
            if (sp.Count() > 0)
            {
                ddlspecimen.DataSource = sp;
                ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                ddlspecimen.DataValueField = "LabSpecimenId";
                ddlspecimen.DataBind();
                ddlspecimen.Items.Insert(0, "Select Lab Specimen");
            }

            var f = from s in db.LaboratoryCategories
                    select new
                    {
                        s.LaboratoryCategoryId,
                        s.LaboratoryCategoryDesc
                    };
            if (f.Count() > 0)
            {
                ddllabcat.DataSource = f;
                ddllabcat.DataTextField = "LaboratoryCategoryDesc";
                ddllabcat.DataValueField = "LaboratoryCategoryId";
                ddllabcat.DataBind();
                ddllabcat.Items.Insert(0, new ListItem("Please select"));
            }


            var fa = from s in db.LaboratoryNames
                         // where s.LaboratoryCategoryId == Convert.ToInt32(ddllabcat.SelectedValue)
                     select new
                     {
                         s.LaboratoryNameId,
                         s.LaboratoryName1
                     };
            if (fa.Count() > 0)
            {
                ddllabname.DataSource = fa;
                ddllabname.DataTextField = "LaboratoryName1";
                ddllabname.DataValueField = "LaboratoryNameId";
                ddllabname.DataBind();
            }


            if (Request.QueryString["Pid"] != null)
            {
                int Pid = Convert.ToInt32((string)Page.Request["Pid"]);
                string ReqDate = (string)this.Page.Request["Reqdate"];
                int ReqId = Convert.ToInt32(Page.Request["ReqId"]);

                var pa = from a in db.Patients
                         where a.PatientId == Pid
                         select new
                         {
                             Name = getPatientName(a.PatientId),
                             a.PatientId
                         };
                if (pa.Count() > 0)
                {
                    ddlPatientId.DataSource = pa;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();

                    ddlPatientId.Enabled = false;
                    ddlPatientId.CssClass = "form-control";
                    ddlPatientId.BackColor = Color.White;

                    txtPatFileNo.Text = getPatNo(Pid);
                }

                var ta = (from i in db.LabTestRequests
                          join pt in db.Patients on i.PatientId equals pt.PatientId
                          where i.PatientId == Pid && i.RequestDate == ReqDate && i.LabTestRequestId == ReqId
                          select i).Take(1).SingleOrDefault();

                if (ta != null)
                {
                    var pr = (from m in db.Patients where m.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue) select m).SingleOrDefault();

                    var dr = (from v in db.LaboratoryNames where v.LaboratoryNameId == ta.LaboratoryNameId select v).SingleOrDefault();
                    decimal uPrice = 0, price;

                    var bill = (from k in db.LabBillingForms
                                join s in db.LaboratoryNames on k.LabBillingFormId equals s.LaboratoryNameId
                                where k.LabTestRequestId == ReqId && k.PatientId == Pid
                                        && k.PatientVisitRecordId == ta.PatientVisitRecordId
                                select k).SingleOrDefault();

                    if (ddlPatientCat.SelectedValue == "3")
                    {
                        int PId = Convert.ToInt32(pr.PatientId);
                        if (pr.PatientSchemeId > 0)
                        {
                            price = Convert.ToDecimal(dr.TestFee);
                            uPrice = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));
                            txtInvFee.Text = String.Format("{0:C}", uPrice);

                            txtInvFee.Enabled = false;
                            txtInvFee.BackColor = System.Drawing.Color.White;
                            txtInvFee.ForeColor = System.Drawing.Color.Red;
                            txtInvFee.CssClass = "form-control";

                            if (bill != null)
                            {
                                payid.Visible = true;
                                lblPaystatus.Text = bill.PaymentStatus;
                                if (bill.PaymentStatus == "Paid")
                                {
                                    lblPaystatus.ForeColor = System.Drawing.Color.Green;
                                }
                            }

                        }
                    }
                    else
                    {
                        price = Convert.ToDecimal(dr.TestFee);
                        txtInvFee.Text = String.Format("{0:C}", price);

                        txtInvFee.Enabled = false;
                        txtInvFee.BackColor = System.Drawing.Color.White;
                        txtInvFee.ForeColor = System.Drawing.Color.Red;
                        txtInvFee.CssClass = "form-control";

                        if (bill != null)
                        {
                            payid.Visible = true;
                            lblPaystatus.Text = bill.PaymentStatus;
                            if (bill.PaymentStatus == "Paid")
                            {
                                lblPaystatus.ForeColor = System.Drawing.Color.Green;
                            }
                        }
                    }


                    if (string.IsNullOrEmpty(ta.UploadUrl2) && string.IsNullOrEmpty(ta.UploadUrl2))
                    {
                        string edate = DateTime.Now.ToString("yyyy-MM-dd");
                        txtresultoutdate.Text = edate;
                    }
                    else
                    {
                        txtresultoutdate.Text = ta.ResultOutDate;
                        if (!string.IsNullOrEmpty(ta.UploadUrl2))
                            txtTestResult.Text = ta.UploadUrl2;

                        if (!string.IsNullOrEmpty(ta.LabTechnicianRemark))
                            txtLabTechRemark.Text = ta.LabTechnicianRemark;
                    }

                    if (!string.IsNullOrEmpty(ta.LabTechnicianName))
                    {
                        ddlLabTechName.SelectedItem.Text = ta.LabTechnicianName;
                    }
                    else
                    {
                        ddlLabTechName.SelectedValue = Convert.ToString(StaffID);
                    }

                    if (ta.LabSpecimenId != null)
                    {
                        ddlspecimen.SelectedValue = Convert.ToString(ta.LabSpecimenId);
                    }
                    if (ta.LaboratoryNameId != null)
                    {
                        ddllabcat.SelectedValue = Convert.ToString(ta.LabSpecimenId);

                        ddllabcat.Enabled = false;
                        ddllabcat.CssClass = "form-control";
                        ddllabcat.BackColor = Color.White;
                    }

                    if (ta.LaboratoryNameId != null)
                    {
                        ddllabname.SelectedValue = Convert.ToString(ta.LaboratoryNameId);

                        ddllabname.Enabled = false;
                        ddllabname.CssClass = "form-control";
                        ddllabname.BackColor = Color.White;
                    }

                    //Bind data to upper text boxes
                    id = Convert.ToString(ta.LabTestRequestId);
                    var p = (from i in db.LabTestRequests
                             join m in db.Patients on i.PatientId equals m.PatientId
                             where i.LabTestRequestId == Convert.ToInt32(id)
                             select new
                             {
                                 i.LabTestRequestId,
                                 m.Gender,
                                 m.DOB,
                                 Name = m.FirstName.ToUpper() + " " + m.LastName.ToUpper()
                             }).SingleOrDefault();
                    if (p != null)
                    {
                        txtAge.Text = p.DOB;
                        txtname.Text = p.Name;
                        if (p.Gender == "M")
                        {
                            txtGender.Text = "MALE";
                        }
                        else if (p.Gender == "F")
                        {
                            txtGender.Text = "FEMALE";
                        }
                    }


                    var pat = from aa in db.PatientTypes
                              where aa.PatientTypeID == Convert.ToInt32(ta.Patient.PatientTypeId)
                              select new
                              {
                                  Name = aa.TypeDescription,
                                  aa.PatientTypeID
                              };
                    if (pat.Count() > 0)
                    {
                        ddlPatientType.DataSource = pat;
                        ddlPatientType.DataTextField = "Name";
                        ddlPatientType.DataValueField = "PatientTypeID";
                        ddlPatientType.DataBind();
                    }

                    var cat = from j in db.PatientCategories
                              where j.PatientCatId == Convert.ToInt32(ta.Patient.PatientCategoryId)
                              select new
                              {
                                  j.Description,
                                  j.PatientCatId
                              };
                    if (cat.Count() > 0)
                    {
                        ddlPatientCat.DataSource = cat;
                        ddlPatientCat.DataTextField = "Description";
                        ddlPatientCat.DataValueField = "PatientCatId";
                        ddlPatientCat.DataBind();

                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = Color.White;
                    }
                    else
                    {
                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = Color.White;
                    }
                }

                var t = (from i in db.LabTestRequestDetails
                         join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                         join m in db.LaboratoryNameSubDetails on i.LaboratoryNameSubDetailID equals m.LaboratoryNameSubDetailID
                         where k.PatientId == Pid && k.RequestDate == ReqDate && k.LabTestRequestId == ReqId
                         select new
                         {
                             Name = getPatientName(k.Patient.PatientId),
                             k.LabCenterName,
                             k.LabSpecimenId,
                             k.LabTechnicianName,
                             k.LabTestRequestId,
                             k.SpecimenDescr,
                             k.ResultOutDate,
                             i.LaboratoryNameId,
                             k.LabTechnicianRemark,
                             i.LabTestRequestDetailId,
                             k.Doc,
                             i.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                             i.LaboratoryNameSubDetailID,
                             i.LaboratoryNameSubDetail.MaleRefValue,
                             i.LaboratoryNameSubDetail.FemaleRefValue,
                             i.LaboratoryNameSubDetail.ChildRefValue,
                             i.LaboratoryNameSubDetail.BabyRefValue

                         }).Distinct();
                if (t.Count() > 0)
                {
                    gvPrescription.DataSource = t;
                    gvPrescription.DataBind();
                    cloth.Visible = true;
                    foreach (ListViewItem gv in gvPrescription.Items)
                    {
                        DropDownList ddllabcenter = (gv.FindControl("ddllabcenter") as DropDownList);
                        HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                        TextBox txtResult = (gv.FindControl("txtResult") as TextBox);
                        TextBox txtResultVal = (gv.FindControl("txtResultVal") as TextBox);

                        HtmlGenericControl MaleNR = (gv.FindControl("MaleNR") as HtmlGenericControl);
                        HtmlGenericControl FemaleNR = (gv.FindControl("FemaleNR") as HtmlGenericControl);
                        HtmlGenericControl ChildNR = (gv.FindControl("ChildNR") as HtmlGenericControl);
                        HtmlGenericControl BabyNR = (gv.FindControl("BabyNR") as HtmlGenericControl);

                        int rowidx = Convert.ToInt32(RowId.Value);

                        var pd = (from a in db.LabTestRequestDetails
                                  join p in db.LabTestRequests on a.LabTestRequestId equals p.LabTestRequestId
                                  join m in db.LaboratoryNameSubDetails on a.LaboratoryNameSubDetailID equals m.LaboratoryNameSubDetailID
                                  where a.LabTestRequestDetailId == Convert.ToInt32(rowidx)
                                  && a.LabTestRequestId == ReqId && a.PatientId == Pid && p.RequestDate == ReqDate
                                  select new
                                  {
                                      a.LaboratoryNameId,
                                      a.LabTestRequestDetailId,
                                      m.LaboratoryNameSubDetail1,
                                      m.LaboratoryNameSubDetailID,
                                      m.MaleRefValue,
                                      m.FemaleRefValue,
                                      m.ChildRefValue,
                                      m.BabyRefValue,
                                      a.TestResult,
                                      a.ResultValue,
                                      a.ModifiedDate,
                                      a.Patient,
                                      a.LaboratoryName,
                                      p.SpecimenDescr,
                                      p.ResultOutDate,
                                      p.LabSpecimenId,
                                      p.LabCenterName,
                                      p.LabTechnicianName
                                  }).SingleOrDefault();
                        if (pd != null)
                        {

                            txtResult.Text = pd.TestResult;
                            txtResultVal.Text = pd.ResultValue;

                            MaleNR.InnerText = "M: " + pd.MaleRefValue;
                            FemaleNR.InnerText = "F: " + pd.FemaleRefValue;
                            ChildNR.InnerText = "C: " + pd.ChildRefValue;
                            BabyNR.InnerText = "B: " + pd.BabyRefValue;

                            //txtNormRange.Text = pd.NormalRange;
                            ddlPatientId.SelectedValue = getPatientName(pd.Patient.PatientId); ;

                            ddllabname.SelectedValue = Convert.ToString(pd.LaboratoryNameId);
                            ddllabcat.SelectedValue = Convert.ToString(pd.LaboratoryName.LaboratoryCategoryId);
                            ddlspecimen.SelectedValue = Convert.ToString(pd.LabSpecimenId);
                            ddllabcenter.SelectedItem.Text = Convert.ToString(pd.LabCenterName);


                            ddllabname.Enabled = false;
                            ddllabname.CssClass = "form-control";
                            ddllabname.BackColor = Color.White;

                            ddlspecimen.Enabled = false;
                            ddlspecimen.CssClass = "form-control";
                            ddlspecimen.BackColor = Color.White;

                            ddllabcenter.Enabled = false;
                            ddllabcenter.CssClass = "form-control";
                            ddllabcenter.BackColor = Color.White;

                            ddllabcat.Enabled = false;
                            ddllabcat.CssClass = "form-control";
                            ddllabcat.BackColor = Color.White;

                            ddlspecimen.Enabled = false;
                            ddlspecimen.CssClass = "form-control";
                            ddlspecimen.BackColor = Color.White;




                        }
                    }

                    SubmitButton.Text = "Edit";
                    readOnly();
                    SubmitButton.CausesValidation = false;



                }

                readOnly();

            }
            else
            {

            }
        }
        catch (Exception ex)
        {
            string Message = "Unable to contact database, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void gvPrescription_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {

        }
        catch (Exception s)
        {
            //
        }
    }

    protected void readOnly()
    {
        txtLabTechRemark.Enabled = false;
        txtLabTechRemark.CssClass = "form-control";
        txtLabTechRemark.BackColor = Color.White;

        ddlPatientId.Enabled = false;
        ddlPatientId.CssClass = "form-control";
        ddlPatientId.BackColor = Color.White;
        ddlLabTechName.Enabled = false;
        ddlLabTechName.CssClass = "form-control";
        ddlLabTechName.BackColor = Color.White;
        txtresultoutdate.Enabled = false;
        txtresultoutdate.CssClass = "form-control";
        txtresultoutdate.BackColor = Color.White;

        ddlspecimen.Enabled = false;
        ddlspecimen.CssClass = "form-control";
        ddlspecimen.BackColor = Color.White;
        ddlPatientType.Enabled = false;
        ddlPatientType.CssClass = "form-control";
        ddlPatientType.BackColor = Color.White;

    }

    protected void noReadOnly()
    {
        txtLabTechRemark.Enabled = true;
        //ddlLabTechName.Enabled = true;
        //txtresultoutdate.Enabled = true;
    }

    protected decimal GetHMOSchemeTotal(int PatId, decimal amt)
    {
        decimal percent = 0, totalprice = 0, Additionalprice = 0;
        var pp = (from b in db.SchemePriceCategories
                  join ku in db.Patients on b.SchemePriceCategoryId equals ku.PatientSchemeId
                  where b.SchemePriceCategoryId == ku.PatientSchemeId && ku.PatientId == PatId
                  select b).SingleOrDefault();
        if (pp != null)
        {
            percent = Convert.ToInt32(pp.SchemePricePercent);

            Additionalprice = ((amt / 100) * percent);
            totalprice = (amt + Additionalprice);
        }

        return totalprice;
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            noReadOnly();
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            //try
            //{

            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                StaffCatID = CookieValue.Values["StaffCatID"];
                if (this.Page.Request["Pid"] != null)
                {
                    int Pid = Convert.ToInt32(Page.Request["Pid"]);
                    string ReqDate = Page.Request["Reqdate"];
                    int ReqId = Convert.ToInt32(Page.Request["ReqId"]);

                    int i = 1, count = 0;

                    var pax = (from lo in db.LabTestRequests
                               join s in db.LaboratoryNames on lo.LaboratoryNameId equals s.LaboratoryNameId
                               where lo.LabTestRequestId == ReqId
                                      && lo.PatientId == Pid
                               select lo).SingleOrDefault();
                    if (pax != null)
                    {
                        if (Image5.HasFile == true)
                        {
                            try
                            {
                                ext = Path.GetExtension(Image5.PostedFile.FileName);
                                //Get The File Extension  
                                string filetype = Path.GetExtension(Image5.PostedFile.FileName).ToLower();
                                if (filetype == ".jpg" || filetype == ".jpeg" || filetype == ".png" || filetype == ".gif" || filetype == ".pdf")
                                {
                                    //Get The File Size In Bite  
                                    double filesize = Image5.PostedFile.ContentLength;
                                    if (filesize <= 10485760)
                                    {
                                        var p = (from k in db.PatientVisitRecords
                                                 where k.PatientVisitRecordId == pax.PatientVisitRecordId
                                                 select k).SingleOrDefault();
                                        if (p != null)
                                        {
                                            photourl = this.Request.ApplicationPath + "TempImageFiles/" + p.Patient.ReferenceCardNumber + p.PatientVisitRecordId + ReqId + ext;
                                        }
                                        object strFileName = Image5.PostedFile.FileName;
                                        Image5.PostedFile.SaveAs(Server.MapPath(photourl));
                                        // server platfrom
                                        pax.UploadUrl1 = photourl;
                                    }
                                    else
                                    {
                                        string message = "File size cannot exceed 10MB. Check your file size.";
                                        Response.Write("<script language='javascript'>window.alert('" + message + "');</script>");
                                        Page.SetFocus(Image5);
                                    }
                                }
                                else
                                {
                                    string message = "File type allowed are image/pdf files. Please save your document as an image or pdf file and try again.";
                                    Response.Write("<script language='javascript'>window.alert('" + message + "');</script>");
                                    Page.SetFocus(Image5);
                                }
                            }
                            catch (Exception)
                            {
                                //
                            }
                        }

                        if (!string.IsNullOrEmpty(txtTestResult.Text))
                        {
                            pax.UploadUrl2 = txtTestResult.Text;
                        }
                        if (!string.IsNullOrEmpty(txtLabTechRemark.Text))
                        {
                            pax.LabTechnicianRemark = txtLabTechRemark.Text;
                        }

                        pax.ResultOutDate = txtresultoutdate.Text;
                        pax.LabTechnicianName = ddlLabTechName.SelectedItem.Text;

                        var px = (from x in db.PatientVisitRecords
                                  where x.PatientId == Pid
                            && x.VisitDate == Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd")
                                  select x).SingleOrDefault();
                        if (px != null)
                        {
                            if (pax.PatientVisitRecordId == null)
                                pax.PatientVisitRecordId = px.PatientVisitRecordId;
                        }
                        else
                        {
                            var pvx = (from x in db.PatientVisitRecords
                                       where x.PatientId == Pid
                                       orderby x.PatientVisitRecordId descending
                                       select x).Take(1).SingleOrDefault();
                            if (pvx != null)
                            {
                                if (pax.PatientVisitRecordId == null)
                                    pax.PatientVisitRecordId = pvx.PatientVisitRecordId;
                            }
                        }
                        db.SubmitChanges();



                        //Update Patient Waiting table for Lab Scientist
                        var stata = (from mx in db.PatientInWaits
                                     where mx.PatientID == pax.PatientId
                           && mx.PatientVisitRecordId == pax.PatientVisitRecordId
                                     select mx).ToList().SingleOrDefault();
                        if (stata != null)
                        {
                            stata.Status = "Waiting to see Doctor";
                            db.SubmitChanges();
                        }
                    }

                    for (int u = 0; u <= gvPrescription.Items.Count - 1; u++)
                    {
                        count = gvPrescription.Items.Count;
                        HiddenField RowId = (gvPrescription.Items[u].FindControl("RowId") as HiddenField);
                        TextBox txtResult = (gvPrescription.Items[u].FindControl("txtResult") as TextBox);
                        TextBox txtResultVal = (gvPrescription.Items[u].FindControl("txtResultVal") as TextBox);

                        int rowidx = Convert.ToInt32(RowId.Value);
                        var o = (from a in db.LabTestRequestDetails
                                 where a.LabTestRequestDetailId == Convert.ToInt32(rowidx)
                                 select a).SingleOrDefault();

                        var au = (from a in db.LabTestRequestDetails
                                  where a.LabTestRequestDetailId == Convert.ToInt32(rowidx)
                                  select a).SingleOrDefault();

                        string LabTestRequestId = au.LabTestRequestId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string LaboratoryNameId = au.LaboratoryNameId.ToString();
                        string PatientVisitRecordId = au.LabTestRequest.PatientVisitRecordId.ToString();
                        string LabSpecimenId = au.LabTestRequest.LabSpecimenId.ToString();
                        string RequestDate = au.LabTestRequest.RequestDate;
                        string RequestedDoctorId = au.LabTestRequest.RequestedDoctorId.ToString();
                        string LabCenterName = au.LabTestRequest.LabCenterName;
                        string TestResult = au.TestResult;
                        string ResultOutDate = au.LabTestRequest.ResultOutDate;
                        string Doc = au.LabTestRequest.Doc;
                        string Value = au.ResultValue;
                        string NormalRange = au.RefValue;
                        string SpecimenDescr = au.LabTestRequest.SpecimenDescr;

                        if (o != null)
                        {
                            o.ResultValue = txtResultVal.Text;
                            o.TestResult = txtResult.Text;
                            db.SubmitChanges();
                        }
                        i = ++i;
                        try
                        {
                            //go and update audit trail 
                            UserAuditClass ua = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LabTestRequestId, PatientId, LaboratoryNameId, PatientVisitRecordId, LabSpecimenId, LabTechnicianRemark, RequestDate, RequestedDoctorId, LabCenterName, TestResult, UploadUrl1, LabTechnicianName, ResultOutDate, Doc, Value, NormalRange, SpecimenDescr";
                            newvalue = o.LabTestRequestId.ToString() + ", " + o.PatientId.ToString() + ", " + o.LaboratoryNameId.ToString() + ", " + pax.PatientVisitRecordId.ToString() + ", " + pax.LabSpecimenId.ToString() + ", " + pax.RequestDate + ", " + pax.RequestedDoctorId.ToString() + ", " + pax.LabCenterName + ", " + o.TestResult + ", " + pax.UploadUrl1 + ", " + pax.ResultOutDate + ", " + pax.Doc + ", " + o.ResultValue + ", " + o.RefValue + ", " + pax.SpecimenDescr;
                            oldvalue = LabTestRequestId + ", " + PatientId + ", " + LaboratoryNameId + ", " + PatientVisitRecordId + ", " + LabSpecimenId + ", " + RequestDate + ", " + RequestedDoctorId + ", " + LabCenterName + ", " + TestResult + ", " + ResultOutDate + ", " + Doc + ", " + Value + ", " + NormalRange + ", " + SpecimenDescr;
                            ua.insertAtrail("LabTestRequest", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here   
                        }
                        catch (Exception ex)
                        {

                        }
                    }

                    //Insert into LabBillingForm
                    var bill = (from k in db.LabBillingForms
                                where k.LabTestRequestId == ReqId && k.PatientId == Pid
                                        && k.PatientVisitRecordId == pax.PatientVisitRecordId
                                select k).SingleOrDefault();
                    if (bill == null)
                    {
                        var pr = (from m in db.Patients
                                  where m.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                                  select m).SingleOrDefault();
                        var dr = (from v in db.LaboratoryNames
                                  where v.LaboratoryNameId == pax.LaboratoryNameId
                                  select v).SingleOrDefault();
                        decimal uPrice = 0, price = 0;

                        LabBillingForm b = new LabBillingForm();
                        b.InvestigationDesc = pax.SpecimenDescr;
                        b.LabTestRequestId = pax.LabTestRequestId;
                        b.PatientId = pax.PatientId;
                        b.PatientVisitRecordId = pax.PatientVisitRecordId;
                        b.CreatedDate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");
                        b.CreatedBy = Convert.ToString(StaffID);

                        if (ddlPatientCat.SelectedValue == "3")
                        {
                            int PId = Convert.ToInt32(pr.PatientId);
                            if (pr.PatientSchemeId > 0)
                            {
                                price = Convert.ToDecimal(dr.TestFee);
                                uPrice = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));
                                b.Price = uPrice;
                                b.Qty = 1;
                                b.Total = uPrice;


                            }
                        }
                        else
                        {
                            price = Convert.ToDecimal(dr.TestFee);
                            uPrice = Convert.ToDecimal(price);
                            b.Price = uPrice;
                            b.Qty = 1;
                            b.Total = uPrice;
                        }
                        db.LabBillingForms.InsertOnSubmit(b);
                        db.SubmitChanges();


                        ////go and insert into patientbillstatement table
                        PatientBillStatementDetail d = new PatientBillStatementDetail();

                        var pay = (from k in db.PatientBillStatementDetails
                                   where k.Description == dr.LaboratoryName1
                                   && k.PatientId == pax.PatientId
                                   && k.BillingTypeId == 100 &&
                                   k.PatientVisitRecordId == pax.PatientVisitRecordId
                                   && k.ID == dr.LaboratoryNameId
                                   select k).SingleOrDefault();
                        if (pay != null)
                        {
                            d.Amount = b.Price;
                            d.BillDate = pr.CreatedDate;
                            d.BillingTypeId = 100;
                            d.Description = Convert.ToString(dr.LaboratoryName1);
                            d.ID = Convert.ToInt32(dr.LaboratoryNameId);
                            d.PatientVisitRecordId = b.PatientVisitRecordId;
                            d.PatientId = pr.PatientId;
                            d.CreatedBy = EmployeeNumber;
                            d.CreatedDate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");

                            db.PatientBillStatementDetails.InsertOnSubmit(d);
                            db.SubmitChanges();
                        }
                    }

                    int icount = i;
                    MessageLabel.Text = ddlPatientId.SelectedItem.Text + " Laboratory Test Result record(s) successfully updated. Number of rows affected are: " + icount.ToString();
                    string Message = MessageLabel.Text;
                    if (i >= count)
                    {
                        string newReqid = "Pid=" + Pid + "&Reqdate=" + ReqDate;
                        string url = "LabBillingInfoAddx.aspx?" + newReqid;
                        string url1 = "LabtestRequestView.aspx";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='" + url1 + "';</script>");
                    }
                }
            }

            //}
            //catch (Exception ex)
            //{
            //    string Message = "Unable to update Patient Lab Test at this time. Please try again later.";
            //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            //}
        }

    }
    protected void ddllabcat_SelectedIndexChanged(object sender, EventArgs e)
    {
        var ln = (from s in db.LaboratoryNames
                  where s.LaboratoryCategoryId == Convert.ToInt32(ddllabcat.SelectedValue)

                  select new
                  {
                      s.LaboratoryName1,
                      s.LaboratoryNameId
                  }).Distinct();
        if (ln.Count() > 0)
        {
            ddllabname.DataSource = ln;
            ddllabname.DataTextField = "LaboratoryName1";
            ddllabname.DataValueField = "LaboratoryNameId";
            ddllabname.DataBind();
            ddllabname.Items.Insert(0, new ListItem("Please select"));
        }
    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            var c = from s in db.Patients
                    where s.PatientId == Convert.ToInt32(hfStaffId.Value)
                    select new
                    {
                        Name = s.FirstName.ToUpper() + " " + s.LastName.ToUpper(),
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientId.DataSource = c;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();

                Label1.Text = "";

                //Bind to upper textboxes
                var q = (from s in db.Patients
                         where s.PatientId == Convert.ToInt32(hfStaffId.Value)
                         select s).SingleOrDefault();

                if (q != null)
                {
                    txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                Label1.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }
    }
}