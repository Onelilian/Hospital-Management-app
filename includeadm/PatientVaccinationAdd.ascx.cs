using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientVaccinationAdd : System.Web.UI.UserControl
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
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    ddlState.Enabled = false;
                    ddlState.CssClass = "form-control";
                    ddlState.BackColor = System.Drawing.Color.White;

                    ddlLGA.Enabled = false;
                    ddlLGA.CssClass = "form-control";
                    ddlLGA.BackColor = System.Drawing.Color.White;

                    txtPhcFacilities.ReadOnly = true;
                    txtPhcFacilities.CssClass = "form-control";
                    txtPhcFacilities.BackColor = System.Drawing.Color.White;

                    getData();
                    getdesc();
                }
                
            }
        }
        catch (Exception ex)
        {
            //MessageLabel.Text = "Server error, please try again later.";
            //MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        try
        {
            txtUHIDNo.BackColor = System.Drawing.Color.White;

            var nurse = (from i in db.Staffs
                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                       where i.StaffCatID == 2
                       select new
                       {
                           i.StaffID,
                           NurseName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                       });

            if (nurse.Count() > 0)
            {
                ddlAdministeredBy.DataSource = nurse;
                ddlAdministeredBy.DataTextField = "NurseName";
                ddlAdministeredBy.DataValueField = "StaffID";
                ddlAdministeredBy.DataBind();
            }

             var pCat = (from k in db.PatientCategories
                                select new
                                {
                                    k.PatientCatId,
                                    k.Description

                                });
                    if (pCat.Count() > 0)
                    {
                        ddlPatientCat.DataSource = pCat;
                        ddlPatientCat.DataTextField = "Description";
                        ddlPatientCat.DataValueField = "PatientCatId";
                        ddlPatientCat.DataBind();

                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = Color.White;
                    }

            var pat = from a in db.PatientTypes
                      select new
                      {
                          Name = a.TypeDescription,
                          a.PatientTypeID
                      };
            if (pat.Count() > 0)
            {
                ddlPatientType.DataSource = pat;
                ddlPatientType.DataTextField = "Name";
                ddlPatientType.DataValueField = "PatientTypeID";
                ddlPatientType.DataBind();

            }

            

            //var hmo = from a in db.HMOs
            //          select new
            //          {
            //              Name = a.HMOName,
            //              a.HMOID
            //          };
            //if (hmo.Count() > 0)
            //{
            //    ddlHMOScheme.DataSource = hmo;
            //    ddlHMOScheme.DataTextField = "Name";
            //    ddlHMOScheme.DataValueField = "HMOID";
            //    ddlHMOScheme.DataBind();

            //}
            //Bind data to upper textboxes for patient visit
            var pt = (from a in db.Patients
                      where a.PatientId == PatId
                      select new
                      {
                          Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                          a.PatientId,
                          a.DOB,
                          a.Gender,
                          a.PatientCategoryId
                      }).SingleOrDefault();
            if (pt != null)
            {

                var pa = (from i in db.Patients
                         where i.PatientId == PatId
                         select i).SingleOrDefault();

                if (pa != null)
                {
                    txtUHIDNo.Text = pa.UHIDNo;
                }

                if (!string.IsNullOrEmpty(pt.DOB))
                {
                    txtDOB.Text = pt.DOB;

                    DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                    DateTime Currentdate = DateTime.UtcNow.AddHours(1).Date;

                    //To get the number of days between two dates.
                    DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                    DateTime TodaysDate = Currentdate;
                    int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                    int NoDays = (daysDiff / 365);
                    txtAge.Text = Convert.ToString(NoDays);
                }

                if (pt.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                else if (pt.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }

                if (pt.PatientCategoryId != null && pt.PatientCategoryId == 3)
                {
                    string hmoname = string.Empty;

                    var hmo = (from k in db.HMOs
                               join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                               where h.PatientId == PatId && k.HMOID == k.HMOID
                               select k).SingleOrDefault();
                    if (hmo != null)
                    {
                        hmoname = hmo.HMOName;

                        var n = from a in db.Patients
                                where a.PatientId == PatId
                                select new
                                {
                                    Name = a.FirstName + " " + a.LastName + "-" + hmoname,
                                    a.PatientId
                                };
                        if (n.Count() > 0)
                        {
                            ddlPatientId.DataSource = n;
                            ddlPatientId.DataTextField = "Name";
                            ddlPatientId.DataValueField = "PatientId";
                            ddlPatientId.DataBind();
                        }
                    }
                }
                else
                {

                    var patt = from a in db.Patients
                               where a.PatientId == PatId
                               select new
                               {
                                   Name = a.FirstName + " " + a.LastName,
                                   a.PatientId
                               };
                    if (patt.Count() > 0)
                    {
                        ddlPatientId.DataSource = patt;
                        ddlPatientId.DataTextField = "Name";
                        ddlPatientId.DataValueField = "PatientId";
                        ddlPatientId.DataBind();
                    }
                }
            }

                        
          

            var lm = from i in db.BillingTypes
                     where i.BillingTypeId == 106
                     select new
                     {
                         i.BillingTypeId,
                         i.BillingTypeDesc
                     };
            if (lm.Count() > 0)
            {
                ddlBillingType.DataSource = lm;
                ddlBillingType.DataTextField = "BillingTypeDesc";
                ddlBillingType.DataValueField = "BillingTypeId";
                ddlBillingType.DataBind();
                //ddlBillingType.Items.Insert(0, "Select Billing Type");

                ddlBillingType.Enabled = false;
                ddlBillingType.CssClass = "form-control";
                ddlBillingType.BackColor = Color.White;
            }

            if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
            {
                PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
                edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                txtVaccineTime.Text = DateTime.UtcNow.AddHours(1).ToString("HH:mm:ss");

                patientPage.Visible = true;
                hideVaccinePanel.Visible = true;
                NoReadOnly();

                var o = (from s in db.PatientVisitRecords
                         where s.PatientId == PatId
                         && s.VisitDate == edate
                         orderby s.PatientVisitRecordId descending
                         select s).SingleOrDefault();
                if (o != null)
                {
                    VisitId = o.PatientVisitRecordId.ToString();

                    txtPatientBp.Text = o.PatientBP;
                    if(o.VisitTme == null)
                    {
                        txtVisitTime.Text = DateTime.UtcNow.AddHours(1).ToString("HH:mm:ss");
                    }
                    else
                    {
                        txtVisitTime.Text = o.VisitTme;
                    }
                    
                    
                    txtPatientTem.Text = o.PatientTemperature;
                    txtVisitDate.Text = o.VisitDate;
                    txtPulseRate.Text = o.PulseRate;
                    txtRespRate.Text = o.RespiratoryRate;
                    txtDescription.Text = o.Description;
                    ddlPatientType.SelectedValue = Convert.ToString(o.Patient.PatientTypeId);
                    txtUHIDNo.Text = o.Patient.UHIDNo;
                    if (o.Patient.PatientCategoryId != null)
                    ddlPatientCat.SelectedValue = Convert.ToString(o.Patient.PatientCategoryId);

                    ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                    SubmitButton.Text = "Edit";

                    //Get Patient Vaccination
                    getPatientVaccinationData(o.PatientId, o.PatientVisitRecordId);

                    foreach (ListViewItem lv in grdPatientRecords.Items)
                    {
                        HiddenField PatientVaccineId = (lv.FindControl("PatientVaccineId") as HiddenField);
                        DropDownList ddlVaccineName = (lv.FindControl("ddlVaccineName") as DropDownList);
                        TextBox txtVaccinationAmount = (lv.FindControl("txtVaccinationAmount") as TextBox);
                        DropDownList ddlPayStatus = (lv.FindControl("ddlPayStatus") as DropDownList);
                        DropDownList ddlDoseNumber = (lv.FindControl("ddlDoseNumber") as DropDownList);

                        var vac = from i in db.Vaccination1s
                                  select new
                                  {
                                      i.VaccinationId,
                                      i.VaccinationName
                                  };
                        if (vac.Count() > 0)
                        {
                            ddlVaccineName.DataSource = vac;
                            ddlVaccineName.DataTextField = "VaccinationName";
                            ddlVaccineName.DataValueField = "VaccinationId";
                            ddlVaccineName.DataBind();
                            ddlVaccineName.Items.Insert(0, "Select Vaccine");
                        }

                        if (!string.IsNullOrEmpty(PatientVaccineId.Value))
                        {
                            var vacc = (from u in db.PatientVaccinations
                                        where u.PatientId == o.PatientId
                                            && u.PatientVisitRecordId == o.PatientVisitRecordId
                                            && u.PatientVaccineId == Convert.ToInt32(PatientVaccineId.Value)
                                        select u).SingleOrDefault();
                            if (vacc != null)
                            {
                                ddlVaccineName.SelectedValue = Convert.ToString(vacc.VaccinationNameId);
                                txtVaccineTime.Text = vacc.VaccineTime;
                                txtVaccinationAmount.Text = string.Format("{0:N}", vacc.VaccinePrice);
                                ddlPayStatus.SelectedValue = vacc.PaymentStatus;

                                var pay = (from d in db.PatientBillStatementDetails
                                           where d.PatientId == o.PatientId
                                           && d.PatientVisitRecordId == o.PatientVisitRecordId
                                           && d.ID == vacc.VaccinationNameId
                                           && d.Amount > 0
                                           && d.BillingTypeId == 106
                                           select d).SingleOrDefault();
                                if (pay != null)
                                {
                                    if (pay.PaymentStatus == "Paid" || pay.PaymentStatus == "HMO Cleared" || pay.PaymentStatus == "Not Billable")
                                    {
                                        lblStatus.Style.Add("color", "blue");

                                        txtVaccinationAmount.Text = string.Format("{0:N}", pay.Amount);
                                        ddlBillingType.SelectedValue = Convert.ToString(pay.BillingTypeId);
                                        ddlPayStatus.SelectedValue = pay.PaymentStatus;


                                        SubmitButton.CausesValidation = false;
                                        hideVaccinePanel.Visible = true;
                                        hideVaccination.Visible = true;

                                        ddlPayStatus.Enabled = false;
                                        ddlPayStatus.CssClass = "form-control";
                                        ddlPayStatus.BackColor = Color.White;
                                        SubmitButton.Text = "Edit";
                                        SubmitButton.Enabled = true;

                                    }
                                    else
                                    {
                                        lblStatus.Style.Add("color", "red");
                                        MessageLabel.Text = "Our record shows that you have an outstanding Vaccination bill payment. Kindly make payment.";
                                        MessageLabel.Visible = true;
                                        SubmitButton.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                SetInitialRow();
                            }
                        }
                        else
                        {
                            SetInitialRow();
                        }

                    }
                    if(grdPatientRecords.Items.Count() == 0)
                        SetInitialRow();
                    patientPage.Visible = true;
                }
                else
                {
                    getdesc();

                        txtVisitTime.Text = DateTime.UtcNow.AddHours(1).ToString("HH:mm:ss");
                        txtVisitDate.Text = edate;

                        SetInitialRow();

                        foreach (ListViewItem lv in grdPatientRecords.Items)
                        {
                            HiddenField PatientVaccineId = (lv.FindControl("PatientVaccineId") as HiddenField);
                            DropDownList ddlVaccineName = (lv.FindControl("ddlVaccineName") as DropDownList);
                            TextBox txtVaccinationAmount = (lv.FindControl("txtVaccinationAmount") as TextBox);
                            DropDownList ddlPayStatus = (lv.FindControl("ddlPayStatus") as DropDownList);
                            DropDownList ddlDoseNumber = (lv.FindControl("ddlDoseNumber") as DropDownList);

                            var vac = from i in db.Vaccination1s
                                      select new
                                      {
                                          i.VaccinationId,
                                          i.VaccinationName
                                      };
                            if (vac.Count() > 0)
                            {
                                ddlVaccineName.DataSource = vac;
                                ddlVaccineName.DataTextField = "VaccinationName";
                                ddlVaccineName.DataValueField = "VaccinationId";
                                ddlVaccineName.DataBind();
                                ddlVaccineName.Items.Insert(0, "Select Vaccine");
                            }
                        }

                }
                

                
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again later.";
            MessageLabel.Focus();
        }
    }
    protected void getdesc()
    {
        try
        {
            var st = (from w in db.Patients
                      where w.PatientId == Convert.ToInt32(ddlPatientId.SelectedValue)
                      select w).SingleOrDefault();
            if (st != null)
            {
                string date1 = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                txtDescription.Text = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;
                txtDescription.ReadOnly = true;
                txtDescription.BackColor = Color.White;
                txtDescription.CssClass = "form-control";
            }
            else
            {
                txtDescription.Text = "";
            }
        }
        catch(Exception s)
        {
            //
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {

        if (SubmitButton.Text == "Submit")
        {
            //try
            //{
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    PatientVisitRecord nt = new PatientVisitRecord();
                    nt.PatientBP = txtPatientBp.Text;
                    nt.VisitTme = txtVisitTime.Text;
                    nt.PatientTemperature = txtPatientTem.Text;
                    nt.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                    nt.PatientWeight = null;
                    nt.RespiratoryRate = txtRespRate.Text;
                    nt.PulseRate = txtPulseRate.Text;
                    nt.Description = txtDescription.Text;
                    nt.PatientHeight = null;
                    nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                    nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    nt.CreatedBy = ddlAdministeredBy.SelectedValue;

                    if (txtPatientTem.Text == string.Empty || ddlPatientId.SelectedValue == string.Empty)
                    {
                        MessageLabel.Text = "Fill in the complete details";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                    else
                    {
                        var q = (from o in db.PatientVisitRecords
                                 where o.PatientId == nt.PatientId
                                 && o.VisitDate == nt.VisitDate
                                 select o).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Patient Visiting record for today already exist.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordView.aspx';</script>");
                        }
                        else
                        {
                            db.PatientVisitRecords.InsertOnSubmit(nt);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientVisitRecordId, PatientId, VisitDate, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                            newvalue = nt.PatientVisitRecordId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.VisitDate + ", " + nt.PulseRate + ", " + nt.RespiratoryRate + ", " + nt.PatientBP + ", " + nt.PatientTemperature + ", " + nt.Description + ", " + nt.StaffRemark;
                            u.insertAtrail("PatientVisitRecord", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            if (nt.PatientVisitRecordId > 0)
                            {
                                Patid = nt.PatientId.ToString();

                                foreach (ListViewItem lv in grdPatientRecords.Items)
                                {
                                    HiddenField PatientVaccineId = (lv.FindControl("PatientVaccineId") as HiddenField);
                                    DropDownList ddlVaccineName = (lv.FindControl("ddlVaccineName") as DropDownList);
                                    TextBox txtVaccinationAmount = (lv.FindControl("txtVaccinationAmount") as TextBox);
                                    DropDownList ddlPayStatus = (lv.FindControl("ddlPayStatus") as DropDownList);
                                    DropDownList ddlDoseNumber = (lv.FindControl("ddlDoseNumber") as DropDownList);

                                    var ka = (from h in db.PatientVaccinations
                                              where h.PatientId == nt.PatientId
                                              && h.VaccinationNameId == Convert.ToInt32(ddlVaccineName.SelectedValue)
                                              && h.DoseNumber == ddlDoseNumber.SelectedValue
                                              select h).SingleOrDefault();
                                    if (ka == null)
                                    {
                                        PatientVaccination pv = new PatientVaccination();

                                        if (!string.IsNullOrEmpty(ddlDoseNumber.SelectedValue))
                                            pv.DoseNumber = ddlDoseNumber.SelectedValue;
                                        pv.PatientCategoryId = Convert.ToInt32(ddlPatientCat.SelectedValue);
                                        pv.PatientId = nt.PatientId;
                                        pv.PatientVisitRecordId = nt.PatientVisitRecordId;
                                        if (!string.IsNullOrEmpty(ddlVaccineName.SelectedValue))
                                            pv.VaccinationNameId = Convert.ToInt32(ddlVaccineName.SelectedValue);
                                        pv.VaccineAdministeredBy = Convert.ToInt32(ddlAdministeredBy.SelectedValue);
                                        pv.VaccineDate = Convert.ToDateTime(nt.VisitDate);
                                        pv.VaccinePrice = Convert.ToDecimal(txtVaccinationAmount.Text);
                                        pv.VaccineTime = txtVaccineTime.Text;
                                        if (!string.IsNullOrEmpty(txtNurseRemark.Text))
                                            pv.NurseRemark = txtNurseRemark.Text;
                                        pv.PaymentStatus = ddlPayStatus.SelectedValue;
                                        if (nt.Patient.PatientSchemeId > 0)
                                            pv.PatientSchemeId = nt.Patient.PatientSchemeId;


                                        db.PatientVaccinations.InsertOnSubmit(pv);
                                        db.SubmitChanges();

                                        if (!string.IsNullOrEmpty(txtVaccinationAmount.Text) && Convert.ToDecimal(txtVaccinationAmount.Text) > 0)
                                        {
                                            ////go and insert into patientbillstatement table
                                            PatientBillStatementDetail d = new PatientBillStatementDetail();
                                            d.Amount = Convert.ToDecimal(txtVaccinationAmount.Text);
                                            d.BillDate = nt.CreatedDate;
                                            d.BillingTypeId = Convert.ToInt32(ddlBillingType.SelectedValue); // 106
                                            d.Description = ddlBillingType.SelectedItem.Text + " - " + Convert.ToString(ddlVaccineName.SelectedItem.Text);
                                            d.ID = Convert.ToInt32(ddlVaccineName.SelectedValue);
                                            d.PatientVisitRecordId = nt.PatientVisitRecordId;
                                            d.PatientId = nt.PatientId;
                                            d.CreatedBy = EmployeeNumber;
                                            d.CreatedDate = nt.CreatedDate;
                                            d.PaymentStatus = ddlPayStatus.SelectedValue;

                                            var pbilla = (from m in db.PatientBillStatementDetails
                                                          where m.BillDate == d.BillDate
                                                              && m.BillingTypeId == d.BillingTypeId
                                                              && m.PatientId == d.PatientId
                                                              && m.PatientVisitRecordId == d.PatientVisitRecordId
                                                              && m.ID == d.ID
                                                          select m).SingleOrDefault();
                                            if (pbilla == null)
                                            {
                                                db.PatientBillStatementDetails.InsertOnSubmit(d);
                                                db.SubmitChanges();



                                            }
                                        }

                                    }
                                }

                                MessageLabel.Text = ddlPatientId.SelectedItem.Text + " vitals and Vaccination billing is saved.";
                                string Message = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVaccinationsView.aspx';</script>");

                            }

                        }


                    }
                }
            //}
            //catch (Exception ex)
            //{
            //    MessageLabel.Text = "Unable to save patient visit record, please try again.";
            //    MessageLabel.Focus();
            //}

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            //try
            //{
                if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
                {
                    PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                    edate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");
                    var c = (from s in db.PatientVisitRecords
                             where s.PatientId == PatId
                             && s.VisitDate == edate
                             orderby s.PatientVisitRecordId descending
                             select s).SingleOrDefault();
                    if (c != null)
                    {
                        VisitId = c.PatientVisitRecordId.ToString();
                    }
                }

                if (this.Page.Request["visitId"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        visitId = (string)this.Page.Request["visitId"];

                        var nt = (from a in db.PatientVisitRecords
                                  where a.PatientVisitRecordId.ToString() == visitId || a.PatientVisitRecordId.ToString() == VisitId
                                  select a).SingleOrDefault();
                        var au = (from a in db.PatientVisitRecords
                                  where a.PatientVisitRecordId.ToString() == visitId || a.PatientVisitRecordId.ToString() == VisitId
                                  select a).SingleOrDefault();

                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string VisitDate = au.VisitDate;
                        string PatientWeight = au.PatientWeight;
                        string PatientHeight = au.PatientHeight;
                        string VisitTime = au.VisitTme;
                        string PulseRate = au.PulseRate;
                        string RespRate = au.RespiratoryRate;
                        string PatientBP = au.PatientBP;
                        string PatientTemperature = au.PatientTemperature;
                        string Description = au.Description;
                        string StaffRemark = au.StaffRemark;

                        nt.PatientBP = txtPatientBp.Text;
                        nt.VisitTme = txtVisitTime.Text;
                        nt.PatientTemperature = txtPatientTem.Text;
                        if (string.IsNullOrEmpty(nt.VisitDate))
                        {
                            nt.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                        }
                        nt.PatientWeight = null;
                        if (string.IsNullOrEmpty(nt.Description))
                        {
                            nt.Description = txtDescription.Text;
                        }
                        nt.PatientHeight = null;
                        nt.RespiratoryRate = txtRespRate.Text;
                        nt.PulseRate = txtPulseRate.Text;
                        if (nt.PatientId == null || nt.PatientId == 0)
                        {
                            nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                        }
                        nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                        db.SubmitChanges();



                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientVisitRecordId, PatientId, VisitDate, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                        newvalue = nt.PatientVisitRecordId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.VisitDate + ", " +  nt.PulseRate + ", " + nt.RespiratoryRate + ", " + nt.PatientBP + ", " + nt.PatientTemperature + ", " + nt.Description + ", " + nt.StaffRemark;
                        oldvalue = PatientVisitRecordId + ", " + PatientId + ", " + VisitDate + ", " +  PulseRate + ", " + RespRate + ", " + VisitTime + ", " + PatientBP + ", " + PatientTemperature + ", " + Description + ", " + StaffRemark;
                        u.insertAtrail("PatientVisitRecord", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = ddlPatientId.SelectedItem.Text + " visiting record is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVaccinationsView.aspx';</script>");
                    }

                }
                else
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
                        {
                            PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
                            edate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");
                            int? VId = 0;
                            var c = (from s in db.PatientVisitRecords
                                     where s.PatientId == PatId
                                     && s.VisitDate == edate
                                     select s).SingleOrDefault();
                            if (c != null)
                            {
                                VId = c.PatientVisitRecordId;
                            }

                            var nt = (from a in db.PatientVisitRecords
                                      where a.PatientVisitRecordId == VId
                                      select a).SingleOrDefault();
                            if (nt != null)
                            {
                                nt.PatientBP = txtPatientBp.Text;
                                nt.VisitTme = txtVisitTime.Text;
                                nt.PatientTemperature = txtPatientTem.Text;
                                if (string.IsNullOrEmpty(nt.VisitDate))
                                {
                                    //nt.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                                }
                                if (string.IsNullOrEmpty(nt.Description))
                                {
                                    nt.Description = txtDescription.Text;
                                }
                                nt.RespiratoryRate = txtRespRate.Text;
                                nt.PulseRate = txtPulseRate.Text;
                                if (nt.PatientId == 0)
                                {
                                    nt.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                                }
                                // nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                                db.SubmitChanges();

                                foreach (ListViewItem lv in grdPatientRecords.Items)
                                {
                                    HiddenField PatientVaccineId = (lv.FindControl("PatientVaccineId") as HiddenField);
                                    DropDownList ddlVaccineName = (lv.FindControl("ddlVaccineName") as DropDownList);
                                    TextBox txtVaccinationAmount = (lv.FindControl("txtVaccinationAmount") as TextBox);
                                    DropDownList ddlPayStatus = (lv.FindControl("ddlPayStatus") as DropDownList);
                                    DropDownList ddlDoseNumber = (lv.FindControl("ddlDoseNumber") as DropDownList);

                                    var ka = (from h in db.PatientVaccinations
                                              where h.PatientId == nt.PatientId
                                              && h.VaccinationNameId == Convert.ToInt32(ddlVaccineName.SelectedValue)
                                              && h.DoseNumber == ddlDoseNumber.SelectedValue
                                              select h).SingleOrDefault();
                                    if (ka == null)
                                    {
                                        PatientVaccination pv = new PatientVaccination();

                                        if (!string.IsNullOrEmpty(ddlDoseNumber.SelectedValue))
                                            pv.DoseNumber = ddlDoseNumber.SelectedValue;
                                        pv.PatientCategoryId = Convert.ToInt32(ddlPatientCat.SelectedValue);
                                        pv.PatientId = nt.PatientId;
                                        pv.PatientVisitRecordId = nt.PatientVisitRecordId;
                                        if (!string.IsNullOrEmpty(ddlVaccineName.SelectedValue))
                                            pv.VaccinationNameId = Convert.ToInt32(ddlVaccineName.SelectedValue);
                                        pv.VaccineAdministeredBy = Convert.ToInt32(ddlAdministeredBy.SelectedValue);
                                        pv.VaccineDate = Convert.ToDateTime(nt.VisitDate);
                                        pv.VaccinePrice = Convert.ToDecimal(txtVaccinationAmount.Text);
                                        pv.VaccineTime = txtVaccineTime.Text;
                                        if (!string.IsNullOrEmpty(txtNurseRemark.Text))
                                            pv.NurseRemark = txtNurseRemark.Text;
                                        pv.PaymentStatus = ddlPayStatus.SelectedValue;
                                        if (nt.Patient.PatientSchemeId > 0)
                                            pv.PatientSchemeId = nt.Patient.PatientSchemeId;


                                        db.PatientVaccinations.InsertOnSubmit(pv);
                                        db.SubmitChanges();

                                        if (!string.IsNullOrEmpty(txtVaccinationAmount.Text) && Convert.ToDecimal(txtVaccinationAmount.Text) > 0)
                                        {
                                            ////go and insert into patientbillstatement table
                                            PatientBillStatementDetail d = new PatientBillStatementDetail();
                                            d.Amount = Convert.ToDecimal(txtVaccinationAmount.Text);
                                            d.BillDate = nt.CreatedDate;
                                            d.BillingTypeId = Convert.ToInt32(ddlBillingType.SelectedValue); // 106
                                            d.Description = ddlBillingType.SelectedItem.Text + " - " + Convert.ToString(ddlVaccineName.SelectedItem.Text);
                                            d.ID = Convert.ToInt32(ddlVaccineName.SelectedValue);
                                            d.PatientVisitRecordId = nt.PatientVisitRecordId;
                                            d.PatientId = nt.PatientId;
                                            d.CreatedBy = EmployeeNumber;
                                            d.CreatedDate = nt.CreatedDate;
                                            d.PaymentStatus = ddlPayStatus.SelectedValue;

                                            var pbilla = (from m in db.PatientBillStatementDetails
                                                          where m.BillDate == d.BillDate
                                                              && m.BillingTypeId == d.BillingTypeId
                                                              && m.PatientId == d.PatientId
                                                              && m.PatientVisitRecordId == d.PatientVisitRecordId
                                                              && m.ID == d.ID
                                                          select m).SingleOrDefault();
                                            if (pbilla == null)
                                            {
                                                db.PatientBillStatementDetails.InsertOnSubmit(d);
                                                db.SubmitChanges();



                                            }
                                        }
                                
                                    }
                                    else
                                    {
                                        AddPatientVaccination(nt.PatientId,nt.PatientVisitRecordId);
                                    }
                                }
                                

                                
                                 
                                    MessageLabel.Text = ddlPatientId.SelectedItem.Text + " Vaccination record is saved.";
                                    string Message = MessageLabel.Text;
                                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVaccinationsView.aspx';</script>");

                                //}
                                //else
                                //{
                                //    MessageLabel.Text = ddlPatientId.SelectedItem.Text + "'''s Vaccination record already exist.";
                                //    string Message = MessageLabel.Text;
                                //    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVaccinationsView.aspx';</script>");
                                //}
                            }
                        }
                    }
                }
            //}
            //catch (Exception t)
            //{
            //    MessageLabel.Text = "Unable to update patient visit record, please try again.";
            //    MessageLabel.Focus();
            //}
        }
    }
    protected void NoReadOnly()
    {
        txtPatientBp.ReadOnly = false;
        txtVisitTime.ReadOnly = false;
        txtPatientTem.ReadOnly = false;
        txtVisitDate.ReadOnly = false;
        txtDescription.ReadOnly = false;
        txtPulseRate.ReadOnly = false;
        txtRespRate.ReadOnly = false;
        ddlPatientId.Enabled = true;
    }
    protected void ReadOnly()
    {
        txtPatientBp.ReadOnly = true;
        txtPatientBp.BackColor = Color.White;

        txtPulseRate.ReadOnly = true;
        txtPulseRate.BackColor = Color.White;

        txtRespRate.ReadOnly = true;
        txtRespRate.BackColor = Color.White;

        txtVisitTime.ReadOnly = true;
        txtVisitTime.BackColor = Color.White;

        txtPatientTem.ReadOnly = true;
        txtPatientTem.BackColor = Color.White;

        txtVisitDate.ReadOnly = true;
        txtVisitDate.BackColor = Color.White;

        txtDescription.ReadOnly = true;
        txtDescription.BackColor = Color.White;
        
        ddlPatientId.Enabled = false;
        ddlPatientId.BackColor = Color.White;
        ddlPatientId.CssClass = "form-control";

        ddlPatientCat.Enabled = false;
        ddlPatientCat.CssClass = "form-control";
        ddlPatientCat.BackColor = Color.White;

    }

    protected void ddlPatientId_SelectedIndexChanged(object sender, EventArgs e)
    {
        MessageLabel.Text = "";
    }

    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientVistRecordView");
        }
        catch(Exception ex)
        {
            string Message = "Page currently unavailable, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        //try
        //{
        if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
        {
            string PatName = Request.Form[txtSearch.UniqueID];
            PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var c = from s in db.Patients
                    where s.PatientId == PatId
                    select new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientId.DataSource = c;
                ddlPatientId.DataTextField = "Name";
                ddlPatientId.DataValueField = "PatientId";
                ddlPatientId.DataBind();

                //getdesc();
                getData();

                MessageLabel.Text = "";

            }
            else
            {
                Label1.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        else
        {
            Label1.Text = "Type mininum of 3 characters, if list of names pop up, click to select patient name from the list.";
            Label1.Visible = true;
            Label1.Focus();
        }
        //}
        //catch (Exception)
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

        DateTime Now = DateTime.UtcNow.AddHours(1);
        int Years = new DateTime(DateTime.UtcNow.AddHours(1).Subtract(Dob).Ticks).Year - 1;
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
   

    protected void ddlVaccineName_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList ddlVaccineName = (DropDownList)sender;
        ListViewItem row = (ListViewItem)ddlVaccineName.NamingContainer;
        TextBox txtVaccinationAmount = (TextBox)row.FindControl("txtVaccinationAmount");

        var vac = (from u in db.Vaccination1s
                   where u.VaccinationId == Convert.ToInt32(ddlVaccineName.SelectedValue)
                   select u).SingleOrDefault();
        if (vac != null)
        {
            txtVaccinationAmount.Text = string.Format("{0:N}", vac.VaccinePrice);
        }
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("PatientVaccineId", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlVaccineName", typeof(string)));
        dt.Columns.Add(new DataColumn("txtVaccinationAmount", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlPayStatus", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlDoseNumber", typeof(string)));
        dr = dt.NewRow();

        dr["PatientVaccineId"] = string.Empty;
        dr["ddlVaccineName"] = string.Empty;
        dr["txtVaccinationAmount"] = string.Empty;
        dr["ddlPayStatus"] = string.Empty;
        dr["ddlDoseNumber"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        grdPatientRecords.DataSource = dt;
        grdPatientRecords.DataBind();

    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        try
        {
                AddNewRowToGrid();            
        }
        catch (Exception ex)
        {

        }
    }

    protected void grdPatientRecords_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
       
            HiddenField PatientVaccineId = (e.Item.FindControl("PatientVaccineId") as HiddenField);
            DropDownList ddlVaccineName = (e.Item.FindControl("ddlVaccineName") as DropDownList);
            TextBox txtVaccinationAmount = (e.Item.FindControl("txtVaccinationAmount") as TextBox);
            DropDownList ddlPayStatus = (e.Item.FindControl("ddlPayStatus") as DropDownList);
            DropDownList ddlDoseNumber = (e.Item.FindControl("ddlDoseNumber") as DropDownList);

            var vac = from i in db.Vaccination1s
                      select new
                      {
                          i.VaccinationId,
                          i.VaccinationName
                      };
            if (vac.Count() > 0)
            {
                ddlVaccineName.DataSource = vac;
                ddlVaccineName.DataTextField = "VaccinationName";
                ddlVaccineName.DataValueField = "VaccinationId";
                ddlVaccineName.DataBind();
                ddlVaccineName.Items.Insert(0, "Select Vaccine");
            }
        
    }
    protected void grdPatientRecords_ItemCreated(object sender, ListViewItemEventArgs e)
    {
        //
    }

    private void AddNewRowToGrid()
    {
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                {
                    drCurrentRow = dtCurrentTable.NewRow();
                    HiddenField PatientVaccineId = (grdPatientRecords.Items[u].FindControl("PatientVaccineId") as HiddenField);
                    DropDownList ddlVaccineName = (grdPatientRecords.Items[u].FindControl("ddlVaccineName") as DropDownList);
                    TextBox txtVaccinationAmount = (grdPatientRecords.Items[u].FindControl("txtVaccinationAmount") as TextBox);
                    DropDownList ddlPayStatus = (grdPatientRecords.Items[u].FindControl("ddlPayStatus") as DropDownList);
                    DropDownList ddlDoseNumber = (grdPatientRecords.Items[u].FindControl("ddlDoseNumber") as DropDownList);

                    dtCurrentTable.Rows[u]["PatientVaccineId"] = PatientVaccineId.Value;
                    dtCurrentTable.Rows[u]["ddlVaccineName"] = ddlVaccineName.SelectedValue;
                    dtCurrentTable.Rows[u]["txtVaccinationAmount"] = txtVaccinationAmount.Text;
                    dtCurrentTable.Rows[u]["ddlPayStatus"] = ddlPayStatus.SelectedValue;
                    dtCurrentTable.Rows[u]["ddlDoseNumber"] = ddlDoseNumber.SelectedValue;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                grdPatientRecords.DataSource = dtCurrentTable;
                grdPatientRecords.DataBind();
            }
        }
        else
        {
            if (grdPatientRecords.Items.Count > 0)
            {
                DataTable dt = new DataTable();
                DataRow dr = null;

                for (int u = 0; u <= grdPatientRecords.Items.Count - 1; u++)
                {
                    dt.Columns.Add(new DataColumn("PatientVaccineId", typeof(string)));
                    dt.Columns.Add(new DataColumn("ddlVaccineName", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtVaccinationAmount", typeof(string)));
                    dt.Columns.Add(new DataColumn("ddlPayStatus", typeof(string)));
                    dt.Columns.Add(new DataColumn("ddlDoseNumber", typeof(string)));
                    dr = dt.NewRow();

                    HiddenField PatientVaccineId = (grdPatientRecords.Items[u].FindControl("PatientVaccineId") as HiddenField);
                    DropDownList ddlVaccineName = (grdPatientRecords.Items[u].FindControl("ddlVaccineName") as DropDownList);
                    TextBox txtVaccinationAmount = (grdPatientRecords.Items[u].FindControl("txtVaccinationAmount") as TextBox);
                    DropDownList ddlPayStatus = (grdPatientRecords.Items[u].FindControl("ddlPayStatus") as DropDownList);
                    DropDownList ddlDoseNumber = (grdPatientRecords.Items[u].FindControl("ddlDoseNumber") as DropDownList);

                    dr["PatientVaccineId"] = PatientVaccineId.Value;
                    dr["ddlVaccineName"] = ddlVaccineName.SelectedValue;
                    dr["txtVaccinationAmount"] = txtVaccinationAmount.Text;
                    dr["ddlPayStatus"] = ddlPayStatus.SelectedValue;
                    dr["ddlDoseNumber"] = ddlDoseNumber.SelectedValue;

                }
                dt.Rows.Add(dr);
                ViewState["CurrentTable"] = dt;

                DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
                DataRow drCurrentRow = null;

                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                    {
                        drCurrentRow = dtCurrentTable.NewRow();
                        HiddenField PatientVaccineId = (grdPatientRecords.Items[u].FindControl("PatientVaccineId") as HiddenField);
                        DropDownList ddlVaccineName = (grdPatientRecords.Items[u].FindControl("ddlVaccineName") as DropDownList);
                        TextBox txtVaccinationAmount = (grdPatientRecords.Items[u].FindControl("txtVaccinationAmount") as TextBox);
                        DropDownList ddlPayStatus = (grdPatientRecords.Items[u].FindControl("ddlPayStatus") as DropDownList);
                        DropDownList ddlDoseNumber = (grdPatientRecords.Items[u].FindControl("ddlDoseNumber") as DropDownList);

                        dtCurrentTable.Rows[u]["PatientVaccineId"] = PatientVaccineId.Value;
                        dtCurrentTable.Rows[u]["ddlVaccineName"] = ddlVaccineName.SelectedValue;
                        dtCurrentTable.Rows[u]["txtVaccinationAmount"] = txtVaccinationAmount.Text;
                        dtCurrentTable.Rows[u]["ddlPayStatus"] = ddlPayStatus.SelectedValue;
                        dtCurrentTable.Rows[u]["ddlDoseNumber"] = ddlDoseNumber.SelectedValue;
                    }
                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["CurrentTable"] = dtCurrentTable;

                    grdPatientRecords.DataSource = dtCurrentTable;
                    grdPatientRecords.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }
        }
        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int u = 0; u <= dt.Rows.Count - 1; u++)
                {
                    HiddenField PatientVaccineId = (grdPatientRecords.Items[u].FindControl("PatientVaccineId") as HiddenField);
                    DropDownList ddlVaccineName = (grdPatientRecords.Items[u].FindControl("ddlVaccineName") as DropDownList);
                    TextBox txtVaccinationAmount = (grdPatientRecords.Items[u].FindControl("txtVaccinationAmount") as TextBox);
                    DropDownList ddlPayStatus = (grdPatientRecords.Items[u].FindControl("ddlPayStatus") as DropDownList);
                    DropDownList ddlDoseNumber = (grdPatientRecords.Items[u].FindControl("ddlDoseNumber") as DropDownList);

                    if (u < dt.Rows.Count - 1)
                    {
                        PatientVaccineId.Value = dt.Rows[u]["PatientVaccineId"].ToString();
                        ddlVaccineName.SelectedValue = dt.Rows[u]["ddlVaccineName"].ToString();
                        txtVaccinationAmount.Text = dt.Rows[u]["txtVaccinationAmount"].ToString();
                        ddlPayStatus.SelectedValue = dt.Rows[u]["ddlPayStatus"].ToString();
                        ddlDoseNumber.SelectedValue = dt.Rows[u]["ddlDoseNumber"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }


    protected void AddPatientVaccination(int? PatId, int? PatVId)
    {
        //try
        //{
        foreach (ListViewItem lv in grdPatientRecords.Items)
        {
            DropDownList ddlVaccineName = (lv.FindControl("ddlVaccineName") as DropDownList);
            TextBox txtVaccinationAmount = (lv.FindControl("txtVaccinationAmount") as TextBox);
            DropDownList ddlPayStatus = (lv.FindControl("ddlPayStatus") as DropDownList);
            DropDownList ddlDoseNumber = (lv.FindControl("ddlDoseNumber") as DropDownList);


            if (!string.IsNullOrEmpty(ddlVaccineName.Text) && !string.IsNullOrEmpty(txtVaccinationAmount.Text))
            {

                var stu = (from u in db.Patients
                           where u.PatientId == PatId
                           select u).SingleOrDefault();
                if (stu != null)
                {
                    //Update Patient Vaccinations table
                    var fup = (from u in db.PatientVaccinations
                               where u.PatientId == PatId && u.PatientVisitRecordId == PatVId
                               && u.VaccinationNameId == Convert.ToInt32(ddlVaccineName.SelectedValue)
                               orderby u.PatientVaccineId descending
                               select u).SingleOrDefault();
                    if (fup != null)
                    {
                        if (!string.IsNullOrEmpty(ddlPayStatus.SelectedValue))
                            fup.PaymentStatus = ddlPayStatus.SelectedValue;
                        if (!string.IsNullOrEmpty(ddlVaccineName.SelectedValue))
                            fup.PatientVaccineId = Convert.ToInt32(ddlVaccineName.SelectedValue);
                        if (!string.IsNullOrEmpty(txtVaccinationAmount.Text))
                            fup.VaccinePrice = Convert.ToDecimal(txtVaccinationAmount.Text);
                        if (!string.IsNullOrEmpty(ddlDoseNumber.SelectedValue))
                            fup.DoseNumber = ddlDoseNumber.SelectedValue;
                        if(!string.IsNullOrEmpty(txtNurseRemark.Text))
                        {
                            fup.NurseRemark = txtNurseRemark.Text;
                        }

                        //save to db
                        db.SubmitChanges();
                    }

                }

            }
            else
            {

            }
        }
        //}
        //catch (Exception ex)
        //{


        //}
    }

    protected void getPatientVaccinationData(int? PatId, int? PatVId)
    {
        var stu = (from u in db.PatientVaccinations
                   join ps in db.Patients on u.PatientId equals ps.PatientId
                   where u.PatientId == ps.PatientId && ps.PatientId == PatId
                   && u.PatientVisitRecordId == PatVId
                   && u.PatientVisitRecordId == u.PatientVisitRecordId
                   select new
                   {
                       u.PaymentStatus,
                       u.VaccinationNameId,
                       u.VaccineAdministeredBy,
                       u.VaccineDate,
                       PatientVisitationId = u.PatientVisitRecordId,
                       u.VaccineTime,
                       u.VaccinePrice,
                       u.PatientCategoryId,
                       u.PatientId,
                       u.PatientVaccineId,
                       u.PhcFacility,
                       u.State,
                       u.LGA
                   }).Distinct().ToList();
        if (stu.Count() > 0)
        {
            grdPatientRecords.DataSource = stu;
            grdPatientRecords.DataBind();

            foreach (ListViewItem lv in grdPatientRecords.Items)
            {
                HiddenField PatientVaccineId = (lv.FindControl("PatientVaccineId") as HiddenField);
                DropDownList ddlVaccineName = (lv.FindControl("ddlVaccineName") as DropDownList);
                TextBox txtVaccinationAmount = (lv.FindControl("txtVaccinationAmount") as TextBox);
                DropDownList ddlPayStatus = (lv.FindControl("ddlPayStatus") as DropDownList);
                DropDownList ddlDoseNumber = (lv.FindControl("ddlDoseNumber") as DropDownList);

                var vac = from i in db.Vaccination1s
                          select new
                          {
                              i.VaccinationId,
                              i.VaccinationName
                          };
                if (vac.Count() > 0)
                {
                    ddlVaccineName.DataSource = vac;
                    ddlVaccineName.DataTextField = "VaccinationName";
                    ddlVaccineName.DataValueField = "VaccinationId";
                    ddlVaccineName.DataBind();
                    ddlVaccineName.Items.Insert(0, "Select Vaccine");
                }

                if (!string.IsNullOrEmpty(PatientVaccineId.Value))
                {
                    var std = (from u in db.PatientVaccinations
                               join ps in db.Patients on u.PatientId equals ps.PatientId
                               where u.PatientId == ps.PatientId && ps.PatientId == PatId
                               && u.PatientVisitRecordId == PatVId
                               && u.PatientVaccineId == Convert.ToInt32(PatientVaccineId.Value)
                               select new
                               {
                                   u.PatientCategoryId,
                                   u.DoseNumber,
                                   u.VaccineAdministeredBy,
                                   u.PaymentStatus,
                                   PatientVisitationId = u.PatientVisitRecordId,
                                   u.VaccinationNameId,
                                   u.VaccineDate,
                                   u.VaccinePrice,
                                   u.VaccineTime,
                                   u.PatientId,
                                   u.PatientVaccineId,
                                   u.PhcFacility,
                                   u.State,
                                   u.LGA
                               }).SingleOrDefault();
                    if (std != null)
                    {
                        ddlVaccineName.SelectedValue = Convert.ToString(std.VaccinationNameId);
                        txtVaccinationAmount.Text = Convert.ToString(std.VaccinePrice);
                        ddlPayStatus.SelectedValue = std.PaymentStatus;
                        ddlDoseNumber.SelectedValue = std.DoseNumber;
                    }
                    if (std.PatientVaccineId > 0)
                       // ddlVaccineName.Enabled = false;
                    ddlVaccineName.BackColor = System.Drawing.Color.White;
                    ddlVaccineName.CssClass = "form-control";

                    if (std.VaccinePrice > 0)
                        txtVaccinationAmount.Enabled = false;
                    txtVaccinationAmount.BackColor = System.Drawing.Color.White;
                    txtVaccinationAmount.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.PaymentStatus))
                        ddlPayStatus.Enabled = false;
                    ddlPayStatus.BackColor = System.Drawing.Color.White;
                    ddlPayStatus.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.DoseNumber))
                       // ddlDoseNumber.Enabled = false;
                    ddlDoseNumber.BackColor = System.Drawing.Color.White;
                    ddlDoseNumber.CssClass = "form-control";

                }
            }

            //AddNewRowToGrid();
        }

    }
}