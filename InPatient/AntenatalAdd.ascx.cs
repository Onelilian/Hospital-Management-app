using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_AntenatalAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, StaffId;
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
                    StaffId = CookieValue.Values["StaffId"];

                    loadingDropData();
                    getdata();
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
                    var o = (from a in db.AnteNatalTbls
                             where a.AnteNatalID.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtBirthWeight.Text = Convert.ToString(o.BirthWeight);
                        ddlStaffName.SelectedValue = Convert.ToString(o.StaffID);
                        txtEDD.Text = Convert.ToDateTime(o.DateOfLabour).ToString("yyyy-MM-dd");
                        txtLMP.Text = Convert.ToDateTime(o.LMPDate).ToString("yyyy-MM-dd");
                        hfSearchId.Value = Convert.ToString(o.PatientID);
                        txtSearch.Text = getPatientName(o.PatientID);
                        txtFamilyHistory.Text = Convert.ToString(o.FamilyHistory);
                        txtNumberAlive.Text = Convert.ToString(o.NoAlive);
                        txtNumberDead.Text = Convert.ToString(o.NoDead);
                        txtPregnacyDuration.Text = Convert.ToString(o.DurationOfPregnancy);
                        txtPregnancyLabourPuerpeum.Text = Convert.ToString(o.PregnancyLabourPuerpeum);
                        txtPreviousHistory.Text = o.PreviousHistory;
                        txtPreviousPregnacies.Text = Convert.ToString(o.PreviousPregnancies);



                        SubmitButton.Text = "Edit";
                        txtFamilyHistory.Enabled = false;
                        txtFamilyHistory.BackColor = Color.White;
                        txtFamilyHistory.CssClass = "form-control";

                        txtPreviousPregnacies.Enabled = false;
                        txtPreviousPregnacies.BackColor = Color.White;
                        txtPreviousPregnacies.CssClass = "form-control";

                        txtPreviousHistory.Enabled = false;
                        txtPreviousHistory.BackColor = Color.White;
                        txtPreviousHistory.CssClass = "form-control";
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

                    AnteNatalTbl lc = new AnteNatalTbl();
                    lc.BirthWeight = Convert.ToString(txtBirthWeight.Text);
                    lc.Created = DateTime.UtcNow.AddDays(1);
                    lc.PatientID = Convert.ToInt32(hfSearchId.Value);
                    if (txtEDD.Text != "")
                        lc.DateOfLabour = Convert.ToDateTime(txtEDD.Text).Date;
                    lc.PregnancyLabourPuerpeum = Convert.ToString(txtPregnancyLabourPuerpeum.Text);
                    lc.DurationOfPregnancy = Convert.ToString(txtPregnacyDuration.Text);
                    lc.FamilyHistory = Convert.ToString(txtFamilyHistory.Text);
                    if (txtLMP.Text != "")
                        lc.LMPDate = Convert.ToDateTime(txtLMP.Text).Date;
                    lc.StaffID = Convert.ToInt32(ddlStaffName.SelectedValue);
                    lc.PreviousHistory = txtPreviousHistory.Text;
                    lc.NoAlive = txtNumberAlive.Text;
                    lc.NoDead = txtNumberDead.Text;
                    lc.PreviousPregnancies = txtPreviousPregnacies.Text;
                    lc.CreatedBy = Convert.ToInt32(ddlStaffName.SelectedValue);

                    var q = (from w in db.AnteNatalTbls
                             where w.AnteNatalID == lc.AnteNatalID
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        MessageLabel.Text = "Ward Category with the same name already exist!";
                        MessageLabel.Focus();
                    }
                    else
                    {
                        MessageLabel.Text = "";
                        db.AnteNatalTbls.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        string Message = "Antenatal record has been successfully submitted to the database, you will be redirected away from this page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AntenatalPage.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtSearch.Text + " Patient Name into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtBirthWeight.Enabled = true;
            txtEDD.Enabled = true;
            txtLMP.Enabled = true;
            txtFamilyHistory.Enabled = true;
            txtPreviousPregnacies.Enabled = true;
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
                        var lc = (from a in db.AnteNatalTbls
                                  where a.AnteNatalID.ToString() == id
                                  select a).SingleOrDefault();
                        var au = (from a in db.AnteNatalTbls
                                  where a.AnteNatalID.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.AnteNatalID.ToString();
                        string LabCatDesc = au.PatientID.ToString();


                        var q = (from w in db.AnteNatalTbls
                                 where w.AnteNatalID.ToString() == LabCatDesc
                                 select w).SingleOrDefault();
                        if (q != null)
                        {

                            MessageLabel.Text = "Ward Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {

                            lc.BirthWeight = Convert.ToString(txtBirthWeight.Text);
                            lc.Created = DateTime.UtcNow.AddDays(1);
                            lc.PatientID = Convert.ToInt32(hfSearchId.Value);
                            if (txtEDD.Text != "")
                                lc.DateOfLabour = Convert.ToDateTime(txtEDD.Text).Date;
                            lc.PregnancyLabourPuerpeum = Convert.ToString(txtPregnancyLabourPuerpeum.Text);
                            lc.DurationOfPregnancy = Convert.ToString(txtPregnacyDuration.Text);
                            lc.FamilyHistory = Convert.ToString(txtFamilyHistory.Text);
                            if (txtLMP.Text != "")
                                lc.LMPDate = Convert.ToDateTime(txtLMP.Text).Date;
                            lc.StaffID = Convert.ToInt32(ddlStaffName.SelectedValue);
                            lc.PreviousHistory = txtPreviousHistory.Text;
                            lc.NoAlive = txtNumberAlive.Text;
                            lc.NoDead = txtNumberDead.Text;
                            lc.PreviousPregnancies = txtPreviousPregnacies.Text;
                            lc.ModifiedBy = Convert.ToInt32(StaffId);
                            lc.ModifiedDate = DateTime.UtcNow.AddDays(1).Date;

                            db.SubmitChanges();

                            string Message = "Antenatal record has been successfully updated in the database, you will be redirected away from this page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AntenatalPage.aspx';</script>");
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Ward record with " + txtSearch.Text + ", please try again.";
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
                     //where i.StaffCatID == 2
                     //&& i.RoleId == 3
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

            ddlStaffName.SelectedValue = StaffId;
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
}