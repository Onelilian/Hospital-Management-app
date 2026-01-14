using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_NurseTreatmentSheetuc : System.Web.UI.UserControl
{
    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, StaffId, NurseId, edate;
    private int count = 0, existingRec = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (user != null)
            {
                EmployeeNumber = user.Values["EmployeeNumber"];
                sname = user.Values["sname"];
                RoleDesc = user.Values["Rolename"];
                RoleId = user.Values["RoleId"];
                StaffId = user.Values["StaffId"];

                if (!IsPostBack)
                {
                    DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
                    DateTime trtmnt20daysBack = DateTime.UtcNow.AddHours(1).AddDays(-20).Date;
                    txtTreatmentDate.Text = currDate.ToString("yyyy-MM-dd");

                    if (Page.Request["id"] != null)
                    {
                        int patId = Convert.ToInt32(Page.Request["Id"]);

                        var existGrd = (from i in db.PatientAdmissions
                                        where i.PatientId == patId
                                        orderby i.AdmissionId descending
                                        select i).ToList().Take(1).SingleOrDefault();

                        if (existGrd != null)
                        {
                            //Pull a max of 20 days back and not today.
                            var prevTreatment = (from i in db.tblTreatmentSheets
                                                 where i.TreatmentDate >= trtmnt20daysBack
                                                 && i.TreatmentDate != currDate
                                                 && i.PatientId == patId
                                                 orderby i.TreatmentDate, i.TreatmentTime, i.TreatmentSheetId ascending
                                                 select new
                                                 {
                                                     TreatmentDate = getTrmtDate(i.TreatmentDate),
                                                     i.TreatmentSheetId,
                                                     TreatmentTime = getTrmtTime(i.TreatmentTime),
                                                     i.TreatmentType,
                                                     i.TreatmentName,
                                                     i.Dosage,
                                                     i.TreatmentRoute
                                                 }).ToList();

                            if (prevTreatment.Count() > 0)
                            {
                                lvSameAdmssnPrevTreatmentComment.DataSource = prevTreatment;
                                lvSameAdmssnPrevTreatmentComment.DataBind();
                                hidePrevTreatmentComment.Visible = true;
                            }
                        }

                        hfPatientId.Value = this.Page.Request["id"];
                        txtSearch.Text = getPatientName(Convert.ToInt32(this.Page.Request["id"]));
                        lblPatientName.InnerText = txtSearch.Text.ToUpper();
                        getPrevTreatmentData(currDate);
                    }
                }
                else
                {
                    //
                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected string getTrmtDate(DateTime? dt)
    {
        string dat = string.Empty;

        if (dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("MMM dd, yyyy");
        }

        return dat;
    }

    protected string getTrmtTime(string trtmtTime)
    {
        string dat = string.Empty;

        if (!string.IsNullOrEmpty(trtmtTime))
            dat = Convert.ToDateTime(trtmtTime).ToString("hh:mm tt");

        return dat;
    }

    protected string getPatientName(int? id)
    {
        string sname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();

        if (!string.IsNullOrEmpty(p.MidleName))
        {
            sname = p.FirstName + " " + p.MidleName + " " + p.LastName + " - " + p.ReferenceCardNumber;
        }
        else if (!string.IsNullOrEmpty(p.Title))
        {
            sname = p.Title + " " + p.FirstName + " " + p.MidleName + " " + p.LastName + " - " + p.ReferenceCardNumber;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName + " - " + p.ReferenceCardNumber;
        }

        return sname;
    }

    protected void getPrevTreatmentData(DateTime? selDate)
    {
        MessageLabel.Text = string.Empty;
        int patId = 0;

        if (!string.IsNullOrEmpty(hfPatientId.Value))
        {
            patId = Convert.ToInt32(hfPatientId.Value);

            var stu = (from u in db.tblTreatmentSheets
                       where u.PatientId == patId
                       && u.TreatmentDate == selDate
                       orderby u.TreatmentSheetId ascending
                       select new
                       {
                           u.TreatmentSheetId,
                           u.TreatmentTime,
                           u.Dosage,
                           u.TreatmentRoute,
                           u.TreatmentName
                       }).Distinct().ToList();
            if (stu.Count() > 0)
            {
                grdSiblingRecords.DataSource = stu;
                grdSiblingRecords.DataBind();

                grdSiblingRecords.Visible = true;
                hideGrid.Visible = true;
                SubmitButton.Text = "Edit";

                foreach (ListViewItem lv in grdSiblingRecords.Items)
                {
                    HiddenField TreatmentSheetId = (HiddenField)lv.FindControl("TreatmentSheetId");
                    TextBox TreatmentTime = (TextBox)lv.FindControl("TreatmentTime");
                    DropDownList ddlTreatmentType = (DropDownList)lv.FindControl("ddlTreatmentType");
                    TextBox Dosage = (TextBox)lv.FindControl("Dosage");
                    TextBox TreatmentRoute = (TextBox)lv.FindControl("TreatmentRoute");
                    TextBox TreatmentName = (TextBox)lv.FindControl("TreatmentName");

                    int trmtShtId = 0;

                    if (!string.IsNullOrEmpty(TreatmentSheetId.Value))
                        trmtShtId = Convert.ToInt32(TreatmentSheetId.Value);

                    var existGrd = (from i in db.tblTreatmentSheets
                                    where i.TreatmentSheetId == trmtShtId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        ddlTreatmentType.SelectedValue = Convert.ToString(existGrd.TreatmentType);
                    }

                    ddlTreatmentType.Enabled = false;
                    ddlTreatmentType.BackColor = System.Drawing.Color.White;
                    ddlTreatmentType.CssClass = "form-control";

                    TreatmentName.Enabled = false;
                    TreatmentName.BackColor = System.Drawing.Color.White;
                    TreatmentName.CssClass = "form-control";

                    TreatmentTime.Enabled = false;
                    TreatmentTime.BackColor = System.Drawing.Color.White;
                    TreatmentTime.CssClass = "form-control";

                    Dosage.Enabled = false;
                    Dosage.BackColor = System.Drawing.Color.White;
                    Dosage.CssClass = "form-control";

                    TreatmentRoute.Enabled = false;
                    TreatmentRoute.BackColor = System.Drawing.Color.White;
                    TreatmentRoute.CssClass = "form-control";
                }

                SetInitialRow();
            }
            else
            {
                grdSiblingRecords.Visible = false;
                SetInitialRow();
                SubmitButton.Text = "Submit";
            }
        }
        else
        {
            MessageLabel.Text = "";
            MessageLabel.Focus();

            grdSiblingRecords.Visible = false;
            SetInitialRow();
            SubmitButton.Text = "Submit";
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            MessageLabel.Text = string.Empty;

            if (SubmitButton.Text == "Submit")
            {
                if (!string.IsNullOrEmpty(hfPatientId.Value))
                {
                    int NoRecords = gvStudentSigblings.Items.Count();
                    int patientId = Convert.ToInt32(hfPatientId.Value);

                    foreach (ListViewItem lv in gvStudentSigblings.Items)
                    {
                        TextBox TreatmentTime = (TextBox)lv.FindControl("TreatmentTime");
                        DropDownList ddlTreatmentType = (DropDownList)lv.FindControl("ddlTreatmentType");
                        TextBox TreatmentName = (TextBox)lv.FindControl("TreatmentName");
                        TextBox Dosage = (TextBox)lv.FindControl("Dosage");
                        TextBox TreatmentRoute = (TextBox)lv.FindControl("TreatmentRoute");

                        DateTime trmtDate = Convert.ToDateTime(txtTreatmentDate.Text);

                        if (TreatmentTime.Text != "" && ddlTreatmentType.SelectedValue != "Select Treatment Type")
                            insertData(patientId, trmtDate, TreatmentTime.Text, Dosage.Text, TreatmentRoute.Text, ddlTreatmentType.SelectedValue, TreatmentName.Text);
                    }

                    if (count > 0)
                    {
                        string msgs = count + " treatment(s) was/were successfully recorded.";
                        Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='NurseTreatmentSheet.aspx';</script>");
                    }
                    else
                    {
                        MessageLabel.Text = "No treatment was recorded for this patient in the selected date.";
                        MessageLabel.Focus();
                    }
                }
                else
                {
                    MessageLabel.Text = "Please search and select a patient from the list displayed in the search box.";
                    MessageLabel.Focus();
                }
            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";

                foreach (ListViewItem lv in grdSiblingRecords.Items)
                {
                    TextBox TreatmentTime = (TextBox)lv.FindControl("TreatmentTime");
                    DropDownList ddlTreatmentType = (DropDownList)lv.FindControl("ddlTreatmentType");
                    TextBox Dosage = (TextBox)lv.FindControl("Dosage");
                    TextBox TreatmentRoute = (TextBox)lv.FindControl("TreatmentRoute");
                    TextBox TreatmentName = (TextBox)lv.FindControl("TreatmentName");

                    TreatmentTime.Enabled = true;
                    ddlTreatmentType.Enabled = true;
                    Dosage.Enabled = true;
                    TreatmentRoute.Enabled = true;
                    TreatmentName.Enabled = true;
                }
            }
            else if (SubmitButton.Text == "Save")
            {
                int NoRecords = grdSiblingRecords.Items.Count();

                if (!string.IsNullOrEmpty(hfPatientId.Value))
                {
                    int patientId = Convert.ToInt32(hfPatientId.Value);

                    foreach (ListViewItem lv in grdSiblingRecords.Items)
                    {
                        HiddenField TreatmentSheetId = (HiddenField)lv.FindControl("TreatmentSheetId");
                        TextBox TreatmentTime = (TextBox)lv.FindControl("TreatmentTime");
                        DropDownList ddlTreatmentType = (DropDownList)lv.FindControl("ddlTreatmentType");
                        TextBox TreatmentName = (TextBox)lv.FindControl("TreatmentName");
                        TextBox Dosage = (TextBox)lv.FindControl("Dosage");
                        TextBox TreatmentRoute = (TextBox)lv.FindControl("TreatmentRoute");

                        int trmtShtId = Convert.ToInt32(TreatmentSheetId.Value);
                        if (TreatmentTime.Text != "" && ddlTreatmentType.SelectedValue != "Select Treatment Type")
                            UpdateData(patientId, trmtShtId, TreatmentTime.Text, Dosage.Text, TreatmentRoute.Text, ddlTreatmentType.SelectedValue, TreatmentName.Text);
                    }

                    if (gvStudentSigblings.Items.Count() > 0)
                        NoRecords += gvStudentSigblings.Items.Count();

                    foreach (ListViewItem lv in gvStudentSigblings.Items)
                    {
                        TextBox TreatmentTime = (TextBox)lv.FindControl("TreatmentTime");
                        DropDownList ddlTreatmentType = (DropDownList)lv.FindControl("ddlTreatmentType");
                        TextBox Dosage = (TextBox)lv.FindControl("Dosage");
                        TextBox TreatmentRoute = (TextBox)lv.FindControl("TreatmentRoute");
                        TextBox TreatmentName = (TextBox)lv.FindControl("TreatmentName");

                        DateTime trmtDate = Convert.ToDateTime(txtTreatmentDate.Text);

                        if (TreatmentTime.Text != "" && ddlTreatmentType.SelectedValue != "Select Treatment Type")
                            insertData(patientId, trmtDate, TreatmentTime.Text, Dosage.Text, TreatmentRoute.Text, ddlTreatmentType.SelectedValue, TreatmentName.Text);
                    }
                }

                if (count > 0)
                {
                    string msgs = count + " treatment(s) was/were successfully updated.";
                    Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='NurseTreatmentSheet.aspx';</script>");
                }
                else
                {
                    MessageLabel.Text = "No grade was updated.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void insertData(int? patId, DateTime? trmtDate, string trmtTime, string dosage, string trmtRoute, string trmtType, string trmtName)
    {
        tblTreatmentSheet gd = new tblTreatmentSheet();
        gd.PatientId = Convert.ToInt32(patId);
        gd.TreatmentDate = trmtDate;
        gd.TreatmentTime = trmtTime;
        gd.Dosage = dosage;
        gd.TreatmentRoute = trmtRoute;
        gd.TreatmentType = trmtType;
        gd.TreatmentName = trmtName;
        gd.CreatedBy = Convert.ToInt32(StaffId);
        gd.CreatedDate = DateTime.UtcNow.AddHours(1).Date;

        //Check if Record Exist Before Inserting
        var chk = (from i in db.tblTreatmentSheets
                   where i.PatientId == gd.PatientId
                   && i.TreatmentTime == gd.TreatmentTime
                   && i.TreatmentDate == gd.TreatmentDate
                   && i.TreatmentName == gd.TreatmentName
                   select i).SingleOrDefault();
        if (chk == null)
        {
            db.tblTreatmentSheets.InsertOnSubmit(gd);
            db.SubmitChanges();
            count += 1;
        }
        else
        {
            existingRec += 1;
        }
    }

    protected void UpdateData(int? patId, int? trmtSheetId, string trmtTime, string dosage, string trmtRoute, string trmtType, string trmtName)
    {
        var gd = (from i in db.tblTreatmentSheets
                  where i.TreatmentSheetId == trmtSheetId
                  && i.PatientId == patId
                  select i).SingleOrDefault();
        if (gd != null)
        {
            gd.TreatmentTime = trmtTime;
            gd.Dosage = dosage;
            gd.TreatmentRoute = trmtRoute;
            gd.TreatmentType = trmtType;
            gd.TreatmentName = trmtName;
            gd.ModifiedBy = Convert.ToInt32(StaffId);
            gd.ModifiedDate = DateTime.UtcNow.AddHours(1).Date;

            db.SubmitChanges();
            count += 1;
        }
        else
        {
            existingRec += 1;
        }
    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }

    protected void gvStudentSigblings_ItemDataBound(object sender, ListViewItemEventArgs e)
    {

    }
    protected void gvStudentSigblings_ItemCreated(object sender, ListViewItemEventArgs e)
    {
        //
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("TreatmentSheetId", typeof(string)));
        dt.Columns.Add(new DataColumn("TreatmentTime", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlTreatmentType", typeof(string)));
        dt.Columns.Add(new DataColumn("TreatmentName", typeof(string)));
        dt.Columns.Add(new DataColumn("Dosage", typeof(string)));
        dt.Columns.Add(new DataColumn("TreatmentRoute", typeof(string)));
        dr = dt.NewRow();

        dr["TreatmentSheetId"] = string.Empty;
        dr["TreatmentTime"] = string.Empty;
        dr["ddlTreatmentType"] = string.Empty;
        dr["TreatmentName"] = string.Empty;
        dr["Dosage"] = string.Empty;
        dr["TreatmentRoute"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        gvStudentSigblings.DataSource = dt;
        gvStudentSigblings.DataBind();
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
                    DropDownList ddlTreatmentType = (gvStudentSigblings.Items[u].FindControl("ddlTreatmentType") as DropDownList);
                    TextBox TreatmentTime = (gvStudentSigblings.Items[u].FindControl("TreatmentTime") as TextBox);
                    TextBox TreatmentName = (gvStudentSigblings.Items[u].FindControl("TreatmentName") as TextBox);
                    TextBox Dosage = (gvStudentSigblings.Items[u].FindControl("Dosage") as TextBox);
                    TextBox TreatmentRoute = (gvStudentSigblings.Items[u].FindControl("TreatmentRoute") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        TreatmentTime.Text = dt.Rows[u]["TreatmentTime"].ToString();
                        TreatmentName.Text = dt.Rows[u]["TreatmentName"].ToString();
                        Dosage.Text = dt.Rows[u]["Dosage"].ToString();
                        TreatmentRoute.Text = dt.Rows[u]["TreatmentRoute"].ToString();

                        ddlTreatmentType.Items.FindByValue(dt.Rows[u]["ddlTreatmentType"].ToString()).Selected = true;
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
                    DropDownList ddlTreatmentType = (gvStudentSigblings.Items[u].FindControl("ddlTreatmentType") as DropDownList);
                    TextBox TreatmentTime = (gvStudentSigblings.Items[u].FindControl("TreatmentTime") as TextBox);
                    TextBox TreatmentName = (gvStudentSigblings.Items[u].FindControl("TreatmentName") as TextBox);
                    TextBox Dosage = (gvStudentSigblings.Items[u].FindControl("Dosage") as TextBox);
                    TextBox TreatmentRoute = (gvStudentSigblings.Items[u].FindControl("TreatmentRoute") as TextBox);

                    drCurrentRow = dtCurrentTable.NewRow();

                    //Store Previous Row Data to DataTable
                    dtCurrentTable.Rows[u]["ddlTreatmentType"] = ddlTreatmentType.SelectedValue;
                    dtCurrentTable.Rows[u]["TreatmentTime"] = TreatmentTime.Text;
                    dtCurrentTable.Rows[u]["TreatmentName"] = TreatmentName.Text;
                    dtCurrentTable.Rows[u]["Dosage"] = Dosage.Text;
                    dtCurrentTable.Rows[u]["TreatmentRoute"] = TreatmentRoute.Text;
                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Save Previous Row Data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                gvStudentSigblings.DataSource = dtCurrentTable;
                gvStudentSigblings.DataBind();
            }
        }
        else
        {
            Response.Write("ViewState is null");
        }

        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
        if (txtTreatmentDate.Text != "")
            currDate = Convert.ToDateTime(txtTreatmentDate.Text);
        DateTime trtmnt20daysBack = currDate.AddDays(-20).Date;

        int patId = 0;

        if (!string.IsNullOrEmpty(hfPatientId.Value))
            patId = Convert.ToInt32(hfPatientId.Value);

        var existGrd = (from i in db.PatientAdmissions
                        where i.PatientId == patId
                        orderby i.AdmissionId descending
                        select i).ToList().Take(1).SingleOrDefault();

        if (existGrd != null)
        {
            //Pull a max of 20 days back and not today.
            var prevTreatment = (from i in db.tblTreatmentSheets
                                 where i.TreatmentDate >= trtmnt20daysBack
                                 && i.TreatmentDate != currDate
                                 && i.PatientId == patId
                                 orderby i.TreatmentDate, i.TreatmentTime, i.TreatmentSheetId ascending
                                 select new
                                 {
                                     TreatmentDate = getTrmtDate(i.TreatmentDate),
                                     i.TreatmentSheetId,
                                     TreatmentTime = getTrmtTime(i.TreatmentTime),
                                     i.TreatmentType,
                                     i.TreatmentName,
                                     i.Dosage,
                                     i.TreatmentRoute
                                 }).ToList();

            if (prevTreatment.Count() > 0)
            {
                lvSameAdmssnPrevTreatmentComment.DataSource = prevTreatment;
                lvSameAdmssnPrevTreatmentComment.DataBind();
                hidePrevTreatmentComment.Visible = true;
            }
        }

        lblPatientName.InnerText = txtSearch.Text.ToUpper();
        getPrevTreatmentData(currDate);
    }
}