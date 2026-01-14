using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_VSObservationAdd : System.Web.UI.UserControl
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
                    getData();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Error encountered while loading page, you will be redirected to view VS observation page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VSObservationView.aspx';</script>");
        }
    }
    protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var p = from i in db.Patients
                        join w in db.VSObservationCharts on i.PatientId equals w.PatientId
                        where w.ObservationChartId.ToString() == id
                        select new
                        {
                            Name = i.FirstName + " " + i.LastName,
                            i.PatientId
                        };
                if (p.Count() > 0)
                {
                    ddlpatient.DataSource = p;
                    ddlpatient.DataTextField = "Name";
                    ddlpatient.DataValueField = "PatientId";
                    ddlpatient.DataBind();
                }

                //Bind data to upper textboxes.
                var m = (from i in db.Patients
                         join w in db.VSObservationCharts on i.PatientId equals w.PatientId
                         where w.ObservationChartId.ToString() == id
                         select new
                         {
                             Name = i.FirstName.ToUpper() + " " + i.LastName.ToUpper(),
                             i.PatientId,
                             i.DOB,
                             i.Gender
                        }).SingleOrDefault();
                if (m != null)
                {
                    txtAge.Text = m.DOB;
                    //txtname.Text = m.Name;
                    if(m.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if(m.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                }
            }


            var s = from k in db.Staffs
                    where k.StaffCategory.StaffCatDescr == "Nurse"
                    && k.StaffNumber == EmployeeNumber
                    select new
                    {
                        Name = k.FirstName + " " + k.LastName + "_" + k.StaffCategory.StaffCatDescr,
                        k.StaffID
                    };
            if (s.Count() > 0)
            {
                ddlObs.DataSource = s;
                ddlObs.DataTextField = "Name";
                ddlObs.DataValueField = "StaffID";
                ddlObs.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.VSObservationCharts
                         where a.ObservationChartId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtDescr.Text = o.ObserveDesr;
                    txtDate.Text = o.ObserveDate;
                    txtP.Text = o.P;
                    txtRemark.Text = o.Remark;
                    txtR.Text = o.R;
                    txtT.Text = o.T;
                    txtTime.Text = o.ObserveTime;
                    ddlpatient.SelectedValue = Convert.ToString(o.PatientId);
                    ddlBp.Text = o.BP;
                    ddlObs.SelectedValue = Convert.ToString(o.ObserveBy);

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }
            }
        }
        catch(Exception ex)
        {
            lblMessage.Text = "Unable to contact database server, please try again.";
            lblMessage.Focus();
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

                    VSObservationChart v = new VSObservationChart();
                    v.ObserveDate = txtDate.Text;
                    v.ObserveTime = txtTime.Text;
                    v.P = txtP.Text;
                    v.R = txtR.Text;
                    v.T = txtT.Text;
                    v.ObserveTime = txtTime.Text;
                    v.ObserveDesr = txtDescr.Text;
                    v.PatientId = Convert.ToInt32(ddlpatient.SelectedValue);
                    v.ObserveBy = Convert.ToInt32(ddlObs.SelectedValue);
                    v.BP = ddlBp.Text;
                    v.Remark = txtRemark.Text;
                    v.CreatedBy = sname;
                    v.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    db.VSObservationCharts.InsertOnSubmit(v);
                    db.SubmitChanges();

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "ObservationChartId, PatientVisitRecordId, PatientID, ObserverDescr, ObserveBy, BP, Remark, ObserveDate, ObserveTime, T, R, P";
                    newvalue = v.ObservationChartId.ToString() + ", " + v.PatientVisitRecordId.ToString() + ", " + v.PatientId.ToString() + ", " + v.ObserveDesr + ", " + v.ObserveBy.ToString() + ", " + v.BP + ", " + v.Remark + ", " + v.ObserveDate + ", " + v.ObserveTime + ", " + v.T + ", " + v.R + ", " + v.P;
                    u.insertAtrail("VSObservationChart", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                    //audit trail ends here

                    lblMessage.Text = ddlpatient.SelectedItem.Text + " Chart " + " record is saved.";
                    string Message = lblMessage.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VSObservationView.aspx';</script>");

                }
            }
            catch(Exception ex)
            {
                lblMessage.Text = "Unable to save " + ddlpatient.SelectedItem.Text + " VS obervation record, please try again.";
                lblMessage.Focus();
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

                        id = this.Page.Request["id"];
                        var v = (from a in db.VSObservationCharts
                                 where a.ObservationChartId.ToString() == id
                                 select a).SingleOrDefault();

                        var au = (from a in db.VSObservationCharts
                                  where a.ObservationChartId.ToString() == id
                                  select a).SingleOrDefault();

                        string ObservationChartId = au.ObservationChartId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string PatientID = au.PatientId.ToString();
                        string ObserverDescr = au.ObserveDesr;
                        string ObserveBy = au.ObserveBy.ToString();
                        string BP = au.BP;
                        string Remark = au.Remark;
                        string ObserveDate = au.ObserveDate;
                        string ObserveTime = au.ObserveTime;
                        string T = au.T;
                        string R = au.R;
                        string P = au.P;

                        v.ObserveDate = txtDate.Text;
                        v.ObserveTime = txtTime.Text;
                        v.P = txtP.Text;
                        v.R = txtR.Text;
                        v.T = txtT.Text;
                        v.ObserveTime = txtTime.Text;
                        v.ObserveDesr = txtDescr.Text;
                        v.PatientId = Convert.ToInt32(ddlpatient.SelectedValue);
                        v.ObserveBy = Convert.ToInt32(ddlObs.SelectedValue);
                        v.BP = ddlBp.Text;
                        v.Remark = txtRemark.Text;
                        v.ModifiedBy = EmployeeNumber;
                        v.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ObservationChartId, PatientVisitRecordId, PatientID, ObserverDescr, ObserveBy, BP, Remark, ObserveDate, ObserveTime, T, R, P";
                        newvalue = v.ObservationChartId.ToString() + ", " + v.PatientVisitRecordId.ToString() + ", " + v.PatientId.ToString() + ", " + v.ObserveDesr + ", " + v.ObserveBy.ToString() + ", " + v.BP + ", " + v.Remark + ", " + v.ObserveDate + ", " + v.ObserveTime + ", " + v.T + ", " + v.R + ", " + v.P;
                        oldvalue = ObservationChartId + ", " + PatientVisitRecordId + ", " + PatientID + ", " + ObserverDescr + ", " + ObserveBy + ", " + BP + ", " + Remark + ", " + ObserveDate + ", " + ObserveTime + ", " + T + ", " + R + ", " + P;
                        u.insertAtrail("VSObservationChart", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        lblMessage.Text = ddlpatient.SelectedItem.Text + " Chart " + " record is updated.";
                        string Message = lblMessage.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='VSObservationView.aspx';</script>");
                    }

                }
            }
            catch(Exception ex)
            {
                lblMessage.Text = "Unable to update " + ddlpatient.SelectedItem.Text + " VS observation record, please try again.";
                lblMessage.Focus();
            }
        }
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("VSObservationView.aspx");
        }
        catch(Exception ex)
        {
            
        }
    }
    protected void NoReadOnly()
    {
        ddlpatient.Enabled = true;
        ddlObs.Enabled = true;
        ddlBp.Enabled = true;
        txtP.ReadOnly = false;
        txtDate.ReadOnly = false;
        txtDescr.ReadOnly = false;
        txtR.ReadOnly = false;
        txtRemark.ReadOnly = false;
        txtT.ReadOnly = false;
        txtTime.ReadOnly = false;
    }
    protected void ReadOnly()
    {
        ddlpatient.Enabled = false;
        ddlpatient.CssClass = "form-control";
        ddlpatient.BackColor = Color.White;

        ddlObs.Enabled = false;
        ddlObs.CssClass = "form-control";
        ddlObs.BackColor = Color.White;

        ddlBp.Enabled = false;
        ddlBp.CssClass = "form-control";
        ddlBp.BackColor = Color.White;

        txtP.ReadOnly = true;
        txtP.CssClass = "form-control";
        txtP.BackColor = Color.White;

        txtDate.ReadOnly = true;
        txtDate.CssClass = "form-control";
        txtDate.BackColor = Color.White;

        txtDescr.ReadOnly = true;
        txtDescr.CssClass = "form-control";
        txtDescr.BackColor = Color.White;

        txtR.ReadOnly = true;
        txtR.CssClass = "form-control";
        txtR.BackColor = Color.White;

        txtRemark.ReadOnly = true;
        txtRemark.CssClass = "form-control";
        txtRemark.BackColor = Color.White;

        txtT.ReadOnly = true;
        txtT.CssClass = "form-control";
        txtT.BackColor = Color.White;

        txtTime.ReadOnly = true;
        txtTime.CssClass = "form-control";
        txtTime.BackColor = Color.White;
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
                ddlpatient.DataSource = c;
                ddlpatient.DataTextField = "Name";
                ddlpatient.DataValueField = "PatientId";
                ddlpatient.DataBind();

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                lblMessage.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            lblMessage.Focus();
        }
    }
}