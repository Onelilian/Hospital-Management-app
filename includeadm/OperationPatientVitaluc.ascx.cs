using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_OperationPatientVitaluc : System.Web.UI.UserControl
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


    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("txtVisitDate", typeof(string)));
        dt.Columns.Add(new DataColumn("OperationPatientVitalId", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPatientTem1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPatientBp1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtPulseRate1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtRespRate1", typeof(string)));
        dt.Columns.Add(new DataColumn("txtVisitTime1", typeof(string)));
        dr = dt.NewRow();

        dr["txtVisitDate"] = string.Empty;
        dr["OperationPatientVitalId"] = string.Empty;
        dr["txtPatientTem1"] = string.Empty;
        dr["txtPatientBp1"] = string.Empty;
        dr["txtPulseRate1"] = string.Empty;
        dr["txtRespRate1"] = string.Empty;
        dr["txtVisitTime1"] = DateTime.Now.ToString("HH:mm:ss");

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        grdPatientRecords.DataSource = dt;
        grdPatientRecords.DataBind();
        hidefollowupVitals.Visible = true;

    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        //try
        //{
            if (hidefollowupVitals.Visible == true)
            {
                AddNewRowToGrid();
            }
            else
            {
                hidefollowupVitals.Visible = true;
            }
        //}
        //catch (Exception ex)
        //{

        //}
    }

    protected void grdPatientRecords_ItemDataBound(object sender, ListViewItemEventArgs e)
    {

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
                    HiddenField OperationPatientVitalId = (grdPatientRecords.Items[u].FindControl("OperationPatientVitalId") as HiddenField);
                    TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                    TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                    TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                    TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                    TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);
                    TextBox txtVisitDate = (grdPatientRecords.Items[u].FindControl("txtVisitDate") as TextBox);

                    dtCurrentTable.Rows[u]["OperationPatientVitalId"] = OperationPatientVitalId.Value;
                    dtCurrentTable.Rows[u]["txtPatientTem1"] = txtPatientTem1.Text;
                    dtCurrentTable.Rows[u]["txtPatientBp1"] = txtPatientBp1.Text;
                    dtCurrentTable.Rows[u]["txtPulseRate1"] = txtPulseRate1.Text;
                    dtCurrentTable.Rows[u]["txtRespRate1"] = txtRespRate1.Text;
                    dtCurrentTable.Rows[u]["txtVisitTime1"] = txtVisitTime1.Text;
                    dtCurrentTable.Rows[u]["txtVisitDate"] = txtVisitDate.Text;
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
                    dt.Columns.Add(new DataColumn("OperationPatientVitalId", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtPatientTem1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtPatientBp1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtPulseRate1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtRespRate1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtVisitTime1", typeof(string)));
                    dt.Columns.Add(new DataColumn("txtVisitDate", typeof(string)));
                    dr = dt.NewRow();

                    HiddenField OperationPatientVitalId = (grdPatientRecords.Items[u].FindControl("OperationPatientVitalId") as HiddenField);
                    TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                    TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                    TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                    TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                    TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);
                    TextBox txtVisitDate = (grdPatientRecords.Items[u].FindControl("txtVisitDate") as TextBox);

                    dr["OperationPatientVitalId"] = OperationPatientVitalId.Value;
                    dr["txtPatientTem1"] = txtPatientTem1.Text;
                    dr["txtPatientBp1"] = txtPatientBp1.Text;
                    dr["txtPulseRate1"] = txtPulseRate1.Text;
                    dr["txtRespRate1"] = txtRespRate1.Text;
                    dr["txtVisitTime1"] = txtVisitTime1.Text;
                    dr["txtVisitDate"] = txtVisitDate.Text;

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
                        HiddenField OperationPatientVitalId = (grdPatientRecords.Items[u].FindControl("OperationPatientVitalId") as HiddenField);
                        TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                        TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                        TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                        TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                        TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);
                        TextBox txtVisitDate = (grdPatientRecords.Items[u].FindControl("txtVisitDate") as TextBox);

                        dtCurrentTable.Rows[u]["OperationPatientVitalId"] = OperationPatientVitalId.Value;
                        dtCurrentTable.Rows[u]["txtPatientTem1"] = txtPatientTem1.Text;
                        dtCurrentTable.Rows[u]["txtPatientBp1"] = txtPatientBp1.Text;
                        dtCurrentTable.Rows[u]["txtPulseRate1"] = txtPulseRate1.Text;
                        dtCurrentTable.Rows[u]["txtRespRate1"] = txtRespRate1.Text;
                        dtCurrentTable.Rows[u]["txtVisitTime1"] = txtVisitTime1.Text;
                        dtCurrentTable.Rows[u]["txtVisitDate"] = txtVisitDate.Text;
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
                    HiddenField OperationPatientVitalId = (grdPatientRecords.Items[u].FindControl("OperationPatientVitalId") as HiddenField);
                    TextBox txtPatientTem1 = (grdPatientRecords.Items[u].FindControl("txtPatientTem1") as TextBox);
                    TextBox txtPatientBp1 = (grdPatientRecords.Items[u].FindControl("txtPatientBp1") as TextBox);
                    TextBox txtPulseRate1 = (grdPatientRecords.Items[u].FindControl("txtPulseRate1") as TextBox);
                    TextBox txtRespRate1 = (grdPatientRecords.Items[u].FindControl("txtRespRate1") as TextBox);
                    TextBox txtVisitTime1 = (grdPatientRecords.Items[u].FindControl("txtVisitTime1") as TextBox);
                    TextBox txtVisitDate = (grdPatientRecords.Items[u].FindControl("txtVisitDate") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        OperationPatientVitalId.Value = dt.Rows[u]["OperationPatientVitalId"].ToString();
                        txtPatientTem1.Text = dt.Rows[u]["txtPatientTem1"].ToString();
                        txtPatientBp1.Text = dt.Rows[u]["txtPatientBp1"].ToString();
                        txtPulseRate1.Text = dt.Rows[u]["txtPulseRate1"].ToString();
                        txtRespRate1.Text = dt.Rows[u]["txtRespRate1"].ToString();
                        txtVisitTime1.Text = dt.Rows[u]["txtVisitTime1"].ToString();
                        txtVisitDate.Text = dt.Rows[u]["txtVisitDate"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }


    protected void AddPatientVisitation(int? PatId)
    {
        //try
        //{
        records = Convert.ToInt32(grdPatientRecords.Items.Count);

        foreach (ListViewItem lv in grdPatientRecords.Items)
        {
            TextBox txtPatientTem1 = (lv.FindControl("txtPatientTem1") as TextBox);
            TextBox txtPatientBp1 = (lv.FindControl("txtPatientBp1") as TextBox);
            TextBox txtPulseRate1 = (lv.FindControl("txtPulseRate1") as TextBox);
            TextBox txtRespRate1 = (lv.FindControl("txtRespRate1") as TextBox);
            TextBox txtVisitTime1 = (lv.FindControl("txtVisitTime1") as TextBox);
            TextBox txtVisitDate = (lv.FindControl("txtVisitDate") as TextBox);

            DateTime VisitDate = DateTime.UtcNow.Date;
            string VisitTme = string.Empty;

            if (!string.IsNullOrEmpty(txtPatientTem1.Text))
            {
                if (!string.IsNullOrEmpty(txtVisitDate.Text))
                    VisitDate = Convert.ToDateTime(txtVisitDate.Text).Date;
            }
            if (!string.IsNullOrEmpty(txtVisitTime1.Text))
                VisitTme = txtVisitTime1.Text;

            var stu = (from u in db.Patients
                       where u.PatientId == PatId
                       select u).SingleOrDefault();
            if (stu != null)
            {
                //Update Patient Visitation Followup table
                var fup = (from u in db.tblOperationPatientVitals
                           where u.PatientId == PatId
                           && u.VisitDate == VisitDate
                           && u.VisitTme == VisitTme
                           orderby u.OperationPatientVitalId descending
                           select u).Take(1).SingleOrDefault();
                if (fup != null)
                {
                    if (!string.IsNullOrEmpty(txtPulseRate1.Text))
                        fup.PulseRate = txtPulseRate1.Text;
                    if (!string.IsNullOrEmpty(txtPatientTem1.Text))
                        fup.PatientTemperature = txtPatientTem1.Text;
                    if (!string.IsNullOrEmpty(txtPatientBp1.Text))
                        fup.PatientBP = txtPatientBp1.Text;
                    if (!string.IsNullOrEmpty(txtRespRate1.Text))
                        fup.RespiratoryRate = txtRespRate1.Text;
                    if (!string.IsNullOrEmpty(txtVisitTime1.Text))
                        fup.VisitTme = txtVisitTime1.Text;
                    if (!string.IsNullOrEmpty(txtVisitDate.Text))
                        fup.VisitDate = Convert.ToDateTime(txtVisitDate.Text).Date;

                    //save to db
                    db.SubmitChanges();
                    rowcount = rowcount + 1;
                }
                else
                {
                    tblOperationPatientVital pvf = new tblOperationPatientVital();
                    pvf.PatientId = PatId;
                    //pvf.PatientVisitRecordId = PatVId;
                    if (!string.IsNullOrEmpty(txtPulseRate1.Text))
                        pvf.PulseRate = txtPulseRate1.Text;
                    if (!string.IsNullOrEmpty(txtPatientTem1.Text))
                        pvf.PatientTemperature = txtPatientTem1.Text;
                    if (!string.IsNullOrEmpty(txtPatientBp1.Text))
                        pvf.PatientBP = txtPatientBp1.Text;
                    if (!string.IsNullOrEmpty(txtRespRate1.Text))
                        pvf.RespiratoryRate = txtRespRate1.Text;
                    if (!string.IsNullOrEmpty(txtVisitTime1.Text))
                        pvf.VisitTme = txtVisitTime1.Text;
                    if (!string.IsNullOrEmpty(txtVisitDate.Text))
                        pvf.VisitDate = Convert.ToDateTime(txtVisitDate.Text).Date;

                    db.tblOperationPatientVitals.InsertOnSubmit(pvf);
                    db.SubmitChanges();
                    rowcount = rowcount + 1;

                    if (pvf.OperationPatientVitalId > 0)
                    {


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

    protected void getPatientVisitationData(int? PatId)
    {
        var stu = (from u in db.tblOperationPatientVitals
                   join ps in db.Patients on u.PatientId equals ps.PatientId
                   where u.PatientId == ps.PatientId && ps.PatientId == PatId
                   // && u.PatientVisitRecordId == PatVId
                   select new
                   {
                       u.PatientBP,
                       u.PatientTemperature,
                       u.RespiratoryRate,
                       u.PulseRate,
                       PatientVisitationId = u.PatientVisitRecordId,
                       u.VisitTme,
                       u.PatientId,
                       u.VisitDate,
                       u.ProcedureID,
                       u.OperationPatientVitalId
                   }).Distinct().ToList();
        if (stu.Count() > 0)
        {
            grdPatientRecords.DataSource = stu;
            grdPatientRecords.DataBind();
            hidefollowupVitals.Visible = true;

            foreach (ListViewItem lv in grdPatientRecords.Items)
            {
                HiddenField OperationPatientVitalId = (lv.FindControl("OperationPatientVitalId") as HiddenField);
                TextBox txtPatientTem1 = (lv.FindControl("txtPatientTem1") as TextBox);
                TextBox txtPatientBp1 = (lv.FindControl("txtPatientBp1") as TextBox);
                TextBox txtPulseRate1 = (lv.FindControl("txtPulseRate1") as TextBox);
                TextBox txtRespRate1 = (lv.FindControl("txtRespRate1") as TextBox);
                TextBox txtVisitTime1 = (lv.FindControl("txtVisitTime1") as TextBox);
                TextBox txtVisitDate = (lv.FindControl("txtVisitDate") as TextBox);

                if (!string.IsNullOrEmpty(OperationPatientVitalId.Value))
                {
                    var std = (from u in db.tblOperationPatientVitals
                               join ps in db.Patients on u.PatientId equals ps.PatientId
                               where u.PatientId == ps.PatientId && ps.PatientId == PatId
                               //&& u.PatientVisitRecordId == PatVId
                               && u.OperationPatientVitalId == Convert.ToInt32(OperationPatientVitalId.Value)
                               select new
                               {
                                   u.PatientBP,
                                   u.PatientTemperature,
                                   u.RespiratoryRate,
                                   u.PulseRate,
                                   PatientVisitationId = u.PatientVisitRecordId,
                                   u.VisitTme,
                                   u.PatientId,
                                   u.VisitDate,
                                   u.PatientVisitRecordId,
                                   u.OperationPatientVitalId
                               }).SingleOrDefault();
                    if (std != null)
                    {
                        txtPatientTem1.Text = std.PatientTemperature;
                        txtPatientBp1.Text = std.PatientBP;
                        txtPulseRate1.Text = std.PulseRate;
                        txtRespRate1.Text = std.RespiratoryRate;
                        txtVisitTime1.Text = std.VisitTme;
                        txtVisitDate.Text = Convert.ToDateTime(std.VisitDate).ToString("yyyy-MM-dd");
                    }
                    if (!string.IsNullOrEmpty(std.PatientTemperature))
                        txtPatientTem1.Enabled = false;
                    txtPatientTem1.BackColor = System.Drawing.Color.White;
                    txtPatientTem1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.PatientBP))
                        txtPatientBp1.Enabled = false;
                    txtPatientBp1.BackColor = System.Drawing.Color.White;
                    txtPatientBp1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.PulseRate))
                        txtPulseRate1.Enabled = false;
                    txtPulseRate1.BackColor = System.Drawing.Color.White;
                    txtPulseRate1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.RespiratoryRate))
                        txtRespRate1.Enabled = false;
                    txtRespRate1.BackColor = System.Drawing.Color.White;
                    txtRespRate1.CssClass = "form-control";

                    if (!string.IsNullOrEmpty(std.VisitTme))
                        txtVisitTime1.Enabled = false;
                    txtVisitTime1.BackColor = System.Drawing.Color.White;
                    txtVisitTime1.CssClass = "form-control";

                    if (std.VisitDate != null)
                        txtVisitDate.Enabled = false;
                    txtVisitDate.BackColor = System.Drawing.Color.White;
                    txtVisitDate.CssClass = "form-control";
                }
            }

            //AddNewRowToGrid();
        }

    }

    private int rowcount = 0, records = 0;
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
        {
            PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            AddPatientVisitation(PatId);

            if (rowcount <= records)
            {
                string Messagex = rowcount + " record(s) of operation vitals for " + txtSearch.Text + " was/were successfully recorded.";
                Response.Write("<script language='javascript'>window.alert('" + Messagex + "');window.location='OperationPatientVital';</script>");
            }
            else
            {
                string msgs = rowcount + " row of operation vitals for " + txtSearch.Text + " was recorded.";
                Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='OperationPatientVital';</script>");
            }
        }
    }

    protected void Submit(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(hfStaffId.Value))
        {
            int patId = Convert.ToInt32(hfStaffId.Value);
            getPatientVisitationData(patId);
            SetInitialRow();
        }
    }
}