using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class OperationNotesPrescriptionuc : System.Web.UI.UserControl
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
                    var sp = from s in db.tblProcedures
                             orderby s.ProcedureName ascending
                             select new
                             {
                                 ProcedureName = s.ProcedureName.ToUpper(),
                                 s.ProcedureID
                             };
                    if (sp.Count() > 0)
                    {
                        ddlProcedure.DataSource = sp;
                        ddlProcedure.DataTextField = "ProcedureName";
                        ddlProcedure.DataValueField = "ProcedureID";
                        ddlProcedure.DataBind();
                        ddlProcedure.Items.Insert(0, "Select Procedure");
                    }

                    if (!string.IsNullOrEmpty(Page.Request["ProcedureID"]))
                    {
                        getOperationNotestData();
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

    protected void getOperationNotestData()
    {
        MessageLabel.Text = string.Empty;
        int patId = 0;

        if (!string.IsNullOrEmpty(Page.Request["ProcedureID"]))
        {
            int ProcedureID = Convert.ToInt32((string)(Page.Request["ProcedureID"]));//PatientProcedureId
            patId = Convert.ToInt32((string)(Page.Request["PatientId"]));

            hfPatientId.Value = Page.Request["PatientId"];
            txtSearch.Text = getPatientName(patId);

            var patPro = (from i in db.tblPatientProcedures
                          where i.PatientProcedureID == ProcedureID
                          select i).ToList().SingleOrDefault();

            if (patPro != null)
                ddlProcedure.SelectedValue = patPro.ProcedureID.ToString();

                var stu = (from u in db.tblOperationNotes
                           where u.PatientId == patId && u.ProcedureID == ProcedureID//PatientProcedureId
                       orderby u.OperationNotesId ascending
                           select new
                           {
                               u.OperationNotesId,
                               u.OperationDate,
                               u.NotesAndPrescriptions,
                               u.OperationRemark,
                               u.NoteType,
                               u.CreatedBy,
                               u.ModifiedBy,
                               u.PatientId,
                               u.ProcedureID
                           }).Distinct().ToList();
            if (stu.Count() > 0)
            {
                grdPatientOperationRecords.DataSource = stu;
                grdPatientOperationRecords.DataBind();

                grdPatientOperationRecords.Visible = true;
                hideGrid.Visible = true;
                SubmitButton.Text = "Edit";

                foreach (ListViewItem lv in grdPatientOperationRecords.Items)
                {
                    HiddenField OperationNotesId = (HiddenField)lv.FindControl("OperationNotesId");
                    TextBox OperationDate = (TextBox)lv.FindControl("OperationDate");
                    TextBox NotesAndPrescriptions = (TextBox)lv.FindControl("NotesAndPrescriptions");
                    TextBox OperationRemark = (TextBox)lv.FindControl("OperationRemark");

                    int InputOutputId = 0;

                    if (!string.IsNullOrEmpty(OperationNotesId.Value))
                        InputOutputId = Convert.ToInt32(OperationNotesId.Value);

                    var existGrd = (from i in db.tblOperationNotes
                                    where i.OperationNotesId == InputOutputId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        OperationDate.Text = Convert.ToDateTime(existGrd.OperationDate).ToString("yyyy-MM-dd");
                        NotesAndPrescriptions.Text = Convert.ToString(existGrd.NotesAndPrescriptions);
                        OperationRemark.Text = Convert.ToString(existGrd.OperationRemark);
                        ddlNoteType.SelectedValue = existGrd.NoteType;

                        var pd = (from i in db.tblProcedures
                                  where i.ProcedureID == existGrd.ProcedureID
                                  select i).ToList().SingleOrDefault();
                        if (pd != null)
                        {
                            ddlProcedure.SelectedValue = pd.ProcedureID.ToString();

                            ddlProcedure.Enabled = false;
                            ddlProcedure.BackColor = System.Drawing.Color.White;
                            ddlProcedure.CssClass = "form-control";
                        }
                    }

                    OperationDate.Enabled = false;
                    OperationDate.BackColor = System.Drawing.Color.White;
                    OperationDate.CssClass = "form-control";

                    NotesAndPrescriptions.Enabled = false;
                    NotesAndPrescriptions.BackColor = System.Drawing.Color.White;
                    NotesAndPrescriptions.CssClass = "form-control";

                    OperationRemark.Enabled = false;
                    OperationRemark.BackColor = System.Drawing.Color.White;
                    OperationRemark.CssClass = "form-control";

                }

                SetInitialRow();
            }
            else
            {
                grdPatientOperationRecords.Visible = false;
                SetInitialRow();
                SubmitButton.Text = "Submit";
            }
        }
        else
        {
            MessageLabel.Text = "";
            MessageLabel.Focus();

            grdPatientOperationRecords.Visible = false;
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
                    int NoRecords = gvPatientOperation.Items.Count();
                    int patientId = Convert.ToInt32(hfPatientId.Value);

                    foreach (ListViewItem lv in gvPatientOperation.Items)
                    {
                        TextBox OperationDate = (TextBox)lv.FindControl("OperationDate");
                        TextBox NotesAndPrescriptions = (TextBox)lv.FindControl("NotesAndPrescriptions");
                        TextBox OperationRemark = (TextBox)lv.FindControl("OperationRemark");

                        DateTime? OperationDatex = DateTime.UtcNow.Date;

                        string NotesAndPrescriptionsx = null, OperationRemarkx = null;

                        if (!string.IsNullOrEmpty(OperationDate.Text))
                            OperationDatex = Convert.ToDateTime(OperationDate.Text).Date;

                        if (!string.IsNullOrEmpty(NotesAndPrescriptions.Text))
                            NotesAndPrescriptionsx = NotesAndPrescriptions.Text;

                        if (!string.IsNullOrEmpty(OperationRemark.Text))
                            OperationRemarkx = OperationRemark.Text;

                        if (!string.IsNullOrEmpty(NotesAndPrescriptions.Text))
                        {
                            insertData(patientId, OperationDatex, NotesAndPrescriptionsx, OperationRemarkx);
                        }
                    }

                    if (count > 0)
                    {
                        string msgs = count + " Operated Patient treatment record(s) was/were successfully recorded.";
                        Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='OperationNotesPrescription.aspx';</script>");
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

                foreach (ListViewItem lv in grdPatientOperationRecords.Items)
                {
                    TextBox OperationDate = (TextBox)lv.FindControl("OperationDate");
                    TextBox NotesAndPrescriptions = (TextBox)lv.FindControl("NotesAndPrescriptions");
                    TextBox OperationRemark = (TextBox)lv.FindControl("OperationRemark");
                    OperationDate.Enabled = true;
                    NotesAndPrescriptions.Enabled = true;
                    OperationRemark.Enabled = true;

                    ddlProcedure.Enabled = true;
                    ddlProcedure.BackColor = System.Drawing.Color.White;
                    ddlProcedure.CssClass = "form-control";
                }
            }
            else if (SubmitButton.Text == "Save")
            {
                int NoRecords = grdPatientOperationRecords.Items.Count();

                if (!string.IsNullOrEmpty(hfPatientId.Value))
                {
                    int patientId = Convert.ToInt32(hfPatientId.Value);

                    foreach (ListViewItem lv in grdPatientOperationRecords.Items)
                    {
                        HiddenField OperationNotesId = (HiddenField)lv.FindControl("OperationNotesId");
                        TextBox OperationDate = (TextBox)lv.FindControl("OperationDate");
                        TextBox NotesAndPrescriptions = (TextBox)lv.FindControl("NotesAndPrescriptions");
                        TextBox OperationRemark = (TextBox)lv.FindControl("OperationRemark");

                        int OperationNotesIdx = Convert.ToInt32(OperationNotesId.Value);

                        DateTime OperationDatex = DateTime.UtcNow.Date;

                        string NotesAndPrescriptionsx = null, OperationRemarkx = null;

                        if (!string.IsNullOrEmpty(OperationDate.Text))
                            OperationDatex = Convert.ToDateTime(OperationDate.Text).Date;

                        if (!string.IsNullOrEmpty(NotesAndPrescriptions.Text))
                            NotesAndPrescriptionsx = NotesAndPrescriptions.Text;

                        if (!string.IsNullOrEmpty(OperationRemark.Text))
                            OperationRemarkx = OperationRemark.Text;

                        if (!string.IsNullOrEmpty(NotesAndPrescriptions.Text))
                        {
                            UpdateData(patientId, OperationNotesIdx, OperationDatex, NotesAndPrescriptionsx, OperationRemarkx);
                        }

                    }

                    if (gvPatientOperation.Items.Count() > 0)
                        NoRecords += gvPatientOperation.Items.Count();

                    foreach (ListViewItem lv in gvPatientOperation.Items)
                    {
                        TextBox OperationDate = (TextBox)lv.FindControl("OperationDate");
                        TextBox NotesAndPrescriptions = (TextBox)lv.FindControl("NotesAndPrescriptions");
                        TextBox OperationRemark = (TextBox)lv.FindControl("OperationRemark");

                        DateTime? OperationDatex = DateTime.UtcNow.Date;

                        string NotesAndPrescriptionsx = null, OperationRemarkx = null;

                        if (!string.IsNullOrEmpty(OperationDate.Text))
                            OperationDatex = Convert.ToDateTime(OperationDate.Text).Date;

                        if (!string.IsNullOrEmpty(NotesAndPrescriptions.Text))
                            NotesAndPrescriptionsx = NotesAndPrescriptions.Text;

                        if (!string.IsNullOrEmpty(OperationRemark.Text))
                            OperationRemarkx = OperationRemark.Text;

                        if (!string.IsNullOrEmpty(NotesAndPrescriptions.Text))
                        {
                            insertData(patientId, OperationDatex, NotesAndPrescriptionsx, OperationRemarkx);
                        }
                    }
                }

                if (count > 0)
                {
                    string msgs = count + "  Operated Patient treatment record(s) was/were successfully updated.";
                    Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='OperationNotesPrescription.aspx';</script>");
                }
                else
                {
                    MessageLabel.Text = "No record was updated.";
                    MessageLabel.Focus();
                }
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void insertData(int? patId, DateTime? OperationDate, string NotesAndPrescriptions, string OperationRemark)
    {
        tblOperationNote gd = new tblOperationNote();
        gd.PatientId = Convert.ToInt32(patId);
        gd.OperationDate = OperationDate;
        gd.NotesAndPrescriptions = NotesAndPrescriptions;
        gd.OperationRemark = OperationRemark;
        gd.NoteType = ddlNoteType.SelectedValue;
        gd.CreatedBy = Convert.ToInt32(StaffId);
        gd.CreatedDate = DateTime.UtcNow.AddHours(1).Date;
        gd.ProcedureID = Convert.ToInt32(ddlProcedure.SelectedValue);

        //Check if Record Exist Before Inserting
        var chk = (from i in db.tblOperationNotes
                   where i.PatientId == gd.PatientId
                   && i.OperationDate == gd.OperationDate
                   && i.NoteType == gd.NoteType
                   && i.OperationRemark == gd.OperationRemark
                   select i).SingleOrDefault();
        if (chk == null)
        {
            db.tblOperationNotes.InsertOnSubmit(gd);
            db.SubmitChanges();
            count += 1;
        }
        else
        {
            existingRec += 1;
        }
    }

    protected void UpdateData(int? patId, int OperationNotesId, DateTime? OperationDate, string NotesAndPrescriptions, string OperationRemark)
    {
        var gd = (from i in db.tblOperationNotes
                  where i.OperationNotesId == OperationNotesId
                  && i.PatientId == patId
                  select i).SingleOrDefault();
        if (gd != null)
        {
            gd.OperationDate = OperationDate;
            gd.NotesAndPrescriptions = NotesAndPrescriptions;
            gd.OperationRemark = OperationRemark;
            gd.NoteType = ddlNoteType.SelectedValue;
            gd.ProcedureID = Convert.ToInt32(ddlProcedure.SelectedValue);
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

    protected void gvPatientOperation_ItemDataBound(object sender, ListViewItemEventArgs e)
    {

    }
    protected void gvPatientOperation_ItemCreated(object sender, ListViewItemEventArgs e)
    {
        //
    }

    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("OperationNotesId", typeof(string)));
        dt.Columns.Add(new DataColumn("OperationDate", typeof(string)));
        dt.Columns.Add(new DataColumn("NotesAndPrescriptions", typeof(string)));
        dt.Columns.Add(new DataColumn("OperationRemark", typeof(string)));
        dr = dt.NewRow();

        dr["OperationNotesId"] = string.Empty;
        dr["OperationDate"] = string.Empty;
        dr["NotesAndPrescriptions"] = string.Empty;
        dr["OperationRemark"] = string.Empty;

        dt.Rows.Add(dr);
        ViewState["CurrentTable"] = dt;

        gvPatientOperation.DataSource = dt;
        gvPatientOperation.DataBind();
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
                    TextBox OperationDate = (gvPatientOperation.Items[u].FindControl("OperationDate") as TextBox);
                    TextBox NotesAndPrescriptions = (gvPatientOperation.Items[u].FindControl("NotesAndPrescriptions") as TextBox);
                    TextBox OperationRemark = (gvPatientOperation.Items[u].FindControl("OperationRemark") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        OperationDate.Text = dt.Rows[u]["OperationDate"].ToString();
                        NotesAndPrescriptions.Text = dt.Rows[u]["NotesAndPrescriptions"].ToString();
                        OperationRemark.Text = dt.Rows[u]["OperationRemark"].ToString();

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
                    TextBox OperationDate = (gvPatientOperation.Items[u].FindControl("OperationDate") as TextBox);
                    TextBox NotesAndPrescriptions = (gvPatientOperation.Items[u].FindControl("NotesAndPrescriptions") as TextBox);
                    TextBox OperationRemark = (gvPatientOperation.Items[u].FindControl("OperationRemark") as TextBox);

                    drCurrentRow = dtCurrentTable.NewRow();

                    //Store Previous Row Data to DataTable
                    dtCurrentTable.Rows[u]["OperationDate"] = OperationDate.Text;
                    dtCurrentTable.Rows[u]["NotesAndPrescriptions"] = NotesAndPrescriptions.Text;
                    dtCurrentTable.Rows[u]["OperationRemark"] = OperationRemark.Text;
                }

                dtCurrentTable.Rows.Add(drCurrentRow);
                //Save Previous Row Data to ViewState
                ViewState["CurrentTable"] = dtCurrentTable;

                gvPatientOperation.DataSource = dtCurrentTable;
                gvPatientOperation.DataBind();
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
        MessageLabel.Text = string.Empty;
        int patId = 0;

        if (!string.IsNullOrEmpty(hfPatientId.Value))
        {
            patId = Convert.ToInt32(hfPatientId.Value);

            txtSearch.Text = getPatientName(patId);

            var patPro = (from i in db.tblPatientProcedures
                          orderby i.PatientProcedureID descending
                          select i).Take(1).SingleOrDefault();

            if (patPro != null)
                ddlProcedure.SelectedValue = patPro.ProcedureID.ToString();

            var stu = (from u in db.tblOperationNotes
                       where u.PatientId == patId
                       orderby u.OperationNotesId ascending
                       select new
                       {
                           u.OperationNotesId,
                           u.OperationDate,
                           u.NotesAndPrescriptions,
                           u.OperationRemark,
                           u.NoteType,
                           u.CreatedBy,
                           u.ModifiedBy,
                           u.PatientId,
                           u.ProcedureID
                       }).Distinct().ToList();
            if (stu.Count() > 0)
            {
                grdPatientOperationRecords.DataSource = stu;
                grdPatientOperationRecords.DataBind();

                grdPatientOperationRecords.Visible = true;
                hideGrid.Visible = true;
                SubmitButton.Text = "Edit";

                foreach (ListViewItem lv in grdPatientOperationRecords.Items)
                {
                    HiddenField OperationNotesId = (HiddenField)lv.FindControl("OperationNotesId");
                    TextBox OperationDate = (TextBox)lv.FindControl("OperationDate");
                    TextBox NotesAndPrescriptions = (TextBox)lv.FindControl("NotesAndPrescriptions");
                    TextBox OperationRemark = (TextBox)lv.FindControl("OperationRemark");

                    int InputOutputId = 0;

                    if (!string.IsNullOrEmpty(OperationNotesId.Value))
                        InputOutputId = Convert.ToInt32(OperationNotesId.Value);

                    var existGrd = (from i in db.tblOperationNotes
                                    where i.OperationNotesId == InputOutputId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        OperationDate.Text = Convert.ToDateTime(existGrd.OperationDate).ToString("yyyy-MM-dd");
                        NotesAndPrescriptions.Text = Convert.ToString(existGrd.NotesAndPrescriptions);
                        OperationRemark.Text = Convert.ToString(existGrd.OperationRemark);
                        ddlNoteType.SelectedValue = existGrd.NoteType;

                        var pd = (from i in db.tblProcedures
                                  where i.ProcedureID == existGrd.ProcedureID
                                  select i).ToList().SingleOrDefault();
                        if (pd != null)
                        {
                            ddlProcedure.SelectedValue = pd.ProcedureID.ToString();

                            ddlProcedure.Enabled = false;
                            ddlProcedure.BackColor = System.Drawing.Color.White;
                            ddlProcedure.CssClass = "form-control";
                        }
                    }

                    OperationDate.Enabled = false;
                    OperationDate.BackColor = System.Drawing.Color.White;
                    OperationDate.CssClass = "form-control";

                    NotesAndPrescriptions.Enabled = false;
                    NotesAndPrescriptions.BackColor = System.Drawing.Color.White;
                    NotesAndPrescriptions.CssClass = "form-control";

                    OperationRemark.Enabled = false;
                    OperationRemark.BackColor = System.Drawing.Color.White;
                    OperationRemark.CssClass = "form-control";

                }

                SetInitialRow();
            }
            else
            {
                grdPatientOperationRecords.Visible = false;
                SetInitialRow();
                SubmitButton.Text = "Submit";
            }
        }
        else
        {
            MessageLabel.Text = "";
            MessageLabel.Focus();

            grdPatientOperationRecords.Visible = false;
            SetInitialRow();
            SubmitButton.Text = "Submit";
        }
    }
}