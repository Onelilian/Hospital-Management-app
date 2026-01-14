using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_OperationInPutOutPutTreatmentuc : System.Web.UI.UserControl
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
                    txtTreatmentDate.Text = currDate.ToString("yyyy-MM-dd");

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
                        getOperationInPutOutPutData();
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

    protected void getOperationInPutOutPutData()
    {
        MessageLabel.Text = string.Empty;
        int patId = 0;
        if (!string.IsNullOrEmpty(Page.Request["ProcedureID"]))
        {
            int ProcedureID = Convert.ToInt32((string)(Page.Request["ProcedureID"]));
            patId = Convert.ToInt32((string)(Page.Request["PatientId"]));

            var stu = (from u in db.tblOperationInPutOutPuts
                       where u.PatientId == patId
                       //&& u.InPutDate == selDate
                       orderby u.OperationInputOutputId ascending
                       select new
                       {
                           u.OperationInputOutputId,
                           u.InPutDate,
                           u.InPutTime,
                           u.InPutFluid,
                           u.InPutQty,

                           u.OutPutDate,
                           u.OutPutTime,
                           u.OutPutUrine,
                           u.OutPutQty,
                           u.CreatedBy,
                           u.ModifiedBy,
                           u.CNumber,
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
                    HiddenField OperationInputOutputId = (HiddenField)lv.FindControl("OperationInputOutputId");
                    TextBox InPutDate = (TextBox)lv.FindControl("InPutDate");
                    TextBox InPutTime = (TextBox)lv.FindControl("InPutTime");
                    TextBox InPutFluid = (TextBox)lv.FindControl("InPutFluid");
                    TextBox InPutQty = (TextBox)lv.FindControl("InPutQty");

                    TextBox OutPutDate = (TextBox)lv.FindControl("OutPutDate");
                    TextBox OutPutTime = (TextBox)lv.FindControl("OutPutTime");
                    TextBox OutPutUrine = (TextBox)lv.FindControl("OutPutUrine");
                    TextBox OutPutQty = (TextBox)lv.FindControl("OutPutQty");

                    int InputOutputId = 0;

                    if (!string.IsNullOrEmpty(OperationInputOutputId.Value))
                        InputOutputId = Convert.ToInt32(OperationInputOutputId.Value);

                    var existGrd = (from i in db.tblOperationInPutOutPuts
                                    where i.OperationInputOutputId == InputOutputId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        InPutDate.Text = Convert.ToString(existGrd.InPutDate);
                        InPutTime.Text = Convert.ToString(existGrd.InPutTime);
                        InPutFluid.Text = Convert.ToString(existGrd.InPutFluid);
                        InPutQty.Text = Convert.ToString(existGrd.InPutQty);

                        OutPutDate.Text = Convert.ToString(existGrd.OutPutDate);
                        OutPutTime.Text = Convert.ToString(existGrd.OutPutTime);
                        OutPutUrine.Text = Convert.ToString(existGrd.OutPutUrine);
                        OutPutQty.Text = Convert.ToString(existGrd.OutPutQty);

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

                    InPutDate.Enabled = false;
                    InPutDate.BackColor = System.Drawing.Color.White;
                    InPutDate.CssClass = "form-control";

                    InPutTime.Enabled = false;
                    InPutTime.BackColor = System.Drawing.Color.White;
                    InPutTime.CssClass = "form-control";

                    InPutFluid.Enabled = false;
                    InPutFluid.BackColor = System.Drawing.Color.White;
                    InPutFluid.CssClass = "form-control";

                    InPutQty.Enabled = false;
                    InPutQty.BackColor = System.Drawing.Color.White;
                    InPutQty.CssClass = "form-control";

                    //
                    OutPutDate.Enabled = false;
                    OutPutDate.BackColor = System.Drawing.Color.White;
                    OutPutDate.CssClass = "form-control";

                    OutPutTime.Enabled = false;
                    OutPutTime.BackColor = System.Drawing.Color.White;
                    OutPutTime.CssClass = "form-control";

                    OutPutUrine.Enabled = false;
                    OutPutUrine.BackColor = System.Drawing.Color.White;
                    OutPutUrine.CssClass = "form-control";

                    OutPutQty.Enabled = false;
                    OutPutQty.BackColor = System.Drawing.Color.White;
                    OutPutQty.CssClass = "form-control";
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
                        TextBox InPutDate = (TextBox)lv.FindControl("InPutDate");
                        TextBox InPutTime = (TextBox)lv.FindControl("InPutTime");
                        TextBox InPutFluid = (TextBox)lv.FindControl("InPutFluid");
                        TextBox InPutQty = (TextBox)lv.FindControl("InPutQty");

                        TextBox OutPutDate = (TextBox)lv.FindControl("OutPutDate");
                        TextBox OutPutTime = (TextBox)lv.FindControl("OutPutTime");
                        TextBox OutPutUrine = (TextBox)lv.FindControl("OutPutUrine");
                        TextBox OutPutQty = (TextBox)lv.FindControl("OutPutQty");

                        DateTime InPutDatex = DateTime.UtcNow.Date;
                        DateTime? OutPutDatex = DateTime.UtcNow.Date;

                        string InPutTimex = null, InPutFluidx = null, InPutQtyx = null, OutPutTimex = null, OutPutUrinex = null, OutPutQtyx = null;

                        if (!string.IsNullOrEmpty(InPutDate.Text))
                            InPutDatex = Convert.ToDateTime(InPutDate.Text).Date;
                        if (!string.IsNullOrEmpty(InPutTime.Text))
                            InPutTimex = InPutTime.Text;
                        if (!string.IsNullOrEmpty(InPutFluid.Text))
                            InPutFluidx = InPutFluid.Text;
                        if (!string.IsNullOrEmpty(InPutQty.Text))
                            InPutQtyx = InPutQty.Text;

                        if (!string.IsNullOrEmpty(OutPutDate.Text))
                            OutPutDatex = Convert.ToDateTime(OutPutDate.Text).Date;
                        if (!string.IsNullOrEmpty(OutPutTime.Text))
                            OutPutTimex = OutPutTime.Text;
                        if (!string.IsNullOrEmpty(OutPutUrine.Text))
                            OutPutUrinex = OutPutUrine.Text;
                        if (!string.IsNullOrEmpty(OutPutQty.Text))
                            OutPutQtyx = OutPutQty.Text;
                        if (!string.IsNullOrEmpty(InPutTime.Text))
                        {
                            insertData(patientId, InPutDatex, InPutTimex, InPutFluidx, InPutQtyx, OutPutDatex, OutPutTimex, OutPutUrinex, OutPutQtyx);
                        }
                    }

                    if (count > 0)
                    {
                        string msgs = count + " Operated Patient treatment record(s) was/were successfully recorded.";
                        Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='OperationInPutOutPutTreatment.aspx';</script>");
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
                    TextBox InPutDate = (TextBox)lv.FindControl("InPutDate");
                    TextBox InPutTime = (TextBox)lv.FindControl("InPutTime");
                    TextBox InPutFluid = (TextBox)lv.FindControl("InPutFluid");
                    TextBox InPutQty = (TextBox)lv.FindControl("InPutQty");

                    TextBox OutPutDate = (TextBox)lv.FindControl("OutPutDate");
                    TextBox OutPutTime = (TextBox)lv.FindControl("OutPutTime");
                    TextBox OutPutUrine = (TextBox)lv.FindControl("OutPutUrine");
                    TextBox OutPutQty = (TextBox)lv.FindControl("OutPutQty");

                    InPutTime.Enabled = true;
                    InPutDate.Enabled = true;
                    InPutFluid.Enabled = true;
                    InPutQty.Enabled = true;
                    OutPutDate.Enabled = true;
                    OutPutTime.Enabled = true;
                    OutPutUrine.Enabled = true;
                    OutPutQty.Enabled = true;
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
                        HiddenField OperationInputOutputId = (HiddenField)lv.FindControl("OperationInputOutputId");
                        TextBox InPutDate = (TextBox)lv.FindControl("InPutDate");
                        TextBox InPutTime = (TextBox)lv.FindControl("InPutTime");
                        TextBox InPutFluid = (TextBox)lv.FindControl("InPutFluid");
                        TextBox InPutQty = (TextBox)lv.FindControl("InPutQty");

                        TextBox OutPutDate = (TextBox)lv.FindControl("OutPutDate");
                        TextBox OutPutTime = (TextBox)lv.FindControl("OutPutTime");
                        TextBox OutPutUrine = (TextBox)lv.FindControl("OutPutUrine");
                        TextBox OutPutQty = (TextBox)lv.FindControl("OutPutQty");

                        int InputOutputId = Convert.ToInt32(OperationInputOutputId.Value);

                        DateTime InPutDatex = DateTime.UtcNow.Date;
                        DateTime? OutPutDatex = DateTime.UtcNow.Date;

                        string InPutTimex = null, InPutFluidx = null, InPutQtyx = null, OutPutTimex = null, OutPutUrinex = null, OutPutQtyx = null;

                        if (!string.IsNullOrEmpty(InPutDate.Text))
                            InPutDatex = Convert.ToDateTime(InPutDate.Text).Date;
                        if (!string.IsNullOrEmpty(InPutTime.Text))
                            InPutTimex = InPutTime.Text;
                        if (!string.IsNullOrEmpty(InPutFluid.Text))
                            InPutFluidx = InPutFluid.Text;
                        if (!string.IsNullOrEmpty(InPutQty.Text))
                            InPutQtyx = InPutQty.Text;

                        if (!string.IsNullOrEmpty(OutPutDate.Text))
                            OutPutDatex = Convert.ToDateTime(OutPutDate.Text).Date;
                        if (!string.IsNullOrEmpty(OutPutTime.Text))
                            OutPutTimex = OutPutTime.Text;
                        if (!string.IsNullOrEmpty(OutPutUrine.Text))
                            OutPutUrinex = OutPutUrine.Text;
                        if (!string.IsNullOrEmpty(OutPutQty.Text))
                            OutPutQtyx = OutPutQty.Text;
                        if (!string.IsNullOrEmpty(InPutTime.Text))
                        {
                            UpdateData(patientId,InputOutputId, InPutDatex, InPutTimex, InPutFluidx, InPutQtyx, OutPutDatex, OutPutTimex, OutPutUrinex, OutPutQtyx);
                        }

                    }

                    if (gvPatientOperation.Items.Count() > 0)
                        NoRecords += gvPatientOperation.Items.Count();

                    foreach (ListViewItem lv in gvPatientOperation.Items)
                    {
                        TextBox InPutDate = (TextBox)lv.FindControl("InPutDate");
                        TextBox InPutTime = (TextBox)lv.FindControl("InPutTime");
                        TextBox InPutFluid = (TextBox)lv.FindControl("InPutFluid");
                        TextBox InPutQty = (TextBox)lv.FindControl("InPutQty");

                        TextBox OutPutDate = (TextBox)lv.FindControl("OutPutDate");
                        TextBox OutPutTime = (TextBox)lv.FindControl("OutPutTime");
                        TextBox OutPutUrine = (TextBox)lv.FindControl("OutPutUrine");
                        TextBox OutPutQty = (TextBox)lv.FindControl("OutPutQty");

                        DateTime? InPutDatex = DateTime.UtcNow.Date;
                        DateTime? OutPutDatex = DateTime.UtcNow.Date;

                        string InPutTimex = null, InPutFluidx = null, InPutQtyx = null, OutPutTimex = null, OutPutUrinex = null, OutPutQtyx = null;

                        if (!string.IsNullOrEmpty(InPutDate.Text))
                            InPutDatex = Convert.ToDateTime(InPutDate.Text).Date;
                        if (!string.IsNullOrEmpty(InPutTime.Text))
                            InPutTimex = InPutTime.Text;
                        if (!string.IsNullOrEmpty(InPutFluid.Text))
                            InPutFluidx = InPutFluid.Text;
                        if (!string.IsNullOrEmpty(InPutQty.Text))
                            InPutQtyx = InPutQty.Text;

                        if (!string.IsNullOrEmpty(OutPutDate.Text))
                            OutPutDatex = Convert.ToDateTime(OutPutDate.Text).Date;
                        if (!string.IsNullOrEmpty(OutPutTime.Text))
                            OutPutTimex = OutPutTime.Text;
                        if (!string.IsNullOrEmpty(OutPutUrine.Text))
                            OutPutUrinex = OutPutUrine.Text;
                        if (!string.IsNullOrEmpty(OutPutQty.Text))
                            OutPutQtyx = OutPutQty.Text;
                        if (!string.IsNullOrEmpty(InPutTime.Text))
                        {
                            insertData(patientId, InPutDatex, InPutTimex, InPutFluidx, InPutQtyx, OutPutDatex, OutPutTimex, OutPutUrinex, OutPutQtyx);
                        }
                    }
                }

                if (count > 0)
                {
                    string msgs = count + "  Operated Patient treatment record(s) was/were successfully updated.";
                    Response.Write("<script language='javascript'>window.alert('" + msgs + "');window.location='OperationInPutOutPutTreatment.aspx';</script>");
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

    protected void insertData(int? patId, DateTime? InPutDate, string InPutTime, string InPutFluid, string InPutQty, DateTime? OutPutDate, string OutPutTime, string OutPutUrine, string OutPutQty)
    {
        tblOperationInPutOutPut gd = new tblOperationInPutOutPut();
        gd.PatientId = Convert.ToInt32(patId);
        gd.InPutDate = InPutDate;
        gd.InPutTime = InPutTime;
        gd.InPutFluid = InPutFluid;
        gd.InPutQty = InPutQty;
        gd.OutPutDate = OutPutDate;
        gd.OutPutTime = OutPutTime;
        gd.OutPutUrine = OutPutUrine;
        gd.OutPutQty = OutPutQty;
        gd.ProcedureID = Convert.ToInt32(ddlProcedure.SelectedValue);
        gd.CreatedBy = Convert.ToInt32(StaffId);

        //Check if Record Exist Before Inserting
        var chk = (from i in db.tblOperationInPutOutPuts
                   where i.PatientId == gd.PatientId
                   && i.InPutDate == gd.InPutDate
                   && i.InPutTime == gd.InPutTime
                   && i.InPutFluid == gd.InPutFluid
                   select i).SingleOrDefault();
        if (chk == null)
        {
            db.tblOperationInPutOutPuts.InsertOnSubmit(gd);
            db.SubmitChanges();
            count += 1;
        }
        else
        {
            existingRec += 1;
        }
    }

    protected void UpdateData(int? patId, int? InputOutputId, DateTime? InPutDate, string InPutTime, string InPutFluid, string InPutQty, DateTime? OutPutDate, string OutPutTime, string OutPutUrine, string OutPutQty)
    {
        var gd = (from i in db.tblOperationInPutOutPuts
                  where i.OperationInputOutputId == InputOutputId
                  && i.PatientId == patId
                  select i).SingleOrDefault();
        if (gd != null)
        {
            gd.InPutDate = InPutDate;
            gd.InPutTime = InPutTime;
            gd.InPutFluid = InPutFluid;
            gd.InPutQty = InPutQty;
            gd.OutPutDate = OutPutDate;
            gd.OutPutTime = OutPutTime;
            gd.OutPutUrine = OutPutUrine;
            gd.OutPutQty = OutPutQty;
            gd.ProcedureID = Convert.ToInt32(ddlProcedure.SelectedValue);
            gd.ModifiedBy = Convert.ToInt32(StaffId);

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

        dt.Columns.Add(new DataColumn("OperationInputOutputId", typeof(string)));       
        dt.Columns.Add(new DataColumn("InPutDate", typeof(string)));
        dt.Columns.Add(new DataColumn("InPutTime", typeof(string)));
        dt.Columns.Add(new DataColumn("InPutFluid", typeof(string)));
        dt.Columns.Add(new DataColumn("InPutQty", typeof(string)));

        dt.Columns.Add(new DataColumn("OutPutDate", typeof(string)));
        dt.Columns.Add(new DataColumn("OutPutTime", typeof(string)));
        dt.Columns.Add(new DataColumn("OutPutUrine", typeof(string)));
        dt.Columns.Add(new DataColumn("OutPutQty", typeof(string)));
        dr = dt.NewRow();

        dr["OperationInputOutputId"] = string.Empty;
        dr["InPutDate"] = string.Empty;
        dr["InPutTime"] = string.Empty;
        dr["InPutFluid"] = string.Empty;
        dr["InPutQty"] = string.Empty;

        dr["OutPutDate"] = string.Empty;
        dr["OutPutTime"] = string.Empty;
        dr["OutPutUrine"] = string.Empty;
        dr["OutPutQty"] = string.Empty;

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
                    TextBox InPutDate = (gvPatientOperation.Items[u].FindControl("InPutDate") as TextBox);
                    TextBox InPutTime = (gvPatientOperation.Items[u].FindControl("InPutTime") as TextBox);
                    TextBox InPutFluid = (gvPatientOperation.Items[u].FindControl("InPutFluid") as TextBox);
                    TextBox InPutQty = (gvPatientOperation.Items[u].FindControl("InPutQty") as TextBox);

                    TextBox OutPutDate = (gvPatientOperation.Items[u].FindControl("OutPutDate") as TextBox);
                    TextBox OutPutTime = (gvPatientOperation.Items[u].FindControl("OutPutTime") as TextBox);
                    TextBox OutPutUrine = (gvPatientOperation.Items[u].FindControl("OutPutUrine") as TextBox);
                    TextBox OutPutQty = (gvPatientOperation.Items[u].FindControl("OutPutQty") as TextBox);

                    if (u < dt.Rows.Count - 1)
                    {
                        InPutDate.Text = dt.Rows[u]["InPutDate"].ToString();
                        InPutTime.Text = dt.Rows[u]["InPutTime"].ToString();
                        InPutFluid.Text = dt.Rows[u]["InPutFluid"].ToString();
                        InPutQty.Text = dt.Rows[u]["InPutQty"].ToString();

                        OutPutDate.Text = dt.Rows[u]["OutPutDate"].ToString();
                        OutPutTime.Text = dt.Rows[u]["OutPutTime"].ToString();
                        OutPutUrine.Text = dt.Rows[u]["OutPutUrine"].ToString();
                        OutPutQty.Text = dt.Rows[u]["OutPutQty"].ToString();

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
                    TextBox InPutDate = (gvPatientOperation.Items[u].FindControl("InPutDate") as TextBox);
                    TextBox InPutTime = (gvPatientOperation.Items[u].FindControl("InPutTime") as TextBox);
                    TextBox InPutFluid = (gvPatientOperation.Items[u].FindControl("InPutFluid") as TextBox);
                    TextBox InPutQty = (gvPatientOperation.Items[u].FindControl("InPutQty") as TextBox);

                    TextBox OutPutDate = (gvPatientOperation.Items[u].FindControl("OutPutDate") as TextBox);
                    TextBox OutPutTime = (gvPatientOperation.Items[u].FindControl("OutPutTime") as TextBox);
                    TextBox OutPutUrine = (gvPatientOperation.Items[u].FindControl("OutPutUrine") as TextBox);
                    TextBox OutPutQty = (gvPatientOperation.Items[u].FindControl("OutPutQty") as TextBox);

                    drCurrentRow = dtCurrentTable.NewRow();

                    //Store Previous Row Data to DataTable
                    dtCurrentTable.Rows[u]["InPutDate"] = InPutDate.Text;
                    dtCurrentTable.Rows[u]["InPutTime"] = InPutTime.Text;
                    dtCurrentTable.Rows[u]["InPutFluid"] = InPutFluid.Text;
                    dtCurrentTable.Rows[u]["InPutQty"] = InPutQty.Text;

                    dtCurrentTable.Rows[u]["OutPutDate"] = OutPutDate.Text;
                    dtCurrentTable.Rows[u]["OutPutTime"] = OutPutTime.Text;
                    dtCurrentTable.Rows[u]["OutPutUrine"] = OutPutUrine.Text;
                    dtCurrentTable.Rows[u]["OutPutQty"] = OutPutQty.Text;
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
        DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
        txtTreatmentDate.Text = currDate.ToString("yyyy-MM-dd");

        if (!string.IsNullOrEmpty(hfPatientId.Value))
        {
           int patId = Convert.ToInt32(hfPatientId.Value);

            var stu = (from u in db.tblOperationInPutOutPuts
                       where u.PatientId == patId
                       //&& u.InPutDate == selDate
                       orderby u.OperationInputOutputId ascending
                       select new
                       {
                           u.OperationInputOutputId,
                           u.InPutDate,
                           u.InPutTime,
                           u.InPutFluid,
                           u.InPutQty,

                           u.OutPutDate,
                           u.OutPutTime,
                           u.OutPutUrine,
                           u.OutPutQty,
                           u.CreatedBy,
                           u.ModifiedBy,
                           u.CNumber,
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
                    HiddenField OperationInputOutputId = (HiddenField)lv.FindControl("OperationInputOutputId");
                    TextBox InPutDate = (TextBox)lv.FindControl("InPutDate");
                    TextBox InPutTime = (TextBox)lv.FindControl("InPutTime");
                    TextBox InPutFluid = (TextBox)lv.FindControl("InPutFluid");
                    TextBox InPutQty = (TextBox)lv.FindControl("InPutQty");

                    TextBox OutPutDate = (TextBox)lv.FindControl("OutPutDate");
                    TextBox OutPutTime = (TextBox)lv.FindControl("OutPutTime");
                    TextBox OutPutUrine = (TextBox)lv.FindControl("OutPutUrine");
                    TextBox OutPutQty = (TextBox)lv.FindControl("OutPutQty");

                    int InputOutputId = 0;

                    if (!string.IsNullOrEmpty(OperationInputOutputId.Value))
                        InputOutputId = Convert.ToInt32(OperationInputOutputId.Value);

                    var existGrd = (from i in db.tblOperationInPutOutPuts
                                    where i.OperationInputOutputId == InputOutputId
                                    select i).ToList().SingleOrDefault();

                    if (existGrd != null)
                    {
                        InPutDate.Text = Convert.ToString(existGrd.InPutDate);
                        InPutTime.Text = Convert.ToString(existGrd.InPutTime);
                        InPutFluid.Text = Convert.ToString(existGrd.InPutFluid);
                        InPutQty.Text = Convert.ToString(existGrd.InPutQty);

                        OutPutDate.Text = Convert.ToString(existGrd.OutPutDate);
                        OutPutTime.Text = Convert.ToString(existGrd.OutPutTime);
                        OutPutUrine.Text = Convert.ToString(existGrd.OutPutUrine);
                        OutPutQty.Text = Convert.ToString(existGrd.OutPutQty);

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

                    InPutDate.Enabled = false;
                    InPutDate.BackColor = System.Drawing.Color.White;
                    InPutDate.CssClass = "form-control";

                    InPutTime.Enabled = false;
                    InPutTime.BackColor = System.Drawing.Color.White;
                    InPutTime.CssClass = "form-control";

                    InPutFluid.Enabled = false;
                    InPutFluid.BackColor = System.Drawing.Color.White;
                    InPutFluid.CssClass = "form-control";

                    InPutQty.Enabled = false;
                    InPutQty.BackColor = System.Drawing.Color.White;
                    InPutQty.CssClass = "form-control";

                    //
                    OutPutDate.Enabled = false;
                    OutPutDate.BackColor = System.Drawing.Color.White;
                    OutPutDate.CssClass = "form-control";

                    OutPutTime.Enabled = false;
                    OutPutTime.BackColor = System.Drawing.Color.White;
                    OutPutTime.CssClass = "form-control";

                    OutPutUrine.Enabled = false;
                    OutPutUrine.BackColor = System.Drawing.Color.White;
                    OutPutUrine.CssClass = "form-control";

                    OutPutQty.Enabled = false;
                    OutPutQty.BackColor = System.Drawing.Color.White;
                    OutPutQty.CssClass = "form-control";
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