using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_AntenatalCardFormuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    private int StaffId, count = 0;
    HttpCookie CookieValue = HttpContext.Current.Request.Cookies["UserInfo"];

    protected void Page_Load(object sender, EventArgs e)
    {
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];
            if (!string.IsNullOrEmpty(CookieValue.Values["StaffId"]))
                StaffId = Convert.ToInt32(CookieValue.Values["StaffId"]);

            if (!IsPostBack)
            {
                getdata();
            }
        }
        else
        {
            Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
        }
    }
    protected void getdata()
    {
        try
        {
            var a = (from i in db.Staffs
                     select new
                     {
                         i.StaffID,
                         FullName = i.FirstName + " " + i.LastName,
                     }).ToList();
            if (a != null)
            {
                ddlStaffName.DataSource = a;
                ddlStaffName.DataTextField = "FullName";
                ddlStaffName.DataValueField = "StaffID";
                ddlStaffName.DataBind();
                ddlStaffName.Items.Insert(0, "Select Nurse");
                ddlStaffName.SelectedValue = StaffId.ToString();
            }

            var doc = (from i in db.Staffs
                       where i.StaffCatID == 1//Doctor.
                       select new
                       {
                           i.StaffID,
                           FullName = i.FirstName + " " + i.LastName,
                       }).ToList();
            if (doc != null)
            {
                ddlDocName.DataSource = doc;
                ddlDocName.DataTextField = "FullName";
                ddlDocName.DataValueField = "StaffID";
                ddlDocName.DataBind();
                ddlDocName.Items.Insert(0, "Select Doctor");
            }

            if (!string.IsNullOrEmpty(this.Page.Request["id"]) && !string.IsNullOrEmpty(this.Page.Request["Section"]))
            {
                //User has inserted the first section.
                if (this.Page.Request["Section"] == "FollowUp")
                {
                    //Hide the first section (Primary Assessment) and show the followUp section ONLY.
                    hidePrimaryAsstSection.Visible = false;
                    hideSubAsstSection.Visible = true;
                    hideSubmitAllBtn.Visible = true;
                }

                SetInitialRow();
                SetInitialLabourRow();
            }
            else
            {
                if (this.Page.Request["id"] != null)
                {
                    //Coming to modify record, make all controls visible to the user.
                    hidePrimaryAsstSection.Visible = true;
                    hideSubAsstSection.Visible = true;
                    hideSubmitAllBtn.Visible = true;

                    int id = Convert.ToInt32(this.Page.Request["id"]);

                    if (id > 0)
                    {
                        pullBackRecord(id);
                        pullBackLabourRecord(id);
                        pullBackDeliveryRecord(id);
                    }
                }
                else
                {
                    //Fresh insert.
                    hidePrimaryAsstSection.Visible = true;
                    hideSubAsstSection.Visible = false;
                    hideSubmitAllBtn.Visible = false;
                }

                SetInitialRow();
                SetInitialLabourRow();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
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
        return sname;
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        //Primary Assessment Section. To be done the first time patient comes for Antenatal.
        if (SubmitButton.Text == "Register & Continue")
        {
            try
            {
                if (!string.IsNullOrEmpty(hfSearchId.Value))
                {
                    int PatId = Convert.ToInt32(hfSearchId.Value);

                    //Pick patient last visitationid at this point.
                    var patVisit = (from i in db.PatientVisitRecords
                                    where i.PatientId == PatId
                                    orderby i.PatientVisitRecordId descending
                                    select i).ToList().Take(1).SingleOrDefault();

                    if (patVisit != null)
                    {
                        tblAntenatal lc = new tblAntenatal();
                        lc.PatientId = Convert.ToInt32(hfSearchId.Value);
                        lc.VisitationId = patVisit.PatientVisitRecordId;
                        lc.Examiner = Convert.ToInt32(StaffId);
                        lc.Bleeding = txtBleeding.Text;
                        lc.Discharge = txtDischarge.Text;
                        lc.UrinarySymptoms = txtUrinarySymptoms.Text;
                        lc.AnkleSwelling = txtSwellingAnkles.Text;
                        lc.OtherSymptoms = txtOtherSymptoms.Text;
                        lc.Details = txtDetails.Text;
                        lc.GeneralCondition = txtGenCondition.Text;
                        lc.Oedema = txtOedema.Text;
                        lc.Anaemia = txtAnaemia.Text;
                        lc.RespiratorySystem = txtRespSystem.Text;
                        lc.CardioVascular = txtCardioSystem.Text;
                        lc.Abdomen = txtAbdomen.Text;
                        lc.Spleen = txtSpleen.Text;
                        lc.Liver = txtLiver.Text;
                        lc.VaginaExamination = txtVaginaExam.Text;
                        lc.OtherAbnormalities = txtOtherAbnorm.Text;
                        lc.Height = txtHeight.Text;
                        lc.Weight = txtWeight.Text;
                        lc.BP = txtBP.Text;
                        lc.Urine = txtUrine.Text;
                        lc.BreastNipples = txtBreastNipple.Text;
                        lc.Hb = txtHB.Text;
                        lc.Genotype = txtGenotype.Text;
                        lc.Kahn = txtKahn.Text;
                        lc.GroupRh = txtGroupRh.Text;
                        lc.ChestXRay = txtChestXRay.Text;
                        lc.Comments = txtComments.Text;
                        lc.SpecialInstRegardingPuerp = txtSpecInstr.Text;
                        lc.AntenatalStatus = "Ongoing";//After Delivery, Status Must Be Set to Completed.
                        lc.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
                        lc.CreatedBy = Convert.ToInt32(StaffId);

                        var q = (from w in db.tblAntenatals
                                 where w.PatientId == lc.PatientId
                                 && w.AntenatalStatus == "Ongoing"
                                 select w).SingleOrDefault();
                        if (q == null)
                        {
                            db.tblAntenatals.InsertOnSubmit(lc);
                            db.SubmitChanges();

                            if (lc.AntenatalId > 0)
                            {
                                string Message = "Antenatal form was successfully created, you will be redirected away from this page.";
                                string redirectURL = "/InPatientV/AntenatalCardForm.aspx?id=" + lc.AntenatalId + "&Section=FollowUp";
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='" + redirectURL + "';</script>");
                            }
                            else
                            {
                                MessageLabel.Text = "Unable to create antenatal record for this patient. Please ensure the patient name was selected and all necessary fields entered correctly.";
                                MessageLabel.Focus();
                            }
                        }
                        else
                        {
                            MessageLabel.Text = txtSearch.Text + " has an active antenatal record with us. Please set the active antenatal record to completed, so you can start a new antenatal with this patient. Thank you.";
                            MessageLabel.Focus();
                        }
                    }
                    else
                    {
                        MessageLabel.Text = "Consulation record does not exist for the selected Patient. Hence, you cannot submit this record.";
                        MessageLabel.Focus();
                    }
                }
                else
                {
                    MessageLabel.Text = "You need to search Patient by name or file number, then select from the list of record.";
                    MessageLabel.Focus();
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtSearch.Text + " antenatal record into the database, please try again.";
                MessageLabel.Focus();
            }
        }
    }

    protected string getDate(DateTime? dt)
    {
        string dat = string.Empty;

        if (dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("yyyy-MM-dd");
        }

        return dat;
    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

        //Check if Patient Visitation Record Exist. Record can only be submitted for Patient with at least 1 visitation record.
        int PatId = 0;

        if (!string.IsNullOrEmpty(hfSearchId.Value))
            PatId = Convert.ToInt32(hfSearchId.Value);

        //Pick patient last visitationid at this point.
        var patVisit = (from i in db.PatientVisitRecords
                        where i.PatientId == PatId
                        orderby i.PatientVisitRecordId descending
                        select i).ToList().Take(1).SingleOrDefault();

        if (patVisit == null)
        {
            MessageLabel.Text = txtSearch.Text + " does not have any consultation record on the system. Hence, antenatal form cannot be submitted.";
            MessageLabel.Focus();
            txtSearch.Text = string.Empty;
            hfSearchId.Value = string.Empty;
        }
        else
        {
            //Pull Patient Current Antenatal Record.
            var ant = (from i in db.tblAntenatals
                       where i.PatientId == PatId
                       && i.AntenatalStatus == "Ongoing"
                       select i).ToList().SingleOrDefault();

            if (ant != null)
            {
                //Redirect to this page using the current antenantal record.
                Response.Redirect("/InPatientV/AntenatalCardForm.aspx?id=" + ant.AntenatalId);
            }
        }
    }

    protected void pullBackRecord(int? id)
    {
        var o = (from i in db.tblAntenatals
                 where i.AntenatalId == id
                 select i).SingleOrDefault();
        if (o != null)
        {
            //Primary Assessment.
            ddlAntenatalStatus.SelectedValue = o.AntenatalStatus;
            txtSearch.Text = getPatientName(o.PatientId);
            hfSearchId.Value = Convert.ToString(o.PatientId);
            ddlStaffName.SelectedValue = Convert.ToString(o.CreatedBy);
            txtBleeding.Text = o.Bleeding;
            txtDischarge.Text = o.Discharge;
            txtUrinarySymptoms.Text = o.UrinarySymptoms;
            txtSwellingAnkles.Text = o.AnkleSwelling;
            txtOtherSymptoms.Text = o.OtherSymptoms;
            txtDetails.Text = o.Details;
            txtGenCondition.Text = o.GeneralCondition;
            txtOedema.Text = o.Oedema;
            txtAnaemia.Text = o.Anaemia;
            txtRespSystem.Text = o.RespiratorySystem;
            txtCardioSystem.Text = o.CardioVascular;
            txtAbdomen.Text = o.Abdomen;
            txtSpleen.Text = o.Spleen;
            txtLiver.Text = o.Liver;
            txtVaginaExam.Text = o.VaginaExamination;
            txtOtherAbnorm.Text = o.OtherAbnormalities;
            txtHeight.Text = o.Height;
            txtWeight.Text = o.Weight;
            txtBP.Text = o.BP;
            txtUrine.Text = o.Urine;
            txtBreastNipple.Text = o.BreastNipples;
            txtHB.Text = o.Hb;
            txtGenotype.Text = o.Genotype;
            txtKahn.Text = o.Kahn;
            txtGroupRh.Text = o.GroupRh;
            txtChestXRay.Text = o.ChestXRay;
            txtComments.Text = o.Comments;
            txtSpecInstr.Text = o.SpecialInstRegardingPuerp;

            //Assessment & Follow-Up Visits.
            txtAssessment.Text = o.Assessment;
            txtHBGenotype.Text = o.HBGenotype;
            txtChestXRayAction.Text = o.ChestRayAction;
            txtRhesusAction.Text = o.RhesusAction;
            txtKahnAction.Text = o.KahnAction;
            txtAntiMalTherapy.Text = o.AntiMalSpecTherapy;
            txtDeliveryForeCast.Text = o.ForeCastAboutDelivery;

            //FollowUpVisit Starts Here.
            var fllw = (from i in db.tblAntenatalFollowUpVisits
                        where i.AntenatalId == id
                        select new
                        {
                            i.FollowUpVisitId,
                            i.PatientVisitationId,
                            Date = getDate(i.VisitDate),
                            i.HeightOfFundus,
                            i.PresentationPosition,
                            i.RelationToBrimPart,
                            i.FoetalHeart,
                            i.Urine,
                            i.BP,
                            i.Weight,
                            i.HB,
                            i.Oedema,
                            i.Remarks,
                            i.ReturnDesc
                        }).ToList();

            if (fllw.Count() > 0)
            {
                grdSiblingRecords.Visible = true;
                grdSiblingRecords.DataSource = fllw;
                grdSiblingRecords.DataBind();
            }

            SubmitButton.Text = "Edit";
            txtSearch.Enabled = false;
            txtSearch.BackColor = Color.White;
            txtSearch.CssClass = "form-control";

            ddlStaffName.Enabled = false;
            ddlStaffName.BackColor = Color.White;
            ddlStaffName.CssClass = "form-control";

            SubmitButton.Visible = false;

            if (o.AntenatalStatus != "Ongoing")
            {
                btnSubmitAll.Visible = false;
                hideSubmitAllBtn.Visible = false;
            }
        }
        else
        {
            MessageLabel.Text = "Antenatal record is not found.";
            MessageLabel.Focus();
        }
    }

    protected void pullBackDeliveryRecord(int? antId)
    {
        //Check if Record Already Exist.
        var patDelivChk = (from w in db.tblAntenatalLabourDeliveries
                           where w.AntenatalId == antId
                           select w).SingleOrDefault();
        if (patDelivChk != null)
        {
            hideLabourRecordSection.Visible = true;
            lblShowHideText.InnerText = "Hide Labour Section";

            ddlDocName.SelectedValue = Convert.ToString(patDelivChk.DoctorId);
            txtDurationFirstStage.Text = patDelivChk.DurationOf1stStage;
            txtDurationSecStage.Text = patDelivChk.DurationOf2ndStage;
            txtLaceration.Text = patDelivChk.Laceration;
            txtEpistomy.Text = patDelivChk.Episitomy;
            txtSuture.Text = patDelivChk.Suture;
            txtDeliveryNote.Text = patDelivChk.Note;
            txtDelivMethod.Text = patDelivChk.MtdOfDeliveryPlacent;
            txtPlacentaExam.Text = patDelivChk.PlacentExam;
            txtBloodLoss.Text = patDelivChk.BloodLoss;
            txtDrugUsed.Text = patDelivChk.DrugUse;
            txtInfant.Text = patDelivChk.Infant;
            txtChildWeight.Text = patDelivChk.BirthWeight;
            ddlGender.SelectedValue = patDelivChk.Gender;
            txtChildLength.Text = patDelivChk.Length;
            txtSHC.Text = patDelivChk.SHC;
            txtHC.Text = patDelivChk.HC;
            txtCRL.Text = patDelivChk.CRL;
            txtAPGARMin.Text = patDelivChk.ApgarMin;
            txtResuscitation.Text = patDelivChk.Resuscitation;
            if (patDelivChk.DateDelivered != null)
                txtDateDelivered.Text = Convert.ToDateTime(patDelivChk.DateDelivered).ToString("yyyy-MM-dd");
            txtTimeDelivered.Text = patDelivChk.TimeDelivered;
            txtDeformity.Text = patDelivChk.Deformity;
            txtDeformityExplained.Text = patDelivChk.DeformityExplained;
        }
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("PatientVisitationId", typeof(string)));
        dt.Columns.Add(new DataColumn("Date", typeof(string)));
        dt.Columns.Add(new DataColumn("HeightOfFundus", typeof(string)));
        dt.Columns.Add(new DataColumn("PresentationPosition", typeof(string)));
        dt.Columns.Add(new DataColumn("RelationToBrimPart", typeof(string)));
        dt.Columns.Add(new DataColumn("FoetalHeart", typeof(string)));
        dt.Columns.Add(new DataColumn("Urine", typeof(string)));
        dt.Columns.Add(new DataColumn("BP", typeof(string)));
        dt.Columns.Add(new DataColumn("Weight", typeof(string)));
        dt.Columns.Add(new DataColumn("HB", typeof(string)));
        dt.Columns.Add(new DataColumn("Oedema", typeof(string)));
        dt.Columns.Add(new DataColumn("Remarks", typeof(string)));
        dt.Columns.Add(new DataColumn("ReturnDesc", typeof(string)));
        dr = dt.NewRow();

        dr["PatientVisitationId"] = string.Empty;
        dr["Date"] = string.Empty;
        dr["HeightOfFundus"] = string.Empty;
        dr["PresentationPosition"] = string.Empty;
        dr["RelationToBrimPart"] = string.Empty;
        dr["FoetalHeart"] = string.Empty;
        dr["Urine"] = string.Empty;
        dr["BP"] = string.Empty;
        dr["Weight"] = string.Empty;
        dr["HB"] = string.Empty;
        dr["Oedema"] = string.Empty;
        dr["Remarks"] = string.Empty;
        dr["ReturnDesc"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        lvNewRecord.DataSource = dt;
        lvNewRecord.DataBind();
        hideGrid.Visible = true;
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
                    TextBox Date = (lvNewRecord.Items[u].FindControl("Date") as TextBox);
                    TextBox HeightOfFundus = (lvNewRecord.Items[u].FindControl("HeightOfFundus") as TextBox);
                    TextBox PresentationPosition = (lvNewRecord.Items[u].FindControl("PresentationPosition") as TextBox);
                    TextBox RelationToBrimPart = (lvNewRecord.Items[u].FindControl("RelationToBrimPart") as TextBox);
                    TextBox FoetalHeart = (lvNewRecord.Items[u].FindControl("FoetalHeart") as TextBox);
                    TextBox Urine = (lvNewRecord.Items[u].FindControl("Urine") as TextBox);
                    TextBox BP = (lvNewRecord.Items[u].FindControl("BP") as TextBox);
                    TextBox Weight = (lvNewRecord.Items[u].FindControl("Weight") as TextBox);
                    TextBox HB = (lvNewRecord.Items[u].FindControl("HB") as TextBox);
                    TextBox Oedema = (lvNewRecord.Items[u].FindControl("Oedema") as TextBox);
                    TextBox Remarks = (lvNewRecord.Items[u].FindControl("Remarks") as TextBox);
                    TextBox ReturnDesc = (lvNewRecord.Items[u].FindControl("ReturnDesc") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        Date.Text = dt.Rows[u]["Date"].ToString();
                        HeightOfFundus.Text = dt.Rows[u]["HeightOfFundus"].ToString();
                        PresentationPosition.Text = dt.Rows[u]["PresentationPosition"].ToString();
                        RelationToBrimPart.Text = dt.Rows[u]["RelationToBrimPart"].ToString();
                        FoetalHeart.Text = dt.Rows[u]["FoetalHeart"].ToString();
                        Urine.Text = dt.Rows[u]["Urine"].ToString();
                        BP.Text = dt.Rows[u]["BP"].ToString();
                        Weight.Text = dt.Rows[u]["Weight"].ToString();
                        HB.Text = dt.Rows[u]["HB"].ToString();
                        Oedema.Text = dt.Rows[u]["Oedema"].ToString();
                        Remarks.Text = dt.Rows[u]["Remarks"].ToString();
                        ReturnDesc.Text = dt.Rows[u]["ReturnDesc"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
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
                    TextBox Date = (lvNewRecord.Items[u].FindControl("Date") as TextBox);
                    TextBox HeightOfFundus = (lvNewRecord.Items[u].FindControl("HeightOfFundus") as TextBox);
                    TextBox PresentationPosition = (lvNewRecord.Items[u].FindControl("PresentationPosition") as TextBox);
                    TextBox RelationToBrimPart = (lvNewRecord.Items[u].FindControl("RelationToBrimPart") as TextBox);
                    TextBox FoetalHeart = (lvNewRecord.Items[u].FindControl("FoetalHeart") as TextBox);
                    TextBox Urine = (lvNewRecord.Items[u].FindControl("Urine") as TextBox);
                    TextBox BP = (lvNewRecord.Items[u].FindControl("BP") as TextBox);
                    TextBox Weight = (lvNewRecord.Items[u].FindControl("Weight") as TextBox);
                    TextBox HB = (lvNewRecord.Items[u].FindControl("HB") as TextBox);
                    TextBox Oedema = (lvNewRecord.Items[u].FindControl("Oedema") as TextBox);
                    TextBox Remarks = (lvNewRecord.Items[u].FindControl("Remarks") as TextBox);
                    TextBox ReturnDesc = (lvNewRecord.Items[u].FindControl("ReturnDesc") as TextBox);

                    drCurrentRow = dtCurrentTable.NewRow();

                    //Store Previous Row Data to DataTable
                    dtCurrentTable.Rows[u]["Date"] = Date.Text;
                    dtCurrentTable.Rows[u]["HeightOfFundus"] = HeightOfFundus.Text;
                    dtCurrentTable.Rows[u]["PresentationPosition"] = PresentationPosition.Text;
                    dtCurrentTable.Rows[u]["RelationToBrimPart"] = RelationToBrimPart.Text;
                    dtCurrentTable.Rows[u]["FoetalHeart"] = FoetalHeart.Text;
                    dtCurrentTable.Rows[u]["Urine"] = Urine.Text;
                    dtCurrentTable.Rows[u]["BP"] = BP.Text;
                    dtCurrentTable.Rows[u]["Weight"] = Weight.Text;
                    dtCurrentTable.Rows[u]["HB"] = HB.Text;
                    dtCurrentTable.Rows[u]["Oedema"] = Oedema.Text;
                    dtCurrentTable.Rows[u]["Remarks"] = Remarks.Text;
                    dtCurrentTable.Rows[u]["ReturnDesc"] = ReturnDesc.Text;
                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Save Previous Row Data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                lvNewRecord.DataSource = dtCurrentTable;
                lvNewRecord.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    protected void btnSubmitAll_Click(object sender, EventArgs e)
    {
        MessageLabelAsst.Text = string.Empty;

        //Update Primary Assessment Section. Incase anything was modified at this point.
        if (this.Page.Request["id"] != null)
        {
            int anttalId = Convert.ToInt32(this.Page.Request["id"]);

            var lc = (from w in db.tblAntenatals
                      where w.AntenatalId == anttalId
                      && w.AntenatalStatus == "Ongoing"
                      select w).SingleOrDefault();
            if (lc != null)
            {
                if (this.Page.Request["Section"] == null)//When it is followup, these parts are not accessible, hence there's no point updating the values now. Because updating the values at this point will reset the fields to blank, since they are not visible and values are no longer present.
                {
                    lc.Bleeding = txtBleeding.Text;
                    lc.Discharge = txtDischarge.Text;
                    lc.UrinarySymptoms = txtUrinarySymptoms.Text;
                    lc.AnkleSwelling = txtSwellingAnkles.Text;
                    lc.OtherSymptoms = txtOtherSymptoms.Text;
                    lc.Details = txtDetails.Text;
                    lc.GeneralCondition = txtGenCondition.Text;
                    lc.Oedema = txtOedema.Text;
                    lc.Anaemia = txtAnaemia.Text;
                    lc.RespiratorySystem = txtRespSystem.Text;
                    lc.CardioVascular = txtCardioSystem.Text;
                    lc.Abdomen = txtAbdomen.Text;
                    lc.Spleen = txtSpleen.Text;
                    lc.Liver = txtLiver.Text;
                    lc.VaginaExamination = txtVaginaExam.Text;
                    lc.OtherAbnormalities = txtOtherAbnorm.Text;
                    lc.Height = txtHeight.Text;
                    lc.Weight = txtWeight.Text;
                    lc.BP = txtBP.Text;
                    lc.Urine = txtUrine.Text;
                    lc.BreastNipples = txtBreastNipple.Text;
                    lc.Hb = txtHB.Text;
                    lc.Genotype = txtGenotype.Text;
                    lc.Kahn = txtKahn.Text;
                    lc.GroupRh = txtGroupRh.Text;
                    lc.ChestXRay = txtChestXRay.Text;
                    lc.Comments = txtComments.Text;
                    lc.SpecialInstRegardingPuerp = txtSpecInstr.Text;
                }

                //Bottom Assessment Starts Here.
                lc.Assessment = txtAssessment.Text;
                lc.HBGenotype = txtHBGenotype.Text;
                lc.ChestRayAction = txtChestXRayAction.Text;
                lc.RhesusAction = txtRhesusAction.Text;
                lc.KahnAction = txtKahnAction.Text;
                lc.AntiMalSpecTherapy = txtAntiMalTherapy.Text;
                lc.ForeCastAboutDelivery = txtDeliveryForeCast.Text;
                lc.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
                lc.ModifiedBy = Convert.ToInt32(StaffId);

                db.SubmitChanges();

                //Now insert or Update FollowUp Record ListView Record.
                if (grdSiblingRecords.Items.Count() > 0)
                {
                    //Previous Record Exist, Update.
                    updateInsertFlwUpVisit(anttalId, "Update");
                }

                if (lvNewRecord.Items.Count() > 0)
                {
                    //New Record Exist, Insert.
                    updateInsertFlwUpVisit(anttalId, "Insert");
                }

                //Check if Labour Record Was Selected.
                if (hideLabourRecordSection.Visible)
                {
                    int AntLaborId = 0, PatVisitId = 0;

                    //Check if Record Already Exist.
                    var patLabr = (from w in db.tblAntenatalLabours
                                   where w.AntenatalId == anttalId
                                   select w).SingleOrDefault();
                    if (patLabr != null)
                    {
                        AntLaborId = patLabr.AntenatalLabourId;
                        PatVisitId = Convert.ToInt32(patLabr.PatientVisitationId);

                        patLabr.LabourDate = Convert.ToDateTime(txtLabourDate.Text);
                        patLabr.TimeOfLabourOnset = txtLabourOnsetTimeOfLabour.Text;
                        patLabr.TimeMembraneRupture = txtLabourMembraneRupture.Text;
                        patLabr.Pulse = txtLabourPulse.Text;
                        patLabr.Temp = txtLabourTemp.Text;
                        patLabr.BP = txtLabourBP.Text;
                        patLabr.Urinalysis = txtLabourUrinalysis.Text;
                        patLabr.AlbumirinActSugar = txtLabourAcetoneSugar.Text;
                        patLabr.Presenttion = txtLabourPresentation.Text;
                        patLabr.Position = txtLabourPos.Text;
                        patLabr.Engagement = txtLabourEngagement.Text;
                        patLabr.InitialVaginaExamination = txtLabourInitVaginaExam.Text;
                        patLabr.Notes = txtLabourNotes.Text;
                        patLabr.ModifiedBy = StaffId;
                        patLabr.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;

                        db.SubmitChanges();
                    }
                    else
                    {
                        if (txtLabourDate.Text != "")
                        {
                            tblAntenatalLabour antLab = new tblAntenatalLabour();
                            antLab.AntenatalId = anttalId;
                            antLab.PatientVisitationId = lc.VisitationId;
                            antLab.PatientId = lc.PatientId;
                            antLab.LabourDate = Convert.ToDateTime(txtLabourDate.Text);
                            antLab.TimeOfLabourOnset = txtLabourOnsetTimeOfLabour.Text;
                            antLab.TimeMembraneRupture = txtLabourMembraneRupture.Text;
                            antLab.Pulse = txtLabourPulse.Text;
                            antLab.Temp = txtLabourTemp.Text;
                            antLab.BP = txtLabourBP.Text;
                            antLab.Urinalysis = txtLabourUrinalysis.Text;
                            antLab.AlbumirinActSugar = txtLabourAcetoneSugar.Text;
                            antLab.Presenttion = txtLabourPresentation.Text;
                            antLab.Position = txtLabourPos.Text;
                            antLab.Engagement = txtLabourEngagement.Text;
                            antLab.InitialVaginaExamination = txtLabourInitVaginaExam.Text;
                            antLab.Notes = txtLabourNotes.Text;
                            antLab.CreatedBy = StaffId;
                            antLab.CreatedDate = DateTime.UtcNow.AddHours(1).Date;

                            db.tblAntenatalLabours.InsertOnSubmit(antLab);
                            db.SubmitChanges();

                            if (antLab.AntenatalLabourId > 0)
                            {
                                AntLaborId = antLab.AntenatalLabourId;
                                PatVisitId = Convert.ToInt32(antLab.PatientVisitationId);
                            }
                        }
                    }

                    //Update Labour Tabular Examination.
                    foreach (ListViewItem lv in lvLabourTablePullBack.Items)
                    {
                        HiddenField AntenatalLabDetId = (HiddenField)lv.FindControl("AntenatalLabourDetailId");
                        TextBox Date = (TextBox)lv.FindControl("Date");
                        TextBox Time = (TextBox)lv.FindControl("Time");
                        TextBox FH = (TextBox)lv.FindControl("FH");
                        TextBox T = (TextBox)lv.FindControl("T");
                        TextBox P = (TextBox)lv.FindControl("P");
                        TextBox BP = (TextBox)lv.FindControl("BP");
                        TextBox Urine = (TextBox)lv.FindControl("Urine");
                        TextBox FregOfCont = (TextBox)lv.FindControl("FregOfCont");
                        TextBox Note = (TextBox)lv.FindControl("Note");

                        DateTime labourDate = DateTime.UtcNow.AddHours(1).Date;
                        if (Date.Text != "")
                            labourDate = Convert.ToDateTime(Date.Text);

                        int pkId = 0;
                        if (!string.IsNullOrEmpty(AntenatalLabDetId.Value))
                            pkId = Convert.ToInt32(AntenatalLabDetId.Value);

                        //Check if Record Already Exist.
                        var patLabrDet = (from w in db.tblAntenatalLabourDetails
                                          where w.AntenatalId == anttalId
                                          && w.AntenatalLabourDetailId == pkId
                                          select w).SingleOrDefault();
                        if (patLabrDet != null)
                        {
                            if (txtLabourDate.Text != "")
                                patLabrDet.LabourDate = labourDate;
                            patLabrDet.LabourTime = Time.Text;
                            patLabrDet.LabourFH = FH.Text;
                            patLabrDet.LabourT = T.Text;
                            patLabrDet.LabourP = P.Text;
                            patLabrDet.LabourBP = BP.Text;
                            patLabrDet.LabourUrine = Urine.Text;
                            patLabrDet.LabourFregOfCont = FregOfCont.Text;
                            patLabrDet.LabourNote = Note.Text;
                            patLabrDet.ModifiedBy = StaffId;
                            patLabrDet.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
                            db.SubmitChanges();
                        }
                    }

                    //Insert Into Labour Tabular Examination.
                    foreach (ListViewItem lv in lvLabourNewRecord.Items)
                    {
                        TextBox Date = (TextBox)lv.FindControl("Date");
                        TextBox Time = (TextBox)lv.FindControl("Time");
                        TextBox FH = (TextBox)lv.FindControl("FH");
                        TextBox T = (TextBox)lv.FindControl("T");
                        TextBox P = (TextBox)lv.FindControl("P");
                        TextBox BP = (TextBox)lv.FindControl("BP");
                        TextBox Urine = (TextBox)lv.FindControl("Urine");
                        TextBox FregOfCont = (TextBox)lv.FindControl("FregOfCont");
                        TextBox Note = (TextBox)lv.FindControl("Note");

                        DateTime labourDate = DateTime.UtcNow.AddHours(1).Date;
                        if (Date.Text != "")
                            labourDate = Convert.ToDateTime(Date.Text);

                        //Check if Record Already Exist.
                        var patLabrDetChk = (from w in db.tblAntenatalLabourDetails
                                             where w.AntenatalId == anttalId
                                             && w.LabourDate == labourDate
                                             && w.LabourTime == Time.Text
                                             select w).SingleOrDefault();
                        if (patLabrDetChk == null)
                        {
                            if (Date.Text != "")
                            {
                                //Insert at this point.
                                tblAntenatalLabourDetail patLabrDet = new tblAntenatalLabourDetail();
                                patLabrDet.AntenatalId = anttalId;
                                patLabrDet.PatientVisitationId = PatVisitId;
                                patLabrDet.AntenatalLabourId = AntLaborId;
                                patLabrDet.PatientId = lc.PatientId;
                                patLabrDet.LabourDate = labourDate;
                                patLabrDet.LabourDate = labourDate;
                                patLabrDet.LabourTime = Time.Text;
                                patLabrDet.LabourFH = FH.Text;
                                patLabrDet.LabourT = T.Text;
                                patLabrDet.LabourP = P.Text;
                                patLabrDet.LabourBP = BP.Text;
                                patLabrDet.LabourUrine = Urine.Text;
                                patLabrDet.LabourFregOfCont = FregOfCont.Text;
                                patLabrDet.LabourNote = Note.Text;
                                patLabrDet.CreatedBy = StaffId;
                                patLabrDet.CreatedDate = DateTime.UtcNow.AddHours(1).Date;

                                db.tblAntenatalLabourDetails.InsertOnSubmit(patLabrDet);
                                db.SubmitChanges();
                            }
                        }
                    }

                    //Check if Record Already Exist.
                    var patDelivChk = (from w in db.tblAntenatalLabourDeliveries
                                       where w.AntenatalId == anttalId
                                       select w).SingleOrDefault();
                    if (patDelivChk == null)
                    {
                        //Insert Delivery Summary Record at this Point.
                        tblAntenatalLabourDelivery delv = new tblAntenatalLabourDelivery();
                        delv.AntenatalId = anttalId;
                        delv.PatientId = lc.PatientId;
                        delv.PatientVisitationId = lc.VisitationId;
                        delv.LabourId = AntLaborId;
                        if (ddlDocName.SelectedItem.Text != "Select Doctor")
                            delv.DoctorId = Convert.ToInt32(ddlDocName.SelectedValue);
                        delv.DurationOf1stStage = txtDurationFirstStage.Text;
                        delv.DurationOf2ndStage = txtDurationSecStage.Text;
                        delv.Laceration = txtLaceration.Text;
                        delv.Episitomy = txtEpistomy.Text;
                        delv.Suture = txtSuture.Text;
                        delv.Note = txtDeliveryNote.Text;
                        delv.MtdOfDeliveryPlacent = txtDelivMethod.Text;
                        delv.PlacentExam = txtPlacentaExam.Text;
                        delv.BloodLoss = txtBloodLoss.Text;
                        delv.DrugUse = txtDrugUsed.Text;
                        delv.Infant = txtInfant.Text;
                        delv.BirthWeight = txtChildWeight.Text;
                        if (ddlGender.SelectedItem.Text != "Select Gender")
                            delv.Gender = ddlGender.SelectedValue;
                        delv.Length = txtChildLength.Text;
                        delv.SHC = txtSHC.Text;
                        delv.HC = txtHC.Text;
                        delv.CRL = txtCRL.Text;
                        delv.ApgarMin = txtAPGARMin.Text;
                        delv.Resuscitation = txtResuscitation.Text;
                        if (txtDateDelivered.Text != "")
                            delv.DateDelivered = Convert.ToDateTime(txtDateDelivered.Text).Date;
                        delv.TimeDelivered = txtTimeDelivered.Text;
                        delv.Deformity = txtDeformity.Text;
                        delv.DeformityExplained = txtDeformityExplained.Text;
                        delv.CreatedBy = StaffId;
                        delv.CreatedDate = DateTime.UtcNow.AddHours(1).Date;

                        db.tblAntenatalLabourDeliveries.InsertOnSubmit(delv);
                        db.SubmitChanges();
                    }
                    else
                    {
                        if (ddlDocName.SelectedItem.Text != "Select Doctor")
                            patDelivChk.DoctorId = Convert.ToInt32(ddlDocName.SelectedValue);
                        patDelivChk.DurationOf1stStage = txtDurationFirstStage.Text;
                        patDelivChk.DurationOf2ndStage = txtDurationSecStage.Text;
                        patDelivChk.Laceration = txtLaceration.Text;
                        patDelivChk.Episitomy = txtEpistomy.Text;
                        patDelivChk.Suture = txtSuture.Text;
                        patDelivChk.Note = txtDeliveryNote.Text;
                        patDelivChk.MtdOfDeliveryPlacent = txtDelivMethod.Text;
                        patDelivChk.PlacentExam = txtPlacentaExam.Text;
                        patDelivChk.BloodLoss = txtBloodLoss.Text;
                        patDelivChk.DrugUse = txtDrugUsed.Text;
                        patDelivChk.Infant = txtInfant.Text;
                        patDelivChk.BirthWeight = txtChildWeight.Text;
                        if (ddlGender.SelectedItem.Text != "Select Gender")
                            patDelivChk.Gender = ddlGender.SelectedValue;
                        patDelivChk.Length = txtChildLength.Text;
                        patDelivChk.SHC = txtSHC.Text;
                        patDelivChk.HC = txtHC.Text;
                        patDelivChk.CRL = txtCRL.Text;
                        patDelivChk.ApgarMin = txtAPGARMin.Text;
                        patDelivChk.Resuscitation = txtResuscitation.Text;
                        if (txtDateDelivered.Text != "")
                            patDelivChk.DateDelivered = Convert.ToDateTime(txtDateDelivered.Text).Date;
                        patDelivChk.TimeDelivered = txtTimeDelivered.Text;
                        patDelivChk.Deformity = txtDeformity.Text;
                        patDelivChk.DeformityExplained = txtDeformityExplained.Text;
                        patDelivChk.ModifiedBy = StaffId;
                        patDelivChk.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;

                        db.SubmitChanges();
                    }

                    //Update Antenatal Delivery Status At This Point.
                    if(ddlAntenatalStatus.SelectedValue != "Ongoing")
                    {
                        lc.AntenatalStatus = ddlAntenatalStatus.SelectedValue;
                        db.SubmitChanges();
                    }
                }

                string Message = "Antenatal was successfully recorded, you will be redirected away from this page.";
                string redirectURL = "/InPatientV/AntenatalCardFormView.aspx";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='" + redirectURL + "';</script>");
            }
        }
        else
        {
            MessageLabelAsst.Text = "Antenatal primary assessment record not found. Hence, this record will not be updated in the database.";
            MessageLabelAsst.Focus();
        }
    }

    protected void updateInsertFlwUpVisit(int? antenatalId, string actionType)
    {
        if (actionType == "Update")
        {
            foreach (ListViewItem lv in grdSiblingRecords.Items)
            {
                HiddenField FollowUpVisitId = (HiddenField)lv.FindControl("FollowUpVisitId");
                TextBox HeightOfFundus = (TextBox)lv.FindControl("HeightOfFundus");
                TextBox PresentationPosition = (TextBox)lv.FindControl("PresentationPosition");
                TextBox RelationToBrimPart = (TextBox)lv.FindControl("RelationToBrimPart");
                TextBox FoetalHeart = (TextBox)lv.FindControl("FoetalHeart");
                TextBox Urine = (TextBox)lv.FindControl("Urine");
                TextBox BP = (TextBox)lv.FindControl("BP");
                TextBox Weight = (TextBox)lv.FindControl("Weight");
                TextBox HB = (TextBox)lv.FindControl("HB");
                TextBox Oedema = (TextBox)lv.FindControl("Oedema");
                TextBox Remarks = (TextBox)lv.FindControl("Remarks");
                TextBox ReturnDesc = (TextBox)lv.FindControl("ReturnDesc");

                int flwId = 0;

                if (!string.IsNullOrEmpty(FollowUpVisitId.Value))
                    flwId = Convert.ToInt32(FollowUpVisitId.Value);

                var flwVisit = (from i in db.tblAntenatalFollowUpVisits
                                where i.FollowUpVisitId == flwId
                                select i).ToList().SingleOrDefault();

                if (flwVisit != null)
                {
                    flwVisit.HeightOfFundus = HeightOfFundus.Text;
                    flwVisit.PresentationPosition = PresentationPosition.Text;
                    flwVisit.RelationToBrimPart = RelationToBrimPart.Text;
                    flwVisit.FoetalHeart = FoetalHeart.Text;
                    flwVisit.Urine = Urine.Text;
                    flwVisit.BP = BP.Text;
                    flwVisit.Weight = Weight.Text;
                    flwVisit.HB = HB.Text;
                    flwVisit.Oedema = Oedema.Text;
                    flwVisit.Remarks = Remarks.Text;
                    flwVisit.ReturnDesc = ReturnDesc.Text;
                    flwVisit.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;
                    flwVisit.ModifiedBy = Convert.ToInt32(StaffId);

                    db.SubmitChanges();
                    count += 1;
                }
            }
        }
        else if (actionType == "Insert")
        {
            int antenatalID = 0;

            if (this.Page.Request["id"] != null)
                antenatalID = Convert.ToInt32(this.Page.Request["id"]);

            var patRec = (from i in db.tblAntenatals
                          where i.AntenatalId == antenatalID
                          select i).SingleOrDefault();

            foreach (ListViewItem lv in lvNewRecord.Items)
            {
                TextBox Date = (TextBox)lv.FindControl("Date");
                TextBox HeightOfFundus = (TextBox)lv.FindControl("HeightOfFundus");
                TextBox PresentationPosition = (TextBox)lv.FindControl("PresentationPosition");
                TextBox RelationToBrimPart = (TextBox)lv.FindControl("RelationToBrimPart");
                TextBox FoetalHeart = (TextBox)lv.FindControl("FoetalHeart");
                TextBox Urine = (TextBox)lv.FindControl("Urine");
                TextBox BP = (TextBox)lv.FindControl("BP");
                TextBox Weight = (TextBox)lv.FindControl("Weight");
                TextBox HB = (TextBox)lv.FindControl("HB");
                TextBox Oedema = (TextBox)lv.FindControl("Oedema");
                TextBox Remarks = (TextBox)lv.FindControl("Remarks");
                TextBox ReturnDesc = (TextBox)lv.FindControl("ReturnDesc");

                DateTime vstDate = DateTime.UtcNow.AddHours(1).Date;

                if (Date.Text != "")
                    vstDate = Convert.ToDateTime(Date.Text).Date;

                var chk = (from i in db.tblAntenatalFollowUpVisits
                           where i.AntenatalId == antenatalID
                           && i.VisitDate == vstDate
                           select i).ToList().SingleOrDefault();

                if (chk == null)
                {
                    if (Date.Text != "")
                    {
                        tblAntenatalFollowUpVisit flwVisit = new tblAntenatalFollowUpVisit();
                        flwVisit.AntenatalId = antenatalID;
                        flwVisit.PatientId = patRec.PatientId;
                        flwVisit.PatientVisitationId = patRec.VisitationId;
                        flwVisit.VisitDate = vstDate;
                        flwVisit.HeightOfFundus = HeightOfFundus.Text;
                        flwVisit.PresentationPosition = PresentationPosition.Text;
                        flwVisit.RelationToBrimPart = RelationToBrimPart.Text;
                        flwVisit.FoetalHeart = FoetalHeart.Text;
                        flwVisit.Urine = Urine.Text;
                        flwVisit.BP = BP.Text;
                        flwVisit.Weight = Weight.Text;
                        flwVisit.HB = HB.Text;
                        flwVisit.Oedema = Oedema.Text;
                        flwVisit.Remarks = Remarks.Text;
                        flwVisit.ReturnDesc = ReturnDesc.Text;
                        flwVisit.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
                        flwVisit.CreatedBy = Convert.ToInt32(StaffId);

                        db.tblAntenatalFollowUpVisits.InsertOnSubmit(flwVisit);
                        db.SubmitChanges();

                        count += 1;
                    }
                }
            }
        }
    }

    protected void grdSiblingRecords_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Del":
                int followUpVstId = Convert.ToInt32(e.CommandArgument);
                deleteRecord(followUpVstId);
                break;
        }
    }

    protected void deleteRecord(int? id)
    {
        var delRec = (from d in db.tblAntenatalFollowUpVisits
                      where d.FollowUpVisitId == id
                      select d).SingleOrDefault();

        if (delRec != null)
        {
            db.tblAntenatalFollowUpVisits.DeleteOnSubmit(delRec);
            db.SubmitChanges();

            int antenatalID = 0;
            if (this.Page.Request["id"] != null)
                antenatalID = Convert.ToInt32(this.Page.Request["id"]);

            //Bind New Records Back to ListView.
            var fllw = (from i in db.tblAntenatalFollowUpVisits
                        where i.AntenatalId == antenatalID
                        select new
                        {
                            i.FollowUpVisitId,
                            i.PatientVisitationId,
                            Date = getDate(i.VisitDate),
                            i.HeightOfFundus,
                            i.PresentationPosition,
                            i.RelationToBrimPart,
                            i.FoetalHeart,
                            i.Urine,
                            i.BP,
                            i.Weight,
                            i.HB,
                            i.Oedema,
                            i.Remarks,
                            i.ReturnDesc
                        }).ToList();

            if (fllw.Count() > 0)
            {
                grdSiblingRecords.Visible = true;
                grdSiblingRecords.DataSource = fllw;
                grdSiblingRecords.DataBind();
            }
        }
    }

    protected void lvLabourTablePullBack_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Del":
                int antLabourDetId = Convert.ToInt32(e.CommandArgument);
                deleteLabourRecord(antLabourDetId);
                break;
        }
    }

    protected void deleteLabourRecord(int? id)
    {
        var delRec = (from d in db.tblAntenatalLabourDetails
                      where d.AntenatalLabourDetailId == id
                      select d).SingleOrDefault();

        if (delRec != null)
        {
            db.tblAntenatalLabourDetails.DeleteOnSubmit(delRec);
            db.SubmitChanges();

            int antenatalID = 0;
            if (this.Page.Request["id"] != null)
                antenatalID = Convert.ToInt32(this.Page.Request["id"]);

            //Pull Back LabourDetails.
            var fllw = (from i in db.tblAntenatalLabourDetails
                        where i.AntenatalId == antenatalID
                        select new
                        {
                            Date = getDate(i.LabourDate),
                            i.AntenatalLabourDetailId,
                            i.PatientVisitationId,
                            Time = i.LabourTime,
                            FH = i.LabourFH,
                            T = i.LabourT,
                            P = i.LabourP,
                            BP = i.LabourBP,
                            Urine = i.LabourUrine,
                            FregOfCont = i.LabourFregOfCont,
                            Note = i.LabourNote
                        }).ToList();

            if (fllw.Count() > 0)
            {
                lvLabourTablePullBack.Visible = true;
                lvLabourTablePullBack.DataSource = fllw;
                lvLabourTablePullBack.DataBind();
            }
        }
    }

    protected void ButtonLabourAdd_ServerClick(object sender, EventArgs e)
    {
        AddNewLabourRowToGrid();
    }

    protected void pullBackLabourRecord(int? id)
    {
        var o = (from i in db.tblAntenatalLabours
                 where i.AntenatalId == id
                 select i).SingleOrDefault();
        if (o != null)
        {
            //Labour Record.
            txtLabourDate.Text = Convert.ToDateTime(o.LabourDate).ToString("yyyy-MM-dd");
            txtLabourOnsetTimeOfLabour.Text = o.TimeOfLabourOnset;
            txtLabourMembraneRupture.Text = o.TimeMembraneRupture;
            txtLabourPulse.Text = o.Pulse;
            txtLabourTemp.Text = o.Temp;
            txtLabourBP.Text = o.BP;
            txtLabourUrinalysis.Text = o.Urinalysis;
            txtLabourAcetoneSugar.Text = o.AlbumirinActSugar;
            txtLabourPresentation.Text = o.Presenttion;
            txtLabourPos.Text = o.Position;
            txtLabourEngagement.Text = o.Engagement;
            txtLabourInitVaginaExam.Text = o.InitialVaginaExamination;
            txtLabourNotes.Text = o.Notes;

            //Labour Table Starts Here.
            var fllw = (from i in db.tblAntenatalLabourDetails
                        where i.AntenatalId == id
                        select new
                        {
                            Date = getDate(i.LabourDate),
                            i.AntenatalLabourDetailId,
                            i.PatientVisitationId,
                            Time = i.LabourTime,
                            FH = i.LabourFH,
                            T = i.LabourT,
                            P = i.LabourP,
                            BP = i.LabourBP,
                            Urine = i.LabourUrine,
                            FregOfCont = i.LabourFregOfCont,
                            Note = i.LabourNote
                        }).ToList();

            if (fllw.Count() > 0)
            {
                lvLabourTablePullBack.Visible = true;
                lvLabourTablePullBack.DataSource = fllw;
                lvLabourTablePullBack.DataBind();
            }
        }
        else
        {
            MessageLabelLabour.Text = "Patient labour record NOT found.";
            MessageLabelLabour.Focus();
        }
    }

    private void SetInitialLabourRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("PatientVisitationId", typeof(string)));
        dt.Columns.Add(new DataColumn("Date", typeof(string)));
        dt.Columns.Add(new DataColumn("Time", typeof(string)));
        dt.Columns.Add(new DataColumn("FH", typeof(string)));
        dt.Columns.Add(new DataColumn("T", typeof(string)));
        dt.Columns.Add(new DataColumn("P", typeof(string)));
        dt.Columns.Add(new DataColumn("BP", typeof(string)));
        dt.Columns.Add(new DataColumn("Urine", typeof(string)));
        dt.Columns.Add(new DataColumn("FregOfCont", typeof(string)));
        dt.Columns.Add(new DataColumn("Note", typeof(string)));
        dr = dt.NewRow();

        dr["PatientVisitationId"] = string.Empty;
        dr["Date"] = string.Empty;
        dr["Time"] = string.Empty;
        dr["FH"] = string.Empty;
        dr["T"] = string.Empty;
        dr["P"] = string.Empty;
        dr["BP"] = string.Empty;
        dr["Urine"] = string.Empty;
        dr["FregOfCont"] = string.Empty;
        dr["Note"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        lvLabourNewRecord.DataSource = dt;
        lvLabourNewRecord.DataBind();
        hideLabourTable.Visible = true;
    }

    private void SetPreviousLabourData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int u = 0; u <= dt.Rows.Count - 1; u++)
                {
                    TextBox Date = (lvLabourNewRecord.Items[u].FindControl("Date") as TextBox);
                    TextBox Time = (lvLabourNewRecord.Items[u].FindControl("Time") as TextBox);
                    TextBox FH = (lvLabourNewRecord.Items[u].FindControl("FH") as TextBox);
                    TextBox T = (lvLabourNewRecord.Items[u].FindControl("T") as TextBox);
                    TextBox P = (lvLabourNewRecord.Items[u].FindControl("P") as TextBox);
                    TextBox BP = (lvLabourNewRecord.Items[u].FindControl("BP") as TextBox);
                    TextBox Urine = (lvLabourNewRecord.Items[u].FindControl("Urine") as TextBox);
                    TextBox FregOfCont = (lvLabourNewRecord.Items[u].FindControl("FregOfCont") as TextBox);
                    TextBox Note = (lvLabourNewRecord.Items[u].FindControl("Note") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        Date.Text = dt.Rows[u]["Date"].ToString();
                        Time.Text = dt.Rows[u]["Time"].ToString();
                        FH.Text = dt.Rows[u]["FH"].ToString();
                        T.Text = dt.Rows[u]["T"].ToString();
                        P.Text = dt.Rows[u]["P"].ToString();
                        BP.Text = dt.Rows[u]["BP"].ToString();
                        Urine.Text = dt.Rows[u]["Urine"].ToString();
                        FregOfCont.Text = dt.Rows[u]["FregOfCont"].ToString();
                        Note.Text = dt.Rows[u]["Note"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    private void AddNewLabourRowToGrid()
    {
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                {
                    TextBox Date = (lvLabourNewRecord.Items[u].FindControl("Date") as TextBox);
                    TextBox Time = (lvLabourNewRecord.Items[u].FindControl("Time") as TextBox);
                    TextBox FH = (lvLabourNewRecord.Items[u].FindControl("FH") as TextBox);
                    TextBox T = (lvLabourNewRecord.Items[u].FindControl("T") as TextBox);
                    TextBox P = (lvLabourNewRecord.Items[u].FindControl("P") as TextBox);
                    TextBox BP = (lvLabourNewRecord.Items[u].FindControl("BP") as TextBox);
                    TextBox Urine = (lvLabourNewRecord.Items[u].FindControl("Urine") as TextBox);
                    TextBox FregOfCont = (lvLabourNewRecord.Items[u].FindControl("FregOfCont") as TextBox);
                    TextBox Note = (lvLabourNewRecord.Items[u].FindControl("Note") as TextBox);

                    drCurrentRow = dtCurrentTable.NewRow();

                    //Store Previous Row Data to DataTable
                    dtCurrentTable.Rows[u]["Date"] = Date.Text;
                    dtCurrentTable.Rows[u]["Time"] = Time.Text;
                    dtCurrentTable.Rows[u]["FH"] = FH.Text;
                    dtCurrentTable.Rows[u]["T"] = T.Text;
                    dtCurrentTable.Rows[u]["P"] = P.Text;
                    dtCurrentTable.Rows[u]["BP"] = BP.Text;
                    dtCurrentTable.Rows[u]["Urine"] = Urine.Text;
                    dtCurrentTable.Rows[u]["FregOfCont"] = FregOfCont.Text;
                    dtCurrentTable.Rows[u]["Note"] = Note.Text;
                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Save Previous Row Data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                lvLabourNewRecord.DataSource = dtCurrentTable;
                lvLabourNewRecord.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousLabourData();
    }

    protected void chkLabourSectionOption_CheckedChanged(object sender, EventArgs e)
    {
        if (lblShowHideText.InnerText == "Show Labour Section" && hideLabourRecordSection.Visible == false)
        {
            hideLabourRecordSection.Visible = true;
            lblShowHideText.InnerText = "Hide Labour Section";
            Page.SetFocus(hideLabourRecordSection);
            chkLabourSectionOption.Checked = false;
        }
        else
        {
            hideLabourRecordSection.Visible = false;
            lblShowHideText.InnerText = "Show Labour Section";
            Page.SetFocus(chkLabourSectionOption);
            chkLabourSectionOption.Checked = false;
        }
    }
}