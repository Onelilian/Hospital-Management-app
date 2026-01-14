using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_FluidIntakeChartAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    audittrail at = new audittrail();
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
            MessageLabel.Text = "Server returned an error.";
        }
    }
    protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var p = from a in db.Patients
                        join w in db.FluidIntakeCharts on a.PatientId equals w.PatientId
                        where w.FluidId.ToString() == id
                        select new
                        {
                            Name = a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                            a.PatientId
                        };
                if (p.Count() > 0)
                {
                    ddlPatientId.DataSource = p;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }
            }

            var k = from a in db.Staffs
                    where a.StaffCatID == 2
                    select new
                    {
                        Name = a.StaffCategory.StaffCatDescr.ToUpper() + " " + a.FirstName.ToUpper() + " " + a.LastName.ToUpper(),
                        a.StaffID
                    };
            if (k.Count() > 0)
            {
                ddlNurse.DataSource = k;
                ddlNurse.DataTextField = "Name";
                ddlNurse.DataValueField = "StaffID";
                ddlNurse.DataBind();
            }

            var f = from b in db.FluidTypes
                    select new
                    {
                        Name = b.Description,
                        b.FluidTypeId
                    };
            if (f.Count() > 0)
            {
                ddlFluidTypeID.DataSource = f;
                ddlFluidTypeID.DataTextField = "Name";
                ddlFluidTypeID.DataValueField = "FluidTypeId";
                ddlFluidTypeID.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.FluidIntakeCharts
                         where a.FluidId == Convert.ToInt32(id)
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtFluidTime2.Text = o.FluidTime.ToString();
                    txtFluidTime2.Visible = true;
                    txtFluidTime.Visible = false;
                    txtRemark.Text = o.Remark;
                    txtVolumeGivenOut.Text = o.VolumeInOutput;
                    txtVolumeIntake.Text = o.VolumeInTake;
                    ddlFluidTypeID.SelectedValue = Convert.ToString(o.FluidTypeId);
                    ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }

                //Bind data to upper textboxes
                var pf = (from a in db.FluidIntakeCharts
                          join p in db.Patients on a.PatientId equals p.PatientId
                          where a.FluidId == Convert.ToInt32(id)
                          select new
                          {
                              a.FluidId,
                              Name = p.FirstName.ToUpper() + " " + p.LastName.ToUpper(),
                              p.DOB,
                              p.Gender
                         }).SingleOrDefault();
                if(pf != null)
                {
                    txtAge.Text = pf.DOB;
                    //txtname.Text = pf.Name;
                    if(pf.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if(pf.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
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
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try {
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

                        FluidIntakeChart fi = new FluidIntakeChart();
                        fi.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                        fi.FluidTypeId = Convert.ToInt32(ddlFluidTypeID.SelectedValue);
                        fi.NurseId = Convert.ToInt32(ddlNurse.SelectedValue);
                        fi.FluidTime = txtFluidTime.Text;
                        fi.VolumeInTake = txtVolumeIntake.Text;
                        fi.VolumeInOutput = txtVolumeGivenOut.Text;
                        fi.CreatedBy = sname;
                        fi.Remark = txtRemark.Text;
                        fi.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.FluidIntakeCharts.InsertOnSubmit(fi);
                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "FluidId, FluidTypeId, FluidTime, NurseId, PatientId, PatientVisitRecordId, VolumeInTake, VolumeInOutput, Remark";
                        newvalue = fi.FluidId.ToString() + ", " + fi.FluidTypeId.ToString() + ", " + fi.FluidTime + ", " + fi.NurseId.ToString() + ", " + fi.PatientId.ToString() + ", " + fi.PatientVisitRecordId.ToString() + ", " + fi.VolumeInTake + ", " + fi.VolumeInOutput + ", " + fi.Remark;
                        u.insertAtrail("FluidIntakeChart", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = "Fluid intake record for " + ddlPatientId.SelectedItem.Text + " is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidIntakeChartView.aspx';</script>");
                    }
                }
                catch (Exception s)
                {
                    MessageLabel.Text = "Unable to insert fluid intake record for " + ddlPatientId.SelectedItem.Text + ", please try again.";
                    MessageLabel.Focus();
                }
                
            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                NoReadOnly();
                SubmitButton.CausesValidation = true;
                txtFluidTime.Visible = true;
                txtFluidTime2.Visible = false;
            }
            else if (SubmitButton.Text == "Save")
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

                        id = this.Page.Request["id"];
                        var fi = (from a in db.FluidIntakeCharts
                                  where a.FluidId == Convert.ToInt32(id)
                                  select a).SingleOrDefault();
                        var au = (from a in db.FluidIntakeCharts
                                  where a.FluidId == Convert.ToInt32(id)
                                  select a).SingleOrDefault();

                        string FluidId = au.FluidId.ToString();
                        string FluidTypeId = au.FluidTypeId.ToString();
                        string FluidTime = au.FluidTime;
                        string NurseId = au.NurseId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string VolumeInTake = au.VolumeInTake;
                        string VolumeInOutput = au.VolumeInOutput;
                        string Remark = au.Remark;

                        fi.PatientId = Convert.ToInt32(ddlPatientId.SelectedValue);
                        fi.FluidTypeId = Convert.ToInt32(ddlFluidTypeID.SelectedValue);
                        fi.NurseId = Convert.ToInt32(ddlNurse.SelectedValue);
                        fi.FluidTime = txtFluidTime.Text;
                        fi.VolumeInTake = txtVolumeIntake.Text;
                        fi.VolumeInOutput = txtVolumeGivenOut.Text;
                        fi.ModifiedBy = sname;
                        fi.Remark = txtRemark.Text;
                        fi.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "FluidId, FluidTypeId, FluidTime, NurseId, PatientId, PatientVisitRecordId, VolumeInTake, VolumeInOutput, Remark";
                        newvalue = fi.FluidId.ToString() + ", " + fi.FluidTypeId.ToString() + ", " + fi.FluidTime + ", " + fi.NurseId.ToString() + ", " + fi.PatientId.ToString() + ", " + fi.PatientVisitRecordId.ToString() + ", " + fi.VolumeInTake + ", " + fi.VolumeInOutput + ", " + fi.Remark;
                        oldvalue = FluidId + ", " + FluidTypeId + ", " + FluidTime + ", " + NurseId + ", " + PatientId + ", " + PatientVisitRecordId + ", " + VolumeInTake + ", " + VolumeInOutput + ", " + Remark;
                        u.insertAtrail("FluidIntakeChart", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        db.SubmitChanges();
                        MessageLabel.Text = "Fluid in take record for " + ddlPatientId.SelectedItem.Text + " is updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='FluidIntakeChartView.aspx';</script>");
                    }
                }
                catch(Exception ex)
                {
                    MessageLabel.Text = "Unable to update fluid intake record for " + ddlPatientId.SelectedItem.Text + ", please try again later.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = s.Message;
        }
    }
    protected void ReadOnly()
    {
        txtFluidTime2.Enabled = false;
        txtFluidTime2.BackColor = Color.White;
        txtFluidTime2.CssClass = "form-control";

        txtRemark.ReadOnly = true;
        txtRemark.BackColor = Color.White;
        txtRemark.CssClass = "form-control";

        txtVolumeGivenOut.ReadOnly = true;
        txtVolumeGivenOut.BackColor = Color.White;
        txtVolumeGivenOut.CssClass = "form-control";

        txtVolumeIntake.ReadOnly = true;
        txtVolumeIntake.BackColor = Color.White;
        txtVolumeIntake.CssClass = "form-control";

        ddlFluidTypeID.Enabled = false;
        ddlFluidTypeID.BackColor = Color.White;
        ddlFluidTypeID.CssClass = "form-control";

        ddlPatientId.Enabled = false;
        ddlPatientId.BackColor = Color.White;
        ddlPatientId.CssClass = "form-control";
    }
    protected void NoReadOnly()
    {
        txtFluidTime.ReadOnly = false;
        txtRemark.ReadOnly = false;
        txtVolumeGivenOut.ReadOnly = false;
        txtVolumeIntake.ReadOnly = false;
        ddlFluidTypeID.Enabled = true;
        ddlPatientId.Enabled = true;
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var t = from i in db.Patients
                    where i.PatientId == StaffID
                    select new
                    {
                        Name = i.FirstName.ToUpper() + " " + i.LastName.ToUpper(),                       
                        i.PatientId
                    };
                if (t.Count() > 0)
                {
                    ddlPatientId.DataSource = t;
                    ddlPatientId.DataTextField = "Name";
                    ddlPatientId.DataValueField = "PatientId";
                    ddlPatientId.DataBind();
                }

                Label1.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                    //txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                    Label1.Text = "";
                }
                else
                {
                    Label1.Text = "Patient name does not exit";
                }
        }
        catch (Exception)
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
        }
    }
}