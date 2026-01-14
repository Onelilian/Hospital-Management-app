using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_ChildDeliveryAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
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

                    getdata();

                    loadingDropData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error";
            MessageLabel.Focus();
        }
    }
    protected void getdata()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                if (id != null)
                {
                    var o = (from a in db.ChildDeliveryTbls
                             where a.ChildDeliveryID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtAPGARMin.Text = Convert.ToString(o.APGARMin);
                        ddlStaffName.SelectedValue = Convert.ToString(o.StaffID);
                        txtBloodLoss.Text = Convert.ToString(o.BloodLoss);
                        ddlPatientNumber.SelectedValue = Convert.ToString(o.PatientID);
                        txtChildLength.Text = Convert.ToString(o.LengthChild);
                        txtChildWeight.Text = Convert.ToString(o.ChildWt);
                        txtComment.Text = Convert.ToString(o.Comment);
                        txtCRL.Text = Convert.ToString(o.CRL);
                        txtDateDelivered.Text = Convert.ToString(o.DateDelivered);
                        txtDeformity.Text = o.Deformity;
                        txtDurationFirstStage.Text = Convert.ToString(o.DurationFirstStage);
                        txtEpistomy.Text = o.Epistomy;
                        txtExaminationOfPlacement.Text = o.ExaminationOfPlacement;
                        txtHC.Text = o.HC;
                        txtLaceration.Text = o.Laceration;
                        txtNote.Text = o.Note;
                        txtResuscitation.Text = o.Resuscitation;
                        txtSCH.Text = o.SHC;
                        txtSecondStage.Text = o.DurationSecondStage;
                        txtSucture.Text = o.Sucture;
                        txtThirdStage.Text = o.DurationThirdStage;
                        txtTimeDelivered.Text= o.TimeDelivered;
                        ddDrugUsed.SelectedValue = Convert.ToString(o.DrugUseID);
                        ddlGender.SelectedValue = o.InfantGender;
                        ddlMethodDeliverty.SelectedValue = o.MethodOfDelivery;
                        ddlDocName.SelectedValue = Convert.ToString(o.DoctorID);



                        SubmitButton.Text = "Edit";
                        txtThirdStage.Enabled = false;
                        txtThirdStage.BackColor = Color.White;
                        txtThirdStage.CssClass = "form-control";

                        txtSecondStage.Enabled = false;
                        txtSecondStage.BackColor = Color.White;
                        txtSecondStage.CssClass = "form-control";

                        txtDurationFirstStage.Enabled = false;
                        txtDurationFirstStage.BackColor = Color.White;
                        txtDurationFirstStage.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Consent Given is not found.";
                        MessageLabel.Focus();
                    }

                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {


        if (SubmitButton.Text == "Submit")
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

                    ChildDeliveryTbl lc = new ChildDeliveryTbl();
                    lc.Sucture = txtSucture.Text;
                    lc.CRL = txtCRL.Text;
                    lc.PatientID = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                    lc.ChildWt = txtChildWeight.Text;
                    lc.SHC = txtSCH.Text;
                    lc.DateDelivered = Convert.ToDateTime(txtDateDelivered.Text);
                    lc.Deformity = txtDeformity.Text;
                    lc.DoctorID = Convert.ToInt32(ddlDocName.SelectedValue);
                    lc.StaffID = Convert.ToInt32(ddlStaffName.SelectedValue);
                    lc.DrugUseID =Convert.ToInt32( ddDrugUsed.SelectedValue);
                    lc.DurationFirstStage = txtDurationFirstStage.Text;
                    lc.DurationSecondStage = txtSecondStage.Text;
                    lc.DurationThirdStage = txtThirdStage.Text;
                    lc.Epistomy = txtEpistomy.Text;
                    lc.APGARMin = txtAPGARMin.Text;
                    lc.Resuscitation = txtResuscitation.Text;
                    lc.BloodLoss= txtBloodLoss.Text;
                    lc.Sucture = txtSucture.Text;
                    lc.BloodLoss=txtBloodLoss.Text; 
                    lc.ExaminationOfPlacement= txtExaminationOfPlacement.Text;
                    lc.InfantGender = ddlGender.SelectedValue;
                    lc.LengthChild = txtChildLength.Text;
                    lc.MethodOfDelivery = ddlMethodDeliverty.SelectedValue;
                    lc.Note = txtNote.Text;
                    lc.TimeDelivered = txtTimeDelivered.Text;
                    


                    var q = (from w in db.ChildDeliveryTbls
                             where w.ChildDeliveryID == lc.ChildDeliveryID
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Ward Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.ChildDeliveryTbls.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                        newvalue = lc.ChildDeliveryID.ToString() + ", " + lc.PatientID.ToString();
                        u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        string Message = "Consent record has been saved, you will be redirected to view Ward category page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AntenatalPage.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + ddlPatientNumber.Text + " Patient Name into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtSucture.Enabled = true;
            txtThirdStage.Enabled = true;
            txtTimeDelivered.Enabled = true;
            txtResuscitation.Enabled = true;
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                if (this.Page.Request["id"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = (string)this.Page.Request["id"];
                        var lc = (from a in db.ChildDeliveryTbls
                                  where a.ChildDeliveryID.ToString() == id
                                  select a).SingleOrDefault();
                        var au = (from a in db.ChildDeliveryTbls
                                  where a.ChildDeliveryID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.ChildDeliveryID.ToString();
                        string LabCatDesc = au.PatientID.ToString();


                        var q = (from w in db.ChildDeliveryTbls
                                 where w.ChildDeliveryID.ToString() == LabCatDesc
                                 select w).SingleOrDefault();
                        if (q != null)
                        {

                            MessageLabel.Text = "Ward Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {

                            lc.Sucture = txtSucture.Text;
                            lc.CRL = txtCRL.Text;
                            lc.PatientID = Convert.ToInt32(ddlPatientNumber.SelectedValue);
                            lc.ChildWt = txtChildWeight.Text;
                            lc.SHC = txtSCH.Text;
                            lc.DateDelivered = Convert.ToDateTime(txtDateDelivered.Text);
                            lc.Deformity = txtDeformity.Text;
                            lc.DoctorID = Convert.ToInt32(ddlDocName.SelectedValue);
                            lc.StaffID = Convert.ToInt32(ddlStaffName.SelectedValue);
                            lc.DrugUseID = Convert.ToInt32(ddDrugUsed.SelectedValue);
                            lc.DurationFirstStage = txtDurationFirstStage.Text;
                            lc.DurationSecondStage = txtSecondStage.Text;
                            lc.DurationThirdStage = txtThirdStage.Text;
                            lc.Epistomy = txtEpistomy.Text;
                            lc.APGARMin = txtAPGARMin.Text;
                            lc.Resuscitation = txtResuscitation.Text;
                            lc.BloodLoss = txtBloodLoss.Text;
                            lc.Sucture = txtSucture.Text;
                            lc.BloodLoss = txtBloodLoss.Text;
                            lc.ExaminationOfPlacement = txtExaminationOfPlacement.Text;
                            lc.InfantGender = ddlGender.SelectedValue;
                            lc.LengthChild = txtChildLength.Text;
                            lc.MethodOfDelivery = ddlMethodDeliverty.SelectedValue;
                            lc.Note = txtNote.Text;
                            lc.TimeDelivered = txtTimeDelivered.Text;

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.ChildDeliveryID.ToString() + ", " + lc.PatientID;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("Ward Category", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Ward category record has been updated, you will be redirected to view Ward category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AntenatalView.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Ward record with " + ddlPatientNumber.Text + ", please try again.";
                MessageLabel.Focus();
            }
        }
    }
    protected string getDate(DateTime? dt)
    {
        string dat = string.Empty;

        if (dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("MMM-dd-yyyy");
        }

        return dat;
    }

    void loadingDropData()
    {
        var a = (from i in db.Staffs
                 where i.StaffCatID == 2
                 && i.RoleId == 3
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
        }

        var b = (from i in db.Patients
                 select new
                 {
                     i.PatientId,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        if (b != null)
        {
            ddlPatientNumber.DataSource = b;
            ddlPatientNumber.DataTextField = "FullName";
            ddlPatientNumber.DataValueField = "PatientId";
            ddlPatientNumber.DataBind();
            ddlPatientNumber.Items.Insert(0, "Select Patient");
        }

        var c = (from i in db.doctors
                 select new
                 {
                     i.Doctorid,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        if (c != null)
        {
            ddlDocName.DataSource = c;
            ddlDocName.DataTextField = "FullName";
            ddlDocName.DataValueField = "Doctorid";
            ddlDocName.DataBind();
            ddlDocName.Items.Insert(0, "Select Doctor");
        }

        var d = (from i in db.Drugs
                 select new
                 {
                     i.DrugId,
                     i.DrugDescription
                     

                 }).ToList();
        if (d != null)
        {
            ddDrugUsed.DataSource = d;
            ddDrugUsed.DataTextField = "DrugDescription";
            ddDrugUsed.DataValueField = "DrugId";
            ddDrugUsed.DataBind();
            ddDrugUsed.Items.Insert(0, "Select Drug");
        }
    }

}