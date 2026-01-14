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
                txtAge.BackColor = System.Drawing.Color.White;
                txtGender.BackColor = System.Drawing.Color.White;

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
        //try
        //{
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

        var sp = (from s in db.LaboratorySpecimens
                  orderby s.LaboratorySpecimenDesc ascending
                  select new
                  {
                      s.LabSpecimenId,
                      LaboratorySpecimenDesc = s.LaboratorySpecimenDesc.ToUpper()
                  }).ToList();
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

            var pa = (from a in db.Patients
                      where a.PatientId == Pid
                      select new
                      {
                          Name = getPatientName(a.PatientId),
                          a.PatientId
                      }).ToList();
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

                if (dr.LaboratoryNameId == 1003)//Widal. Make OtherResultBox invisible and WidalBox visible.
                {
                    hideCultureSection.Visible = true;
                    hideWidalResultDiv.Visible = true;
                    otherResultDiv.Visible = false;
                    hideSemenAnalysisBox.Visible = false;
                    hideLFTTest.Visible = false;
                    hideSERUrea.Visible = false;
                    hideFBC.Visible = false;

                    txtTestResultCulture.Text = ta.Culture;
                    txtSalTyphiDORes.Text = ta.SalTyphiDORes;
                    txtSalTyphiDHRes.Text = ta.SalTyphiDHRes;

                    txtSalParatyphiAORes.Text = ta.SalParatyphiAORes;
                    txtSalParatyphiAHRes.Text = ta.SalParatyphiAHRes;

                    txtSalParatyphiBORes.Text = ta.SalParatyphiBORes;
                    txtSalParatyphiBHRes.Text = ta.SalParatyphiBHRes;

                    txtSalParatyphiCORes.Text = ta.SalParatyphiCORes;
                    txtSalParatyphiCHRes.Text = ta.SalParatyphiCHRes;
                }
                else if (dr.LaboratoryNameId == 1009 || dr.LaboratoryNameId == 1064)//Make Semen Analyis visible.
                {
                    hideCultureSection.Visible = true;
                    hideSemenAnalysisBox.Visible = true;
                    hideWidalResultDiv.Visible = false;
                    otherResultDiv.Visible = false;
                    hideLFTTest.Visible = false;
                    hideSERUrea.Visible = false;
                    hideFBC.Visible = false;

                    txtTestResultCulture.Text = ta.Culture;

                    var othLabResSem = (from i in db.tblLabTestOtherResults
                                        where (i.LaboratoryNameId == 1009 || i.LaboratoryNameId == 1064)
                                        && i.LabTestRequestId == ReqId
                                        select i).ToList();

                    if (othLabResSem.Count() > 0)
                    {
                        foreach (var rec in othLabResSem)
                        {
                            if (rec.SubTestName == "Time Produced")
                                txtTimeProduced.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Time Examined")
                                txtTimeExamined.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Volume")
                                txtVolume.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Color")
                                txtColor.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Liquification")
                                txtLiquification.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Viscosity")
                                txtViscosity.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Active")
                                txtActive.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Sluggish")
                                txtSluggish.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Non-Motile")
                                txtNonMotile.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "WBC")
                                txtWBC.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Yeast Cells")
                                txtYeastCells.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Morphology")
                                txtMorphology.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Number")
                                txtNumber.Text = rec.SubTestValue;
                        }
                    }
                }
                else if (dr.LaboratoryNameId == 1027)//Make LFT visible.
                {
                    hideWidalResultDiv.Visible = false;
                    otherResultDiv.Visible = false;
                    hideSemenAnalysisBox.Visible = false;
                    hideLFTTest.Visible = true;
                    hideSERUrea.Visible = false;
                    hideFBC.Visible = false;

                    hideCultureSection.Visible = true;
                    txtTestResultCulture.Text = ta.Culture;

                    var othLabRes = (from i in db.tblLabTestOtherResults
                                     where i.LaboratoryNameId == 1027
                                     && i.LabTestRequestId == ReqId
                                     select i).ToList();

                    if (othLabRes.Count() > 0)
                    {
                        foreach (var rec in othLabRes)
                        {
                            if (rec.SubTestName == "SGOT")
                                txtSGOTValue.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "SGPT")
                                txtSGPTValue.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Total Billirubin")
                                txtTotalBillirubin.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Direct Billirubin")
                                txtDirectBillirubin.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Alkaline Phosphate")
                                txtAlkalinePhosphate.Text = rec.SubTestValue;
                        }
                    }
                }
                else if (dr.LaboratoryNameId == 1018)//Make SER UREA visible.
                {
                    hideWidalResultDiv.Visible = false;
                    otherResultDiv.Visible = false;
                    hideSemenAnalysisBox.Visible = false;
                    hideLFTTest.Visible = false;
                    hideSERUrea.Visible = true;
                    hideFBC.Visible = false;

                    hideCultureSection.Visible = true;
                    txtTestResultCulture.Text = ta.Culture;

                    var othLabRes = (from i in db.tblLabTestOtherResults
                                     where i.LaboratoryNameId == 1018
                                     && i.LabTestRequestId == ReqId
                                     select i).ToList();

                    if (othLabRes.Count() > 0)
                    {
                        foreach (var rec in othLabRes)
                        {
                            if (rec.SubTestName == "Electrolyte")
                                txtElectrolyte.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Urea")
                                txtUrea.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Creatinine")
                                txtCreatinine.Text = rec.SubTestValue;
                        }
                    }
                }
                else if (dr.LaboratoryNameId == 1002)//Make FBC visible.
                {
                    hideSemenAnalysisBox.Visible = false;
                    hideWidalResultDiv.Visible = false;
                    otherResultDiv.Visible = false;
                    hideLFTTest.Visible = false;
                    hideSERUrea.Visible = false;
                    hideFBC.Visible = true;

                    hideCultureSection.Visible = true;
                    txtTestResultCulture.Text = ta.Culture;

                    var othLabResSem = (from i in db.tblLabTestOtherResults
                                        where i.LaboratoryNameId == 1002
                                        && i.LabTestRequestId == ReqId
                                        select i).ToList();

                    if (othLabResSem.Count() > 0)
                    {
                        foreach (var rec in othLabResSem)
                        {
                            if (rec.SubTestName == "PCV")
                                txtFBCPCV.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "HB")
                                txtFBCHB.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "WBC (T)")
                                txtFBCWBCT.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Neutrophil")
                                txtNeutrophil.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Lymphocyte")
                                txtLymphocyte.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Eosinophil")
                                txtEosinophil.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Monocytes")
                                txtMonocytes.Text = rec.SubTestValue;
                            else if (rec.SubTestName == "Basophils")
                                txtBasophils.Text = rec.SubTestValue;
                        }
                    }
                }
                else//Not tabular result.
                {
                    hideWidalResultDiv.Visible = false;
                    otherResultDiv.Visible = true;
                    hideSemenAnalysisBox.Visible = false;
                    hideLFTTest.Visible = false;
                    hideSERUrea.Visible = false;
                    hideFBC.Visible = false;
                    hideCultureSection.Visible = false;

                    txtLabTechResult.Text = ta.LabTechnicianRemark;
                }

                decimal uPrice = 0, price;

                ddllabcat.SelectedValue = Convert.ToString(ta.LaboratoryCategoryId);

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
                                PayStatLabel.Text = "Payment has already been made for this lab test.";
                            }
                            else
                            {
                                PayStatLabel.Text = "Patient is yet to pay for this lab test.";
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
                    string edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    txtresultoutdate.Text = edate;
                }
                else
                {
                    txtresultoutdate.Text = ta.ResultOutDate;
                    if (!string.IsNullOrEmpty(ta.UploadUrl2))
                        txtTestResult.Text = ta.UploadUrl2;
                }

                try
                {
                    if (!string.IsNullOrEmpty(ta.LabTechnicianName))
                    {
                        ddlLabTechName.SelectedItem.Text = ta.LabTechnicianName;
                    }
                    else
                    {
                        ddlLabTechName.SelectedValue = Convert.ToString(StaffID);
                    }
                }
                catch (Exception ex) { }

                if (ta.LabSpecimenId != null)
                {
                    ddlspecimen.SelectedValue = Convert.ToString(ta.LabSpecimenId);
                }
                if (ta.LaboratoryNameId != null)
                {
                    ddllabcat.SelectedValue = Convert.ToString(ta.LabSpecimenId);
                }

                if (ta.LaboratoryNameId != null)
                {
                    ddllabname.SelectedValue = Convert.ToString(ta.LaboratoryNameId);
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
                    //txtname.Text = p.Name;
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

            SubmitButton.Text = "Edit";
            SubmitButton.CausesValidation = false;

            doReadOnly();
        }
        else
        {

        }
        //}
        //catch (Exception ex)
        //{
        //    string Message = "Unable to contact database, please try again later.";
        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        //}
    }

    protected void doReadOnly()
    {
        ddllabcat.Enabled = false;
        ddllabcat.CssClass = "form-control";
        ddllabcat.BackColor = Color.White;

        ddllabname.Enabled = false;
        ddllabname.CssClass = "form-control";
        ddllabname.BackColor = Color.White;

        ddlspecimen.Enabled = false;
        ddlspecimen.CssClass = "form-control";
        ddlspecimen.BackColor = Color.White;

        txtresultoutdate.Enabled = false;
        txtresultoutdate.CssClass = "form-control";
        txtresultoutdate.BackColor = Color.White;

        txtLabTechResult.Enabled = false;
        txtLabTechResult.CssClass = "form-control";
        txtLabTechResult.BackColor = Color.White;
    }

    protected void noReadOnly()
    {
        txtLabTechResult.Enabled = true;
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
            SubmitButton.CausesValidation = true;
            noReadOnly();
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

                        if (pax.LaboratoryNameId == 1003)//WIDAL Reaction Test.
                        {
                            pax.SalTyphiDORes = txtSalTyphiDORes.Text;
                            pax.SalTyphiDHRes = txtSalTyphiDHRes.Text;

                            pax.SalParatyphiAORes = txtSalParatyphiAORes.Text;
                            pax.SalParatyphiAHRes = txtSalParatyphiAHRes.Text;

                            pax.SalParatyphiBORes = txtSalParatyphiBORes.Text;
                            pax.SalParatyphiBHRes = txtSalParatyphiBHRes.Text;

                            pax.SalParatyphiCORes = txtSalParatyphiCORes.Text;
                            pax.SalParatyphiCHRes = txtSalParatyphiCHRes.Text;

                            if (!string.IsNullOrEmpty(txtTestResultCulture.Text))
                                pax.Culture = txtTestResultCulture.Text;
                        }
                        else if (pax.LaboratoryNameId == 1009 || pax.LaboratoryNameId == 1064)//Semen Analysis Test.
                        {
                            if (!string.IsNullOrEmpty(txtTestResultCulture.Text))
                                pax.Culture = txtTestResultCulture.Text;

                            if (pax.LaboratoryNameId == 1009)
                                insertUpdateSemenAnalysisTest(ReqId, Pid, 1009);
                            else
                                insertUpdateSemenAnalysisTest(ReqId, Pid, 1064);
                        }
                        else if (pax.LaboratoryNameId == 1027)//LFT Analysis Test.
                        {
                            if (!string.IsNullOrEmpty(txtTestResultCulture.Text))
                                pax.Culture = txtTestResultCulture.Text;

                            insertUpdateLFTTest(ReqId, Pid, 1027);
                        }
                        else if (pax.LaboratoryNameId == 1018)//SER Urea Test.
                        {
                            if (!string.IsNullOrEmpty(txtTestResultCulture.Text))
                                pax.Culture = txtTestResultCulture.Text;

                            insertUpdateSERUreaTest(ReqId, Pid, 1018);
                        }
                        else if (pax.LaboratoryNameId == 1002)//FBC Test.
                        {
                            if (!string.IsNullOrEmpty(txtTestResultCulture.Text))
                                pax.Culture = txtTestResultCulture.Text;

                            insertUpdateFBCTest(ReqId, Pid, 1002);
                        }
                        else//Other Non-Tabular Form Tests.
                        {
                            if (!string.IsNullOrEmpty(txtLabTechResult.Text))
                            {
                                pax.LabTechnicianRemark = txtLabTechResult.Text;
                            }
                        }

                        pax.ResultOutDate = txtresultoutdate.Text;
                        pax.LabTechnicianName = ddlLabTechName.SelectedItem.Text;

                        int PatVId = 0;
                        if (this.Page.Request["PatVId"] != null)
                            PatVId = Convert.ToInt32(this.Page.Request["PatVId"]);

                        var px = (from x in db.PatientVisitRecords
                                  where x.PatientId == Pid
                            && x.PatientVisitRecordId == PatVId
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
                        b.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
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
                            d.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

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
                   //txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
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

    protected void insertUpdateSemenAnalysisTest(int ReqId, int Pid, int LabNameId)
    {
        var chk = (from c1 in db.tblLabTestOtherResults
                   where c1.LaboratoryNameId == LabNameId
                   && c1.LabTestRequestId == ReqId
                   && c1.SubTestName == "Time Produced"
                   select c1).SingleOrDefault();

        if (chk == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Time Produced";
            tp.SubTestValue = txtTimeProduced.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chk.SubTestValue = txtTimeProduced.Text;
            chk.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chk.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkTEx = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Time Examined"
                      select c1).SingleOrDefault();

        if (chkTEx == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Time Examined";
            tp.SubTestValue = txtTimeExamined.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkTEx.SubTestValue = txtTimeExamined.Text;
            chkTEx.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkTEx.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkVol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Volume"
                      select c1).SingleOrDefault();

        if (chkVol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Volume";
            tp.SubTestValue = txtVolume.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkVol.SubTestValue = txtVolume.Text;
            chkVol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkVol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkCol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Color"
                      select c1).SingleOrDefault();

        if (chkCol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Color";
            tp.SubTestValue = txtColor.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkCol.SubTestValue = txtColor.Text;
            chkCol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkCol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkLqf = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Liquification"
                      select c1).SingleOrDefault();

        if (chkLqf == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Liquification";
            tp.SubTestValue = txtLiquification.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkLqf.SubTestValue = txtLiquification.Text;
            chkLqf.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkLqf.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkVis = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Viscosity"
                      select c1).SingleOrDefault();

        if (chkVis == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Viscosity";
            tp.SubTestValue = txtViscosity.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkVis.SubTestValue = txtViscosity.Text;
            chkVis.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkVis.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkActive = (from c1 in db.tblLabTestOtherResults
                         where c1.LaboratoryNameId == LabNameId
                         && c1.LabTestRequestId == ReqId
                         && c1.SubTestName == "Active"
                         select c1).SingleOrDefault();

        if (chkActive == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Active";
            tp.SubTestValue = txtActive.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkActive.SubTestValue = txtActive.Text;
            chkActive.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkActive.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkSlug = (from c1 in db.tblLabTestOtherResults
                       where c1.LaboratoryNameId == LabNameId
                       && c1.LabTestRequestId == ReqId
                       && c1.SubTestName == "Sluggish"
                       select c1).SingleOrDefault();

        if (chkSlug == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Sluggish";
            tp.SubTestValue = txtSluggish.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkSlug.SubTestValue = txtSluggish.Text;
            chkSlug.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkSlug.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkNMot = (from c1 in db.tblLabTestOtherResults
                       where c1.LaboratoryNameId == LabNameId
                       && c1.LabTestRequestId == ReqId
                       && c1.SubTestName == "Non-Motile"
                       select c1).SingleOrDefault();

        if (chkNMot == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Non-Motile";
            tp.SubTestValue = txtNonMotile.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkNMot.SubTestValue = txtNonMotile.Text;
            chkNMot.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkNMot.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkWBC = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "WBC"
                      select c1).SingleOrDefault();

        if (chkWBC == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "WBC";
            tp.SubTestValue = txtWBC.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkWBC.SubTestValue = txtWBC.Text;
            chkWBC.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkWBC.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkYCell = (from c1 in db.tblLabTestOtherResults
                        where c1.LaboratoryNameId == LabNameId
                        && c1.LabTestRequestId == ReqId
                        && c1.SubTestName == "Yeast Cells"
                        select c1).SingleOrDefault();

        if (chkYCell == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Yeast Cells";
            tp.SubTestValue = txtYeastCells.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkYCell.SubTestValue = txtYeastCells.Text;
            chkYCell.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkYCell.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkMorph = (from c1 in db.tblLabTestOtherResults
                        where c1.LaboratoryNameId == LabNameId
                        && c1.LabTestRequestId == ReqId
                        && c1.SubTestName == "Morphology"
                        select c1).SingleOrDefault();

        if (chkMorph == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Morphology";
            tp.SubTestValue = txtMorphology.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkMorph.SubTestValue = txtMorphology.Text;
            chkMorph.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkMorph.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkNumb = (from c1 in db.tblLabTestOtherResults
                       where c1.LaboratoryNameId == LabNameId
                       && c1.LabTestRequestId == ReqId
                       && c1.SubTestName == "Number"
                       select c1).SingleOrDefault();

        if (chkNumb == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Number";
            tp.SubTestValue = txtNumber.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkNumb.SubTestValue = txtNumber.Text;
            chkNumb.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkNumb.ModifiedBy = StaffID;

            db.SubmitChanges();
        }
    }

    protected void insertUpdateLFTTest(int ReqId, int Pid, int LabNameId)
    {
        var chk = (from c1 in db.tblLabTestOtherResults
                   where c1.LaboratoryNameId == LabNameId
                   && c1.LabTestRequestId == ReqId
                   && c1.SubTestName == "SGOT"
                   select c1).SingleOrDefault();

        if (chk == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "SGOT";
            tp.SubTestValue = txtSGOTValue.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chk.SubTestValue = txtSGOTValue.Text;
            chk.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chk.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkTEx = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "SGPT"
                      select c1).SingleOrDefault();

        if (chkTEx == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "SGPT";
            tp.SubTestValue = txtSGPTValue.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkTEx.SubTestValue = txtSGPTValue.Text;
            chkTEx.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkTEx.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkVol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Total Billirubin"
                      select c1).SingleOrDefault();

        if (chkVol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Total Billirubin";
            tp.SubTestValue = txtTotalBillirubin.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkVol.SubTestValue = txtTotalBillirubin.Text;
            chkVol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkVol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkCol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Direct Billirubin"
                      select c1).SingleOrDefault();

        if (chkCol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Direct Billirubin";
            tp.SubTestValue = txtDirectBillirubin.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkCol.SubTestValue = txtDirectBillirubin.Text;
            chkCol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkCol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkLqf = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Alkaline Phosphate"
                      select c1).SingleOrDefault();

        if (chkLqf == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Alkaline Phosphate";
            tp.SubTestValue = txtAlkalinePhosphate.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkLqf.SubTestValue = txtAlkalinePhosphate.Text;
            chkLqf.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkLqf.ModifiedBy = StaffID;

            db.SubmitChanges();
        }
    }

    protected void insertUpdateSERUreaTest(int ReqId, int Pid, int LabNameId)
    {
        var chk = (from c1 in db.tblLabTestOtherResults
                   where c1.LaboratoryNameId == LabNameId
                   && c1.LabTestRequestId == ReqId
                   && c1.SubTestName == "Electrolyte"
                   select c1).SingleOrDefault();

        if (chk == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Electrolyte";
            tp.SubTestValue = txtElectrolyte.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chk.SubTestValue = txtElectrolyte.Text;
            chk.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chk.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkTEx = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Urea"
                      select c1).SingleOrDefault();

        if (chkTEx == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Urea";
            tp.SubTestValue = txtUrea.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkTEx.SubTestValue = txtUrea.Text;
            chkTEx.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkTEx.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkVol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Creatinine"
                      select c1).SingleOrDefault();

        if (chkVol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Creatinine";
            tp.SubTestValue = txtCreatinine.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkVol.SubTestValue = txtCreatinine.Text;
            chkVol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkVol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }
    }

    protected void insertUpdateFBCTest(int ReqId, int Pid, int LabNameId)
    {
        var chk = (from c1 in db.tblLabTestOtherResults
                   where c1.LaboratoryNameId == LabNameId
                   && c1.LabTestRequestId == ReqId
                   && c1.SubTestName == "PCV"
                   select c1).SingleOrDefault();

        if (chk == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "PCV";
            tp.SubTestValue = txtFBCPCV.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chk.SubTestValue = txtFBCPCV.Text;
            chk.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chk.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkTEx = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "HB"
                      select c1).SingleOrDefault();

        if (chkTEx == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "HB";
            tp.SubTestValue = txtFBCHB.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkTEx.SubTestValue = txtFBCHB.Text;
            chkTEx.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkTEx.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkVol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "WBC (T)"
                      select c1).SingleOrDefault();

        if (chkVol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "WBC (T)";
            tp.SubTestValue = txtFBCWBCT.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkVol.SubTestValue = txtFBCWBCT.Text;
            chkVol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkVol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkCol = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Neutrophil"
                      select c1).SingleOrDefault();

        if (chkCol == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Neutrophil";
            tp.SubTestValue = txtNeutrophil.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkCol.SubTestValue = txtNeutrophil.Text;
            chkCol.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkCol.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkLqf = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Lymphocyte"
                      select c1).SingleOrDefault();

        if (chkLqf == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Lymphocyte";
            tp.SubTestValue = txtLymphocyte.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkLqf.SubTestValue = txtLymphocyte.Text;
            chkLqf.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkLqf.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkVis = (from c1 in db.tblLabTestOtherResults
                      where c1.LaboratoryNameId == LabNameId
                      && c1.LabTestRequestId == ReqId
                      && c1.SubTestName == "Eosinophil"
                      select c1).SingleOrDefault();

        if (chkVis == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Eosinophil";
            tp.SubTestValue = txtEosinophil.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkVis.SubTestValue = txtEosinophil.Text;
            chkVis.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkVis.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkActive = (from c1 in db.tblLabTestOtherResults
                         where c1.LaboratoryNameId == LabNameId
                         && c1.LabTestRequestId == ReqId
                         && c1.SubTestName == "Monocytes"
                         select c1).SingleOrDefault();

        if (chkActive == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Monocytes";
            tp.SubTestValue = txtMonocytes.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkActive.SubTestValue = txtMonocytes.Text;
            chkActive.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkActive.ModifiedBy = StaffID;

            db.SubmitChanges();
        }

        var chkSlug = (from c1 in db.tblLabTestOtherResults
                       where c1.LaboratoryNameId == LabNameId
                       && c1.LabTestRequestId == ReqId
                       && c1.SubTestName == "Basophils"
                       select c1).SingleOrDefault();

        if (chkSlug == null)
        {
            tblLabTestOtherResult tp = new tblLabTestOtherResult();
            tp.SubTestName = "Basophils";
            tp.SubTestValue = txtBasophils.Text;
            tp.LabTestRequestId = ReqId;
            tp.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
            tp.CreatedBy = StaffID;
            tp.LaboratoryNameId = LabNameId;
            tp.PatientId = Pid;

            db.tblLabTestOtherResults.InsertOnSubmit(tp);
            db.SubmitChanges();
        }
        else//Record Exists, Update.
        {
            chkSlug.SubTestValue = txtBasophils.Text;
            chkSlug.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
            chkSlug.ModifiedBy = StaffID;

            db.SubmitChanges();
        }
    }
}