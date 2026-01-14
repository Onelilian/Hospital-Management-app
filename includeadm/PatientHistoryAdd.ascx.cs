using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientHistoryAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, Patid;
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

                    //txtname.BackColor = Color.White;
                    txtAge.BackColor = Color.White;
                    txtGender.BackColor = Color.White;

                    getData();

                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error, please try again later.";
            MessageLabel.Focus();
        }
    }
    protected void getData()
    {
        try
        {
            string PatientId = Request.Form[hfStaffId.UniqueID];

            var p = (from a in db.Patients
                     where a.PatientId.ToString() == PatientId
                     select new
                     {
                         Name = getPatientName(a.PatientId),
                         a.PatientId,
                         a.DOB,
                         a.Gender
                     }).SingleOrDefault();
            if (p != null)
            {
                //txtname.Text = p.Name;
                txtAge.Text = p.DOB;
                txtGender.Text = p.Gender;
            }

            if (this.Page.Request["Patid"] != null)
            {
                Patid = Page.Request["Patid"];

                var n = from a in db.Patients
                        where a.PatientId.ToString() == Patid
                        select new
                        {
                            Name = getPatientName(a.PatientId),
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlName.DataSource = n;
                    ddlName.DataTextField = "Name";
                    ddlName.DataValueField = "PatientId";
                    ddlName.DataBind();
                }

                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(Patid)
                          select new
                          {
                              Name = getPatientName(a.PatientId),
                              a.PatientId,
                              a.DOB,
                              a.Gender
                          }).SingleOrDefault();
                if (pt != null)
                {
                    txtAge.Text = pt.DOB;
                   // txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                }
            }

            if (this.Page.Request["id"] != null)
            {
                id = Page.Request["id"];

                var n = from a in db.Patients
                        join w in db.PatientPastHistories on a.PatientId equals w.PatientId
                        where w.PatientPastMedicationId.ToString() == id
                        select new
                        {
                            Name = getPatientName(a.PatientId),
                            a.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlName.DataSource = n;
                    ddlName.DataTextField = "Name";
                    ddlName.DataValueField = "PatientId";
                    ddlName.DataBind();
                }

                var d = (from a in db.Patients
                         join w in db.PatientPastHistories on a.PatientId equals w.PatientId
                         where w.PatientPastMedicationId.ToString() == id
                         select new
                         {
                             Name = getPatientName(a.PatientId),
                             a.PatientId,
                             a.DOB,
                             a.Gender
                         }).SingleOrDefault();
                if (d != null)
                {
                   // txtname.Text = d.Name;
                    if (d.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (d.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                    txtAge.Text = d.DOB;
                }
            }

            //Binds existing data for selected patient to controls
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from a in db.PatientPastHistories
                         where a.PatientPastMedicationId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    ddlName.SelectedValue = Convert.ToString(o.PatientId);
                    TxtAd.Text = o.PastHospitalAdmission;
                    txtAllergies.Text = o.KnownAlergy;
                    TxtCOPD.Text = o.COPD;
                    radioAlcohol.SelectedValue = o.Alcohol;
                    radioAsmathic.SelectedValue = o.Asthma;
                    radiobtnhbp.SelectedValue = o.HBP;
                    radioEpil.SelectedValue = o.Epilepsy;
                    RBLOorS.Text = o.OperationSurgery;
                    txtHI.Text = o.Others;

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                    CancelButton.CausesValidation = false;
                }

            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server.";
            MessageLabel.Focus();
        }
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

                    PatientPastHistory ph = new PatientPastHistory();
                    ph.Alcohol = radioAlcohol.SelectedValue;
                    ph.Asthma = radioAsmathic.SelectedValue;
                    ph.COPD = TxtCOPD.Text;
                    ph.Epilepsy = radioEpil.SelectedValue;
                    ph.HBP = radiobtnhbp.SelectedValue; ;
                    ph.KnownAlergy = txtAllergies.Text;
                    ph.PastHospitalAdmission = TxtAd.Text;
                    ph.OperationSurgery = RBLOorS.Text;
                    ph.Others = txtHI.Text;
                    ph.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                    ph.CreatedBy = sname;
                    ph.PatientId = Convert.ToInt32(ddlName.SelectedValue);

                    var y = (from i in db.PatientPastHistories
                             where i.PatientId == Convert.ToInt32(ddlName.SelectedValue)
                             select i).SingleOrDefault();
                    if (y == null)
                    {
                            db.PatientPastHistories.InsertOnSubmit(ph);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientPastMedicationId, PatientId, KnownAlergy, OperationSurgery, Asthma, Epilepsy, Alcohol, COPOD, HBP, PastHospitalAdmission, Others";
                            newvalue = ph.PatientPastMedicationId.ToString() + ", " + ph.PatientId.ToString() + ", " + ph.KnownAlergy + ", " + ph.OperationSurgery + ", " + ph.Asthma + ", " + ph.Epilepsy + ", " + ph.Alcohol + ", " + ph.COPD + ", " + ph.HBP + ", " + ph.PastHospitalAdmission + ", " + ph.Others;
                            u.insertAtrail("PatientPastHistory", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            MessageLabel.Text = ddlName.SelectedItem.Text + " record saved.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientHistoryView.aspx';</script>");
                    }
                    else
                    {
                        string Message = "Patient history already exist in the database, you will be redirected to view patient history page.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientHistoryView';</script>");
                    }
                }
            }
            catch(Exception ex)
            {
                //MessageLabel.Text = "Unable to save patient history.";
                //MessageLabel.Focus();
            }
        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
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
                        var ph = (from a in db.PatientPastHistories
                                  where a.PatientPastMedicationId.ToString() == id
                                  select a).SingleOrDefault();
                        var au = (from a in db.PatientPastHistories
                                  where a.PatientPastMedicationId.ToString() == id
                                  select a).SingleOrDefault();

                        string PatientPastMedicationId = au.PatientPastMedicationId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string KnownAlergy = au.KnownAlergy;
                        string OperationSurgery = au.OperationSurgery;
                        string Asthma = au.Asthma;
                        string Epilepsy = au.Epilepsy;
                        string Alcohol = au.Alcohol;
                        string COPOD = au.COPD;
                        string HBP = au.HBP;
                        string PastHospitalAdmission = au.PastHospitalAdmission;
                        string Others = au.Others;

                        ph.Asthma = radioAsmathic.SelectedValue;
                        ph.COPD = TxtCOPD.Text;
                        ph.Epilepsy = radioEpil.SelectedValue;
                        ph.HBP = radiobtnhbp.SelectedValue; ;
                        ph.KnownAlergy = txtAllergies.Text;
                        ph.PastHospitalAdmission = TxtAd.Text;
                        ph.OperationSurgery = RBLOorS.Text;
                        ph.Others = txtHI.Text;
                        ph.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        ph.ModifiedBy = sname;
                        ph.PatientId = Convert.ToInt32(ddlName.SelectedValue);

                        try
                        {
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PatientPastMedicationId, PatientId, KnownAlergy, OperationSurgery, Asthma, Epilepsy, Alcohol, COPOD, HBP, PastHospitalAdmission, Others";
                            newvalue = ph.PatientPastMedicationId.ToString() + ", " + ph.PatientId.ToString() + ", " + ph.KnownAlergy + ", " + ph.OperationSurgery + ", " + ph.Asthma + ", " + ph.Epilepsy + ", " + ph.Alcohol + ", " + ph.COPD + ", " + ph.HBP + ", " + ph.PastHospitalAdmission + ", " + ph.Others;
                            oldvalue = PatientPastMedicationId + ", " + PatientId + ", " + KnownAlergy + ", " + OperationSurgery + ", " + Asthma + ", " + Epilepsy + ", " + Alcohol + ", " + COPOD + ", " + HBP + ", " + PastHospitalAdmission + ", " + Others;
                            u.insertAtrail("PatientPastHistory", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            MessageLabel.Text = ddlName.SelectedItem.Text + " record is updated.";
                            string Message = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientHistoryView.aspx';</script>");
                        }
                        catch(Exception s)
                        {
                            MessageLabel.Text = "Unable to update patient history, please try again.";
                            MessageLabel.Focus();
                        }
                    }

                }
            }
            catch(Exception ex)
            {
                //
            }
        }
    }
    protected void ReadOnly()
    {
        ddlName.Enabled = false;
        ddlName.CssClass = "form-control";
        ddlName.BackColor = Color.White;

        radioAlcohol.Enabled = false;
        radioAlcohol.BackColor = Color.White;

        radioAsmathic.Enabled = false;
        radioAsmathic.BackColor = Color.White;

        radiobtnhbp.Enabled = false;
        radiobtnhbp.BackColor = Color.White; 

        radioEpil.Enabled = false;
        radioEpil.BackColor = Color.White;

        RBLOorS.ReadOnly = true;
        RBLOorS.BackColor = Color.White;

        TxtAd.ReadOnly = true;
        TxtAd.BackColor = Color.White;

        txtAllergies.ReadOnly = true;
        txtAllergies.BackColor = Color.White;

        TxtCOPD.ReadOnly = true;
        TxtCOPD.BackColor = Color.White;

        txtHI.ReadOnly = true;
        txtHI.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        ddlName.Enabled = true;
        radioAlcohol.Enabled = true;
        radioAsmathic.Enabled = true; 
        radiobtnhbp.Enabled = true;
        radioEpil.Enabled = true; 
        RBLOorS.ReadOnly = false; 
        TxtAd.ReadOnly = false;
        txtAllergies.ReadOnly = false;
        TxtCOPD.ReadOnly = false;
        txtHI.ReadOnly = false;
    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientHistoryView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Page not found at the moment, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddPatientHistory.aspx';</script>");
            //MessageLabel.Text = "Page not found, please try again later.";
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);
            var c = from s in db.Patients
                    where s.PatientId == StaffID
                    select new
                    {
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlName.DataSource = c;
                ddlName.DataTextField = "Name";
                ddlName.DataValueField = "PatientId";
                ddlName.DataBind();

                MessageLabel.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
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
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }           
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}