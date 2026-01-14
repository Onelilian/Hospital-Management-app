using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_ChildHealthCareAdduc : System.Web.UI.UserControl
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
                    var o = (from a in db.child_health_cards
                             where a.ChildHealthCardid.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtPHCFacility.Text = Convert.ToString(o.PhcFacility);
                        ddlStaffName.SelectedValue = Convert.ToString(o.StaffID);
                        txtVacinationAmount.Text = Convert.ToString(o.VaccinationAmount);
                        hfStaffId.Value = Convert.ToString(o.Patientid);
                        txtVacinationDate.Text = Convert.ToString(o.VacinationDate);
                        txtVacinationDateNext.Text = Convert.ToString(o.NewVacinationDate);
                        ddlLocalGovernment.SelectedValue = Convert.ToString(o.LGA);
                        ddlState.SelectedValue = Convert.ToString(o.State);
                        ddlVacination.Text = Convert.ToString(o.Vacinationid);

                        var pat = (from i in db.Patients where i.PatientId == o.Patientid select i).SingleOrDefault();
                        txtSearch.Text = pat.FirstName + " " + pat.LastName;
                       

                        SubmitButton.Text = "Edit";
                        txtPHCFacility.Enabled = false;
                        txtPHCFacility.BackColor = Color.White;
                        txtPHCFacility.CssClass = "form-control";

                        txtVacinationDate.Enabled = false;
                        txtVacinationDate.BackColor = Color.White;
                        txtVacinationDate.CssClass = "form-control";

                        txtVacinationDateNext.Enabled = false;
                        txtVacinationDateNext.BackColor = Color.White;
                        txtVacinationDateNext.CssClass = "form-control";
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

        int PatId = 0;
        if (SubmitButton.Text == "Submit")
        {
            try
            {


                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    if (!string.IsNullOrEmpty(hfStaffId.Value))
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        PatId = Convert.ToInt32(hfStaffId.Value);

                        child_health_card lc = new child_health_card();
                        lc.Vacinationid = Convert.ToInt32(ddlVacination.SelectedValue);
                        lc.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
                        lc.Patientid = PatId;
                        lc.VacinationDate = Convert.ToDateTime(txtVacinationDate.Text);
                        lc.State = Convert.ToString(ddlState.SelectedValue);
                        lc.LGA = Convert.ToString(ddlLocalGovernment.SelectedValue);
                        lc.VaccinationAmount = Convert.ToDecimal(txtVacinationAmount.Text);
                        lc.NewVacinationDate = Convert.ToDateTime(txtVacinationDateNext.Text);
                        lc.StaffID = Convert.ToInt32(ddlStaffName.SelectedValue);
                        lc.PhcFacility = txtPHCFacility.Text;

                        var q = (from w in db.child_health_cards
                                 where w.ChildHealthCardid == lc.ChildHealthCardid
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Child Health Care with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            MessageLabel.Text = "";
                            db.child_health_cards.InsertOnSubmit(lc);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.ChildHealthCardid.ToString() + ", " + lc.Patientid.ToString();
                            u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            string Message = " Child Health Care record has been saved, you will be redirected to view page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ChildHealthPage.aspx';</script>");
                        }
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
            txtPHCFacility.Enabled = true;
            txtVacinationAmount.Enabled = true;
            txtVacinationDate.Enabled = true;
            txtVacinationDateNext.Enabled = true;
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
                        var lc = (from a in db.child_health_cards
                                  where a.ChildHealthCardid.ToString() == id
                                  select a).SingleOrDefault();
                        var au = (from a in db.child_health_cards
                                  where a.ChildHealthCardid.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.ChildHealthCardid.ToString();
                        string LabCatDesc = au.Patientid.ToString();


                        var q = (from w in db.child_health_cards
                                 where w.ChildHealthCardid.ToString() == LabCatDesc
                                 select w).SingleOrDefault();
                        if (q != null)
                        {

                            MessageLabel.Text = "Child Health Care with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            if (!string.IsNullOrEmpty(hfStaffId.Value))
                            {
                                PatId = Convert.ToInt32(hfStaffId.Value);

                                lc.Vacinationid = Convert.ToInt32(ddlVacination.SelectedValue);
                                lc.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
                                lc.Patientid = PatId;
                                lc.VacinationDate = Convert.ToDateTime(txtVacinationDate.Text);
                                lc.State = Convert.ToString(ddlState.SelectedValue);
                                lc.LGA = Convert.ToString(ddlLocalGovernment.SelectedValue);
                                lc.VaccinationAmount = Convert.ToDecimal(txtVacinationAmount.Text);
                                lc.NewVacinationDate = Convert.ToDateTime(txtVacinationDateNext.Text);
                                lc.StaffID = Convert.ToInt32(ddlStaffName.SelectedValue);
                                lc.PhcFacility = txtPHCFacility.Text;

                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                                newvalue = lc.ChildHealthCardid.ToString() + ", " + lc.Patientid;
                                oldvalue = LabCatId + ", " + LabCatDesc;
                                u.insertAtrail("Ward Category", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here

                                string Message = "Ward category record has been updated, you will be redirected to view Ward category page.";
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ChildHealthView.aspx';</script>");
                            }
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

        var c = (from i in db.Vaccination1s
                 select new
                 {
                     i.VaccinationId,
                     i.VaccinationName

                 }).ToList();
        if (c != null)
        {
            ddlVacination.DataSource = c;
            ddlVacination.DataTextField = "VaccinationName";
            ddlVacination.DataValueField = "VaccinationId";
            ddlVacination.DataBind();
            ddlVacination.Items.Insert(0, "Select Vacination");
        }
    }


    protected void ddlVacination_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlVacination.SelectedItem.Text !="Select Vacination")
        {
            int vacID = Convert.ToInt32(ddlVacination.SelectedValue);

            var a = (from i in db.Vaccination1s
                     where i.VaccinationId==vacID
                     select i).SingleOrDefault();
            if (a != null)
            {
                txtVacinationAmount.Text =Convert.ToString(a.VaccinePrice);
            }
        }
    }
}