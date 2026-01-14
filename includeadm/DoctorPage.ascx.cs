using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class includeadm_DoctorPage : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, CompareDate, staffCat;
    private int StaffCatID;
    DataTable dtCurrentTable;
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        string xdate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        CompareDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        string searchdate = string.Empty;
        if (!string.IsNullOrEmpty(txtSearchDate.Text))
        {
            searchdate = Convert.ToDateTime(txtSearchDate.Text).ToString("yyyy-MM-dd");
        }
        if (xdate == searchdate || string.IsNullOrEmpty(searchdate))
        {
            edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        }
        else if (xdate != searchdate)
        {
            edate = searchdate;
        }

        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];
            staffCat = CookieValue.Values["StaffCatDescr"];
            staffID = CookieValue.Values["StaffId"];
            StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);

            if (StaffCatID <= 3 || StaffCatID == 7)
            {
                if (!IsPostBack)
                {
                    var room = (from s in db.wardrooms
                                select new
                                {
                                    s.RoomNumber,
                                    s.WardRoomID
                                }).ToList();
                    if (room.Count() > 0)
                    {
                        ddlRoomName.DataSource = room;
                        ddlRoomName.DataTextField = "RoomNumber";
                        ddlRoomName.DataValueField = "WardRoomID";
                        ddlRoomName.DataBind();
                        ddlRoomName.Items.Insert(0, new ListItem("Select Room"));
                    }

                    txtDateAdmittedx.Text = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                    //Get Patient Waiting List
                    getWaitingListData();

                    //Get Patient on Admission List
                    getPatientsOnAdmission();

                    ddldeliveredby.Visible = false;
                    lblprescribed.Visible = false;
                    lblremark.Visible = false;
                    txtPharmRemark.Visible = false;

                    if (btnDocSubmit.Text == "Edit")
                    {
                        ddldeliveredby.Visible = true;
                        lblprescribed.Visible = true;
                        lblremark.Visible = true;
                        txtPharmRemark.Visible = true;
                    }

                    if (Page.Request["PatId"] != null)
                    {
                        Patid = (string)this.Page.Request["PatId"];
                        FromDashBoardFecthdata(Patid);
                    }

                    if (ClearchkBox.SelectedValue == "Cleared")
                    {
                        ClearchkBox.Enabled = false;
                        btnDocSubmit.Enabled = false;
                        btnDocSubmit.CssClass = "btn btn-danger";
                    }
                    //Patient Vitals/Visitation Section Starts Here
                    getdesc();

                    txtComplainDate.Text = edate;
                    txtComplainDate.Enabled = false;
                    txtComplainDate.BackColor = System.Drawing.Color.White;
                    txtComplainDate.CssClass = "form-control";

                }

                //ddlRoomName.Enabled = false;
                //ddlRoomName.CssClass = "form-control";
                //ddlRoomName.BackColor = System.Drawing.Color.White;
            }
            else
            {
                string Message = "You are not authorize to view this page. You will be redirected to away from this page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
            }
        }
        else
        {
            FormsAuthentication.RedirectToLoginPage();
        }
        //}
        //catch (Exception s)
        //{
        //    string Message = s.Message;
        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        //}
    }

    //LABTEST REQUEST BEGINS HERE
    protected void getLabTestRequestdata()
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            try
            {
                var d = from i in db.Staffs
                        where i.StaffCatID == 1
                        && i.StaffNumber == EmployeeNumber
                        select new
                        {
                            Name = i.StaffCategory.StaffCatDescr + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper(),
                            i.StaffID
                        };
                if (d.Count() > 0)
                {
                    ddlDoct.DataSource = d;
                    ddlDoct.DataTextField = "Name";
                    ddlDoct.DataValueField = "StaffID";
                    ddlDoct.DataBind();
                }
                var dproc = from i in db.Staffs
                            where i.StaffCatID == 1
                            && i.StaffNumber == EmployeeNumber
                            select new
                            {
                                Name = i.StaffCategory.StaffCatDescr + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper(),
                                i.StaffID
                            };
                if (dproc.Count() > 0)
                {
                    ddlProceedureDoctor.DataSource = dproc;
                    ddlProceedureDoctor.DataTextField = "Name";
                    ddlProceedureDoctor.DataValueField = "StaffID";
                    ddlProceedureDoctor.DataBind();
                }



                var lt = from j in db.Staffs
                         where j.StaffCatID == 4
                         select new
                         {
                             Name = j.FirstName + " " + j.LastName + "_" + j.StaffCategory.StaffCatDescr,
                             j.StaffID
                         };
                if (lt.Count() > 0)
                {
                    ddlLabTechName.DataSource = lt;
                    ddlLabTechName.DataTextField = "Name";
                    ddlLabTechName.DataValueField = "StaffID";
                    ddlLabTechName.DataBind();
                }
                var cat = from j in db.PatientCategories
                          select new
                          {
                              j.Description,
                              j.PatientCatId
                          };
                if (cat.Count() > 0)
                {
                    ddlPatientCat.DataSource = cat;
                    ddlPatientCat.DataTextField = "Description";
                    ddlPatientCat.DataValueField = "PatientCatId";
                    ddlPatientCat.DataBind();

                    ddlPatientCat.Enabled = false;
                    ddlPatientCat.CssClass = "form-control";
                    ddlPatientCat.BackColor = Color.White;
                }

                //if (this.Page.Request["Pid"] != null)
                //{
                //int Pid = Convert.ToInt32(Page.Request["Pid"]);
                //string ReqDate = this.Page.Request["Reqdate"];
                if (!string.IsNullOrEmpty(ddlPatientName.SelectedValue) && !string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue))
                {
                    var t = (from i in db.LabTestRequests
                             where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                             && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                             select new
                             {
                                 Name = getPatientName(i.Patient.PatientId),
                                 i.LabCenterName,
                                 i.LabSpecimenId,
                                 i.LaboratoryCategoryId,
                                 i.LabTechnicianName,
                                 i.LabTestRequestId,
                                 i.PatientVisitRecordId,
                                 i.PatientId,
                                 //i.NormalRange,
                                 //i.Value,
                                 //i.TestResult,
                                 i.SpecimenDescr,
                                 i.ResultOutDate,
                                 i.LaboratoryNameId,
                                 i.LabTechnicianRemark,
                                 i.Doc,
                                 i.UploadUrl1,
                                 RowNumber = 1,
                                 newReqId = "PatVId=" + i.PatientVisitRecordId + "&Pid=" + i.PatientId + "&Reqdate=" + i.RequestDate,
                             }).Distinct();
                    if (t.Count() > 0)
                    {
                        gvLabTestRequestPrev.DataSource = t;
                        gvLabTestRequestPrev.DataBind();
                        gvLabTestRequestPrev.Visible = true;

                        cloth.Visible = true;
                        gvLabTestRequestPrevDiv.Visible = false;

                        ButtonAddLab.Enabled = true;
                        ButtonAddLab.CssClass = "btn btn-success";

                        for (int u = 0; u <= gvLabTestRequestPrev.Items.Count - 1; u++)
                        {
                            DropDownList ddlspecimen = (gvLabTestRequestPrev.Items[u].FindControl("ddlspecimen") as DropDownList);
                            DropDownList ddllabcat = (gvLabTestRequestPrev.Items[u].FindControl("ddllabcatx") as DropDownList);
                            DropDownList ddllabname = (gvLabTestRequestPrev.Items[u].FindControl("ddllabname") as DropDownList);
                            DropDownList ddllabcenter = (gvLabTestRequestPrev.Items[u].FindControl("ddllabcenter") as DropDownList);
                            // TextBox txtNormRange = (gvLabTestRequest.Items[u].FindControl("txtNormRange") as TextBox);
                            HiddenField RowId = (gvLabTestRequestPrev.Items[u].FindControl("RowId") as HiddenField);
                            TextBox txtSpec = (gvLabTestRequestPrev.Items[u].FindControl("txtSpec") as TextBox);
                            LinkButton DocUpload1 = (gvLabTestRequestPrev.Items[u].FindControl("LinkButton1") as LinkButton);
                            LinkButton ViewResult = (gvLabTestRequestPrev.Items[u].FindControl("LinkButton2") as LinkButton);

                            HiddenField HiddenPatId = (gvLabTestRequestPrev.Items[u].FindControl("HiddenPatId") as HiddenField);
                            HiddenField HiddenReqId = (gvLabTestRequestPrev.Items[u].FindControl("HiddenReqId") as HiddenField);
                            HiddenField HiddenPatVId = (gvLabTestRequestPrev.Items[u].FindControl("HiddenPatVId") as HiddenField);

                            HtmlControl blinkId2 = gvLabTestRequestPrev.Items[u].FindControl("blinkId1") as HtmlControl;

                            int xcount = gvLabTestRequestPrev.Items.Count;

                            int rowidx = Convert.ToInt32(RowId.Value);

                            var sp = (from s in db.LaboratorySpecimens
                                      orderby s.LaboratorySpecimenDesc ascending
                                      select new
                                      {
                                          s.LabSpecimenId,
                                          LaboratorySpecimenDesc = s.LaboratorySpecimenDesc
                                      }).ToList();
                            if (sp.Count() > 0)
                            {
                                ddlspecimen.DataSource = sp;
                                ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                                ddlspecimen.DataValueField = "LabSpecimenId";
                                ddlspecimen.DataBind();
                                ddlspecimen.Items.Insert(0, "Select Lab Specimen");
                            }

                            var f = (from s in db.LaboratoryCategories
                                     select new
                                     {
                                         s.LaboratoryCategoryId,
                                         s.LaboratoryCategoryDesc
                                     }).ToList();
                            if (f.Count() > 0)
                            {
                                ddllabcat.DataSource = f;
                                ddllabcat.DataTextField = "LaboratoryCategoryDesc";
                                ddllabcat.DataValueField = "LaboratoryCategoryId";
                                ddllabcat.DataBind();
                                ddllabcat.Items.Insert(0, new ListItem("Please select"));
                            }

                            var ln = from s in db.LaboratoryNames
                                     select new
                                     {
                                         s.LaboratoryName1,
                                         s.LaboratoryNameId
                                     };
                            if (ln.Count() > 0)
                            {
                                ddllabname.DataSource = ln;
                                ddllabname.DataTextField = "LaboratoryName1";
                                ddllabname.DataValueField = "LaboratoryNameId";
                                ddllabname.DataBind();
                                ddllabname.Items.Insert(0, new ListItem("Please select"));
                            }
                            var pd = (from a in db.LabTestRequests
                                      join s in db.LaboratorySpecimens on a.LabSpecimenId equals s.LabSpecimenId
                                      where a.LabTestRequestId == Convert.ToInt32(rowidx)
                                      select a).SingleOrDefault();
                            if (pd != null)
                            {
                                txtLabTechRemark.Text = pd.LabTechnicianRemark;
                                if (string.IsNullOrEmpty(pd.UploadUrl1))
                                {
                                    DocUpload1.Enabled = false;
                                    DocUpload1.ToolTip = "This Record has no downloadable document.";
                                    DocUpload1.ForeColor = System.Drawing.Color.Red;
                                    DocUpload1.Font.Bold = true;
                                }
                                else if (!string.IsNullOrEmpty(pd.UploadUrl1))
                                {
                                    DocUpload1.Enabled = true;
                                    DocUpload1.ToolTip = "This Record has downloadable document.";
                                    DocUpload1.ForeColor = System.Drawing.Color.Green;
                                    DocUpload1.Font.Bold = true;
                                }

                                if (string.IsNullOrEmpty(pd.ResultOutDate))
                                {
                                    ViewResult.Enabled = false;
                                    ViewResult.ToolTip = "This Lab Test Result has not yet been updated.";
                                    ViewResult.ForeColor = System.Drawing.Color.Red;
                                    ViewResult.Font.Bold = true;
                                    // Hide Bliking GIF
                                    blinkId1.Visible = false;
                                    blinkId2.Visible = false;
                                }
                                else if (!string.IsNullOrEmpty(pd.ResultOutDate))
                                {
                                    ViewResult.Enabled = true;
                                    ViewResult.ToolTip = "This Lab Test Result has been updated.";
                                    ViewResult.Font.Bold = true;
                                    ViewResult.ForeColor = System.Drawing.Color.Green;
                                    // show Bliking GIF
                                    blinkId1.Visible = true;
                                    blinkId2.Visible = true;
                                }

                                ddllabname.SelectedValue = Convert.ToString(pd.LaboratoryNameId);
                                ddllabcat.SelectedValue = Convert.ToString(pd.LaboratoryCategoryId);
                                ddlspecimen.SelectedValue = Convert.ToString(pd.LabSpecimenId);
                                ddllabcenter.SelectedValue = Convert.ToString(pd.LabCenterName);

                                ddllabname.Enabled = false;
                                ddllabname.CssClass = "form-control";
                                ddllabname.BackColor = Color.White;

                                ddlspecimen.Enabled = false;
                                ddlspecimen.CssClass = "form-control";
                                ddlspecimen.BackColor = Color.White;

                                ddllabcenter.Enabled = false;
                                ddllabcenter.CssClass = "form-control";
                                ddllabcenter.BackColor = Color.White;

                                ddllabcat.Enabled = false;
                                ddllabcat.CssClass = "form-control";
                                ddllabcat.BackColor = Color.White;

                                ddlLabTechName.Enabled = false;
                                ddlLabTechName.CssClass = "form-control";
                                ddlLabTechName.BackColor = Color.White;

                                if (!string.IsNullOrEmpty(pd.LabTechnicianName))
                                {
                                    ddlLabTechName.SelectedItem.Text = pd.LabTechnicianName;
                                }


                                if (!string.IsNullOrEmpty(pd.ResultOutDate))
                                {
                                    txtresultoutdate.Text = pd.ResultOutDate;
                                    txtresultoutdate.Enabled = false;
                                    txtresultoutdate.CssClass = "form-control";
                                    txtresultoutdate.BackColor = Color.White;
                                }

                                //txtNormRange.Enabled = false;
                                //txtNormRange.CssClass = "form-control";
                                //txtNormRange.BackColor = Color.White;

                                txtSpec.Enabled = false;
                                txtSpec.CssClass = "form-control";
                                txtSpec.BackColor = Color.White;

                                hideLabScientist.Visible = true;
                                btnLabSubmit.Visible = false;
                            }

                        }

                        if (ClearchkBox.SelectedValue == "Cleared")
                        {
                            ClearchkBox.Enabled = false;
                            btnDocSubmit.Enabled = false;
                            btnDocSubmit.CssClass = "btn btn-danger";
                        }


                    }
                    else
                    {
                        //cloth.Visible = false;
                        gvLabTestRequestPrev.Visible = false;
                        gvLabTestRequestPrevDiv.Visible = false;
                    }

                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
                lblMessage.Focus();
            }
        }
    }

    protected void ContinueButtonLabtest_Click()
    {
        try
        {
            cloth.Visible = true;

            txtresultoutdate.Text = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

            SetInitialRow();
        }
        catch (Exception ex)
        {
            //
        }
    }

    void GenerateLabtestReqRows(int intRowCout)
    {
        try
        {
            DataRow workRow;
            DataTable workTable = new DataTable();
            workTable.Columns.Add("ddllabcat", typeof(System.String));
            workTable.Columns.Add("ddllabname", typeof(System.String));
            workTable.Columns.Add("ddllabcenter", typeof(System.String));
            workTable.Columns.Add("ddlspecimen", typeof(System.String));
            workTable.Columns.Add("txtSpec", typeof(System.String));
            workTable.Columns.Add("LabTestRequestId", typeof(System.String));
            workTable.Columns.Add("PatientId", typeof(System.String));
            workTable.Columns.Add("PatientVisitRecordId", typeof(System.String));
            workTable.Columns.Add("newReqId", typeof(System.String));
            workTable.Columns.Add("UploadUrl1", typeof(System.String));

            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["ddllabcat"] = string.Empty;
                workRow["ddllabname"] = string.Empty;
                workRow["ddllabcenter"] = string.Empty;
                workRow["ddlspecimen"] = string.Empty;
                workRow["txtSpec"] = string.Empty;
                workRow["LabTestRequestId"] = string.Empty;
                workRow["UploadUrl1"] = string.Empty;
                workRow["PatientId"] = string.Empty;
                workRow["PatientVisitRecordId"] = string.Empty;
                workRow["newReqId"] = string.Empty;
                workTable.Rows.Add(workRow);
            }
            gvLabTestRequest.DataSource = workTable;
            gvLabTestRequest.DataBind();
        }
        catch (Exception a)
        {
            lblMessage.Text = "Unable to generate number of selected test rows.";
            lblMessage.Focus();
        }
    }

    private void AddNewRowToGridLab()
    {
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTable"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int u = 0; u <= dtCurrentTable.Rows.Count - 1; u++)
                {
                    //extract the TextBox values
                    DropDownList ddlspecimen = (gvLabTestRequest.Items[u].FindControl("ddlspecimen") as DropDownList);
                    DropDownList ddllabcat = (gvLabTestRequest.Items[u].FindControl("ddllabcat") as DropDownList);
                    DropDownList ddllabname = (gvLabTestRequest.Items[u].FindControl("ddllabname") as DropDownList);
                    DropDownList ddllabcenter = (gvLabTestRequest.Items[u].FindControl("ddllabcenter") as DropDownList);

                    HiddenField RowId = (gvLabTestRequest.Items[u].FindControl("RowId") as HiddenField);
                    HiddenField lblspecimen = (gvLabTestRequest.Items[u].FindControl("lblspecimen") as HiddenField);

                    TextBox txtSpec = (gvLabTestRequest.Items[u].FindControl("txtSpec") as TextBox);
                    LinkButton DocUpload1 = (gvLabTestRequest.Items[u].FindControl("LinkButton1") as LinkButton);
                    LinkButton ViewResult = (gvLabTestRequest.Items[u].FindControl("LinkButton2") as LinkButton);

                    HiddenField HiddenPatId = (gvLabTestRequest.Items[u].FindControl("HiddenPatId") as HiddenField);
                    HiddenField HiddenReqId = (gvLabTestRequest.Items[u].FindControl("HiddenReqId") as HiddenField);
                    HiddenField HiddenPatVId = (gvLabTestRequest.Items[u].FindControl("HiddenPatVId") as HiddenField);

                    //int rowidx = Convert.ToInt32(RowId.Value);
                    var sp = from s in db.LaboratorySpecimens
                             orderby s.LaboratorySpecimenDesc ascending
                             select new
                             {
                                 s.LabSpecimenId,
                                 LaboratorySpecimenDesc = s.LaboratorySpecimenDesc.ToUpper()
                             };
                    if (sp.Count() > 0)
                    {
                        ddlspecimen.DataSource = sp;
                        ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                        ddlspecimen.DataValueField = "LabSpecimenId";
                        ddlspecimen.DataBind();
                        ddlspecimen.Items.Insert(0, "Select Lab Specimen");
                    }

                    var f = from s in db.LaboratoryCategories
                            select new
                            {
                                s.LaboratoryCategoryId,
                                s.LaboratoryCategoryDesc
                            };
                    if (f.Count() > 0)
                    {
                        ddllabcat.DataSource = f;
                        ddllabcat.DataTextField = "LaboratoryCategoryDesc";
                        ddllabcat.DataValueField = "LaboratoryCategoryId";
                        ddllabcat.DataBind();
                        ddllabcat.Items.Insert(0, new ListItem("Please select"));
                    }

                    var ln = from s in db.LaboratoryNames
                             select new
                             {
                                 s.LaboratoryName1,
                                 s.LaboratoryNameId
                             };
                    if (ln.Count() > 0)
                    {
                        ddllabname.DataSource = ln;
                        ddllabname.DataTextField = "LaboratoryName1";
                        ddllabname.DataValueField = "LaboratoryNameId";
                        ddllabname.DataBind();
                        ddllabname.Items.Insert(0, new ListItem("Please select"));
                    }
                    drCurrentRow = dtCurrentTable.NewRow();
                    if (gvLabTestRequestPrev.Items.Count > 0)
                    {
                        int newrow = gvLabTestRequestPrev.Items.Count;
                        drCurrentRow["RowNumber"] = newrow + dtCurrentTable.Rows.Count + 1;
                    }
                    else
                    {
                        drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    }
                    dtCurrentTable.Rows[u]["LabTestRequestId"] = RowId.Value;
                    dtCurrentTable.Rows[u]["LabSpecimenId"] = ddlspecimen.SelectedValue;
                    dtCurrentTable.Rows[u]["txtSpec"] = txtSpec.Text;
                    dtCurrentTable.Rows[u]["ddllabcat"] = ddllabcat.SelectedValue;
                    dtCurrentTable.Rows[u]["ddllabname"] = ddllabname.SelectedValue;
                    dtCurrentTable.Rows[u]["ddllabcenter"] = ddllabcenter.SelectedValue;
                    //dtCurrentTable.Rows[u]["txtResult"] = txtResult.Text;
                    //dtCurrentTable.Rows[u]["txtNormRange"] = txtNormRange.Text;
                    //dtCurrentTable.Rows[u]["txtResultVal"] = txtResultVal.Text;
                    dtCurrentTable.Rows[u]["UploadUrl1"] = DocUpload1.CommandArgument;
                    dtCurrentTable.Rows[u]["LaboratoryCategoryId"] = ddllabcat.SelectedValue;
                    dtCurrentTable.Rows[u]["LaboratoryNameId"] = ddllabname.SelectedValue;
                    dtCurrentTable.Rows[u]["LabTestRequestId"] = ViewResult.CommandArgument;

                    dtCurrentTable.Rows[u]["PatientId"] = HiddenPatId.Value;
                    //dtCurrentTable.Rows[u]["LabTestRequestId"] = HiddenReqId.Value;
                    dtCurrentTable.Rows[u]["PatientVisitRecordId"] = HiddenPatVId.Value;
                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTable"] = dtCurrentTable;
                gvLabTestRequest.DataSource = dtCurrentTable;
                gvLabTestRequest.DataBind();

            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        //Set Previous Data on Postbacks
        SetPreviousDataLab();
    }

    private void SetPreviousDataLab()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTable"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTable"];
            if (dt.Rows.Count > 0)
            {
                for (int u = 0; u <= dt.Rows.Count - 1; u++)
                {
                    DropDownList ddlspecimen = (gvLabTestRequest.Items[u].FindControl("ddlspecimen") as DropDownList);
                    DropDownList ddllabcat = (gvLabTestRequest.Items[u].FindControl("ddllabcat") as DropDownList);
                    DropDownList ddllabname = (gvLabTestRequest.Items[u].FindControl("ddllabname") as DropDownList);
                    DropDownList ddllabcenter = (gvLabTestRequest.Items[u].FindControl("ddllabcenter") as DropDownList);

                    // TextBox txtNormRange = (gvLabTestRequest.Items[u].FindControl("txtNormRange") as TextBox);
                    HiddenField RowId = (gvLabTestRequest.Items[u].FindControl("RowId") as HiddenField);
                    HiddenField lblspecimen = (gvLabTestRequest.Items[u].FindControl("lblspecimen") as HiddenField);

                    TextBox txtSpec = (gvLabTestRequest.Items[u].FindControl("txtSpec") as TextBox);
                    //TextBox txtResult = (gvLabTestRequest.Items[u].FindControl("txtResult") as TextBox);
                    //TextBox txtResultVal = (gvLabTestRequest.Items[u].FindControl("txtResultVal") as TextBox);
                    LinkButton DocUpload1 = (gvLabTestRequest.Items[u].FindControl("LinkButton1") as LinkButton); LinkButton ViewResult = (gvLabTestRequest.Items[u].FindControl("LinkButton2") as LinkButton);

                    HiddenField HiddenPatId = (gvLabTestRequest.Items[u].FindControl("HiddenPatId") as HiddenField);
                    HiddenField HiddenReqId = (gvLabTestRequest.Items[u].FindControl("HiddenReqId") as HiddenField);
                    HiddenField HiddenPatVId = (gvLabTestRequest.Items[u].FindControl("HiddenPatVId") as HiddenField);

                    if (u < dt.Rows.Count - 1)
                    {
                        ddlspecimen.SelectedValue = dt.Rows[u]["LabSpecimenId"].ToString();
                        ddllabcat.SelectedValue = dt.Rows[u]["LaboratoryCategoryId"].ToString();
                        ddllabname.SelectedValue = dt.Rows[u]["LaboratoryNameId"].ToString();
                        ddllabcenter.SelectedValue = dt.Rows[u]["ddllabcenter"].ToString();

                        // txtNormRange.Text = dt.Rows[u]["txtNormRange"].ToString();
                        RowId.Value = dt.Rows[u]["LabTestRequestId"].ToString();
                        txtSpec.Text = dt.Rows[u]["txtSpec"].ToString();
                        lblspecimen.Value = dt.Rows[u]["LabSpecimenId"].ToString();
                        //txtResult.Text = dt.Rows[u]["txtResult"].ToString();
                        //txtResultVal.Text = dt.Rows[u]["txtResultVal"].ToString();
                        DocUpload1.CommandArgument = dt.Rows[u]["UploadUrl1"].ToString();
                        ViewResult.CommandArgument = dt.Rows[u]["LabTestRequestId"].ToString();

                        HiddenPatId.Value = dt.Rows[u]["PatientId"].ToString();
                        HiddenReqId.Value = dt.Rows[u]["LabTestRequestId"].ToString();
                        HiddenPatId.Value = dt.Rows[u]["PatientVisitRecordId"].ToString();

                    }

                    rowIndex++;
                }
            }
        }
    }

    protected void ButtonAddLab_Click(object sender, EventArgs e)
    {
        AddNewRowToGridLab();
    }
    protected void gvLabTestRequest_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {
            //foreach (ListViewItem row in gvLabTestRequest.Items)
            //{
            HiddenField lbllabcat = (e.Item.FindControl("lbllabcat") as HiddenField);
            HiddenField lblspecimen = (e.Item.FindControl("lblspecimen") as HiddenField);
            HiddenField lbllabname = (e.Item.FindControl("lbllabname") as HiddenField);

            DropDownList ddllabcat = (e.Item.FindControl("ddllabcat") as DropDownList);
            DropDownList ddllabname = (e.Item.FindControl("ddllabname") as DropDownList);
            DropDownList ddlspecimen = (e.Item.FindControl("ddlspecimen") as DropDownList);


            //ddllabcat.Items.Clear();
            ddllabcat.AppendDataBoundItems = true;
            //ddllabcat.Items.Add(new ListItem("Please select Category", "0"));

            var f = from s in db.LaboratoryCategories
                    select new
                    {
                        s.LaboratoryCategoryId,
                        s.LaboratoryCategoryDesc
                    };
            if (f.Count() > 0)
            {

                ddllabcat.DataSource = f;
                ddllabcat.DataTextField = "LaboratoryCategoryDesc";
                ddllabcat.DataValueField = "LaboratoryCategoryId";
                ddllabcat.DataBind();
                ddllabcat.Items.Insert(0, new ListItem("Please select Category"));

                if (ddllabcat.SelectedValue != string.Empty && lbllabcat.Value != null)
                    ddllabcat.SelectedValue = lbllabcat.Value.Trim();
                else
                    ddllabcat.SelectedValue = "0";
            }


            ddllabname.Items.Clear();
            ddllabname.AppendDataBoundItems = true;
            //ddllabname.Items.Add(new ListItem("Please select Lab Test", "0"));


            var ln = from s in db.LaboratoryNames
                     select new
                     {
                         s.LaboratoryName1,
                         s.LaboratoryNameId
                     };
            if (f.Count() > 0)
            {

                ddllabname.DataSource = ln;
                ddllabname.DataTextField = "LaboratoryName1";
                ddllabname.DataValueField = "LaboratoryNameId";
                ddllabname.DataBind();
                ddllabname.Items.Insert(0, new ListItem("Please select Lab Test"));

                if (ddllabname.SelectedValue != string.Empty && lbllabname.Value != null)
                    ddllabname.SelectedValue = lbllabname.Value.Trim();
                else
                    ddllabname.SelectedValue = "0";
            }

            //ddlspecimen.Items.Clear();
            ddlspecimen.AppendDataBoundItems = true;
            //ddlspecimen.Items.Add(new ListItem("Please select Specimen", "0"));

            var sp = from s in db.LaboratorySpecimens
                     select new
                     {
                         s.LabSpecimenId,
                         s.LaboratorySpecimenDesc
                     };
            if (sp.Count() > 0)
            {

                ddlspecimen.DataSource = sp;
                ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                ddlspecimen.DataValueField = "LabSpecimenId";
                ddlspecimen.DataBind();
                ddlspecimen.Items.Insert(0, new ListItem("Please select Specimen"));

                if (ddlspecimen.SelectedValue != string.Empty && lblspecimen.Value != null)
                    ddlspecimen.SelectedValue = lblspecimen.Value.Trim();
                else
                    ddlspecimen.SelectedValue = "0";
            }

            //}
        }
        catch (Exception s)
        {
            //
        }
    }
    protected void ddllabcat_SelectedIndexChanged(object sender, EventArgs e)
    {
        //foreach (ListViewItem gv in gvLabTestRequest.Items)
        //{

        DropDownList ddllabcat = (DropDownList)sender;
        ListViewItem gv = (ListViewItem)ddllabcat.NamingContainer;
        DropDownList ddlspecimen = (gv.FindControl("ddlspecimen") as DropDownList);
        DropDownList ddllabname = (gv.FindControl("ddllabname") as DropDownList);

        var f = from s in db.LaboratoryNames
                where s.LaboratoryCategoryId == Convert.ToInt32(ddllabcat.SelectedValue)
                select new
                {
                    s.LaboratoryNameId,
                    s.LaboratoryName1
                };
        if (f.Count() > 0)
        {
            ddllabname.DataSource = f;
            ddllabname.DataTextField = "LaboratoryName1";
            ddllabname.DataValueField = "LaboratoryNameId";
            ddllabname.DataBind();
        }
        else
        {
            ddllabname.DataSource = null;
            ddllabname.DataBind();
        }

        //}
        collapse.Attributes.CssStyle.Add("class", "panel-collapsed");
    }

    protected void InsertLabTestData(string center, int lnameid, int specimenId, string specimen, string ospecimen, int CategoryId)
    {
        try
        {
            string currDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

            var lab = (from k in db.LabTestRequests
                       where k.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                           && k.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                           && k.LabSpecimenId == specimenId
                           && k.LaboratoryNameId == lnameid
                           && k.CreatedDate == currDate
                       select k).SingleOrDefault();
            if (lab == null)
            {
                LabTestRequest r = new LabTestRequest();
                r.LabCenterName = center;
                r.LaboratoryNameId = lnameid;
                r.Doc = Convert.ToString(specimenId);
                if (!string.IsNullOrEmpty(ospecimen))
                {
                    r.SpecimenDescr = specimen + ", " + ospecimen;
                    r.LabSpecimenId = specimenId;
                }
                else
                {
                    r.SpecimenDescr = specimen;
                    r.LabSpecimenId = specimenId;
                }
                r.RequestedDoctorId = Convert.ToInt32(ddlDoct.SelectedValue);
                r.PatientId = Convert.ToInt32(hfStaffId.Value);
                r.CreatedDate = currDate;
                r.RequestDate = edate;
                r.CreatedBy = sname;
                r.LaboratoryCategoryId = CategoryId;

                if (!string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue))
                {
                    r.PatientVisitRecordId = Convert.ToInt32(ddlPatientVisitation.SelectedValue);
                }

                db.LabTestRequests.InsertOnSubmit(r);
                db.SubmitChanges();

                //Update Patient Waiting table for Lab Scientist
                var stat = (from i in db.PatientInWaits
                            where i.PatientID == r.PatientId
                  && i.PatientVisitRecordId == r.PatientVisitRecordId
                            select i).ToList().SingleOrDefault();
                if (stat != null)
                {
                    stat.Status = "Waiting For Lab Test";
                    db.SubmitChanges();
                }


                int id = Convert.ToInt32(r.LaboratoryNameId);
                int ReqId = Convert.ToInt32(r.LabTestRequestId);
                int Pid = Convert.ToInt32(r.PatientId);
                int PatientVisitId = Convert.ToInt32(r.PatientVisitRecordId);
                string StaffId = r.CreatedBy;
                //Insert into LabBillingForm
                var bill = (from k in db.LabBillingForms
                            where k.LabTestRequestId == ReqId && k.PatientId == Pid
                                    && k.PatientVisitRecordId == PatientVisitId
                            select k).SingleOrDefault();
                if (bill == null)
                {
                    var pr = (from m in db.Patients
                              where m.PatientId == Convert.ToInt32(Pid)
                              select m).SingleOrDefault();
                    var dr = (from v in db.LaboratoryNames
                              where v.LaboratoryNameId == id
                              select v).SingleOrDefault();
                    decimal uPrice = 0, tot = 0, price;

                    LabBillingForm b = new LabBillingForm();
                    b.InvestigationDesc = r.SpecimenDescr;
                    b.LabTestRequestId = ReqId;
                    b.PatientId = Pid;
                    b.PatientVisitRecordId = PatientVisitId;
                    b.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    b.CreatedBy = StaffId;
                    b.PaymentStatus = "Billed";
                    b.Remarks = "Lab Test billed.";
                    if (ddlPatientCat.SelectedValue == "3")
                    {
                        int PId = Convert.ToInt32(pr.PatientId);
                        if (pr.PatientSchemeId > 0)
                        {
                            price = Convert.ToDecimal(dr.TestFee);
                            uPrice = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));
                            b.Price = uPrice;
                            b.Qty = 1;
                            b.Total = uPrice;
                        }
                    }
                    else
                    {
                        price = Convert.ToDecimal(dr.TestFee);
                        uPrice = Convert.ToDecimal(price);
                        b.Price = uPrice;
                        b.Qty = 1;
                        b.Total = uPrice;
                    }
                    db.LabBillingForms.InsertOnSubmit(b);
                    db.SubmitChanges();

                    var labb = (from hu in db.LaboratoryNames
                                where hu.LaboratoryNameId == r.LaboratoryNameId
                                select hu).SingleOrDefault();

                    ////go and insert into patientbillstatement table
                    PatientBillStatementDetail d = new PatientBillStatementDetail();

                    d.Amount = b.Price;
                    d.BillDate = r.CreatedDate;
                    d.BillingTypeId = 100;
                    d.Description = Convert.ToString(labb.LaboratoryName1);
                    d.ID = Convert.ToInt32(dr.LaboratoryNameId);
                    d.PatientVisitRecordId = b.PatientVisitRecordId;
                    d.PatientId = pr.PatientId;
                    d.CreatedBy = EmployeeNumber;
                    d.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    d.PaymentStatus = "Billed";

                    var pbill = (from m in db.PatientBillStatementDetails
                                 where m.BillDate == d.BillDate
                                     && m.BillingTypeId == d.BillingTypeId
                                     && m.PatientId == d.PatientId
                                     && m.PatientVisitRecordId == d.PatientVisitRecordId
                                     && m.ID == d.ID
                                 select m).SingleOrDefault();
                    if (pbill == null)
                    {
                        db.PatientBillStatementDetails.InsertOnSubmit(d);
                        db.SubmitChanges();
                    }
                    else
                    {
                        pbill.Description = Convert.ToString(labb.LaboratoryName1);
                        db.SubmitChanges();
                    }


                }

                // Insert into Lab RequestDetails

                var dob = (from b in db.Patients where b.PatientId == Pid select b).SingleOrDefault();
                int PatAge;
                string pdob;

                List<LaboratoryNameSubDetail> objectlist = new List<LaboratoryNameSubDetail>();
                objectlist = (from u in db.LaboratoryNameSubDetails
                              where u.LaboratoryNameId == id
                              orderby u.LaboratoryNameSubDetail1 ascending
                              select u).ToList();

                if (objectlist.Count > 0 || objectlist != null)
                {
                    //Foreach loop keep adding the same item to the list > cannot insert Entity already exists in database
                    //Instead of using foreach loop, below is a better solution to loop thru a list and insert 1 by 1 into database

                    //var labdetail = objectlist.Select(k => new LabTestRequestDetail
                    //{
                    //     LaboratoryNameSubDetailID = k.LaboratoryNameSubDetailID,
                    //    LabTestRequestId = ReqId,
                    //    LaboratoryNameId = id,
                    //    PatientId = Pid,
                    //}).ToList();
                    //End of loop

                    for (int i = 0; i < objectlist.Count(); i++)
                    {
                        LabTestRequestDetail la = new LabTestRequestDetail();

                        la.LaboratoryNameSubDetailID = objectlist[i].LaboratoryNameSubDetailID;
                        la.LabTestRequestId = ReqId;
                        la.LaboratoryNameId = id;
                        la.PatientId = Pid;
                        if (!string.IsNullOrEmpty(dob.DOB))
                        {
                            pdob = dob.DOB;
                            string Patdob = CalculatePatientAge(pdob);
                            PatAge = Convert.ToInt32(Patdob);
                            if (PatAge <= 2)
                            {
                                //Baby
                                la.RefValue = objectlist[i].BabyRefValue;
                            }
                            else if (PatAge >= 3 && PatAge <= 12)
                            {
                                //Child
                                la.RefValue = objectlist[i].ChildRefValue;
                            }
                            else if (PatAge >= 13)
                            {
                                //Adult
                                if (dob.Gender == "F")
                                {
                                    la.RefValue = objectlist[i].FemaleRefValue;
                                }
                                else
                                {
                                    la.RefValue = objectlist[i].MaleRefValue;
                                }
                            }
                        }
                        la.CreatedDate = edate;
                        la.CreatedBy = sname;

                        var req = (from u in db.LabTestRequestDetails
                                   where u.LaboratoryNameSubDetailID == la.LaboratoryNameSubDetailID
                                   && u.LaboratoryNameId == la.LaboratoryNameId
                                   && u.PatientId == la.PatientId
                                   && u.LabTestRequestId == la.LabTestRequestId
                                   select u).SingleOrDefault();
                        if (req == null)
                        {
                            db.LabTestRequestDetails.InsertOnSubmit(la);

                        }
                    }
                    db.SubmitChanges();

                }
            }
            else if (lab != null)
            {
                lab.LabCenterName = center;
                lab.LaboratoryNameId = lnameid;
                lab.Doc = Convert.ToString(specimenId);
                if (!string.IsNullOrEmpty(ospecimen))
                {
                    lab.SpecimenDescr = specimen + ", " + ospecimen;
                    lab.LabSpecimenId = specimenId;
                }
                else
                {
                    lab.SpecimenDescr = specimen;
                    lab.LabSpecimenId = specimenId;
                }

                db.SubmitChanges();

                //Update Patient Waiting table for Lab Scientist
                var stat = (from i in db.PatientInWaits
                            where i.PatientID == lab.PatientId
                  && i.PatientVisitRecordId == lab.PatientVisitRecordId
                            select i).ToList().SingleOrDefault();
                if (stat != null)
                {
                    stat.Status = "Waiting For Lab Test";
                    db.SubmitChanges();
                }
            }


            //lblMessage.Text = "Lab Test Request is Saved.";
            string Message = lblMessage.Text;
            // Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
        catch (Exception c)
        {
            lblMessage.Text = "Unable to insert laboratory test record into the database, please try again.";
            lblMessage.Focus();
        }
    }

    private string CalculatePatientAge(string DOBx)
    {
        DateTime Dob = Convert.ToDateTime(DOBx);

        DateTime Now = DateTime.UtcNow.AddHours(1);
        int Years = new DateTime(DateTime.UtcNow.AddHours(1).Subtract(Dob).Ticks).Year - 1;
        DateTime PastYearDate = Dob.AddYears(Years);
        int Months = 0;
        string Age = string.Empty;
        for (int i = 1; i <= 12; i++)
        {
            if (PastYearDate.AddMonths(i) == Now)
            {
                Months = i;
                break;
            }
            else if (PastYearDate.AddMonths(i) >= Now)
            {
                Months = i - 1;
                break;
            }
        }
        int Days = Now.Subtract(PastYearDate.AddMonths(Months)).Days;
        Age = Years.ToString();

        return Age;
    }

    protected void PatientLabRequestAddEdit()
    {
        try
        {
            foreach (ListViewItem gv in gvLabTestRequest.Items)
            {
                int labcatid = 0;
                DropDownList ddllabcat = (DropDownList)gv.FindControl("ddllabcat");
                labcatid = Convert.ToInt32(ddllabcat.SelectedValue);
                int lnameid = 0;
                DropDownList ddllabname = (DropDownList)gv.FindControl("ddllabname");
                lnameid = Convert.ToInt32(ddllabname.SelectedValue);
                DropDownList ddllabcenter = (DropDownList)gv.FindControl("ddllabcenter");
                string center = "";
                center = ddllabcenter.SelectedValue;

                DropDownList ddlspecimen = (gv.FindControl("ddlspecimen") as DropDownList);
                TextBox txtSpec = (gv.FindControl("txtSpec") as TextBox);

                string specimen, ospecimen = null;
                int specimenID = Convert.ToInt32(ddlspecimen.SelectedValue);
                specimen = ddlspecimen.SelectedItem.Text;
                if (txtSpec.Text != "")
                {
                    ospecimen = txtSpec.Text;
                }

                if (!string.IsNullOrEmpty(specimen) && !string.IsNullOrEmpty(center) && lnameid > 0)
                {
                    InsertLabTestData(center, lnameid, specimenID, specimen, ospecimen, labcatid);
                }
            }

        }
        catch (Exception c)
        {
            //MessageLabel.Text = "Unable to";
        }
    }

    protected void btnLabSubmit_Click(object sender, EventArgs e)
    {
        PatientLabRequestAddEdit();
    }
    protected void GridLabTestRequest_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.

            case ("dwn"):
                //Code to download file from specified Server Directory
                string rowdata = Convert.ToString(e.CommandArgument);
                //first check if URL is empty or has data
                if (rowdata != string.Empty || rowdata != "")
                {
                    Response.Clear();
                    Response.ContentType = "application/octet-stream";
                    Response.AppendHeader("Content-Disposition", "filename=" + e.CommandArgument);
                    Response.TransmitFile(Server.MapPath(rowdata));
                    Response.End();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Document not found!');</script>");
                    this.Page.Focus();
                }
                break;
            case ("view"):
                string viewdata = Convert.ToString(e.CommandArgument);
                //first check if URL is empty or has data
                if (viewdata != string.Empty || viewdata != "")
                {
                    foreach (ListViewItem gv in gvLabTestRequestPrev.Items)
                    {
                        LinkButton LinkButton2 = (LinkButton)gv.FindControl("LinkButton2");
                        HiddenField HiddenPatId = (HiddenField)gv.FindControl("HiddenPatId");
                        HiddenField RowId = (HiddenField)gv.FindControl("RowId");
                        HiddenField HiddenPatVId = (HiddenField)gv.FindControl("HiddenPatVId");

                        int ReqId = Convert.ToInt32(RowId.Value);
                        string RqId = Convert.ToString(ReqId);

                        var det = (from m in db.LabTestRequestDetails
                                   join k in db.LabTestRequests on m.LabTestRequestId equals k.LabTestRequestId
                                   where m.LabTestRequestId == ReqId
                                   && k.PatientId == Convert.ToInt32(HiddenPatId.Value)
                                   && k.PatientVisitRecordId == Convert.ToInt32(HiddenPatVId.Value)
                                   select m);
                        if (det != null)
                        {
                            getModal(RqId);
                            StringBuilder sb = new StringBuilder();
                            sb.Append(@"<script language='javascript'>");
                            sb.Append(@"$('#popup').modal('show');");
                            sb.Append(@"</script>");
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);

                            //Response.Redirect("LaboratoryTestResult?" + viewdata);
                            Response.Redirect("LabResult?" + viewdata);
                        }
                        else
                        {
                            Response.Redirect("LabResult?" + viewdata);
                        }
                    }
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Lab-Test RequestId not found!');</script>");
                    this.Page.Focus();
                }

                break;
            case ("Del"):
                ImageButton lb = (ImageButton)sender;
                ListViewItem gvRow = (ListViewItem)lb.NamingContainer;
                int rowID = gvRow.DataItemIndex;
                if (ViewState["CurrentTable"] != null)
                {
                    DataTable dt = (DataTable)ViewState["CurrentTable"];
                    if (dt.Rows.Count > 1)
                    {
                        if (gvRow.DataItemIndex < dt.Rows.Count - 1)
                        {
                            //Remove the Selected Row data and reset row number  
                            dt.Rows.Remove(dt.Rows[rowID]);
                            ResetRowID(dt);
                        }
                    }

                    //Store the current data in ViewState for future reference  
                    ViewState["CurrentTable"] = dt;

                    //Re bind the GridView for the updated data  
                    gvLabTestRequest.DataSource = dt;
                    gvLabTestRequest.DataBind();
                }

                //Set Previous Data on Postbacks  
                SetPreviousDataLab();
                break;
        }
    }

    //PRESCRIPTION CODE STARTS HERE
    protected void getPrescriptiondata()
    {
        try
        {
            var pr = from i in db.Staffs // Doctor, Nurse and Pharmacist only
                     where i.StaffCatID <= 3
                     select new
                     {
                         name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                         i.StaffID
                     };
            if (pr.Count() > 0)
            {
                ddlPrescribeBy.DataSource = pr;
                ddlPrescribeBy.DataTextField = "name";
                ddlPrescribeBy.DataValueField = "StaffID";
                ddlPrescribeBy.DataBind();
            }

            var fm = from i in db.Staffs // Doctor, Nurse and Pharmacist only
                     where i.StaffCatID <= 3
                     select new
                     {
                         name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                         i.StaffID
                     };
            if (fm.Count() > 0)
            {
                ddldeliveredby.DataSource = fm;
                ddldeliveredby.DataTextField = "name";
                ddldeliveredby.DataValueField = "StaffID";
                ddldeliveredby.DataBind();
            }


            var s = from j in db.Staffs
                    where j.StaffCatID == 1
                    select new
                    {
                        Name = j.FirstName + " " + j.LastName + "_" + j.StaffCategory.StaffCatDescr,
                        j.StaffID
                    };
            if (s.Count() > 0)
            {
                ddlTreatedBy.DataSource = s;
                ddlTreatedBy.DataTextField = "Name";
                ddlTreatedBy.DataValueField = "StaffID";
                ddlTreatedBy.DataBind();

                ddlTreatedBy.SelectedValue = staffID;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }
    //Dosage description
    protected string getDrugPreId()
    {
        Random p = new Random();
        int id = p.Next(1, 800);
        string str = id.ToString("D2");
        string year = DateTime.UtcNow.AddHours(1).ToString("yy");
        string day = DateTime.UtcNow.AddHours(1).Date.ToString("dd");
        string month = DateTime.UtcNow.AddHours(1).ToString("MM");
        string sid = year + day + month + str;//passes all the code to SID that makes a one time pass code for parents
        return sid;
    }
    //For edit
    protected void getPrescriptionDataa()
    {
        //Always Check if Patient ID and PatientVisitation ID is Present on the page
        if (!string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
        {
            var c = (from i in db.Prescriptions
                     where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                        && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                     select new
                     {
                         txtSearchDrug = i.Drug.DrugDescription,
                         dosagetxt = i.Drugs,
                         DrugIdd = i.DrugId,
                         DrugId = i.DrugId,
                         i.PrescriptionId,
                         // RowNumberId = 0
                     }).Distinct();
            if (c.Count() > 0)
            {
                gvPrescriptionPrev.DataSource = c;
                gvPrescriptionPrev.DataBind();
                gvPrescriptionPrev.Visible = true;
                //ViewState["CurrentTablex"] = c;
                PrescriptionDiv.Visible = true;
                presV.Visible = true;

                ButtonAdd.Enabled = true;
                ButtonAdd.CssClass = "btn btn-success";

                for (int u = 0; u <= gvPrescriptionPrev.Items.Count - 1; u++)
                {
                    HiddenField txtDrugid = (HiddenField)gvPrescriptionPrev.Items[u].FindControl("txtDrugid");

                    DropDownList ddlDrugs = (gvPrescriptionPrev.Items[u].FindControl("ddlDrug") as DropDownList);
                    HiddenField drugtxt = (gvPrescriptionPrev.Items[u].FindControl("txtDrugid") as HiddenField);
                    HiddenField RowId = (gvPrescriptionPrev.Items[u].FindControl("RowId") as HiddenField);
                    TextBox dosagetxt = (gvPrescriptionPrev.Items[u].FindControl("dosagetxt") as TextBox);
                    // Label RowNumberId = (Label)gvPrescriptionPrev.Items[u].FindControl("RowNumberId");

                    int did = Convert.ToInt32(drugtxt.Value);
                    int rowidx = Convert.ToInt32(RowId.Value);
                    var sp = from s in db.Drugs
                             orderby s.DrugDescription ascending
                             select new
                             {
                                 s.DrugId,
                                 DrugDescription = s.DrugDescription.ToUpper()
                             };
                    if (sp.Count() > 0)
                    {
                        ddlDrugs.DataSource = sp;
                        ddlDrugs.DataTextField = "DrugDescription";
                        ddlDrugs.DataValueField = "DrugId";
                        ddlDrugs.DataBind();
                        ddlDrugs.Items.Insert(0, "Select Drug");
                    }

                    var pd = (from i in db.Prescriptions
                              where i.PrescriptionId == rowidx
                              select i).SingleOrDefault();
                    if (pd != null)
                    {
                        dosagetxt.Text = pd.Drugs;
                        ddlDrugs.SelectedValue = pd.DrugId.ToString();


                        txtPresDate.Text = pd.PrescriptionDate;
                        txtPharmRemark.Text = pd.PharmacistRemark;
                        ddlPrsecriptionStatus.SelectedItem.Text = pd.WFStatus;
                        if (pd.PharmacistId != null)
                        {
                            ddldeliveredby.SelectedValue = Convert.ToString(pd.PharmacistId);
                        }
                        ddlPrescribeBy.SelectedValue = Convert.ToString(pd.PrescribedBy);
                        ReadOnly();

                        btnSubmitPrescription.Visible = false;

                        dosagetxt.Enabled = false;
                        dosagetxt.BackColor = System.Drawing.Color.White;
                        dosagetxt.CssClass = "form-control";

                        ddlDrugs.Enabled = false;
                        ddlDrugs.BackColor = System.Drawing.Color.White;
                        ddlDrugs.CssClass = "form-control";

                        txtPresDate.Enabled = false;
                        txtPresDate.BackColor = System.Drawing.Color.White;
                        txtPresDate.CssClass = "form-control";

                        ddlPrescribeBy.Enabled = false;
                        ddlPrescribeBy.BackColor = System.Drawing.Color.White;
                        ddlPrescribeBy.CssClass = "form-control";

                        //Make Clearance CheckBox Visible
                        cleardiv.Visible = true;


                    }
                    else
                    {

                    }
                }
                PrescriptionDiv.Visible = true;
                presV.Visible = true;
            }
            else
            {
                gvPrescriptionPrev.Visible = false;
                hideId.Text = getDrugPreId();

                if (Convert.ToInt32(StaffCatID) <= 3)
                {
                    ddlPrescribeBy.SelectedValue = staffID;
                    ddlPrescribeBy.Enabled = false;
                    ddlPrescribeBy.CssClass = "form-control";
                    ddlPrescribeBy.BackColor = System.Drawing.Color.White;
                }
                if (Convert.ToInt32(StaffCatID) <= 3)
                {
                    ddldeliveredby.SelectedValue = staffID;
                    ddldeliveredby.Enabled = false;
                    ddldeliveredby.CssClass = "form-control";
                    ddldeliveredby.BackColor = System.Drawing.Color.White;
                }
            }
        }

    }  //end of edit
    protected void btnPrescriptionReq_Click()
    {
        try
        {
            txtPresDate.Text = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

            if (txtPresDate.Text != "")
            {
                lblMessage.Text = "";
                cloth.Visible = true;
                HiddenFieldPrescription.Value = "1";


                GeneratePrescriptionRows();


                PrescriptionDiv.Visible = true;
            }
            else
            {
                lblMessage.Text = "Select Prescription Date";
                string Message = lblMessage.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }

            if (txtPresDate.Text == "")
            {
                lblMessage.Text = "Pick a Date.";
                string Message = lblMessage.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Unable to contact database server, please try again later.";
            lblMessage.Focus();
        }
    }

    void GeneratePrescriptionRows()
    {
        //try
        //{
        DataTable dt = new DataTable();
        DataRow dr = null;
        dt.Columns.Add(new DataColumn("RowNumberId", typeof(string)));
        dt.Columns.Add(new DataColumn("txtDrugid", typeof(string)));
        dt.Columns.Add(new DataColumn("dosagetxt", typeof(string)));
        dt.Columns.Add(new DataColumn("txtSearchDrug", typeof(string)));
        dt.Columns.Add(new DataColumn("PrescriptionId", typeof(string)));
        dr = dt.NewRow();

        var ta = (from i in db.Prescriptions
                  where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                     && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                  select i).ToList();
        if (ta.Count() > 0)
        {
            int newrow = ta.Count();
            dr["RowNumberId"] = newrow + 1;
        }
        else
        {
            dr["RowNumberId"] = 1;
        }
        dr["txtDrugid"] = string.Empty;
        dr["dosagetxt"] = string.Empty;
        dr["txtSearchDrug"] = string.Empty;
        dr["PrescriptionId"] = string.Empty;

        dt.Rows.Add(dr);


        //Store the DataTable in ViewState for future reference   
        ViewState["CurrentTablex"] = dt;

        //Bind the Gridview   
        gvPrescription.DataSource = dt;
        gvPrescription.DataBind();
        PrescriptionDiv.Visible = true;

        //After binding the gridview, we can then extract and fill the DropDownList with Data   
        //DropDownList ddlDrug = (DropDownList)gvPrescription.Items[0].FindControl("ddlDrug");
        //var dp = (from u in db.Drugs
        //          orderby u.DrugDescription ascending
        //          select new
        //          {
        //              u.DrugDescription,
        //              u.DrugId
        //          }).ToList();
        //if (dp.Count() > 0)
        //{
        //    var myAsc = dp.OrderBy(p => p.DrugDescription);
        //    ddlDrug.DataSource = myAsc;
        //    ddlDrug.DataTextField = "DrugDescription";
        //    ddlDrug.DataValueField = "DrugId";
        //    ddlDrug.DataBind();
        //    ddlDrug.Items.Insert(0, "Please select Drug");
        //}
        //}
        //catch (Exception a)
        //{
        //    lblMessage.Text = "Rows could not be generated!";
        //    lblMessage.Focus();
        //}
    }

    private void AddNewRowToGrid()
    {

        if (ViewState["CurrentTablex"] != null)
        {

            dtCurrentTable = (DataTable)ViewState["CurrentTablex"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                if (gvPrescriptionPrev.Items.Count > 0)
                {
                    int newrow = gvPrescriptionPrev.Items.Count;
                    drCurrentRow["RowNumberId"] = newrow + dtCurrentTable.Rows.Count + 1;
                }
                else
                {
                    drCurrentRow["RowNumberId"] = dtCurrentTable.Rows.Count + 1;
                }

                //add new row to DataTable   
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState for future reference   

                ViewState["CurrentTablex"] = dtCurrentTable;


                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the TextBox values
                    //Label RowNumberId = (Label)gvPrescription.Items[i].FindControl("RowNumberId");
                    HiddenField RowId = (HiddenField)gvPrescription.Items[i].FindControl("RowId");
                    HiddenField txtDrugid = (HiddenField)gvPrescription.Items[i].FindControl("txtDrugid");
                    TextBox dosagetxt = (TextBox)gvPrescription.Items[i].FindControl("dosagetxt");
                    TextBox txtSearchDrug = (TextBox)gvPrescription.Items[i].FindControl("txtSearchDrug");

                    // drCurrentRow = dtCurrentTable.NewRow();
                    dtCurrentTable.Rows[i]["PrescriptionId"] = RowId.Value;
                    dtCurrentTable.Rows[i]["txtDrugid"] = txtDrugid.Value;
                    dtCurrentTable.Rows[i]["dosagetxt"] = dosagetxt.Text;
                    dtCurrentTable.Rows[i]["txtSearchDrug"] = txtSearchDrug.Text;

                }

                //Rebind the Grid with the current data to reflect changes

                // dtCurrentTable.Rows.Add(drCurrentRow);
                // ViewState["CurrentTablex"] = dtCurrentTable;
                gvPrescription.DataSource = dtCurrentTable;
                gvPrescription.DataBind();

            }
        }
        else
        {
            Response.Write("ViewState is null");

        }
        //Set Previous Data on Postbacks   
        SetPreviousData();

    }

    private void SetPreviousData()
    {

        int rowIndex = 0;
        if (ViewState["CurrentTablex"] != null)
        {

            DataTable dt = (DataTable)ViewState["CurrentTablex"];
            if (dt.Rows.Count > 0)
            {

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    HiddenField RowId = (HiddenField)gvPrescription.Items[i].FindControl("RowId");
                    HiddenField Hdddosage = (HiddenField)gvPrescription.Items[i].FindControl("Hdddosage");
                    HiddenField txtDrugid = (HiddenField)gvPrescription.Items[i].FindControl("txtDrugid");
                    TextBox dosagetxt = (TextBox)gvPrescription.Items[i].FindControl("dosagetxt");
                    TextBox txtSearchDrug = (TextBox)gvPrescription.Items[i].FindControl("txtSearchDrug");

                    //var dp = (from u in db.Drugs
                    //          orderby u.DrugDescription ascending
                    //          select new
                    //          {
                    //              u.DrugDescription,
                    //              u.DrugId
                    //          }).ToList();
                    //if (dp.Count() > 0)
                    //{
                    //    var myAsc = dp.OrderBy(p => p.DrugDescription);
                    //    ddlDrug.DataSource = myAsc;
                    //    ddlDrug.DataTextField = "DrugDescription";
                    //    ddlDrug.DataValueField = "DrugId";
                    //    ddlDrug.DataBind();
                    //    ddlDrug.Items.Insert(0, "Please select Drug");
                    //}

                    if (i < dt.Rows.Count - 1)
                    {
                        //Assign the value from DataTable to the TextBox controls
                        //RowNumberId.Text = dt.Rows[i]["RowNumberId"].ToString();
                        RowId.Value = dt.Rows[i]["PrescriptionId"].ToString();
                        txtDrugid.Value = dt.Rows[i]["txtDrugid"].ToString();
                        dosagetxt.Text = dt.Rows[i]["dosagetxt"].ToString();
                        txtSearchDrug.Text = dt.Rows[i]["txtSearchDrug"].ToString();

                        //Set the Previous Selected Items on Each DropDownList  on Postbacks   
                        //ddlDrug.ClearSelection();
                        //ddlDrug.Items.FindByValue(dt.Rows[i]["DrugId"].ToString()).Selected = true;
                        ////ddlDrug.SelectedValue = dt.Rows[i]["DrugId"].ToString();

                    }

                    rowIndex++;
                }
            }
        }
    }

    private void ResetRowID(DataTable dt)
    {
        int rowNumber = 1;
        if (dt.Rows.Count > 0)
        {
            foreach (DataRow row in dt.Rows)
            {
                row[0] = rowNumber;
                rowNumber++;
            }
        }
    }

    protected void gv_ItemCreated(object sender, ListViewItemEventArgs e)
    {
        //if (e.Item.ItemType == DataControlItemType.DataRow)
        //{
        DataTable dt = (DataTable)ViewState["CurrentTablex"];
        ImageButton lb = (ImageButton)e.Item.FindControl("imgBtnDelete");
        if (lb != null)
        {
            if (dt.Rows.Count > 1)
            {
                if (e.Item.DataItemIndex == dt.Rows.Count - 1)
                {
                    lb.Visible = false;
                }
            }
            else
            {
                lb.Visible = false;
            }
        }
        //}
    }

    protected void lstViewEmployeeDetails_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        //====== Here we use switch state to distinguish which link button is clicked based 
        //====== on command name supplied to the link button.
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.
            case ("Del"):
                ImageButton lb = (ImageButton)sender;
                ListViewItem gvRow = (ListViewItem)lb.NamingContainer;
                int rowID = gvRow.DataItemIndex;
                if (ViewState["CurrentTable"] != null)
                {
                    DataTable dt = (DataTable)ViewState["CurrentTable"];
                    if (dt.Rows.Count > 1)
                    {
                        if (gvRow.DataItemIndex < dt.Rows.Count - 1)
                        {
                            //Remove the Selected Row data and reset row number  
                            dt.Rows.Remove(dt.Rows[rowID]);
                            ResetRowID(dt);
                        }
                    }

                    //Store the current data in ViewState for future reference  
                    ViewState["CurrentTable"] = dt;

                    //Re bind the GridView for the updated data  
                    gvPrescription.DataSource = dt;
                    gvPrescription.DataBind();
                }

                //Set Previous Data on Postbacks  
                SetPreviousData();
                break;
        }
    }
    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }
    protected void gvPrescription_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {

            //DropDownList ddlDrug = (e.Item.FindControl("ddlDrug") as DropDownList);
            //HiddenField lbl1 = (e.Item.FindControl("txtDrugid") as HiddenField);

            ////if (ddlDrug.Items.Count > 0)
            ////{
            //    //ddlDrug.Items.Clear();
            //    ddlDrug.AppendDataBoundItems = true;
            //    ddlDrug.Items.Add(new ListItem("Please select Drug", "-1"));

            //var s = from k in db.Drugs
            //        orderby k.DrugDescription ascending
            //        select new
            //        {
            //            DrugDescription = k.DrugDescription.ToUpper(),
            //            k.DrugId
            //        };

            //if (s.Count() > 0)
            //{
            //    ddlDrug.DataSource = s;
            //    ddlDrug.DataTextField = "DrugDescription";
            //    ddlDrug.DataValueField = "DrugId";
            //    ddlDrug.DataBind();

            //    if (ddlDrug.SelectedValue != string.Empty && lbl1.Value != null)
            //        ddlDrug.SelectedValue = lbl1.Value.Trim();
            //    else
            //        ddlDrug.SelectedValue = "-1";
            //}
            // }



        }
        catch (Exception s)
        {
            //
        }
    }
    //setting visiting record
    protected string getvisitRec()
    {
        string visitRec = "";
        var st = (from w in db.Patients
                  where w.PatientId.ToString() == hfStaffId.Value
                  select w).SingleOrDefault();
        if (st != null)
        {
            string date1 = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
            visitRec = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;
        }
        return visitRec;
    }

    protected decimal GetHMOSchemeTotal(int PatId, decimal amt)
    {
        decimal percent = 0, totalprice = 0, Additionalprice = 0;
        var pp = (from b in db.SchemePriceCategories
                  join ku in db.Patients on b.SchemePriceCategoryId equals ku.PatientSchemeId
                  where b.SchemePriceCategoryId == ku.PatientSchemeId && ku.PatientId == PatId
                  select b).SingleOrDefault();
        if (pp != null)
        {
            percent = Convert.ToInt32(pp.SchemePricePercent);

            Additionalprice = ((amt / 100) * percent);
            totalprice = (amt + Additionalprice);
        }

        return totalprice;
    }

    protected void InsertData(int drugid, string dosage)
    {

        if (Convert.ToInt32(StaffCatID) <= 3)
        {
            if (drugid > 0 && !string.IsNullOrEmpty(dosage))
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

                        //Always Check if Patient ID and PatientVisitation ID is Present on the page
                        if (!string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
                        {
                            var prc = (from d in db.Prescriptions
                                       where d.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                                       && d.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                       && d.DrugId == drugid
                                       && d.PrescriptionDate == DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd")
                                       select d).SingleOrDefault();
                            if (prc == null)
                            {
                                Prescription pr = new Prescription();
                                pr.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                                pr.PharmacistRemark = txtPharmRemark.Text;
                                pr.PrescriptionDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                                pr.PrescribedBy = Convert.ToInt32(ddlPrescribeBy.SelectedValue);
                                pr.DrugId = drugid;
                                pr.CreatedBy = EmployeeNumber;
                                pr.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                                pr.DrugPrescriptionId = Convert.ToInt32(hideId.Text);
                                pr.WFStatus = "Prescribed";
                                pr.Drugs = dosage;

                                var dr = (from v in db.Drugs where v.DrugId == drugid select v).SingleOrDefault();
                                var patxId = (from ua in db.Patients
                                              where ua.PatientId == Convert.ToInt32(Convert.ToInt32(ddlPatientName.SelectedValue))
                                              select ua).SingleOrDefault();

                                if (ddlPatientCat.SelectedValue == "3")
                                {
                                    if (patxId.PatientSchemeId > 0)
                                    {
                                        decimal tot = Convert.ToDecimal(dr.HospPrice);
                                        decimal amt = Convert.ToDecimal(tot);
                                        int PId = Convert.ToInt32(pr.PatientId);
                                        decimal price = Convert.ToDecimal(dr.HospPrice);

                                        pr.Total = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                        pr.Price = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));
                                        pr.PaymentStatus = "Not Billed";
                                    }
                                }
                                else
                                {
                                    pr.Total = Convert.ToDecimal(dr.HospPrice);
                                    pr.Price = Convert.ToDecimal(dr.HospPrice);
                                    pr.PaymentStatus = "Not Billed";
                                }

                                //Compare if the visting record matches with the getVisitrecord function
                                var t = (from w in db.PatientVisitRecords
                                         where w.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                                         && w.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                         select w).SingleOrDefault();

                                if (t != null)
                                {
                                    pr.PatientVisitRecordId = t.PatientVisitRecordId;
                                }

                                var pp = (from u in db.Prescriptions
                                          where u.DrugPrescriptionId == pr.DrugPrescriptionId
                                          && u.DrugId == pr.DrugId
                                          && u.PatientId == pr.PatientId
                                          && u.PrescriptionDate == pr.PrescriptionDate
                                          select u).SingleOrDefault();
                                if (pp == null)
                                {
                                    db.Prescriptions.InsertOnSubmit(pr);
                                    db.SubmitChanges();

                                    string id = pr.PrescriptionId.ToString();

                                    if (pr.PrescriptionId > 0)
                                    {
                                        ////go and insert into patientbillstatement table
                                        PatientBillStatementDetail d = new PatientBillStatementDetail();

                                        d.Amount = pr.Total;
                                        d.BillDate = pr.CreatedDate;
                                        d.BillingTypeId = 102;
                                        d.Description = Convert.ToString(pr.Drug.DrugDescription);
                                        d.ID = Convert.ToInt32(id);
                                        d.PatientVisitRecordId = pr.PatientVisitRecordId;
                                        d.PatientId = pr.PatientId;
                                        d.CreatedBy = EmployeeNumber;
                                        d.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                                        d.PaymentStatus = "Billed";

                                        var pbill = (from m in db.PatientBillStatementDetails
                                                     where m.BillDate == d.BillDate
                                                         && m.BillingTypeId == d.BillingTypeId
                                                         && m.PatientId == d.PatientId
                                                         && m.PatientVisitRecordId == d.PatientVisitRecordId
                                                         && m.ID == d.ID
                                                     select m).SingleOrDefault();
                                        if (pbill == null)
                                        {
                                            //Let pharmacist generate the Bill for these

                                            // db.PatientBillStatementDetails.InsertOnSubmit(d);
                                            //db.SubmitChanges();
                                        }

                                        //go and update audit trail 
                                        UserAuditClass u = new UserAuditClass();
                                        string fieldname, oldvalue, newvalue;
                                        fieldname = oldvalue = newvalue = "";
                                        //name & concatinate all the fields here
                                        fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                                        newvalue = pr.PrescriptionId.ToString() + ", " + pr.PrescriptionDate + ", " + pr.DrugPrescriptionId.ToString() + ", " + pr.PatientVisitRecordId.ToString() + ", " + pr.DrugId.ToString() + ", " + pr.NoOfPrescription.ToString() + ", " + pr.Drugs + ", " + pr.DoctorRemark + ", " + pr.PrescribedBy.ToString() + ", " + pr.PharmacistRemark + ", " + pr.PatientId.ToString() + ", " + pr.WFStatus + ", " + pr.PharmacistId.ToString() + ", " + pr.Collecteddate;
                                        u.insertAtrail("Prescription", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                        //end
                                        //end

                                        //lblMessage.Text = "Prescription record has been successfully saved.";
                                        string Message = lblMessage.Text;
                                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                                        btnSubmitPrescription.Visible = false;
                                        //
                                        ReadOnly();
                                    }
                                }

                            }
                        }
                    }
                }
                catch (Exception s)
                {
                    lblMessage.Text = "Unable to save prescription record, please try again.";
                    lblMessage.Focus();
                }

            }
            else
            {
                presV.Visible = false;
                Label1.Text = "You must select drug name and provide instruction..";
                Page.Focus();
            }
        }

    }
    protected void EditData(int drugid, string dosage, int did1)
    {

        //if (btnDocSubmit.Text == "Edit")
        //{
        //    btnDocSubmit.Text = "Save";
        //    NoReadOnlyPrescription();
        //}
        if (drugid > 0 && !string.IsNullOrEmpty(dosage) && did1 > 0)
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                //Always Check if Patient ID and PatientVisitation ID is Present on the page
                if (!string.IsNullOrEmpty(PatientVisitationIdHide.Value) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
                {
                    var p = (from d in db.Prescriptions
                             where d.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                             && d.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                             && d.DrugId == drugid
                             && d.PrescriptionDate == DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd")
                             select d).SingleOrDefault();
                    if (p == null)
                    {
                        var au = (from i in db.Prescriptions
                                  where i.PrescriptionId == p.PrescriptionId
                                  select i).SingleOrDefault();

                        string PrescriptionId = au.PrescriptionId.ToString();
                        string PrescriptionDate = au.PrescriptionDate;
                        string DrugPrescriptionId = au.DrugPrescriptionId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string DrugId = au.DrugId.ToString();
                        string NoOfPrescription = au.NoOfPrescription.ToString();
                        string Drugs = au.Drugs;
                        string DoctorRemark = au.DoctorRemark;
                        string PrescribedBy = au.PrescribedBy.ToString();
                        string PharmacistRemark = au.PharmacistRemark;
                        string PatientId = au.PatientId.ToString();
                        string WFStatus = au.WFStatus;
                        string PharmacistId = au.PharmacistId.ToString();
                        string CollectedDate = au.Collecteddate;
                        try
                        {
                            p.DrugId = drugid;
                            p.Drugs = dosage;
                            p.PharmacistId = Convert.ToInt32(ddldeliveredby.SelectedValue);
                            p.PharmacistRemark = txtPharmRemark.Text;
                            p.ModifiedBy = EmployeeNumber;
                            p.ModifiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                            db.SubmitChanges();
                        }
                        catch (Exception ex)
                        {
                            lblMessage.Text = "Unable to update prescription record, please try again.";
                            lblMessage.Focus();
                        }
                        //end

                        try
                        {
                            var pd = (from i in db.PatientBillStatementDetails
                                      where i.ID == did1
                                      select i).SingleOrDefault();

                            //Update Amount with Prescription Total
                            if (ddlPatientCat.SelectedValue == "3")
                            {
                                if (p.Patient.PatientSchemeId > 0)
                                {
                                    decimal amt = Convert.ToDecimal(p.Total);
                                    int PId = Convert.ToInt32(p.PatientId);
                                    pd.Amount = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                }
                            }
                            else
                            {
                                pd.Amount = p.Total;
                            }
                            pd.BillDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                            pd.Description = Convert.ToString(p.Drug.DrugDescription);
                            pd.PatientVisitRecordId = p.PatientVisitRecordId;
                            pd.ModifiedBy = EmployeeNumber;
                            pd.ModifiedDate = edate;
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                            newvalue = p.PrescriptionId.ToString() + ", " + p.PrescriptionDate + ", " + p.DrugPrescriptionId.ToString() + ", " + p.PatientVisitRecordId.ToString() + ", " + p.DrugId.ToString() + ", " + p.NoOfPrescription.ToString() + ", " + p.Drugs + ", " + p.DoctorRemark + ", " + p.PrescribedBy.ToString() + ", " + p.PharmacistRemark + ", " + p.PatientId.ToString() + ", " + p.WFStatus + ", " + p.PharmacistId.ToString() + ", " + p.Collecteddate;
                            oldvalue = PrescriptionId + ", " + PrescriptionDate + ", " + DrugPrescriptionId + ", " + PatientVisitRecordId + ", " + DrugId + ", " + NoOfPrescription + ", " + Drugs + ", " + DoctorRemark + ", " + PrescribedBy + ", " + PharmacistRemark + ", " + PatientId + ", " + WFStatus + ", " + PharmacistId + ", " + CollectedDate;
                            u.insertAtrail("Prescription", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            btnSubmitPrescription.Visible = false;

                            if (p.PrescriptionId > 0)
                            {
                                //blMessage.Text = "Prescription record has been updated.";
                                string Message = lblMessage.Text;
                                //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                            }
                        }
                        catch (Exception ex)
                        {
                        }
                    }
                }
            }
        }
    }

    protected void PatientPrescriptionAddEdit()
    {

        if (Convert.ToInt32(StaffCatID) <= 3)
        {
            try
            {
                hideId.Text = getDrugPreId();

                foreach (ListViewItem gv in gvPrescription.Items)
                {
                    HiddenField Iddetail = (gv.FindControl("RowId") as HiddenField);
                    int drugid = 0;
                    TextBox txtSearchDrug = (TextBox)gv.FindControl("txtSearchDrug");
                    HiddenField txtDrugid = (gv.FindControl("txtDrugid") as HiddenField);

                    string drugdesc = txtSearchDrug.Text;
                    TextBox dosagetxt = (TextBox)gv.FindControl("dosagetxt");
                    string dosage = "";

                    //if (string.IsNullOrEmpty(dosagetxt.Text))
                    //{
                    //    lblMessage.Text = "key in Dosage.";
                    //    string mssg = lblMessage.Text;
                    //    Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                    //}
                    //else
                    //{
                    //    dosage = dosagetxt.Text;
                    //}
                    if (!string.IsNullOrEmpty(Iddetail.Value) && !string.IsNullOrEmpty(dosagetxt.Text) && !string.IsNullOrEmpty(txtSearchDrug.Text))
                    {
                        dosage = dosagetxt.Text;
                        drugid = Convert.ToInt32(txtDrugid.Value);
                        int did1 = Convert.ToInt32(Iddetail.Value);
                        EditData(drugid, dosage, did1);
                    }
                    else if (string.IsNullOrEmpty(Iddetail.Value) && !string.IsNullOrEmpty(dosagetxt.Text) && !string.IsNullOrEmpty(txtDrugid.Value))
                    {
                        dosage = dosagetxt.Text;
                        drugid = Convert.ToInt32(txtDrugid.Value);
                        InsertData(drugid, dosage);
                    }
                }

                //lblMessage.Text = "Patient Prescription record has been saved.";
                string Message = lblMessage.Text;
                // Response.Write("<script language='javascript'>window.alert('" + Message + "');;</script>");
            }
            catch (Exception s)
            {
                lblMessage.Text = "Unable to save prescription record, please try again.";
                lblMessage.Focus();
            }
        }
        else
        {
            lblMessage.Text = "Prescription process can only be initiated by a doctor.";
            string Message = lblMessage.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void btnSubmitPrescription_Click(object sender, EventArgs e)
    {
        PatientPrescriptionAddEdit();
    }
    //PRESCRIPTION CODE ENDS HERE


    //PATIENT TREATMENT CODE STARTS HERE
    protected void PatientTreatmentAddEdit()
    {
        //Always Check if Patient ID and PatientVisitation ID is Present on the page
        if (!string.IsNullOrEmpty(PatientVisitationIdHide.Value) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
        {

            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                var ta = (from i in db.Treatments
                          where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                          && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                          select i).SingleOrDefault();
                if (ta == null)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(txtTreatmentDesc.Text))
                        {
                            Treatment t = new Treatment();
                            t.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                            t.TreatedBy = Convert.ToInt32(ddlTreatedBy.SelectedValue);
                            t.Remark = txtRemark.Text;
                            t.TreatmentDescr = txtTreatmentDesc.Text;
                            t.PatientVisitRecordId = Convert.ToInt32(PatientVisitationIdHide.Value);
                            t.CreatedBy = sname;
                            t.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                            if (!string.IsNullOrEmpty(txtTreatmentDesc2.Text))
                            {
                                t.TreatmentDescrSecond = txtTreatmentDesc2.Text;
                            }

                            var s = (from a in db.PatientComplains
                                     orderby a.ComplainId descending
                                     where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                            && a.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                                     select new
                                     {
                                         // PatientId = a.Patient.Title + " " + a.Patient.FirstName + " " + a.Patient.LastName,
                                         // StaffId = a.Staff.FirstName + " " + a.Staff.LastName,
                                         a.TreatmentPlan,
                                         a.ComplainDate,
                                         a.ComplainsDesc,
                                         a.DiagnosisNote,
                                         a.ComplainId
                                     }).Take(1).SingleOrDefault();
                            if (s != null)
                            {
                                t.ComplainId = s.ComplainId;
                            }

                            db.Treatments.InsertOnSubmit(t);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                            newvalue = t.TreatmentId.ToString() + ", " + t.PatientVisitRecordId.ToString() + ", " + t.ComplainId.ToString() + ", " + t.TreatmentDescr + ", " + t.PatientId.ToString() + ", " + t.TreatedBy.ToString() + ", " + t.Remark;
                            u.insertAtrail("Treatment", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            string Message = "Treatment for " + ddlPatientName.SelectedItem.Text + " record is saved.";
                            // Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                            btnSubmitTreatment.Visible = false;
                        }
                    }
                    catch (Exception ex)
                    {
                        lblMessage.Text = "Unable to save treatment record for " + ddlPatientName.SelectedItem.Text + ", please try again.";
                        lblMessage.Focus();
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(txtTreatmentDesc.Text))
                    {
                        try
                        {
                            var au = (from i in db.Treatments
                                      where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                  && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                                      select i).SingleOrDefault();

                            string TreatmentId = au.TreatmentId.ToString();
                            string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                            string ComplainId = au.ComplainId.ToString();
                            string TreatmentDescr = au.TreatmentDescr;
                            string PatientId = au.PatientId.ToString();
                            string TreatedBy = au.TreatedBy.ToString();
                            string Remark = au.Remark;

                            ta.TreatedBy = Convert.ToInt32(ddlTreatedBy.SelectedValue);
                            ta.Remark = txtRemark.Text;
                            ta.TreatmentDescr = txtTreatmentDesc.Text;
                            ta.ModifiedBy = sname;
                            ta.ModifiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                            if (!string.IsNullOrEmpty(txtTreatmentDesc2.Text))
                            {
                                ta.TreatmentDescrSecond = txtTreatmentDesc2.Text;
                            }

                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "TreatmentId, PatientVisitRecordId, ComplainId, TreatmentDescr, PatientId, TreatedBy, Remark";
                            newvalue = ta.TreatmentId.ToString() + ", " + ta.PatientVisitRecordId.ToString() + ", " + ta.ComplainId.ToString() + ", " + ta.TreatmentDescr + ", " + ta.PatientId.ToString() + ", " + ta.TreatedBy.ToString() + ", " + ta.Remark;
                            oldvalue = TreatmentId + ", " + PatientVisitRecordId + ", " + ComplainId + ", " + TreatmentDescr + ", " + PatientId + ", " + TreatedBy + ", " + Remark;
                            u.insertAtrail("Treatment", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            //lblMessage.Text = "Treatment for " + ddlPatientName.SelectedItem.Text + " record is saved.";
                            string Message = lblMessage.Text;
                            //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");


                        }
                        catch (Exception s)
                        {
                            lblMessage.Text = "Unable to update treatment record for " + ddlPatientName.SelectedItem.Text + ", please try again.";
                            lblMessage.Focus();
                        }
                    }
                }
            }

        }
    }
    protected void btnSubmitTreatment_Click(object sender, EventArgs e)
    {
        PatientTreatmentAddEdit();
    }




    //PATIENT VISITATION CODE STARTS HERE
    protected void getData()
    {
        try
        {
            if (this.Page.Request["PatId"] != null)
            {
                Patid = Page.Request["PatId"];

                //Bind data to upper textboxes
                var pt = (from a in db.Patients
                          where a.PatientId == Convert.ToInt32(Patid)
                          select new
                          {
                              Name = getPatientName(a.PatientId),
                              a.PatientId,
                              a.DOB,
                              a.Gender,
                              a.INOUTPatient
                          }).SingleOrDefault();
                if (pt != null)
                {
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }

                    if (!string.IsNullOrEmpty(pt.INOUTPatient))
                    {
                        ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                    }
                    if (!string.IsNullOrEmpty(pt.DOB))
                    {
                        txtDOB.Text = pt.DOB;

                        DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                        DateTime Currentdate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).Date;

                        //To get the number of days between two dates.
                        DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                        DateTime TodaysDate = Currentdate;
                        int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                        int NoDays = (daysDiff / 365);
                        txtAge.Text = Convert.ToString(NoDays);
                    }
                }

                var pa = from a in db.Patients
                         where a.PatientId.ToString() == hfStaffId.Value
                         select new
                         {
                             Name = getPatientName(a.PatientId),
                             a.PatientId
                         };
                if (pa.Count() > 0)
                {
                    ddlPatientName.DataSource = pa;
                    ddlPatientName.DataTextField = "Name";
                    ddlPatientName.DataValueField = "PatientId";
                    ddlPatientName.DataBind();
                }

            }

            if (!string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue))
            {
                if (this.Page.Request["PatId"] != null)
                {
                    Patid = this.Page.Request["PatId"];

                    var o = (from a in db.PatientVisitRecords
                             where a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                                 && a.PatientId.ToString() == Patid
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtPatientBp.Text = o.PatientBP;
                        txtVisitTime.Text = o.VisitTme;
                        txtPatientTem.Text = o.PatientTemperature;
                        txtVisitDate.Text = o.VisitDate;
                        txtPulseRate.Text = o.PulseRate;
                        txtRespRate.Text = o.RespiratoryRate;
                        txtPatientWeight.Text = o.PatientWeight;
                        txtDescription.Text = o.Description;
                        txtPatientHeight.Text = o.PatientHeight;

                        ClearchkBox.SelectedValue = o.ClearanceStatus;
                        if (o.ClearanceStatus == "Cleared")
                        {
                            ClearchkBox.Enabled = false;
                            btnDocSubmit.Enabled = false;
                            btnDocSubmit.CssClass = "btn btn-danger";
                        }
                        btnSubmitVisitation.Text = "Edit";
                        btnSubmitVisitation.CausesValidation = false;

                        PatientVisitationIdHide.Value = Convert.ToString(o.PatientVisitRecordId);

                        ReadOnlyVisit();

                        if (o.BillingIdUsed > 0)
                        {
                            DateTime VisitDate = DateTime.UtcNow.AddHours(1).Date;
                            DateTime CurrentDate = DateTime.UtcNow.AddHours(1).Date;
                            DateTime PrevExpiryDate = DateTime.UtcNow.AddHours(1);

                            var prev = (from a in db.PatientBillStatementDetails
                                        join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                        where a.PatientBillStateDetailsId == o.BillingIdUsed
                                        select new
                                        {
                                            a.PatientVisitRecordId,
                                            a.Amount,
                                            PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                            m.VisitDate

                                        }).SingleOrDefault();
                            if (prev != null)
                            {
                                txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                                HidePreviousPyament.Visible = true;

                                txtFamilyMember.Text = prev.PName;
                                HideFamilyMember.Visible = true;

                                try
                                {
                                    VisitDate = Convert.ToDateTime(prev.VisitDate);
                                    PrevExpiryDate = DateTime.UtcNow.AddHours(1).AddDays(-8);

                                    int? Remainningdays = Convert.ToInt32((Convert.ToDateTime(VisitDate) - PrevExpiryDate).TotalDays);

                                    if (Remainningdays > 0)
                                    {
                                        txtRemainingDays.Text = Convert.ToString(Remainningdays) + " day(s) remaining";
                                        HideRemainingDays.Visible = true;

                                        HideLastVisit.Visible = true;
                                        txtLastVisit.Text = prev.VisitDate;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    //
                                }
                            }
                        }
                    }

                }


                if (this.Page.Request["PatId"] != null)
                {
                    id = this.Page.Request["PatId"];

                    var o = (from i in db.Treatments
                             where i.PatientId.ToString() == id
                             && i.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                             select i).SingleOrDefault();

                    if (o != null)
                    {
                        ddlPatientName.SelectedValue = Convert.ToString(o.PatientId);
                        ddlTreatedBy.SelectedValue = Convert.ToString(o.TreatedBy);
                        txtRemark.Text = o.Remark;
                        txtTreatmentDesc.Text = o.TreatmentDescr;

                        if (!string.IsNullOrEmpty(o.TreatmentDescrSecond))
                        {
                            txtTreatmentDesc2.Text = o.TreatmentDescrSecond;
                            hideSecondRow.Visible = true;
                            NewDiagnoseButton.Visible = false;

                            txtTreatmentDesc2.Enabled = false;
                            txtTreatmentDesc2.BackColor = System.Drawing.Color.White;
                            txtTreatmentDesc2.CssClass = "form-control";

                        }

                        btnSubmitTreatment.Text = "Edit";
                        ReadOnlyTreat();
                        btnSubmitTreatment.CausesValidation = false;
                    }
                }


                try
                {
                    var r = from a in db.Staffs
                            where a.StaffNumber == EmployeeNumber
                            select new
                            {
                                Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                                a.StaffID

                            };
                    if (r.Count() > 0)
                    {
                        ddlTreatedBy.DataSource = r;
                        ddlTreatedBy.DataTextField = "Name";
                        ddlTreatedBy.DataValueField = "StaffID";
                        ddlTreatedBy.DataBind();
                    }

                    if (this.Page.Request["PatId"] != null)
                    {
                        id = this.Page.Request["PatId"];

                        var o = (from a in db.PatientComplains
                                 where a.PatientId.ToString() == id
                                 && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            //ddlPatientId.SelectedValue = Convert.ToString(o.PatientId);
                            ddlTreatedBy.SelectedValue = Convert.ToString(o.StaffId);
                            txtdynogsis.Text = o.DiagnosisNote;
                            txtPhysicalExamination.Text = o.PhysicalExamination;
                            txtTreatmentDesc.Text = o.TreatmentPlan;
                            txtComplainDate.Text = o.ComplainDate;
                            txtComplainDescription.Text = o.ComplainsDesc;

                            if (!string.IsNullOrEmpty(o.ComplainsDescSecond))
                            {
                                txtComplainDescription2.Text = o.ComplainsDescSecond;
                                hideSecondRow.Visible = true;
                                NewDiagnoseButton.Visible = false;

                                txtComplainDescription2.Enabled = false;
                                txtComplainDescription2.BackColor = System.Drawing.Color.White;
                                txtComplainDescription2.CssClass = "form-control";
                            }
                        }

                        btnSubmitComplaint.Text = "Edit";
                        complaintReadOnly();
                    }
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Unable to contact database server, please try again.";
                    lblMessage.Focus();
                }

            }
        }
        catch (Exception ex)
        {
            lblMessage.Text = "Unable to contact database server, please try again later.";
            lblMessage.Focus();
        }
    }
    protected void getdesc()
    {
        try
        {
            var st = (from w in db.Patients
                      where w.PatientId.ToString() == hfStaffId.Value
                      select w).SingleOrDefault();
            if (st != null)
            {
                string date1 = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");
                txtDescription.Text = st.LastName + "_" + st.FirstName + "_" + st.ReferenceCardNumber + "_" + date1;
                txtDescription.ReadOnly = true;
                txtDescription.BackColor = Color.White;
                txtDescription.CssClass = "form-control";
            }
            else
            {
                txtDescription.Text = "";
            }
        }
        catch (Exception s)
        {
            //
        }
    }

    protected void btnSubmitVisitation_Click(object sender, EventArgs e)
    {

        PatientVisitationAddEdit();
    }

    //Function to submit and save patient vitals
    protected void PatientVisitationAddEdit()
    {


        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];


            string vdate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
            var pv = (from a in db.PatientVisitRecords
                      where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                      && a.VisitDate == vdate
                      select a).SingleOrDefault();
            if (pv == null)
            {
                PatientVisitRecord nt = new PatientVisitRecord();
                nt.PatientBP = txtPatientBp.Text;
                nt.VisitTme = txtVisitTime.Text;
                nt.PatientTemperature = txtPatientTem.Text;
                nt.VisitDate = vdate;
                nt.PatientWeight = txtPatientWeight.Text;
                nt.RespiratoryRate = txtRespRate.Text;
                nt.PulseRate = txtPulseRate.Text;
                nt.Description = txtDescription.Text;
                nt.PatientHeight = txtPatientHeight.Text;
                nt.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                if (txtPatientBp.Text == string.Empty || txtPatientTem.Text == string.Empty || txtPatientWeight.Text == string.Empty ||
                    txtPatientHeight.Text == string.Empty || ddlPatientName.SelectedValue == string.Empty)
                {
                    lblMessage.Text = "Fill in the complete details";
                    string Message = lblMessage.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                }
                else
                {
                    var q = (from o in db.PatientVisitRecords
                             where o.PatientId == nt.PatientId
                             && o.VisitDate == vdate
                             select o).SingleOrDefault();
                    if (q != null)
                    {

                        q.PatientBP = txtPatientBp.Text;
                        q.PatientTemperature = txtPatientTem.Text;
                        q.PatientWeight = txtPatientWeight.Text;
                        q.RespiratoryRate = txtRespRate.Text;
                        q.PulseRate = txtPulseRate.Text;
                        db.SubmitChanges();

                        lblMessage.Text = "Patient Visiting record for today already exist.";
                        string Message = lblMessage.Text;


                        // Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }
                    else
                    {
                        db.PatientVisitRecords.InsertOnSubmit(nt);
                        db.SubmitChanges();

                        PatientVisitationIdHide.Value = Convert.ToString(nt.PatientVisitRecordId);

                        var pav = (from h in db.PatientVisitRecords
                                   where h.PatientVisitRecordId == nt.PatientVisitRecordId
                                   select new
                                   {
                                       h.PatientVisitRecordId,
                                       h.Description

                                   });
                        if (pav != null)
                        {
                            ddlPatientVisitation.DataSource = pav;
                            ddlPatientVisitation.DataValueField = "PatientVisitRecordId";
                            ddlPatientVisitation.DataTextField = "Description";
                            ddlPatientVisitation.DataBind();

                            HidePatientVisit.Visible = true;
                        }


                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientVisitRecordId, PatientId, VisitDate, PatientWeight, PatientHeight, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                        newvalue = nt.PatientVisitRecordId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.VisitDate + ", " + nt.PatientWeight + ", " + nt.PatientHeight + ", " + nt.PulseRate + ", " + nt.RespiratoryRate + ", " + nt.PatientBP + ", " + nt.PatientTemperature + ", " + nt.Description + ", " + nt.StaffRemark;
                        u.insertAtrail("PatientVisitRecord", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        if (nt.PatientVisitRecordId > 0)
                        {

                            Patid = nt.PatientId.ToString();
                            lblMessage.Text = ddlPatientName.SelectedItem.Text + " vitals record is saved.";
                            //Response.Write("<script language='javascript'>window.alert('" + MessageLabel.Text + "');</script>");

                            var ka = (from h in db.Patients
                                      where h.PatientId == nt.PatientId
                                      select h).SingleOrDefault();
                            if (ka.PatientTypeId == 1)
                            {
                                var pt = (from i in db.PatientParents
                                          where i.Patientid == nt.PatientId
                                          select i).SingleOrDefault();
                                if (pt == null)
                                {
                                    //Response.Redirect("AddPatientParent.aspx?Patid=" + Patid);
                                }
                                else
                                {
                                    string Message = lblMessage.Text;
                                    // Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientVistRecordView.aspx';</script>");
                                }
                            }

                            string Messagex = lblMessage.Text;
                            //Response.Write("<script language='javascript'>window.alert('" + Messagex + "');</script>");
                        }

                    }
                }

            }
            else if (pv != null)
            {
                try
                {
                    var au = (from a in db.PatientVisitRecords
                              where a.PatientVisitRecordId == pv.PatientVisitRecordId
                              select a).SingleOrDefault();

                    string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                    string PatientId = au.PatientId.ToString();
                    string VisitDate = au.VisitDate;
                    string PatientWeight = au.PatientWeight;
                    string PatientHeight = au.PatientHeight;
                    string VisitTime = au.VisitTme;
                    string PulseRate = au.PulseRate;
                    string RespRate = au.RespiratoryRate;
                    string PatientBP = au.PatientBP;
                    string PatientTemperature = au.PatientTemperature;
                    string Description = au.Description;
                    string StaffRemark = au.StaffRemark;

                    pv.PatientBP = txtPatientBp.Text;
                    // pv.VisitTme = txtVisitTime.Text;
                    pv.PatientTemperature = txtPatientTem.Text;
                    //pv.VisitDate = Convert.ToDateTime(txtVisitDate.Text).ToString("yyyy-MM-dd");
                    pv.PatientWeight = txtPatientWeight.Text;
                    pv.Description = txtDescription.Text;
                    pv.PatientHeight = txtPatientHeight.Text;
                    pv.RespiratoryRate = txtRespRate.Text;
                    pv.PulseRate = txtPulseRate.Text;

                    pv.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                    pv.ModifiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                    //Check Clearance Status
                    if (!string.IsNullOrEmpty(ClearchkBox.SelectedValue))
                    {
                        pv.ClearanceStatus = ClearchkBox.Text;
                    }

                    db.SubmitChanges();

                    PatientVisitationIdHide.Value = Convert.ToString(pv.PatientVisitRecordId);

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "PatientVisitRecordId, PatientId, VisitDate, PatientWeight, PatientHeight, PulseRate, RespiratoryRate, VisitTime, PatientBP, PatientTemperature, Description, StaffRemark";
                    newvalue = pv.PatientVisitRecordId.ToString() + ", " + pv.PatientId.ToString() + ", " + pv.VisitDate + ", " + pv.PatientWeight + ", " + pv.PatientHeight + ", " + pv.PulseRate + ", " + pv.RespiratoryRate + ", " + pv.PatientBP + ", " + pv.PatientTemperature + ", " + pv.Description + ", " + pv.StaffRemark;
                    oldvalue = PatientVisitRecordId + ", " + PatientId + ", " + VisitDate + ", " + PatientWeight + ", " + PatientHeight + ", " + PulseRate + ", " + RespRate + ", " + VisitTime + ", " + PatientBP + ", " + PatientTemperature + ", " + Description + ", " + StaffRemark;
                    u.insertAtrail("PatientVisitRecord", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                    //audit trail ends here
                    if (pv.PatientVisitRecordId > 0)
                    {
                        lblMessage.Text = ddlPatientName.SelectedItem.Text + " Vitals record is saved.";
                        string Message = lblMessage.Text;
                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');;</script>");
                    }

                }
                catch (Exception t)
                {
                    lblMessage.Text = "Unable to update patient visit record, please try again.";
                    lblMessage.Focus();
                }

            }

        }
    }//Function to submit and save vitals ends here

    //------------------------------- Vitals Ends Here


    //------------------------------- Complaint starts here
    //Function to submit and save patient's complaint
    protected void PatientComplaintAddEdit()
    {
        //Always Check if Patient ID and PatientVisitation ID is Present on the page
        if (!string.IsNullOrEmpty(PatientVisitationIdHide.Value) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                // Check if not exist
                var au = (from a in db.PatientComplains
                          where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                          && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                          select a).SingleOrDefault();
                if (au == null)
                {
                    try
                    {
                        PatientComplain nt = new PatientComplain();
                        nt.ComplainDate = txtComplainDate.Text;
                        nt.ComplainsDesc = txtComplainDescription.Text;
                        nt.DiagnosisNote = txtdynogsis.Text;
                        nt.PhysicalExamination = txtPhysicalExamination.Text;
                        nt.StaffId = Convert.ToInt32(ddlTreatedBy.SelectedValue);
                        nt.TreatmentPlan = txtTreatmentDesc.Text;
                        nt.PatientVisitRecordId = Convert.ToInt32(ddlPatientVisitation.SelectedValue);
                        nt.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                        nt.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                        if (hideSecondRow.Visible == true)
                        {
                            if (!string.IsNullOrEmpty(txtComplainDescription2.Text))
                            {
                                nt.ComplainsDescSecond = txtComplainDescription2.Text;
                            }
                        }

                        db.PatientComplains.InsertOnSubmit(nt);
                        db.SubmitChanges();

                        if (nt.ComplainId > 0)
                        {
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "ComplainId, PatientId, StaffId, TreatmentId, PatientVisitRecordId, ComplainDesc, ComplainDate, DiagnosisNote, TreatmentPlan";
                            newvalue = nt.ComplainId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.StaffId.ToString() + ", " + nt.TreatmentId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.ComplainsDesc + ", " + nt.ComplainDate + ", " + nt.DiagnosisNote + ", " + nt.TreatmentPlan;
                            u.insertAtrail("PatientComplain", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            complaintReadOnly();
                            btnSubmitComplaint.Visible = false;

                            //string Messagex = ddlPatientName.SelectedItem.Text + " " + txtComplainDescription.Text + " record is saved.";
                            //Response.Write("<script language='javascript'>window.alert('" + Messagex + "');</script>");
                        }

                    }
                    catch (Exception ex)
                    {
                        string Message = "Unable to save Patient Complaint(s) at this time. Please try again later.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }

                }
                else if (au != null)
                {
                    try
                    {

                        var nt = (from a in db.PatientComplains
                                  where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                              && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                                  select a).SingleOrDefault();

                        string ComplainId = au.ComplainId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string StaffId = au.StaffId.ToString();
                        string TreatmentId = au.TreatmentId.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string ComplainDesc = au.ComplainsDesc;
                        string ComplainDate = au.ComplainDate;
                        string DiagnosisNote = au.DiagnosisNote;
                        string TreatmentPlan = au.TreatmentPlan;
                        string PhysExam = au.PhysicalExamination;

                        nt.ComplainDate = txtComplainDate.Text;
                        nt.ComplainsDesc = txtComplainDescription.Text;

                        nt.StaffId = Convert.ToInt32(ddlTreatedBy.SelectedValue);
                        nt.DiagnosisNote = txtdynogsis.Text;
                        nt.PhysicalExamination = txtPhysicalExamination.Text;
                        nt.TreatmentPlan = txtTreatmentDesc.Text;
                        nt.PhysicalExamination = txtPhysicalExamination.Text;
                        //nt.PatientVisitRecordId = Convert.ToInt32(ddlPatientVisitation.SelectedValue);
                        //nt.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                        nt.ModifiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                        if (hideSecondRow.Visible == true)
                        {
                            if (!string.IsNullOrEmpty(txtComplainDescription2.Text))
                            {
                                nt.ComplainsDescSecond = txtComplainDescription2.Text;
                            }
                        }

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "ComplainId, PatientId, StaffId, TreatmentId, PatientVisitRecordId, ComplainDesc, ComplainDate, DiagnosisNote, TreatmentPlan";
                        newvalue = nt.ComplainId.ToString() + ", " + nt.PatientId.ToString() + ", " + nt.StaffId.ToString() + ", " + nt.TreatmentId.ToString() + ", " + nt.PatientVisitRecordId.ToString() + ", " + nt.ComplainsDesc + ", " + nt.ComplainDate + ", " + nt.DiagnosisNote + ", " + nt.TreatmentPlan;
                        oldvalue = ComplainId + ", " + PatientId + ", " + StaffId + ", " + TreatmentId + ", " + PatientVisitRecordId + ", " + ComplainDesc + ", " + ComplainDate + ", " + DiagnosisNote + ", " + TreatmentPlan;
                        u.insertAtrail("PatientComplain", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        //MessageLabel2.Text = ddlPatientId.SelectedItem.Text + " " + txtComplainDescription.Text + " record has been updated.";
                        //string Message = MessageLabel2.Text;
                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientComplainView.aspx';</script>");
                    }
                    catch (Exception ex)
                    {
                        string Message = "Unable to update Patient Complaint(s) at this time. Please try again later.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }


                }

            }

        }
    }//End function to submit patient's complaint

    //Call function to submit and save patient's complain 
    protected void btnSubmitComplaint_Click(object sender, EventArgs e)
    {
        PatientComplaintAddEdit();
    }

    protected void complaintReadOnly()
    {
        txtComplainDate.Enabled = false;
        txtComplainDate.BackColor = Color.White;
        txtComplainDate.CssClass = "form-control";

        txtComplainDescription.Enabled = false;
        txtComplainDescription.BackColor = Color.White;
        txtComplainDescription.CssClass = "form-control";

        txtTreatmentDesc.Enabled = false;
        txtTreatmentDesc.BackColor = Color.White;
        txtTreatmentDesc.CssClass = "form-control";

        txtdynogsis.Enabled = false;
        txtdynogsis.BackColor = Color.White;
        txtdynogsis.CssClass = "form-control";

        txtPhysicalExamination.Enabled = false;
        txtPhysicalExamination.BackColor = Color.White;
        txtPhysicalExamination.CssClass = "form-control";

        ddlTreatedBy.Enabled = false;
        ddlTreatedBy.BackColor = Color.White;
        ddlTreatedBy.CssClass = "form-control";

    }

    protected void NoReadOnlycomplaint()
    {
        // txtComplainDate.Enabled = true;
        //txtComplainDate.BackColor = Color.White;
        //txtComplainDate.CssClass = "form-control";

        txtComplainDescription.ReadOnly = false;
        txtComplainDescription.BackColor = Color.White;
        txtComplainDescription.CssClass = "form-control";

        txtTreatmentDesc.ReadOnly = false;
        txtTreatmentDesc.BackColor = Color.White;
        txtTreatmentDesc.CssClass = "form-control";

        txtdynogsis.ReadOnly = false;
        txtdynogsis.BackColor = Color.White;
        txtdynogsis.CssClass = "form-control";

        txtPhysicalExamination.Enabled = true;
        txtPhysicalExamination.BackColor = Color.White;
        txtPhysicalExamination.CssClass = "form-control";

        ddlTreatedBy.Enabled = false;
        ddlTreatedBy.BackColor = Color.White;
        ddlTreatedBy.CssClass = "form-control";

    }

    protected void ddlPatientId_SelectedIndexChanged(object sender, EventArgs e)
    {
        getdesc();
        lblMessage.Text = "";
    }

    protected void view_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("PatientVistRecordView");
        }
        catch (Exception ex)
        {
            string Message = "Page currently unavailable, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void ReadOnly()
    {
        txtPharmRemark.Enabled = false;
        txtPharmRemark.CssClass = "form-control";
        txtPharmRemark.BackColor = Color.White;

        txtPresDate.Enabled = false;
        txtPresDate.CssClass = "form-control";
        txtPresDate.BackColor = Color.White;

        CalendarExtender1.Enabled = false;

        ddlPrescribeBy.Enabled = false;
        ddlPrescribeBy.CssClass = "form-control";
        ddlPrescribeBy.BackColor = Color.White;

        ddlPrsecriptionStatus.Enabled = false;
        ddlPrsecriptionStatus.CssClass = "form-control";
        ddlPrsecriptionStatus.BackColor = Color.White;

        ddldeliveredby.Enabled = false;
        ddldeliveredby.CssClass = "form-control";
        ddldeliveredby.BackColor = Color.White;


        txtLabTechRemark.Enabled = false;
        txtLabTechRemark.CssClass = "form-control";
        txtLabTechRemark.BackColor = Color.White;

        ddlLabTechName.Enabled = false;
        ddlLabTechName.CssClass = "form-control";
        ddlLabTechName.BackColor = Color.White;
        txtresultoutdate.Enabled = false;
        txtresultoutdate.CssClass = "form-control";
        txtresultoutdate.BackColor = Color.White;

        ddlPatientName.Enabled = false;
        ddlPatientName.BackColor = Color.White;
        ddlPatientName.CssClass = "form-control";
    }

    protected void NoReadOnly()
    {
        txtPharmRemark.ReadOnly = true;
        txtPharmRemark.CssClass = "form-control";
        txtPharmRemark.BackColor = Color.White;

        txtPresDate.ReadOnly = false;
        txtPresDate.CssClass = "form-control";
        txtPresDate.BackColor = Color.White;

        CalendarExtender1.Enabled = true;

        ddlPrescribeBy.Enabled = true;
        ddlPrescribeBy.CssClass = "form-control";
        ddlPrescribeBy.BackColor = Color.White;

        ddlPrsecriptionStatus.Enabled = true;
        ddlPrsecriptionStatus.CssClass = "form-control";
        ddlPrsecriptionStatus.BackColor = Color.White;

        ddldeliveredby.Enabled = true;
        ddldeliveredby.CssClass = "form-control";
        ddldeliveredby.BackColor = Color.White;

        ddlPatientName.Enabled = false;
        ddlPatientName.BackColor = Color.White;
        ddlPatientName.CssClass = "form-control";
    }
    protected void NoReadOnlyPrescription()
    {
        ddldeliveredby.Enabled = true;
        txtPharmRemark.ReadOnly = false;
        ddldeliveredby.Enabled = true;
        ddlPrsecriptionStatus.Enabled = true;
    }

    protected void ReadOnlyVisit()
    {
        txtPatientBp.ReadOnly = true;
        txtPatientBp.BackColor = Color.White;

        txtPulseRate.ReadOnly = true;
        txtPulseRate.BackColor = Color.White;

        txtRespRate.ReadOnly = true;
        txtRespRate.BackColor = Color.White;

        txtVisitTime.Enabled = false;
        txtVisitTime.CssClass = "form-control";
        txtVisitTime.BackColor = Color.White;

        txtPatientTem.ReadOnly = true;
        txtPatientTem.BackColor = Color.White;

        txtVisitDate.ReadOnly = true;
        txtVisitDate.Enabled = false;
        txtVisitDate.CssClass = "form-control";
        txtVisitDate.BackColor = Color.White;

        txtPatientWeight.ReadOnly = true;
        txtPatientWeight.BackColor = Color.White;

        txtDescription.ReadOnly = true;
        txtDescription.BackColor = Color.White;

        txtPatientHeight.ReadOnly = true;
        txtPatientHeight.BackColor = Color.White;

        ddlPatientName.Enabled = false;
        ddlPatientName.BackColor = Color.White;
        ddlPatientName.CssClass = "form-control";

        ddlPatientCat.Enabled = false;
        ddlPatientCat.CssClass = "form-control";
        ddlPatientCat.BackColor = Color.White;

        ddlConsulationType.Enabled = false;
        ddlConsulationType.CssClass = "form-control";
        ddlConsulationType.BackColor = Color.White;

        txtFrontdeskRemark.Enabled = false;
        txtFrontdeskRemark.CssClass = "form-control";
        txtFrontdeskRemark.BackColor = Color.White;
        ddlConsulationType.Enabled = false;
        ddlConsulationType.CssClass = "form-control";
        ddlConsulationType.BackColor = Color.White;

        ddlConsultationVisitType.Enabled = false;
        ddlConsultationVisitType.CssClass = "form-control";
        ddlConsultationVisitType.BackColor = Color.White;


    }
    protected void NoReadOnlyVisit()
    {
        //txtVisitTime.Enabled = false ;        
        //txtVisitDate.Enabled = false;
        //txtPatientWeight.ReadOnly = true;
        //txtDescription.ReadOnly = true;
        //txtPatientHeight.ReadOnly = true;
        txtPatientBp.ReadOnly = false;
        txtPulseRate.ReadOnly = false;
        txtRespRate.ReadOnly = false;
        txtPatientTem.ReadOnly = false;
    }
    protected void NoReadOnlyTreat()
    {
        ddlPatientName.Enabled = true;
        ddlTreatedBy.Enabled = true;
        txtRemark.ReadOnly = false;
        txtTreatmentDesc.ReadOnly = false;
    }
    protected void ReadOnlyTreat()
    {
        ddlPatientName.Enabled = false;
        ddlPatientName.CssClass = "form-control";
        ddlPatientName.BackColor = Color.White;

        ddlTreatedBy.Enabled = false;
        ddlTreatedBy.CssClass = "form-control";
        ddlTreatedBy.BackColor = Color.White;

        txtRemark.ReadOnly = true;
        txtRemark.BackColor = Color.White;

        txtTreatmentDesc.ReadOnly = true;
        txtTreatmentDesc.BackColor = Color.White;
    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            getWaitingListData();

            edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
            if (!string.IsNullOrEmpty(txtSearchDate.Text))
            {
                edate = txtSearchDate.Text;
            }

            //Bind data to upper textboxes
            var pt = (from a in db.Patients
                      where a.PatientId == Convert.ToInt32(hfStaffId.Value)
                      select new
                      {
                          Name = getPatientName(a.PatientId),
                          a.PatientId,
                          a.DOB,
                          a.Gender,
                          a.PatientCategoryId,
                          a.INOUTPatient
                      }).SingleOrDefault();
            if (pt != null)
            {
                if (pt.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                else if (pt.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }
                if (!string.IsNullOrEmpty(pt.INOUTPatient))
                {
                    ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                }
                if (!string.IsNullOrEmpty(pt.DOB))
                {
                    txtDOB.Text = pt.DOB;

                    DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                    DateTime Currentdate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).Date;

                    //To get the number of days between two dates.
                    DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                    DateTime TodaysDate = Currentdate;
                    int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                    int NoDays = (daysDiff / 365);
                    txtAge.Text = Convert.ToString(NoDays);
                }

                if (pt.PatientCategoryId > 0)
                {
                    ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                }

                PatdetailsDiv.Visible = true;
                MainDiv.Visible = true;

                int PatVisitRecId = Convert.ToInt32(ddlPatientVisitation.SelectedValue);

                var q = (from w in db.PatientAdmissions
                         where w.PatientId == Convert.ToInt32(hfStaffId.Value)
                         && w.PatientVisitRecordId == PatVisitRecId
                         select w).SingleOrDefault();
                if (q != null)
                {
                    ddlRoomName.SelectedValue = Convert.ToString(q.WardRoomID);
                    txtDateAdmittedx.Text = Convert.ToDateTime(q.AdimissionDate).ToString("yyyy-MM-dd");
                    txtDoctorComment.Text = q.AdmissionRemark;
                }
            }
        }
        catch (Exception)
        {
            lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            lblMessage.Focus();
        }

        try
        {
            var pa = from a in db.Patients
                     where a.PatientId == Convert.ToInt32(hfStaffId.Value)
                     select new
                     {
                         Name = getPatientName(a.PatientId),
                         a.PatientId
                     };
            if (pa.Count() > 0)
            {
                ddlPatientName.DataSource = pa;
                ddlPatientName.DataTextField = "Name";
                ddlPatientName.DataValueField = "PatientId";
                ddlPatientName.DataBind();

                ddlPatientName.Enabled = false;
                ddlPatientName.CssClass = "form-control";
                ddlPatientName.BackColor = Color.White;
            }

            var lm = from i in db.tblConsultations
                     select new
                     {
                         i.ConsultationID,
                         i.Description
                     };
            if (lm.Count() > 0)
            {
                ddlConsulationType.DataSource = lm;
                ddlConsulationType.DataTextField = "Description";
                ddlConsulationType.DataValueField = "ConsultationID";
                ddlConsulationType.DataBind();
                ddlConsulationType.Items.Insert(0, "Select Consultation-Type Billing");
            }


        }
        catch (Exception ex)
        {

        }
        try
        {

            var c = from s in db.PatientVisitRecords
                    where s.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                    && s.VisitDate.Replace("/", "-") == edate
                    orderby s.PatientVisitRecordId descending
                    select new
                    {
                        Name = s.Description,
                        s.PatientVisitRecordId,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientVisitation.DataSource = c;
                ddlPatientVisitation.DataTextField = "Name";
                ddlPatientVisitation.DataValueField = "PatientVisitRecordId";
                ddlPatientVisitation.DataBind();

                var ca = (from s in db.PatientVisitRecords
                          where s.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                          && s.VisitDate.Replace("/", "-") == edate
                          select s).Take(1).SingleOrDefault();
                if (ca != null)
                {
                    PatientVisitationIdHide.Value = Convert.ToString(ca.PatientVisitRecordId);
                }

                HidePatientVisit.Visible = true;


                // Fetch All Visitation Information based on today's date

                visitId = ddlPatientVisitation.SelectedValue;

                var o = (from a in db.PatientVisitRecords
                         where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                          && a.VisitDate.Replace("/", "-") == edate
                            && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtPatientBp.Text = o.PatientBP;
                    txtVisitTime.Text = o.VisitTme;
                    txtPatientTem.Text = o.PatientTemperature;
                    txtVisitDate.Text = o.VisitDate;
                    txtPulseRate.Text = o.PulseRate;
                    txtRespRate.Text = o.RespiratoryRate;
                    txtPatientWeight.Text = o.PatientWeight;
                    txtDescription.Text = o.Description;
                    txtPatientHeight.Text = o.PatientHeight;

                    if (o.ConsultationPayStatus == "Paid")
                    {
                        lblStatus.Style.Add("color", "blue");
                        txtFrontdeskRemark.Text = o.FrontDeskRemark;
                    }
                    else
                    {
                        lblStatus.Style.Add("color", "red");
                        txtFrontdeskRemark.Text = o.FrontDeskRemark;
                    }
                    ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                    ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                    ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;

                    ddlPayStatus.Enabled = false;
                    ddlPayStatus.CssClass = "form-control";
                    ddlPayStatus.BackColor = Color.White;

                    if (o.BillingIdUsed > 0)
                    {
                        DateTime VisitDate = DateTime.UtcNow.AddHours(1).Date;
                        DateTime CurrentDate = DateTime.UtcNow.AddHours(1).Date;
                        DateTime PrevExpiryDate = DateTime.UtcNow.AddHours(1);

                        var prev = (from a in db.PatientBillStatementDetails
                                    join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                    where a.PatientBillStateDetailsId == o.BillingIdUsed
                                    select new
                                    {
                                        a.PatientVisitRecordId,
                                        a.Amount,
                                        PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                        m.VisitDate

                                    }).SingleOrDefault();
                        if (prev != null)
                        {
                            txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                            HidePreviousPyament.Visible = true;

                            txtFamilyMember.Text = prev.PName;
                            HideFamilyMember.Visible = true;

                            try
                            {
                                VisitDate = Convert.ToDateTime(prev.VisitDate);
                                PrevExpiryDate = DateTime.UtcNow.AddHours(1).AddDays(-8);

                                int? Remainningdays = Convert.ToInt32((Convert.ToDateTime(VisitDate) - PrevExpiryDate).TotalDays);

                                if (Remainningdays > 0)
                                {
                                    txtRemainingDays.Text = Convert.ToString(Remainningdays) + " day(s) remaining";
                                    HideRemainingDays.Visible = true;

                                    HideLastVisit.Visible = true;
                                    txtLastVisit.Text = prev.VisitDate;
                                }
                            }
                            catch (Exception ex)
                            {
                                //
                            }
                        }
                    }


                    btnDocSubmit.Text = "Edit";
                    btnDocSubmit.CssClass = "btn btn-warning";
                    btnSubmitVisitation.Text = "Edit";
                    btnSubmitVisitation.CausesValidation = false;
                    btnSubmitVisitation.Visible = false;
                    if (!string.IsNullOrEmpty(o.ClearanceStatus))
                    {
                        ClearchkBox.SelectedValue = o.ClearanceStatus;
                    }
                    if (o.ClearanceStatus == "Cleared")
                    {
                        ClearchkBox.Enabled = false;
                        btnDocSubmit.Enabled = false;
                        btnDocSubmit.CssClass = "btn btn-danger";
                    }

                    var fup = (from u in db.PatientVisitRecordFollowups
                               where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                               && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                               orderby u.PatientVisitRecordFollowupId descending
                               select u).ToList();
                    if (fup.Count() > 0)
                    {
                        if (fup.Count() == 1)
                        {
                            var fup1 = (from u in db.PatientVisitRecordFollowups
                                        where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                        && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                        orderby u.PatientVisitRecordFollowupId descending
                                        select u).SingleOrDefault();
                            if (fup1.PatientTemperature != null)
                            {
                                hidefollowupVitals.Visible = true;
                                getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);

                            }
                        }
                    }

                    var wl = (from ka in db.PatientInWaits
                              where ka.PatientID == o.PatientId
                              && ka.PatientVisitRecordId == o.PatientVisitRecordId
                              select ka).SingleOrDefault();

                    var doc = (from i in db.Staffs
                               join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                               where i.StaffCatID == 1
                               && i.StaffID == Convert.ToInt32(staffID)
                               select new
                               {
                                   i.StaffID,
                                   DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                               });

                    if (doc.Count() > 0)
                    {
                        ddlDoctor.DataSource = doc;
                        ddlDoctor.DataTextField = "DoctorName";
                        ddlDoctor.DataValueField = "StaffID";
                        ddlDoctor.DataBind();
                    }

                    if (edate == CompareDate)
                    {
                        try
                        {
                            //Update Waiting
                            wl.DoctorName = sname;
                            db.SubmitChanges();

                            o.DoctorStaffID = Convert.ToInt32(staffID);
                            db.SubmitChanges();
                        }
                        catch (Exception ex)
                        {
                            //
                        }
                    }

                    var pat = from a in db.PatientTypes
                              where a.PatientTypeID == Convert.ToInt32(o.Patient.PatientTypeId)
                              select new
                              {
                                  Name = a.TypeDescription,
                                  a.PatientTypeID
                              };
                    if (pat.Count() > 0)
                    {
                        ddlPatientType.DataSource = pat;
                        ddlPatientType.DataTextField = "Name";
                        ddlPatientType.DataValueField = "PatientTypeID";
                        ddlPatientType.DataBind();
                    }




                    ReadOnlyVisit();

                    //Generate Precsription ListviewItem Single Row
                    btnPrescriptionReq_Click();

                    //Generate Lab Test Request ListviewItem Single Row
                    ContinueButtonLabtest_Click();

                    //Generate Proceedure ListviewItem Single Row
                    GenerateProcedureRows();
                }
            }
            else
            {
                //Patient Vitals/Visitation Section Starts Here
                getdesc();
                HidePatientVisit.Visible = false;
            }
        }
        catch (Exception ex)
        {

        }
        lblMessage.Text = "";

        //-------------------------------------- Patient Treatment
        try
        {
            var tm = (from i in db.Treatments
                      where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                      && i.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                      select i).Take(1).SingleOrDefault();
            if (tm != null)
            {
                ddlPatientName.SelectedValue = Convert.ToString(tm.PatientId);
                ddlTreatedBy.SelectedValue = Convert.ToString(tm.TreatedBy);
                txtRemark.Text = tm.Remark;
                txtTreatmentDesc.Text = tm.TreatmentDescr;

                if (!string.IsNullOrEmpty(tm.TreatmentDescrSecond))
                {
                    txtTreatmentDesc2.Text = tm.TreatmentDescrSecond;
                    hideSecondRow.Visible = true;
                    NewDiagnoseButton.Visible = false;

                    txtTreatmentDesc2.Enabled = false;
                    txtTreatmentDesc2.BackColor = System.Drawing.Color.White;
                    txtTreatmentDesc2.CssClass = "form-control";
                }

                btnSubmitTreatment.Text = "Edit";
                ReadOnlyTreat();
                btnSubmitTreatment.Visible = false;

                //Make Clearance CheckBox Visible
                cleardiv.Visible = true;

                btnHistory.Visible = true;
            }
        }
        catch (Exception ex)
        {

        }



        //---------------------------Patient Complaint
        try
        {
            var r = from a in db.Staffs
                    where a.StaffNumber == EmployeeNumber
                    select new
                    {
                        Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                        a.StaffID

                    };
            if (r.Count() > 0)
            {
                ddlTreatedBy.DataSource = r;
                ddlTreatedBy.DataTextField = "Name";
                ddlTreatedBy.DataValueField = "StaffID";
                ddlTreatedBy.DataBind();
            }

            var o = (from a in db.PatientComplains
                     where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                     && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                     select a).SingleOrDefault();
            if (o != null)
            {
                ddlTreatedBy.SelectedValue = Convert.ToString(o.StaffId);
                txtdynogsis.Text = o.DiagnosisNote;
                txtPhysicalExamination.Text = o.PhysicalExamination;
                txtTreatmentDesc.Text = o.TreatmentPlan;
                txtComplainDate.Text = o.ComplainDate;
                txtComplainDescription.Text = o.ComplainsDesc;

                if (!string.IsNullOrEmpty(o.ComplainsDescSecond))
                {
                    txtComplainDescription2.Text = o.ComplainsDescSecond;
                    hideSecondRow.Visible = true;
                    NewDiagnoseButton.Visible = false;

                    txtComplainDescription2.Enabled = false;
                    txtComplainDescription2.BackColor = System.Drawing.Color.White;
                    txtComplainDescription2.CssClass = "form-control";
                }

                btnSubmitComplaint.Text = "Edit";
                complaintReadOnly();

                btnSubmitComplaint.Visible = false;
            }

        }
        catch (Exception ex)
        {
            //lblMessage.Text = "Unable to fetch Patient Complaint, please try again.";
            lblMessage.Focus();
        }



        //------------------------------------- Patient Prescription
        getPrescriptiondata();
        getPrescriptionDataa();



        //------------------------------------- Patient's Lab Test
        getLabTestRequestdata();



        //------------------------------------- Patient's Proceedure
        getPatientProceedureData();


    }


    protected string getPatientName(int? id)
    {
        string sname = string.Empty, hmoname = string.Empty;

        var p = (from i in db.Patients
                 where i.PatientId == id
                 select i).SingleOrDefault();
        if (p != null)
        {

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

            var hmo = (from k in db.HMOs
                       join h in db.PatientTPAHMOs on k.HMOID equals h.HMOID
                       where h.PatientId == id && k.HMOID == k.HMOID
                       select k).SingleOrDefault();
            if (hmo != null)
            {
                hmoname = "-" + hmo.HMOName;
            }
        }
        return sname.ToUpper() + "-" + p.ReferenceCardNumber + hmoname;
    }


    protected void CancelButton_Click(object sender, EventArgs e)
    {

    }

    protected void ddlRApp_SelectedIndexChanged(object sender, EventArgs e)
    {

    }


    protected void FromDashBoardFecthdata(string PatId)
    {
        try
        {
            //Bind data to upper textboxes
            hfStaffId.Value = PatId;

            var pt = (from a in db.Patients
                      where a.PatientId == Convert.ToInt32(hfStaffId.Value)
                      select new
                      {
                          Name = getPatientName(a.PatientId),
                          a.PatientId,
                          a.DOB,
                          a.PatientCategoryId,
                          a.Gender,
                          a.INOUTPatient
                      }).SingleOrDefault();
            if (pt != null)
            {
                if (pt.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                else if (pt.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }
                if (!string.IsNullOrEmpty(pt.INOUTPatient))
                {
                    ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                }

                if (!string.IsNullOrEmpty(pt.DOB))
                {
                    txtDOB.Text = pt.DOB;

                    DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                    DateTime Currentdate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).Date;

                    //To get the number of days between two dates.
                    DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                    DateTime TodaysDate = Currentdate;
                    int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                    int NoDays = (daysDiff / 365);
                    txtAge.Text = Convert.ToString(NoDays);
                }

                ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                PatdetailsDiv.Visible = true;
                MainDiv.Visible = true;
            }
        }
        catch (Exception)
        {
            lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            lblMessage.Focus();
        }

        try
        {
            var pa = from a in db.Patients
                     where a.PatientId == Convert.ToInt32(hfStaffId.Value)
                     select new
                     {
                         Name = getPatientName(a.PatientId),
                         a.PatientId,
                         a.PatientCategoryId
                     };
            if (pa.Count() > 0)
            {
                ddlPatientName.DataSource = pa;
                ddlPatientName.DataTextField = "Name";
                ddlPatientName.DataValueField = "PatientId";
                ddlPatientName.DataBind();

                ddlPatientName.Enabled = false;
                ddlPatientName.CssClass = "form-control";
                ddlPatientName.BackColor = Color.White;

                //ddlPatientCat.SelectedValue = Convert.ToString(pa.PatientCategoryId);
            }

        }
        catch (Exception ex)
        {

        }


        try
        {

            var c = from s in db.PatientVisitRecords
                    where s.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                    && s.VisitDate == edate
                    orderby s.PatientVisitRecordId descending
                    select new
                    {
                        Name = s.Description,
                        s.PatientVisitRecordId,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlPatientVisitation.DataSource = c;
                ddlPatientVisitation.DataTextField = "Name";
                ddlPatientVisitation.DataValueField = "PatientVisitRecordId";
                ddlPatientVisitation.DataBind();

                var ca = (from s in db.PatientVisitRecords
                          where s.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                          && s.VisitDate == edate
                          select s).SingleOrDefault();
                if (ca != null)
                {
                    PatientVisitationIdHide.Value = Convert.ToString(ca.PatientVisitRecordId);
                }

                HidePatientVisit.Visible = true;




                // Fetch All Visitation Information based on today's date

                visitId = ddlPatientVisitation.SelectedValue;

                var o = (from a in db.PatientVisitRecords
                         where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                            && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtPatientBp.Text = o.PatientBP;
                    txtVisitTime.Text = o.VisitTme;
                    txtPatientTem.Text = o.PatientTemperature;
                    txtVisitDate.Text = o.VisitDate;
                    txtPulseRate.Text = o.PulseRate;
                    txtRespRate.Text = o.RespiratoryRate;
                    txtPatientWeight.Text = o.PatientWeight;
                    txtDescription.Text = o.Description;
                    txtPatientHeight.Text = o.PatientHeight;

                    btnDocSubmit.Text = "Edit";
                    btnDocSubmit.CssClass = "btn btn-warning";
                    btnSubmitVisitation.Text = "Edit";
                    btnSubmitVisitation.CausesValidation = false;
                    btnSubmitVisitation.Visible = false;

                    var fup = (from u in db.PatientVisitRecordFollowups
                               where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                               && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                               orderby u.PatientVisitRecordFollowupId descending
                               select u).ToList();
                    if (fup.Count() > 0)
                    {
                        if (fup.Count() == 1)
                        {
                            var fup1 = (from u in db.PatientVisitRecordFollowups
                                        where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                        && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                        orderby u.PatientVisitRecordFollowupId descending
                                        select u).SingleOrDefault();
                            if (fup1.PatientTemperature != null)
                            {
                                hidefollowupVitals.Visible = true;
                                getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);

                            }
                        }


                    }

                    if (!string.IsNullOrEmpty(o.ClearanceStatus))
                    {
                        ClearchkBox.SelectedValue = o.ClearanceStatus;
                    }
                    if (o.ClearanceStatus == "Cleared")
                    {
                        ClearchkBox.Enabled = false;
                        btnDocSubmit.Enabled = false;
                        btnDocSubmit.CssClass = "btn btn-danger";
                    }

                    ReadOnlyVisit();
                }
            }
            else
            {
                //Patient Vitals/Visitation Section Starts Here
                getdesc();
                HidePatientVisit.Visible = false;
            }
        }
        catch (Exception ex)
        {

        }
        lblMessage.Text = "";

        //-------------------------------------- Patient Treatment

        try
        {
            var tm = (from i in db.Treatments
                      where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                      && i.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                      select i).SingleOrDefault();

            if (tm != null)
            {
                ddlPatientName.SelectedValue = Convert.ToString(tm.PatientId);
                ddlTreatedBy.SelectedValue = Convert.ToString(tm.TreatedBy);
                txtRemark.Text = tm.Remark;
                txtTreatmentDesc.Text = tm.TreatmentDescr;

                if (!string.IsNullOrEmpty(tm.TreatmentDescrSecond))
                {
                    txtTreatmentDesc2.Text = tm.TreatmentDescrSecond;
                    hideSecondRow.Visible = true;
                    NewDiagnoseButton.Visible = false;

                    txtTreatmentDesc2.Enabled = false;
                    txtTreatmentDesc2.BackColor = System.Drawing.Color.White;
                    txtTreatmentDesc2.CssClass = "form-control";
                }

                btnSubmitTreatment.Text = "Edit";
                ReadOnlyTreat();
                btnSubmitTreatment.CausesValidation = false;
                btnSubmitTreatment.Visible = false;

                //Make Clearance CheckBox Visible
                cleardiv.Visible = true;
            }
        }
        catch (Exception ex)
        {

        }

        //---------------------------Patient Complaint
        try
        {
            var r = from a in db.Staffs
                    where a.StaffNumber == EmployeeNumber
                    select new
                    {
                        Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                        a.StaffID

                    };
            if (r.Count() > 0)
            {
                ddlTreatedBy.DataSource = r;
                ddlTreatedBy.DataTextField = "Name";
                ddlTreatedBy.DataValueField = "StaffID";
                ddlTreatedBy.DataBind();
            }

            var o = (from a in db.PatientComplains
                     where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                     && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                     select a).SingleOrDefault();
            if (o != null)
            {
                ddlTreatedBy.SelectedValue = Convert.ToString(o.StaffId);
                txtdynogsis.Text = o.DiagnosisNote;
                txtPhysicalExamination.Text = o.PhysicalExamination;
                txtTreatmentDesc.Text = o.TreatmentPlan;
                txtComplainDate.Text = o.ComplainDate;
                txtComplainDescription.Text = o.ComplainsDesc;

                if (!string.IsNullOrEmpty(o.ComplainsDescSecond))
                {
                    txtComplainDescription2.Text = o.ComplainsDescSecond;
                    hideSecondRow.Visible = true;
                    NewDiagnoseButton.Visible = false;

                    txtComplainDescription2.Enabled = false;
                    txtComplainDescription2.BackColor = System.Drawing.Color.White;
                    txtComplainDescription2.CssClass = "form-control";
                }
                btnSubmitComplaint.Text = "Edit";
                complaintReadOnly();

                btnSubmitComplaint.Visible = false;
            }

        }
        catch (Exception ex)
        {
            //lblMessage.Text = "Unable to fetch Patient Complaint, please try again.";
            lblMessage.Focus();
        }
        //------------------------------------- Patient Prescription
        getPrescriptiondata();
        getPrescriptionDataa();

        //------------------------------------- Patient's Lab Test
        getLabTestRequestdata();

        //------------------------------------- Patient's Proceedure
        getPatientProceedureData();

    }


    protected void btnDocSubmit_Click(object sender, EventArgs e)
    {
        //int initialNoVisitRecord, initialNoComplaint, newNoComplaint, newNoVisitRecord;
        //initialNoVisitRecord = db.PatientVisitRecords.Count();
        //initialNoComplaint = db.PatientComplains.Count();
        //newNoVisitRecord = initialNoVisitRecord + 1;
        //newNoComplaint = initialNoComplaint + 1;

        string classname = "panel-heading clickable panel-collapse";
        // Add a class
        collapse.Attributes.Add("class", String.Join(" ", collapse
                .Attributes["class"]
                .Split(' ')
                .Except(new string[] { "", classname })
                .Concat(new string[] { classname })
                .ToArray()
        ));

        // Remove a class
        presV.Attributes.Add("class", String.Join(" ", presV
                .Attributes["class"]
                .Split(' ')
                .Except(new string[] { "", classname })
                .ToArray()
        ));

        // Remove a class
        ComplaintId.Attributes.Add("class", String.Join(" ", ComplaintId
                .Attributes["class"]
                .Split(' ')
                .Except(new string[] { "", classname })
                .ToArray()
        ));


        if (btnDocSubmit.Text == "Submit")
        {
            if (HiddenFieldVitals.Value == "1" || HiddenFieldVitals.Value == "")
            {
                PatientVisitationAddEdit();
            }

            if (HiddenFieldComplaint.Value == "1" || HiddenFieldComplaint.Value == "")
            {
                PatientComplaintAddEdit();
            }

            if (HiddenFieldLabrequest.Value == "1" || HiddenFieldLabrequest.Value == "")
            {
                PatientLabRequestAddEdit();
            }

            if (HiddenFieldTreatment.Value == "1" || HiddenFieldTreatment.Value == "")
            {
                PatientTreatmentAddEdit();
            }

            if (HiddenFieldPrescription.Value == "1" || HiddenFieldPrescription.Value == "")
            {
                PatientPrescriptionAddEdit();
            }

            PatientProcedureAddEdit();

            if (!string.IsNullOrEmpty(txtDoctorComment.Text) && !string.IsNullOrEmpty(txtDateAdmittedx.Text))
                PatientAdmissionAddEdit();

            //Update InPatient/Outpatient Status
            int PatId = Convert.ToInt32(ddlPatientName.SelectedValue);
            UpdatePatientCareType(PatId);


            btnDocSubmit.Text = "Edit";
            btnDocSubmit.CssClass = "btn btn-warning";
            //Call ReadOnly Methods
            ReadOnly();
            ReadOnlyTreat();
            ReadOnlyVisit();
            complaintReadOnly();


            if (ClearchkBox.SelectedValue == "Cleared")
            {
                ClearchkBox.Enabled = false;
                btnDocSubmit.Enabled = false;
                btnDocSubmit.CssClass = "btn btn-danger";
            }

            lblMessage.Text = "Patient record has been saved.";
            string Message = lblMessage.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/MedicalDirectorP.aspx';</script>");
        }
        else if (btnDocSubmit.Text == "Edit")
        {
            if (string.IsNullOrEmpty(txtComplainDescription.Text))
            {
                NoReadOnlycomplaint();
            }
            if (string.IsNullOrEmpty(txtTreatmentDesc.Text))
            {
                NoReadOnlyTreat();
            }
            if (gvPrescriptionPrev.Visible == false && gvPrescriptionPrev.Items.Count() <= 0)
            {
                NoReadOnlyPrescription();
                NoReadOnly();
            }

            NoReadOnlyVisit();

            btnDocSubmit.Text = "Save";
            btnDocSubmit.CssClass = "btn btn-success";


        }
        else if (btnDocSubmit.Text == "Save")
        {
            if (HiddenFieldVitals.Value == "1" || HiddenFieldVitals.Value == "")
            {
                PatientVisitationAddEdit();
            }

            if (HiddenFieldComplaint.Value == "1" || HiddenFieldComplaint.Value == "")
            {
                PatientComplaintAddEdit();
            }

            if (HiddenFieldLabrequest.Value == "1" || HiddenFieldLabrequest.Value == "")
            {
                PatientLabRequestAddEdit();
            }

            if (HiddenFieldTreatment.Value == "1" || HiddenFieldTreatment.Value == "")
            {
                PatientTreatmentAddEdit();
            }

            if (HiddenFieldPrescription.Value == "1" || HiddenFieldPrescription.Value == "")
            {
                PatientPrescriptionAddEdit();
            }

            PatientProcedureAddEdit();

            try
            {
                //Doctor Made Comment Regarding Admission. Insert into PatientAdmission Table.
                if (!string.IsNullOrEmpty(txtDoctorComment.Text))
                {
                    DateTime date = DateTime.UtcNow.AddHours(1).Date;
                    int pvId = Convert.ToInt32(ddlPatientVisitation.SelectedValue);
                    InsertPatientAdmission(pvId);
                }
            }
            catch (Exception ex)
            {
                //
            }

            int PatId = 0;
            var pv = (from k in db.PatientVisitRecords
                      where k.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                      select k).ToList().SingleOrDefault();
            if (pv != null)
            {
                PatId = Convert.ToInt32(pv.PatientId);
                edate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");

                var stat = (from i in db.PatientInWaits
                            where i.PatientID == PatId && i.CreatedDate == edate
                            && i.Status == "Waiting to See Doctor"
                            select i).Take(1).SingleOrDefault();
                if (stat != null)
                {
                    try
                    {
                        hfStaffId.Value = stat.PatientID.ToString();
                        PatId = Convert.ToInt32(stat.PatientID);

                        HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);

                        stat.Status = "Answered";
                        stat.DoctorName = sname;
                        db.SubmitChanges();
                    }
                    catch (Exception ex)
                    {

                    }

                }
            }

            btnDocSubmit.Text = "Edit";
            btnDocSubmit.CssClass = "btn btn-warning";
            //Call ReadOnly Methods
            ReadOnly();
            ReadOnlyTreat();
            ReadOnlyVisit();
            complaintReadOnly();

            if (ClearchkBox.SelectedValue == "Cleared")
            {
                ClearchkBox.Enabled = false;
                btnDocSubmit.Enabled = false;
                btnDocSubmit.CssClass = "btn btn-danger";
            }

            lblMessage.Text = "Patient record has been updated.";
            string Message = lblMessage.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/MedicalDirectorP.aspx';</script>");
        }

        //if (db.PatientComplains.Count() == newNoComplaint && db.PatientVisitRecords.Count() == newNoVisitRecord)
        //{
        //    string Message = "Patient's vitals and complaint record submitted successfully.";
        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='dashboard.aspx';</script>");
        //}
        //else
        //{
        //    string Message = "Unable to save vitals and complaint record, please try again.";
        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        //}

        // Add a class
        collapse.Attributes.Add("class", String.Join(" ", collapse
                .Attributes["class"]
                .Split(' ')
                .Except(new string[] { "", classname })
                .Concat(new string[] { classname })
                .ToArray()
        ));

        // Remove a class
        presV.Attributes.Add("class", String.Join(" ", presV
                .Attributes["class"]
                .Split(' ')
                .Except(new string[] { "", classname })
                .ToArray()
        ));
        // Remove a class
        ComplaintId.Attributes.Add("class", String.Join(" ", ComplaintId
                .Attributes["class"]
                .Split(' ')
                .Except(new string[] { "", classname })
                .ToArray()
        ));


    }

    protected void txtTreatmentDesc_TextChanged(object sender, EventArgs e)
    {

        HiddenFieldTreatment.Value = "1";
    }
    protected void ddlspecimen_SelectedIndexChanged(object sender, EventArgs e)
    {

        HiddenFieldLabrequest.Value = "1";
    }
    protected void txtComplainDescription_TextChanged(object sender, EventArgs e)
    {

        HiddenFieldComplaint.Value = "1";
    }
    protected void txtVisitDate_TextChanged(object sender, EventArgs e)
    {

        HiddenFieldVitals.Value = "1";
    }

    protected string getCatDesc(int? patCat)
    {
        string catDesc = string.Empty;

        var cd = (from i in db.PatientCategories
                  where i.PatientCatId == patCat
                  select i).SingleOrDefault();
        if (cd != null)
        {
            catDesc = cd.Description;
        }
        return catDesc;
    }

    private string CalculateYourAge(string DOBx)
    {
        DateTime Dob = Convert.ToDateTime(DOBx);

        DateTime Now = DateTime.UtcNow.AddHours(1);
        int Years = new DateTime(DateTime.UtcNow.AddHours(1).Subtract(Dob).Ticks).Year - 1;
        DateTime PastYearDate = Dob.AddYears(Years);
        int Months = 0;
        for (int i = 1; i <= 12; i++)
        {
            if (PastYearDate.AddMonths(i) == Now)
            {
                Months = i;
                break;
            }
            else if (PastYearDate.AddMonths(i) >= Now)
            {
                Months = i - 1;
                break;
            }
        }
        int Days = Now.Subtract(PastYearDate.AddMonths(Months)).Days;
        string patAge = string.Empty;
        if (!string.IsNullOrEmpty(DOBx))
        {
            patAge = String.Format("{0}Yr(s), {1}Mon(s), {2}Day(s)",
           Years, Months, Days);
        }
        else
        {
            patAge = "DOB is undefined";
        }
        return patAge;
    }

    protected string getDoctorName(int? id)
    {
        string sname = string.Empty, CatDes = null;

        var p = (from i in db.Staffs
                 where i.StaffID == id
                 select i).SingleOrDefault();
        if (p != null)
        {
            var stc = (from k in db.StaffCategories
                       where k.StaffCategoryID == p.StaffCatID
                       select k).SingleOrDefault();
            if (stc != null)
            {
                CatDes = stc.StaffCatDescr;

                if (!string.IsNullOrEmpty(CatDes))
                {
                    sname = CatDes + " " + p.FirstName + " " + p.LastName;
                }
            }
            else
            {
                sname = p.FirstName + " " + p.LastName;
            }
        }


        return sname;
    }

    protected void getWaitingListData()
    {
        //try
        //{
        edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        //if (!string.IsNullOrEmpty(txtSearchDate.Text))
        //edate = txtSearchDate.Text;

        GridWaitingPat.DataSource = null;
        GridWaitingPat.DataBind();

        var c = (from s in db.PatientInWaits
                 join pt in db.Patients on s.PatientID equals pt.PatientId
                 join pvv in db.PatientVisitRecords on s.PatientVisitRecordId equals pvv.PatientVisitRecordId
                 join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                 from k in u.DefaultIfEmpty()
                 where s.CreatedDate.Replace("/", "-") == edate &&
                 s.Status == "Waiting to see Doctor"
                 orderby s.PatientInWaitID ascending
                 select new
                 {
                     s.PatientInWaitID,
                     Name = pt.FirstName + " " + pt.LastName,
                     s.RoomNo,
                     pt.UHIDNo,
                     s.PatientID,
                     Ward = k.wardcategory.WardCategoryDesc,
                     PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                     s.PatientVisitRecord.Description,
                     DoctorName = getDoctorName(pvv.DoctorStaffID),
                     s.Mobile,
                     WaitingDate = edate,
                     WaitingTime = s.DateAdmitted,
                     s.Status,
                     Age = CalculateYourAge(pt.DOB),
                     PatientType = getPatTypeDesc(Convert.ToInt32(pt.PatientTypeId))
                 }).Distinct().ToList();
        if (c.Count() > 0)
        {
            GridWaitingPat.DataSource = c;
            GridWaitingPat.DataBind();
            Label1.Text = "";
            WaitingListId.Visible = true;
        }
        else
        {
            Label1.Text = "No waiting patient found!";
            Page.Focus();
        }
        //}
        //catch (Exception ex)
        //{

        //}
    }

    protected string getPatTypeDesc(int? id)
    {
        string desc;

        var p = (from i in db.PatientTypes
                 where i.PatientTypeID == id
                 select i).SingleOrDefault();

        desc = p.TypeDescription;

        return desc;
    }

    protected void GridWaitingPat_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case "Edt":

                // int patientID;          


                //LinkButton LinkButton = (LinkButton)e.Item.FindControl("LinkButton1");
                edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                int PatId = 0;
                int PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                var stat = (from i in db.PatientInWaits
                            where i.PatientInWaitID == PatVWId && i.CreatedDate == edate
                            select i).SingleOrDefault();
                if (stat != null)
                {
                    try
                    {
                        hfStaffId.Value = stat.PatientID.ToString();
                        PatId = Convert.ToInt32(stat.PatientID);

                        HiddenFieldWaitId.Value = Convert.ToString(stat.PatientVisitRecordId);

                        //stat.Status = "Answered";
                        //stat.DoctorName = sname;
                        //db.SubmitChanges();
                    }
                    catch (Exception ex)
                    {

                    }

                }



                try
                {
                    //Bind data to upper textboxes
                    var pt = (from a in db.Patients
                              where a.PatientId == PatId
                              select new
                              {
                                  Name = getPatientName(a.PatientId),
                                  a.PatientId,
                                  a.DOB,
                                  a.Gender,
                                  a.PatientCategoryId,
                                  a.INOUTPatient
                              }).SingleOrDefault();
                    if (pt != null)
                    {
                        if (pt.Gender == "M")
                        {
                            txtGender.Text = "MALE";
                        }
                        else if (pt.Gender == "F")
                        {
                            txtGender.Text = "FEMALE";
                        }

                        if (!string.IsNullOrEmpty(pt.INOUTPatient))
                        {
                            ddlPatientCareType.SelectedValue = pt.INOUTPatient;
                        }

                        if (!string.IsNullOrEmpty(pt.DOB))
                        {
                            txtDOB.Text = pt.DOB;

                            DateTime Birthdate = Convert.ToDateTime(pt.DOB).Date;
                            DateTime Currentdate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).Date;

                            //To get the number of days between two dates.
                            DateTime DOB = new DateTime(Birthdate.Year, Birthdate.Month, Birthdate.Day);
                            DateTime TodaysDate = Currentdate;
                            int daysDiff = ((TimeSpan)(TodaysDate - DOB)).Days;

                            int NoDays = (daysDiff / 365);
                            txtAge.Text = Convert.ToString(NoDays);
                        }

                        if (pt.PatientCategoryId > 0)
                        {
                            ddlPatientCat.SelectedValue = Convert.ToString(pt.PatientCategoryId);
                        }

                        PatdetailsDiv.Visible = true;
                        MainDiv.Visible = true;
                    }
                }
                catch (Exception)
                {
                    lblMessage.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
                    lblMessage.Focus();
                }

                try
                {
                    var pa = from a in db.Patients
                             where a.PatientId == PatId
                             select new
                             {
                                 Name = getPatientName(a.PatientId),
                                 a.PatientId
                             };
                    if (pa.Count() > 0)
                    {
                        ddlPatientName.DataSource = pa;
                        ddlPatientName.DataTextField = "Name";
                        ddlPatientName.DataValueField = "PatientId";
                        ddlPatientName.DataBind();

                        ddlPatientName.Enabled = false;
                        ddlPatientName.CssClass = "form-control";
                        ddlPatientName.BackColor = Color.White;
                    }

                }
                catch (Exception ex)
                {

                }


                try
                {

                    var c = from s in db.PatientVisitRecords
                            where s.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                            && s.VisitDate == edate
                            orderby s.PatientVisitRecordId descending
                            select new
                            {
                                Name = s.Description,
                                s.PatientVisitRecordId,
                                s.PatientId
                            };
                    if (c.Count() > 0)
                    {
                        ddlPatientVisitation.DataSource = c;
                        ddlPatientVisitation.DataTextField = "Name";
                        ddlPatientVisitation.DataValueField = "PatientVisitRecordId";
                        ddlPatientVisitation.DataBind();

                        var ca = (from s in db.PatientVisitRecords
                                  where s.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                  && s.VisitDate == edate
                                  select s).SingleOrDefault();
                        if (ca != null)
                        {
                            PatientVisitationIdHide.Value = Convert.ToString(ca.PatientVisitRecordId);
                        }

                        HidePatientVisit.Visible = true;


                        // Fetch All Visitation Information based on today's date

                        visitId = ddlPatientVisitation.SelectedValue;

                        var o = (from a in db.PatientVisitRecords
                                 where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                    && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                                 select a).SingleOrDefault();
                        if (o != null)
                        {
                            txtPatientBp.Text = o.PatientBP;
                            txtVisitTime.Text = o.VisitTme;
                            txtPatientTem.Text = o.PatientTemperature;
                            txtVisitDate.Text = o.VisitDate;
                            txtPulseRate.Text = o.PulseRate;
                            txtRespRate.Text = o.RespiratoryRate;
                            txtPatientWeight.Text = o.PatientWeight;
                            txtDescription.Text = o.Description;
                            txtPatientHeight.Text = o.PatientHeight;

                            if (o.BillingIdUsed > 0)
                            {
                                DateTime VisitDate = DateTime.UtcNow.AddHours(1).Date;
                                DateTime CurrentDate = DateTime.UtcNow.AddHours(1).Date;
                                DateTime PrevExpiryDate = DateTime.UtcNow.AddHours(1);

                                var prev = (from a in db.PatientBillStatementDetails
                                            join m in db.PatientVisitRecords on a.PatientVisitRecordId equals m.PatientVisitRecordId
                                            where a.PatientBillStateDetailsId == o.BillingIdUsed
                                            select new
                                            {
                                                a.PatientVisitRecordId,
                                                a.Amount,
                                                PName = a.Patient.FirstName + " " + a.Patient.LastName,
                                                m.VisitDate

                                            }).SingleOrDefault();
                                if (prev != null)
                                {
                                    txtPreviousPyament.Text = string.Format("{0:N}", prev.Amount);
                                    HidePreviousPyament.Visible = true;

                                    txtFamilyMember.Text = prev.PName;
                                    HideFamilyMember.Visible = true;

                                    try
                                    {
                                        VisitDate = Convert.ToDateTime(prev.VisitDate);
                                        PrevExpiryDate = DateTime.UtcNow.AddHours(1).AddDays(-8);

                                        int? Remainningdays = Convert.ToInt32((Convert.ToDateTime(VisitDate) - PrevExpiryDate).TotalDays);

                                        if (Remainningdays > 0)
                                        {
                                            txtRemainingDays.Text = Convert.ToString(Remainningdays) + " day(s) remaining";
                                            HideRemainingDays.Visible = true;

                                            HideLastVisit.Visible = true;
                                            txtLastVisit.Text = prev.VisitDate;
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        //
                                    }
                                }
                            }

                            //Update Patient Visitation

                            if (edate == CompareDate)
                            {
                                try
                                {
                                    o.DoctorStaffID = Convert.ToInt32(staffID);
                                    db.SubmitChanges();
                                }
                                catch (Exception ex)
                                {
                                    //
                                }
                            }

                            btnDocSubmit.Text = "Edit";
                            btnDocSubmit.CssClass = "btn btn-warning";
                            btnSubmitVisitation.Text = "Edit";
                            btnSubmitVisitation.CausesValidation = false;
                            btnSubmitVisitation.Visible = false;
                            if (!string.IsNullOrEmpty(o.ClearanceStatus))
                            {
                                ClearchkBox.SelectedValue = o.ClearanceStatus;
                            }
                            if (o.ClearanceStatus == "Cleared")
                            {
                                ClearchkBox.Enabled = false;
                                btnDocSubmit.Enabled = false;
                                btnDocSubmit.CssClass = "btn btn-danger";
                            }

                            var wl = (from ka in db.PatientInWaits
                                      where ka.PatientID == o.PatientId
                                      && ka.PatientVisitRecordId == o.PatientVisitRecordId
                                      select ka).SingleOrDefault();

                            var doc = (from i in db.Staffs
                                       join sc in db.StaffCategories on i.StaffCatID equals sc.StaffCategoryID
                                       where i.StaffCatID == 1 && i.StaffID == Convert.ToInt32(staffID)
                                       select new
                                       {
                                           i.StaffID,
                                           DoctorName = sc.StaffCatDescr.ToUpper() + " " + i.FirstName.ToUpper() + " " + i.LastName.ToUpper()
                                       });

                            if (doc.Count() > 0)
                            {
                                ddlDoctor.DataSource = doc;
                                ddlDoctor.DataTextField = "DoctorName";
                                ddlDoctor.DataValueField = "StaffID";
                                ddlDoctor.DataBind();
                            }


                            var pat = from a in db.PatientTypes
                                      where a.PatientTypeID == Convert.ToInt32(o.Patient.PatientTypeId)
                                      select new
                                      {
                                          Name = a.TypeDescription,
                                          a.PatientTypeID
                                      };
                            if (pat.Count() > 0)
                            {
                                ddlPatientType.DataSource = pat;
                                ddlPatientType.DataTextField = "Name";
                                ddlPatientType.DataValueField = "PatientTypeID";
                                ddlPatientType.DataBind();
                            }

                            var lm = from i in db.tblConsultations
                                     select new
                                     {
                                         i.ConsultationID,
                                         i.Description
                                     };
                            if (lm.Count() > 0)
                            {
                                ddlConsulationType.DataSource = lm;
                                ddlConsulationType.DataTextField = "Description";
                                ddlConsulationType.DataValueField = "ConsultationID";
                                ddlConsulationType.DataBind();
                                ddlConsulationType.Items.Insert(0, "Select Consultation-Type Billing");
                            }

                            if (o.ConsultationPayStatus == "Paid")
                            {
                                lblStatus.Style.Add("color", "blue");
                                txtFrontdeskRemark.Text = o.FrontDeskRemark;
                            }
                            else
                            {
                                lblStatus.Style.Add("color", "red");
                                txtFrontdeskRemark.Text = o.FrontDeskRemark;
                            }
                            ddlConsulationType.SelectedValue = Convert.ToString(o.ConsultationID);
                            ddlPayStatus.SelectedValue = o.ConsultationPayStatus;
                            ddlConsultationVisitType.SelectedValue = o.ConsultationVisitType;

                            ddlPayStatus.Enabled = false;
                            ddlPayStatus.CssClass = "form-control";
                            ddlPayStatus.BackColor = Color.White;

                            var fup = (from u in db.PatientVisitRecordFollowups
                                       where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                       && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                       orderby u.PatientVisitRecordFollowupId descending
                                       select u).ToList();
                            if (fup.Count() > 0)
                            {
                                if (fup.Count() == 1)
                                {
                                    var fup1 = (from u in db.PatientVisitRecordFollowups
                                                where u.PatientId == o.PatientId && u.PatientVisitRecordId == o.PatientVisitRecordId
                                                && u.Main_PatientVisitRecordId == o.PatientVisitRecordId
                                                orderby u.PatientVisitRecordFollowupId descending
                                                select u).SingleOrDefault();
                                    if (fup1.PatientTemperature != null)
                                    {
                                        hidefollowupVitals.Visible = true;
                                        getPatientVisitationData(o.PatientId, o.PatientVisitRecordId);

                                    }
                                }


                            }

                            ReadOnlyVisit();

                            //Generate Precsription ListviewItem Single Row
                            btnPrescriptionReq_Click();

                            //Generate Lab Test Request ListviewItem Single Row
                            ContinueButtonLabtest_Click();

                            //Generate Precsription ListviewItem Single Row
                            GenerateProcedureRows();
                        }
                    }
                    else
                    {
                        //Patient Vitals/Visitation Section Starts Here
                        getdesc();
                        HidePatientVisit.Visible = false;
                    }
                }
                catch (Exception ex)
                {

                }
                lblMessage.Text = "";

                //-------------------------------------- Patient Treatment
                try
                {
                    var tm = (from i in db.Treatments
                              where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                              && i.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                              select i).SingleOrDefault();
                    if (tm != null)
                    {
                        ddlPatientName.SelectedValue = Convert.ToString(tm.PatientId);
                        ddlTreatedBy.SelectedValue = Convert.ToString(tm.TreatedBy);
                        txtRemark.Text = tm.Remark;
                        txtTreatmentDesc.Text = tm.TreatmentDescr;

                        btnSubmitTreatment.Text = "Edit";
                        ReadOnlyTreat();
                        btnSubmitTreatment.Visible = false;

                        //Make Clearance CheckBox Visible
                        cleardiv.Visible = true;
                    }
                }
                catch (Exception ex)
                {

                }



                //---------------------------Patient Complaint
                try
                {
                    var r = from a in db.Staffs
                            where a.StaffNumber == EmployeeNumber
                            select new
                            {
                                Name = a.StaffCategory.StaffCatDescr + " " + a.FirstName + " " + a.LastName,
                                a.StaffID

                            };
                    if (r.Count() > 0)
                    {
                        ddlTreatedBy.DataSource = r;
                        ddlTreatedBy.DataTextField = "Name";
                        ddlTreatedBy.DataValueField = "StaffID";
                        ddlTreatedBy.DataBind();
                    }

                    var o = (from a in db.PatientComplains
                             where a.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                             && a.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        ddlTreatedBy.SelectedValue = Convert.ToString(o.StaffId);
                        txtdynogsis.Text = o.DiagnosisNote;
                        txtPhysicalExamination.Text = o.PhysicalExamination;
                        txtTreatmentDesc.Text = o.TreatmentPlan;
                        txtComplainDate.Text = o.ComplainDate;
                        txtComplainDescription.Text = o.ComplainsDesc;

                        if (!string.IsNullOrEmpty(o.ComplainsDescSecond))
                        {
                            txtComplainDescription2.Text = o.ComplainsDescSecond;
                            hideSecondRow.Visible = true;
                            NewDiagnoseButton.Visible = false;

                            txtComplainDescription2.Enabled = false;
                            txtComplainDescription2.BackColor = System.Drawing.Color.White;
                            txtComplainDescription2.CssClass = "form-control";
                        }

                        btnSubmitComplaint.Text = "Edit";
                        complaintReadOnly();

                        btnSubmitComplaint.Visible = false;
                    }

                }
                catch (Exception ex)
                {
                    //lblMessage.Text = "Unable to fetch Patient Complaint, please try again.";
                    lblMessage.Focus();
                }



                //------------------------------------- Patient Prescription
                getPrescriptiondata();
                getPrescriptionDataa();
                //------------------------------------- Patient's Lab Test
                getLabTestRequestdata();

                //------------------------------------- Patient's Proceedure
                getPatientProceedureData();


                break;
            case ("View"):
                string viewdata = Convert.ToString(e.CommandArgument);
                //first check if URL is empty or has data
                if (viewdata != string.Empty || viewdata != "")
                {
                    PatId = 0;
                    PatVWId = Convert.ToInt32(e.CommandArgument.ToString());
                    var sta = (from i in db.PatientInWaits
                               where i.PatientInWaitID == PatVWId && i.CreatedDate == edate
                               select i).SingleOrDefault();
                    if (sta != null)
                    {
                        hfStaffId.Value = sta.PatientID.ToString();
                        PatId = Convert.ToInt32(sta.PatientID);

                        HiddenFieldWaitId.Value = Convert.ToString(sta.PatientVisitRecordId);

                        int Pid = Convert.ToInt32(PatId);
                        getPatientHistoryModal(Pid, sta.PatientVisitRecordId);
                        StringBuilder sb = new StringBuilder();
                        sb.Append(@"<script language='javascript'>");
                        sb.Append(@"$('#popupx').modal('show');");
                        sb.Append(@"</script>");
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);
                    }

                }

                break;
        }
    }

    void getPatientHistoryModal(int? id, int? pvId)
    {
        try
        {
            var y = from i in db.PatientPastHistories
                    join p in db.Patients on i.PatientId equals p.PatientId
                    where i.PatientId == id
                    select new
                    {
                        ContactName = getPatientName(p.PatientId),
                        i.PatientPastMedicationId,
                        i.PastHospitalAdmission,
                        i.Alcohol,
                        i.Asthma,
                        i.COPD,
                        i.Epilepsy,
                        i.HBP,
                        i.KnownAlergy,
                        i.OperationSurgery,
                        i.Others
                    };
            if (y.Count() > 0)
            {
                GridViewData.DataSource = y;
                GridViewData.DataBind();
                grid1.Visible = true;
                pastmedicalhistoryid.Visible = true;
            }
            else
            {
                string Message = "No patient past medical history found.";
                //MessageLabel.Text = Message;
                //MessageLabel.Visible = true;
                pastmedicalhistoryid.Visible = false;
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }

        }
        catch (Exception p)
        {

        }

        try
        {
            var pvs = (from a in db.PatientVisitRecords
                       where a.PatientId == id
                       orderby a.PatientVisitRecordId descending
                       select new
                       {
                           PatientName = getPatientName(a.PatientId),
                           PatientVisitDesc = a.Description,
                           a.VisitDate,
                           a.CreatedDate,
                           a.PatientVisitRecordId,
                           a.PatientId

                       }).Distinct().ToList();
            if (pvs.Count() > 0)
            {
                var asc = pvs.OrderByDescending(p => p.PatientVisitRecordId);
                Repeater1.DataSource = asc;
                Repeater1.DataBind();
                PatientHisDiv.Visible = true;
                HideMedicalDetails.Visible = true;

                foreach (RepeaterItem ri in Repeater1.Items)
                {
                    HiddenField hidePatientVisitationId = (HiddenField)ri.FindControl("hidePatientVisitationId");
                    LinkButton lblPatientVisitDesc = (LinkButton)ri.FindControl("lblPatientVisitDesc");

                    HtmlGenericControl hidemainDiv = (HtmlGenericControl)ri.FindControl("hidemainDiv");
                    HtmlGenericControl ComplaintHisDiv = (HtmlGenericControl)ri.FindControl("ComplaintHisDiv");
                    HtmlGenericControl TreatmentHisDiv = (HtmlGenericControl)ri.FindControl("TreatmentHisDiv");
                    HtmlGenericControl LabHisDiv = (HtmlGenericControl)ri.FindControl("LabHisDiv");
                    HtmlGenericControl PrescriptionHisDiv = (HtmlGenericControl)ri.FindControl("PrescriptionHisDiv");

                    DataList dlComplaintPatientHistory = (DataList)ri.FindControl("dlComplaintPatientHistory");
                    DataList dlTreatmentPatientHistory = (DataList)ri.FindControl("dlTreatmentPatientHistory");
                    ListView dlLabPatientHistory = (ListView)ri.FindControl("dlLabPatientHistory");
                    ListView dlPrescriptionPatientHistory = (ListView)ri.FindControl("dlPrescriptionPatientHistory");


                    pvId = Convert.ToInt32(hidePatientVisitationId.Value);
                    string VisitDesc = lblPatientVisitDesc.Text;
                    lblPatientVisitDesc.Text = VisitDesc.Replace("_", "-");


                    try
                    {

                        var s = (from a in db.PatientComplains
                                 join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                 where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                 && a.PatientVisitRecordId == pvId
                                 orderby a.ComplainId descending
                                 select new
                                 {
                                     PatientName = getPatientName(a.PatientId),
                                     StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                     PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                     a.ComplainDate,
                                     Complaints = a.ComplainsDesc,
                                     a.ComplainsDescSecond,
                                     a.DiagnosisNote,
                                     vs.VisitDate,
                                     a.CreatedDate,
                                     a.ComplainId,

                                 }).Distinct().ToList();
                        if (s.Count() > 0)
                        {
                            dlComplaintPatientHistory.DataSource = s;
                            dlComplaintPatientHistory.DataBind();
                            ComplaintHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;
                            hidemainDiv.Visible = true;
                            lblPatientVisitDesc.Visible = true;

                        }
                        else
                        {
                            dlComplaintPatientHistory.DataSource = null;
                            dlComplaintPatientHistory.DataBind();
                            ComplaintHisDiv.Visible = false;
                            hidemainDiv.Visible = false;
                            lblPatientVisitDesc.Visible = false;
                        }

                        var pc = (from a in db.Prescriptions
                                  join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                  join pay in db.PatientBillStatementDetails on a.PrescriptionId equals pay.ID into pa
                                  orderby a.PrescriptionId descending
                                  from pp in pa.DefaultIfEmpty()
                                  where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                    && a.PatientVisitRecordId == pvId
                                    && a.PrescriptionId == pp.ID && pp.BillingTypeId == 102
                                  select new
                                  {
                                      PatientName = getPatientName(a.PatientId),
                                      StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                      PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                      a.PrescriptionId,
                                      a.PrescribedBy,
                                      a.NoOfPrescription,
                                      a.PrescriptionDate,
                                      Prescription = a.Drugs,
                                      DrusDescription = a.Drug.DrugDescription,
                                      Doctor = getStaffName(a.PrescribedBy),
                                      vs.VisitDate,
                                      a.CreatedDate,
                                      pp.PaymentStatus
                                  }).Distinct().ToList();
                        if (pc.Count() > 0)
                        {
                            dlPrescriptionPatientHistory.DataSource = pc;
                            dlPrescriptionPatientHistory.DataBind();
                            PrescriptionHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;

                            StringBuilder sb = new StringBuilder();
                            sb.Append(@"<script language='javascript'>");
                            sb.Append(@"$('#popupx').modal('show');");
                            sb.Append(@"</script>");
                            ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);
                        }
                        else
                        {
                            var pac = (from a in db.Prescriptions
                                       join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                       where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                       && a.PatientVisitRecordId == pvId
                                       orderby a.PrescriptionId descending
                                       select new
                                       {
                                           PatientName = getPatientName(a.PatientId),
                                           StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                           PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                           a.PrescriptionId,
                                           a.PrescribedBy,
                                           a.NoOfPrescription,
                                           a.PrescriptionDate,
                                           Prescription = a.Drugs,
                                           DrusDescription = a.Drug.DrugDescription,
                                           Doctor = getStaffName(a.PrescribedBy),
                                           vs.VisitDate,
                                           a.CreatedDate,
                                           PaymentStatus = "Payment not found!"
                                       }).Distinct().ToList();
                            if (pac.Count() > 0)
                            {
                                dlPrescriptionPatientHistory.DataSource = pac;
                                dlPrescriptionPatientHistory.DataBind();
                                PrescriptionHisDiv.Visible = true;
                                HideMedicalDetails.Visible = true;
                            }
                            else
                            {
                                dlPrescriptionPatientHistory.DataSource = null;
                                dlPrescriptionPatientHistory.DataBind();
                                PrescriptionHisDiv.Visible = false;
                            }
                        }

                    }
                    catch (Exception p)
                    {

                    }

                    try
                    {
                        var tm = (from a in db.Treatments
                                  join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                  where a.PatientId == id && a.PatientVisitRecordId == vs.PatientVisitRecordId
                                  && a.PatientVisitRecordId == pvId
                                  orderby a.TreatmentId descending
                                  select new
                                  {
                                      PatientName = getPatientName(a.PatientId),
                                      StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                      PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                      TreatmentDesc = a.TreatmentDescr,
                                      a.TreatmentDescrSecond,
                                      Doctor = getStaffName(a.TreatedBy),
                                      vs.VisitDate,
                                      a.CreatedDate,
                                      a.TreatmentId,

                                  }).Distinct().ToList();
                        if (tm.Count() > 0)
                        {
                            dlTreatmentPatientHistory.DataSource = tm;
                            dlTreatmentPatientHistory.DataBind();
                            TreatmentHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;
                        }
                        else
                        {
                            dlTreatmentPatientHistory.DataSource = null;
                            dlTreatmentPatientHistory.DataBind();
                            TreatmentHisDiv.Visible = false;
                        }

                    }
                    catch (Exception p)
                    {

                    }

                    try
                    {
                        var lab = (from a in db.LabTestRequests
                                   join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                   join pay in db.PatientBillStatementDetails on a.LaboratoryNameId equals pay.ID
                                   join s in db.LaboratoryNames on a.LaboratoryNameId equals s.LaboratoryNameId
                                   where a.PatientVisitRecordId == vs.PatientVisitRecordId
                                       && a.PatientId == id && a.PatientVisitRecordId == pvId
                                       && a.LaboratoryNameId == pay.ID && pay.BillingTypeId == 100
                                       && a.PatientVisitRecordId == pay.PatientVisitRecordId
                                   orderby a.LabTestRequestId descending

                                   select new
                                   {
                                       PatientName = getPatientName(a.PatientId),
                                       StaffName = a.Staff.FirstName + " " + a.Staff.LastName,
                                       PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + a.Staff.FirstName + " " + a.Staff.LastName,
                                       TreatmentDesc = a.SpecimenDescr,
                                       Labtestname = a.LaboratoryNameId,
                                       LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                                       a.RequestedDoctorId,
                                       Testresult = a.UploadUrl2,
                                       Doctor = getStaffName(a.RequestedDoctorId),
                                       vs.VisitDate,
                                       a.CreatedDate,
                                       a.LabTestRequestId,
                                       pay.PaymentStatus
                                   }).Distinct().ToList();
                        if (lab.Count() > 0)
                        {
                            dlLabPatientHistory.DataSource = lab;
                            dlLabPatientHistory.DataBind();
                            LabHisDiv.Visible = true;
                            HideMedicalDetails.Visible = true;
                        }
                        else
                        {
                            var laba = (from a in db.LabTestRequests
                                        join vs in db.PatientVisitRecords on a.PatientVisitRecordId equals vs.PatientVisitRecordId
                                        join s in db.LaboratoryNames on a.LaboratoryNameId equals s.LaboratoryNameId
                                        where a.PatientVisitRecordId == vs.PatientVisitRecordId
                                            && a.PatientId == id
                                            && a.PatientVisitRecordId == pvId
                                        orderby a.LabTestRequestId descending
                                        select new
                                        {
                                            PatientName = getPatientName(a.PatientId),
                                            StaffName = getStaffName(a.RequestedDoctorId),
                                            PatientVisitDesc = vs.Description.Replace("_", " ") + " -  Dr. " + getStaffName(a.RequestedDoctorId),
                                            TreatmentDesc = a.SpecimenDescr,
                                            Labtestname = a.LaboratoryNameId,
                                            LaboratorySpecimen = a.LaboratorySpecimen.LaboratorySpecimenDesc,
                                            a.RequestedDoctorId,
                                            Testresult = a.UploadUrl2,
                                            Doctor = getStaffName(a.RequestedDoctorId),
                                            vs.VisitDate,
                                            a.CreatedDate,
                                            a.LabTestRequestId,
                                            PaymentStatus = "Payment not found!"
                                        }).Distinct().ToList();
                            if (laba.Count() > 0)
                            {
                                dlLabPatientHistory.DataSource = laba;
                                dlLabPatientHistory.DataBind();
                                LabHisDiv.Visible = true;
                                HideMedicalDetails.Visible = true;
                            }
                            else
                            {
                                dlLabPatientHistory.DataSource = null;
                                dlLabPatientHistory.DataBind();
                                LabHisDiv.Visible = false;
                            }
                        }
                    }
                    catch (Exception p)
                    {

                    }


                }
            }
            else
            {
                Repeater1.DataSource = null;
                Repeater1.DataBind();
                PatientHisDiv.Visible = false;
            }

        }
        catch (Exception p)
        {

        }


    }


    protected void GridWaitingPat_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {

    }


    private void SetInitialRow()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;

        dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
        dt.Columns.Add(new DataColumn("LabTestRequestId", typeof(string)));
        dt.Columns.Add(new DataColumn("LabSpecimenId", typeof(string)));
        dt.Columns.Add(new DataColumn("txtSpec", typeof(string)));
        dt.Columns.Add(new DataColumn("ddllabcat", typeof(string)));
        dt.Columns.Add(new DataColumn("ddllabname", typeof(string)));
        dt.Columns.Add(new DataColumn("ddllabcenter", typeof(string)));
        //dt.Columns.Add(new DataColumn("txtResult", typeof(string)));
        //dt.Columns.Add(new DataColumn("txtNormRange", typeof(string)));
        //dt.Columns.Add(new DataColumn("txtResultVal", typeof(string)));
        dt.Columns.Add(new DataColumn("UploadUrl1", typeof(string)));
        dt.Columns.Add(new DataColumn("LaboratoryCategoryId", typeof(string)));
        dt.Columns.Add(new DataColumn("LaboratoryNameId", typeof(string)));
        dt.Columns.Add(new DataColumn("PatientId", typeof(string)));
        dt.Columns.Add(new DataColumn("PatientVisitRecordId", typeof(string)));
        dt.Columns.Add(new DataColumn("newReqId", typeof(string)));
        dr = dt.NewRow();

        var t = (from i in db.LabTestRequests
                 join s in db.LaboratoryNames on i.LaboratoryNameId equals s.LaboratoryNameId
                 where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                 && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                 select new
                 {
                     Name = getPatientName(i.Patient.PatientId),
                     i.LabCenterName,
                     i.LabSpecimenId,

                     i.LabTechnicianName,
                     i.LabTestRequestId,
                     i.PatientVisitRecordId,
                     i.PatientId,
                     //i.NormalRange,
                     //i.Value,
                     //i.TestResult,
                     i.SpecimenDescr,
                     i.ResultOutDate,
                     i.LaboratoryNameId,
                     i.LabTechnicianRemark,
                     i.Doc,
                     i.UploadUrl1,
                     RowNumber = 1,
                     newReqId = "PatVId=" + i.PatientVisitRecordId + "&Pid=" + i.PatientId + "&Reqdate=" + i.RequestDate,
                 }).Distinct();
        if (t.Count() > 0)
        {
            int newrow = t.Count();
            dr["RowNumber"] = newrow + 1;
        }
        else
        {
            dr["RowNumber"] = 1;
        }
        dr["LabTestRequestId"] = string.Empty;
        dr["LabSpecimenId"] = string.Empty;
        dr["txtSpec"] = string.Empty;
        dr["ddllabcat"] = string.Empty;
        dr["ddllabname"] = string.Empty;
        dr["ddllabcenter"] = string.Empty;
        //dr["txtResult"] = string.Empty;
        //dr["txtNormRange"] = string.Empty;
        //dr["txtResultVal"] = string.Empty;
        dr["UploadUrl1"] = string.Empty;
        dr["LaboratoryCategoryId"] = string.Empty;
        dr["LaboratoryNameId"] = string.Empty;
        dr["PatientId"] = string.Empty;
        dr["PatientVisitRecordId"] = string.Empty;
        dr["newReqId"] = string.Empty;
        dt.Rows.Add(dr);
        //dr = dt.NewRow();
        //Store the DataTable in ViewState
        ViewState["CurrentTable"] = dt;
        gvLabTestRequest.DataSource = dt;
        gvLabTestRequest.DataBind();
    }


    protected void FetchGridData(int Id)
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                var pat = (from a in db.Patients
                           where a.PatientId == Id
                           select a).SingleOrDefault();
                if (pat != null)
                {
                    int i = 1;
                    var pab = (from k in db.PatientBillStatementDetails
                               where k.PatientId == Id && k.CreatedDate == pat.CreatedDate
                               orderby k.PatientBillStateDetailsId descending
                               select new
                               {
                                   k.CreatedDate,
                                   k.BillingType.BillingTypeDesc,
                                   k.BillingTypeId,
                                   k.BillNo,
                                   k.Description,
                                   k.Discount,
                                   k.ExpiryDate,
                                   k.ID,
                                   k.ItemCode,
                                   k.NetAmount,
                                   k.PatientBillStateDetailsId,
                                   k.PaymentMode,
                                   k.PatientVisitRecordId,
                                   k.Quantity,
                                   k.Amount,
                                   k.BillDate,
                                   RowNumber = i
                               }).ToList();
                    if (pab.Count > 0)
                    {
                        //ViewState["CurrentTable"] = pab;
                        gvLabTestRequest.DataSource = pab;
                        gvLabTestRequest.DataBind();

                        foreach (ListViewItem gv in gvLabTestRequest.Items)
                        {
                            HiddenField HiddenField1 = (HiddenField)gv.FindControl("HiddenField1");
                            TextBox txtBillDate = (TextBox)gv.FindControl("txtBillDate");
                            TextBox txtBillNo = (TextBox)gv.FindControl("txtBillNo");
                            DropDownList ddlBillType = (DropDownList)gv.FindControl("ddlBillType");
                            TextBox txtItemName = (TextBox)gv.FindControl("txtItemName");
                            TextBox txtItemCode = (TextBox)gv.FindControl("txtItemCode");
                            TextBox txtQuantity = (TextBox)gv.FindControl("txtQuantity");
                            TextBox txtAmount = (TextBox)gv.FindControl("txtAmount");
                            TextBox txtDiscount = (TextBox)gv.FindControl("txtDiscount");
                            TextBox txtNetAmount = (TextBox)gv.FindControl("txtNetAmount");
                            DropDownList ddlPayment = (DropDownList)gv.FindControl("ddlPayment");
                            TextBox txtExpDate = (TextBox)gv.FindControl("txtExpDate");

                            int bId = Convert.ToInt32(HiddenField1.Value);

                            var bill = (from k in db.PatientBillStatementDetails
                                        where k.PatientId == Id
                                        && k.PatientBillStateDetailsId == bId
                                        select k).SingleOrDefault();

                            if (bill != null)
                            {
                                txtBillDate.Text = bill.BillDate;
                                txtBillNo.Text = bill.BillNo;
                                txtItemCode.Text = bill.ItemCode;
                                txtItemName.Text = bill.Description;
                                txtQuantity.Text = bill.Quantity.ToString();
                                txtAmount.Text = bill.Amount.ToString();
                                txtNetAmount.Text = bill.NetAmount.ToString();
                                txtDiscount.Text = bill.Discount.ToString();
                                txtExpDate.Text = bill.ExpiryDate;
                                var dp = (from u in db.BillingTypes
                                          select new
                                          {
                                              u.BillingTypeDesc,
                                              u.BillingTypeId
                                          }).ToList();
                                if (dp.Count() > 0)
                                {
                                    ddlBillType.DataSource = dp;
                                    ddlBillType.DataTextField = "BillingTypeDesc";
                                    ddlBillType.DataValueField = "BillingTypeId";
                                    ddlBillType.DataBind();
                                    // ddlBillType.Items.Insert(0, "Select Bill Type");
                                    ddlBillType.SelectedValue = Convert.ToString(bill.BillingTypeId);
                                }
                                var da = (from u in db.BillingPayments
                                          select new
                                          {
                                              u.Description,
                                              u.BillPayId
                                          }).ToList();
                                if (da.Count() > 0)
                                {
                                    ddlPayment.DataSource = da;
                                    ddlPayment.DataTextField = "Description";
                                    ddlPayment.DataValueField = "BillPayId";
                                    ddlPayment.DataBind();
                                    // ddlPayment.Items.Insert(0, "Select Payment");

                                    ddlPayment.SelectedValue = Convert.ToString(bill.PaymentMode);
                                }
                            }

                        }
                    }
                }

            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void GridView1_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        //try
        //{
        foreach (ListViewItem row in gvLabTestRequest.Items)
        {
            Label lbllabcat = (row.FindControl("lbllabcat") as Label);

            DropDownList ddllabcat = (row.FindControl("ddllabcat") as DropDownList);

            DropDownList ddllabname = (row.FindControl("ddllabname") as DropDownList);

            DropDownList ddlspecimen = (row.FindControl("ddlspecimen") as DropDownList);

            //ddllabcat.Items.Clear();
            ddllabcat.AppendDataBoundItems = true;
            ddllabcat.Items.Add(new ListItem("-Select-", "-1"));


            var f = from s in db.LaboratoryCategories
                    select new
                    {
                        s.LaboratoryCategoryId,
                        s.LaboratoryCategoryDesc
                    };
            if (f.Count() > 0)
            {

                ddllabcat.DataSource = f;
                ddllabcat.DataTextField = "LaboratoryCategoryDesc";
                ddllabcat.DataValueField = "LaboratoryCategoryId";
                ddllabcat.DataBind();
                ddllabcat.Items.Insert(0, new ListItem("Please select"));

                if (ddllabcat.SelectedValue != string.Empty && lbllabcat.Text != null)
                    ddllabcat.SelectedValue = lbllabcat.Text.Trim();
                else
                    ddllabcat.SelectedValue = "-1";
            }



            var ln = from s in db.LaboratoryNames
                     select new
                     {
                         s.LaboratoryName1,
                         s.LaboratoryCategoryId
                     };
            if (f.Count() > 0)
            {

                ddllabname.DataSource = ln;
                ddllabname.DataTextField = "LaboratoryName1";
                ddllabname.DataValueField = "LaboratoryCategoryId";
                ddllabname.DataBind();
                ddllabname.Items.Insert(0, new ListItem("Please select"));
            }

            var sp = from s in db.LaboratorySpecimens
                         //where s.ToString() == ddllabcat.SelectedValue
                     select new
                     {
                         s.LabSpecimenId,
                         s.LaboratorySpecimenDesc
                     };
            if (sp.Count() > 0)
            {

                ddlspecimen.DataSource = sp;
                ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                ddlspecimen.DataValueField = "LabSpecimenId";
                ddlspecimen.DataBind();
                ddlspecimen.Items.Insert(0, new ListItem("Please select Specimen"));
            }



        }
        //}
        //catch (Exception ex)
        //{

        //}
    }

    protected void PopupModal()
    {
        // getModal();
        System.Text.StringBuilder sb = new System.Text.StringBuilder();
        sb.Append(@"<script language='javascript'>");
        sb.Append(@"$('#popup').modal('show');");
        sb.Append(@"</script>");
        ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);

    }
    protected void getModal(string RqId)
    {
        try
        {

            if (RqId != null)
            {
                //int Pid = Convert.ToInt32((string)Page.Request["Pid"]);
                //string ReqDate = (string)this.Page.Request["Reqdate"];
                int ReqId = Convert.ToInt32(RqId);

                var ta = (from i in db.LabTestRequests
                          join pt in db.Patients on i.PatientId equals pt.PatientId
                          where i.LabTestRequestId == ReqId // i.PatientId == Pid && i.RequestDate == ReqDate
                          select i).SingleOrDefault();

                var t = (from i in db.LabTestRequestDetails
                         join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                         join m in db.LaboratoryNameSubDetails on i.LaboratoryNameSubDetailID equals m.LaboratoryNameSubDetailID
                         where k.PatientVisitRecordId == ta.PatientVisitRecordId
                         && i.LabTestRequestId == ReqId
                         select new
                         {
                             Name = getPatientName(k.Patient.PatientId),
                             k.LabCenterName,
                             k.LabSpecimenId,
                             k.LabTechnicianName,
                             k.LabTestRequestId,
                             k.SpecimenDescr,
                             k.ResultOutDate,
                             i.LaboratoryNameId,
                             k.LabTechnicianRemark,
                             i.LabTestRequestDetailId,
                             k.Doc,
                             k.PatientVisitRecordId,
                             k.PatientId,
                             i.LaboratoryNameSubDetail.LaboratoryNameSubDetail1,
                             i.LaboratoryNameSubDetailID,
                             i.LaboratoryNameSubDetail.MaleRefValue,
                             i.LaboratoryNameSubDetail.FemaleRefValue,
                             i.LaboratoryNameSubDetail.ChildRefValue,
                             i.LaboratoryNameSubDetail.BabyRefValue

                         }).Distinct();
                if (t.Count() > 0)
                {
                    gvListView1.DataSource = t;
                    gvListView1.DataBind();

                    foreach (ListViewItem gv in gvListView1.Items)
                    {
                        DropDownList ddllabcenter = (gv.FindControl("ddllabcenter") as DropDownList);
                        HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                        TextBox txtResult = (gv.FindControl("txtResult") as TextBox);
                        TextBox txtResultVal = (gv.FindControl("txtResultVal") as TextBox);

                        HtmlGenericControl MaleNR = (gv.FindControl("MaleNR") as HtmlGenericControl);
                        HtmlGenericControl FemaleNR = (gv.FindControl("FemaleNR") as HtmlGenericControl);
                        HtmlGenericControl ChildNR = (gv.FindControl("ChildNR") as HtmlGenericControl);
                        HtmlGenericControl BabyNR = (gv.FindControl("BabyNR") as HtmlGenericControl);

                        int rowidx = Convert.ToInt32(RowId.Value);

                        var pd = (from a in db.LabTestRequestDetails
                                  join p in db.LabTestRequests on a.LabTestRequestId equals p.LabTestRequestId
                                  join m in db.LaboratoryNameSubDetails on a.LaboratoryNameSubDetailID equals m.LaboratoryNameSubDetailID
                                  where a.LabTestRequestDetailId == Convert.ToInt32(rowidx)
                                  && a.LabTestRequestId == ReqId //&& a.PatientId == Pid && p.RequestDate == ReqDate
                                  select new
                                  {
                                      a.LaboratoryNameId,
                                      a.LabTestRequestDetailId,
                                      m.LaboratoryNameSubDetail1,
                                      m.LaboratoryNameSubDetailID,
                                      m.MaleRefValue,
                                      m.FemaleRefValue,
                                      m.ChildRefValue,
                                      m.BabyRefValue,
                                      a.TestResult,
                                      a.ResultValue,
                                      p.PatientId,
                                      p.LabTestRequestId,
                                      p.PatientVisitRecordId,
                                      a.ModifiedDate,
                                      a.Patient,
                                      LaboratoryName = getLabName(a.LaboratoryNameId),
                                      p.SpecimenDescr,
                                      p.ResultOutDate,
                                      p.LabSpecimenId,
                                      p.LabCenterName,
                                      p.LabTechnicianName
                                  }).SingleOrDefault();
                        if (pd != null)
                        {
                            txtLabTechRemark.Text = ta.LabTechnicianRemark;
                            if (string.IsNullOrEmpty(pd.ResultValue) && string.IsNullOrEmpty(pd.TestResult))
                            {
                                string edate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                                txtresultoutdate.Text = edate;
                            }
                            else
                            {
                                txtresultoutdate.Text = pd.ResultOutDate;
                            }
                            txtResult.Text = pd.TestResult;
                            txtResultVal.Text = pd.ResultValue;

                            MaleNR.InnerText = "M: " + pd.MaleRefValue;
                            FemaleNR.InnerText = "F: " + pd.FemaleRefValue;
                            ChildNR.InnerText = "C: " + pd.ChildRefValue;
                            BabyNR.InnerText = "B: " + pd.BabyRefValue;

                            ddllabcenter.SelectedValue = ta.LabCenterName;

                        }
                    }

                }
                else
                {

                }
            }
        }
        catch (Exception ex)
        {
            string Message = "Unable to contact database, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected string getLabName(int? labNameId)
    {
        string name = string.Empty;

        var lab = (from i in db.LaboratoryNames
                   where i.LaboratoryNameId == labNameId
                   select i).SingleOrDefault();

        if (lab != null)
            name = lab.LaboratoryName1;

        return name;
    }

    protected void gvListView1_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {

        }
        catch (Exception s)
        {
            //
        }
    }

    protected string getStaffName(int? id)
    {
        string sname = string.Empty;
        int? CatId = 0; string CatDes = null;

        var p = (from i in db.Staffs
                 where i.StaffID == id
                 select i).SingleOrDefault();
        if (p.StaffCatID != null)
        {
            var stc = (from k in db.StaffCategories
                       where k.StaffCategoryID == p.StaffCatID
                       select k).SingleOrDefault();
            CatId = p.StaffCatID;
            CatDes = stc.StaffCatDescr;
        }

        if (!string.IsNullOrEmpty(CatDes))
        {
            sname = CatDes + " " + p.FirstName + " " + p.LastName;
        }
        else
        {
            sname = p.FirstName + " " + p.LastName;
        }
        return sname;
    }

    protected void btnHistory_Click(object sender, EventArgs e)
    {
        try
        {
            var tm = (from i in db.Treatments
                      where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                      && i.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                      select i).SingleOrDefault();
            if (tm != null)
            {
                // Call and display history Modal
                hfStaffId.Value = tm.PatientId.ToString();
                int PatId = Convert.ToInt32(tm.PatientId);
                HiddenFieldWaitId.Value = Convert.ToString(tm.PatientVisitRecordId);
                int Pid = Convert.ToInt32(PatId);
                getPatientHistoryModal(Pid, tm.PatientVisitRecordId);
                StringBuilder sb = new StringBuilder();
                sb.Append(@"<script language='javascript'>");
                sb.Append(@"$('#popupx').modal('show');");
                sb.Append(@"</script>");
                ScriptManager.RegisterStartupScript(this, this.GetType(), "JSScript", sb.ToString(), false);



            }
        }
        catch (Exception ex)
        {

        }
    }

    protected decimal GetHMOSchemeTotalx(int PatId, decimal amt)
    {
        decimal percent = 0, totalprice = 0, Additionalprice = 0;
        var pp = (from b in db.SchemePriceCategories
                  join ku in db.Patients on b.SchemePriceCategoryId equals ku.PatientSchemeId
                  where b.SchemePriceCategoryId == ku.PatientSchemeId && ku.PatientId == PatId
                  select b).SingleOrDefault();
        if (pp != null)
        {
            percent = Convert.ToInt32(pp.SchemePricePercent);

            Additionalprice = ((amt / 100) * percent);
            totalprice = (amt + Additionalprice);
        }

        return totalprice;
    }

    protected void btnNewComplaint_Click(object sender, EventArgs e)
    {
        if (hideSecondRow.Visible == false)
        {
            hideSecondRow.Visible = true;

            NewDiagnoseButton.Visible = false;
        }
    }

    protected void getPatientVisitationData(int? PatId, int? PatVId)
    {
        var stu = (from u in db.PatientVisitRecordFollowups
                   join ps in db.Patients on u.PatientId equals ps.PatientId
                   where u.PatientId == ps.PatientId && ps.PatientId == PatId
                   && u.PatientVisitRecordId == PatVId
                   && u.Main_PatientVisitRecordId == u.PatientVisitRecordId
                   select new
                   {
                       u.PatientBP,
                       u.PatientTemperature,
                       u.RespiratoryRate,
                       u.PulseRate,
                       PatientVisitationId = u.PatientVisitRecordId,
                       u.VisitTme,
                       u.PatientId,
                       u.PatientVisitRecordFollowupId
                   }).Distinct().ToList();
        if (stu.Count() > 0)
        {
            grdPatientRecords.DataSource = stu;
            grdPatientRecords.DataBind();
            hidefollowupVitals.Visible = true;

            foreach (ListViewItem lv in grdPatientRecords.Items)
            {
                HiddenField PatientVisitRecordFollowupId = (lv.FindControl("PatientVisitRecordFollowupId") as HiddenField);
                TextBox txtPatientTem1 = (lv.FindControl("txtPatientTem1") as TextBox);
                TextBox txtPatientBp1 = (lv.FindControl("txtPatientBp1") as TextBox);
                TextBox txtPulseRate1 = (lv.FindControl("txtPulseRate1") as TextBox);
                TextBox txtRespRate1 = (lv.FindControl("txtRespRate1") as TextBox);
                TextBox txtVisitTime1 = (lv.FindControl("txtVisitTime1") as TextBox);

                if (!string.IsNullOrEmpty(PatientVisitRecordFollowupId.Value))
                {
                    var std = (from u in db.PatientVisitRecordFollowups
                               join ps in db.Patients on u.PatientId equals ps.PatientId
                               where u.PatientId == ps.PatientId && ps.PatientId == PatId
                               && u.PatientVisitRecordId == PatVId
                               && u.PatientVisitRecordFollowupId == Convert.ToInt32(PatientVisitRecordFollowupId.Value)
                               select new
                               {
                                   u.PatientBP,
                                   u.PatientTemperature,
                                   u.RespiratoryRate,
                                   u.PulseRate,
                                   PatientVisitationId = u.PatientVisitRecordId,
                                   u.VisitTme,
                                   u.PatientId,
                                   u.PatientVisitRecordFollowupId
                               }).SingleOrDefault();
                    if (std != null)
                    {
                        txtPatientTem1.Text = std.PatientTemperature;
                        txtPatientBp1.Text = std.PatientBP;
                        txtPulseRate1.Text = std.PulseRate;
                        txtRespRate1.Text = std.RespiratoryRate;
                        txtVisitTime1.Text = std.VisitTme;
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
                }
            }

            //AddNewRowToGrid();
        }

    }

    protected void UpdatePatientCareType(int PatientId)
    {
        var st = (from w in db.Patients
                  where w.PatientId == PatientId
                  select w).SingleOrDefault();
        if (st != null)
        {
            if (st.INOUTPatient != ddlPatientCareType.SelectedValue)
            {
                st.INOUTPatient = ddlPatientCareType.SelectedValue;
                db.SubmitChanges();
            }

        }
    }


    protected void getPatientProceedureData()
    {
        //Always Check if Patient ID and PatientVisitation ID is Present on the page
        if (!string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
        {
            var c = (from i in db.tblPatientProcedures
                     join p in db.tblProcedures on i.ProcedureID equals p.ProcedureID
                     where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                        && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                     select new
                     {
                         p.ProcedureName,
                         PatientProcedureID = i.PatientProcedureID,
                         i.ProcedureID,
                         i.ProcedureDescription,
                         i.ProceedureDate,
                         i.PatientId,
                         i.PatientVisitRecordId,
                         ProcedureAmount = i.Total
                     }).Distinct();
            if (c.Count() > 0)
            {
                gvProceedurePrev.DataSource = c;
                gvProceedurePrev.DataBind();
                gvProceedurePrev.Visible = true;
                //ViewState["CurrentTablex"] = c;
                ProceedureDiv.Visible = true;
                presV.Visible = true;

                ButtonProceedureAdd.Enabled = true;
                ButtonProceedureAdd.CssClass = "btn btn-success";

                for (int u = 0; u <= gvProceedurePrev.Items.Count - 1; u++)
                {
                    DropDownList ddlProcedure = (gvProceedurePrev.Items[u].FindControl("ddlProcedure") as DropDownList);
                    HiddenField hfProcedureID = (gvProceedurePrev.Items[u].FindControl("hfProcedureID") as HiddenField);
                    HiddenField RowId = (gvProceedurePrev.Items[u].FindControl("RowId") as HiddenField);
                    TextBox ProcedureDescription = (gvProceedurePrev.Items[u].FindControl("ProcedureDescription") as TextBox);
                    // Label RowNumberId = (Label)gvProceedurePrev.Items[u].FindControl("RowNumberId");

                    int did = Convert.ToInt32(hfProcedureID.Value);
                    int rowidx = Convert.ToInt32(RowId.Value);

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

                    var pd = (from i in db.tblPatientProcedures
                              where i.PatientProcedureID == rowidx
                              select i).ToList().SingleOrDefault();
                    if (pd != null)
                    {
                        ProcedureDescription.Text = pd.ProcedureDescription;
                        ddlProcedure.SelectedValue = pd.ProcedureID.ToString();

                        txtProceedureDate.Text = Convert.ToDateTime(pd.ProceedureDate).ToString("yyyy-MM-dd");
                        ddlProceedureStatus.SelectedItem.Text = pd.ProcedureStatus;

                        ddlProceedureDoctor.SelectedValue = Convert.ToString(pd.ProceedureDoctorId);
                        // ReadOnly();

                        ProcedureDescription.Enabled = false;
                        ProcedureDescription.BackColor = System.Drawing.Color.White;
                        ProcedureDescription.CssClass = "form-control";

                        ddlProcedure.Enabled = false;
                        ddlProcedure.BackColor = System.Drawing.Color.White;
                        ddlProcedure.CssClass = "form-control";

                        txtProceedureDate.Enabled = false;
                        txtProceedureDate.BackColor = System.Drawing.Color.White;
                        txtProceedureDate.CssClass = "form-control";

                        ddlProceedureDoctor.Enabled = false;
                        ddlProceedureDoctor.BackColor = System.Drawing.Color.White;
                        ddlProceedureDoctor.CssClass = "form-control";

                        //Make Clearance CheckBox Visible
                        ProceedureDiv.Visible = true;


                    }
                    else
                    {

                    }
                }
                ProceedureDiv.Visible = true;
                presV.Visible = true;
            }
            else
            {
                gvProceedurePrev.Visible = false;

                if (Convert.ToInt32(StaffCatID) <= 3)
                {
                    ddlProceedureDoctor.SelectedValue = staffID;
                    ddlProceedureDoctor.Enabled = false;
                    ddlProceedureDoctor.CssClass = "form-control";
                    ddlProceedureDoctor.BackColor = System.Drawing.Color.White;
                }

            }
        }

    }  //end of edit

    protected void PatientProcedureAddEdit()
    {

        if (Convert.ToInt32(StaffCatID) <= 3)
        {
            try
            {
                foreach (ListViewItem gv in gvProceedure.Items)
                {
                    HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                    int ProceedureId = 0;
                    DropDownList ddlProcedure = (DropDownList)gv.FindControl("ddlProcedure");
                    decimal procedureAmt = 0;

                    string ProcedureName = ddlProcedure.SelectedItem.Text;
                    TextBox ProcedureDescription = (TextBox)gv.FindControl("ProcedureDescription");
                    TextBox ProcedureAmount = (TextBox)gv.FindControl("ProcedureAmount");
                    string Description = "";

                    if (!string.IsNullOrEmpty(ProcedureAmount.Text))
                        procedureAmt = Convert.ToDecimal(ProcedureAmount.Text);

                    if (!string.IsNullOrEmpty(RowId.Value) && !string.IsNullOrEmpty(ProcedureDescription.Text) && !string.IsNullOrEmpty(ddlProcedure.SelectedValue))
                    {
                        Description = ProcedureDescription.Text;
                        ProceedureId = Convert.ToInt32(ddlProcedure.SelectedValue);
                        int PatientProcedureID = Convert.ToInt32(RowId.Value);
                        EditProcedureData(ProceedureId, Description, PatientProcedureID, procedureAmt);
                    }
                    else if (string.IsNullOrEmpty(RowId.Value) && !string.IsNullOrEmpty(ProcedureDescription.Text) && !string.IsNullOrEmpty(ddlProcedure.SelectedValue))
                    {
                        Description = ProcedureDescription.Text;
                        ProceedureId = Convert.ToInt32(ddlProcedure.SelectedValue);
                        InsertProcedureData(ProceedureId, Description, procedureAmt);
                    }
                }

                //lblMessage.Text = "Patient Procedure record has been saved.";
                string Message = lblMessage.Text;
                // Response.Write("<script language='javascript'>window.alert('" + Message + "');;</script>");

            }
            catch (Exception s)
            {
                lblMessage.Text = "Unable to save Procedure record, please try again.";
                lblMessage.Focus();
            }

        }
        else
        {
            lblMessage.Text = "Procedure process can only be initiated by a doctor.";
            string Message = lblMessage.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }

    }

    void GenerateProcedureRows()
    {
        DataTable dt = new DataTable();
        DataRow dr = null;
        dt.Columns.Add(new DataColumn("RowNumberId", typeof(string)));
        dt.Columns.Add(new DataColumn("RowId", typeof(string)));
        dt.Columns.Add(new DataColumn("ProcedureID", typeof(string)));
        dt.Columns.Add(new DataColumn("ddlProcedure", typeof(string)));
        dt.Columns.Add(new DataColumn("hfProcedureID", typeof(string)));
        dt.Columns.Add(new DataColumn("ProcedureDescription", typeof(string)));
        dt.Columns.Add(new DataColumn("ProcedureAmount", typeof(string)));
        dt.Columns.Add(new DataColumn("PatientProcedureID", typeof(string)));
        dr = dt.NewRow();

        var ta = (from i in db.tblPatientProcedures
                  where i.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                     && i.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                  select i).ToList();
        if (ta.Count() > 0)
        {
            int newrow = ta.Count();
            dr["RowNumberId"] = newrow + 1;
        }
        else
        {
            dr["RowNumberId"] = 1;
        }
        dr["RowId"] = string.Empty;
        dr["ProcedureID"] = string.Empty;
        dr["hfProcedureID"] = string.Empty;
        dr["ddlProcedure"] = string.Empty;
        dr["ProcedureDescription"] = string.Empty;
        dr["ProcedureAmount"] = string.Empty;
        dr["PatientProcedureID"] = string.Empty;
        dt.Rows.Add(dr);


        //Store the DataTable in ViewState for future reference   
        ViewState["CurrentTableProceedure"] = dt;

        //Bind the Gridview   
        gvProceedure.DataSource = dt;
        gvProceedure.DataBind();
        ProceedureDiv.Visible = true;

    }

    private void AddNewProceedureRowToGrid()
    {
        if (ViewState["CurrentTableProceedure"] != null)
        {

            dtCurrentTable = (DataTable)ViewState["CurrentTableProceedure"];
            DataRow drCurrentRow = null;

            if (dtCurrentTable.Rows.Count > 0)
            {
                drCurrentRow = dtCurrentTable.NewRow();

                if (gvProceedurePrev.Items.Count > 0)
                {
                    int newrow = gvProceedurePrev.Items.Count;
                    drCurrentRow["RowNumberId"] = newrow + dtCurrentTable.Rows.Count + 1;
                }
                else
                {
                    drCurrentRow["RowNumberId"] = dtCurrentTable.Rows.Count + 1;
                }

                //add new row to DataTable   
                dtCurrentTable.Rows.Add(drCurrentRow);
                //Store the current data to ViewState for future reference   

                ViewState["CurrentTableProceedure"] = dtCurrentTable;


                for (int i = 0; i < dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the TextBox values
                    //Label RowNumberId = (Label)gvProceedure.Items[i].FindControl("RowNumberId");
                    HiddenField RowId = (HiddenField)gvProceedure.Items[i].FindControl("RowId");
                    HiddenField hfProcedureID = (HiddenField)gvProceedure.Items[i].FindControl("hfProcedureID");
                    TextBox ProcedureDescription = (TextBox)gvProceedure.Items[i].FindControl("ProcedureDescription");
                    TextBox ProcedureAmount = (TextBox)gvProceedure.Items[i].FindControl("ProcedureAmount");
                    DropDownList ddlProcedure = (DropDownList)gvProceedure.Items[i].FindControl("ddlProcedure");

                    // drCurrentRow = dtCurrentTable.NewRow();
                    dtCurrentTable.Rows[i]["PatientProcedureID"] = RowId.Value;
                    dtCurrentTable.Rows[i]["ProcedureDescription"] = ProcedureDescription.Text;
                    dtCurrentTable.Rows[i]["ProcedureAmount"] = ProcedureAmount.Text;
                    dtCurrentTable.Rows[i]["ProcedureID"] = ddlProcedure.SelectedValue;
                }

                //Rebind the Grid with the current data to reflect changes

                // dtCurrentTable.Rows.Add(drCurrentRow);
                // ViewState["CurrentTablex"] = dtCurrentTable;
                gvProceedure.DataSource = dtCurrentTable;
                gvProceedure.DataBind();

            }
        }
        else
        {
            Response.Write("ViewState is null");

        }
        //Set Previous Data on Postbacks   
        SetPreviousProceedureData();

    }

    private void SetPreviousProceedureData()
    {

        int rowIndex = 0;
        if (ViewState["CurrentTableProceedure"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTableProceedure"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    HiddenField RowId = (HiddenField)gvProceedure.Items[i].FindControl("RowId");
                    HiddenField hfProcedureID = (HiddenField)gvProceedure.Items[i].FindControl("hfProcedureID");
                    TextBox ProcedureDescription = (TextBox)gvProceedure.Items[i].FindControl("ProcedureDescription");
                    TextBox ProcedureAmount = (TextBox)gvProceedure.Items[i].FindControl("ProcedureAmount");
                    DropDownList ddlProcedure = (DropDownList)gvProceedure.Items[i].FindControl("ddlProcedure");

                    var dp = (from u in db.tblProcedures
                              orderby u.ProcedureName ascending
                              select new
                              {
                                  u.ProcedureName,
                                  u.ProcedureID
                              }).ToList();
                    if (dp.Count() > 0)
                    {
                        var myAsc = dp.OrderBy(p => p.ProcedureName);
                        ddlProcedure.DataSource = myAsc;
                        ddlProcedure.DataTextField = "ProcedureName";
                        ddlProcedure.DataValueField = "ProcedureID";
                        ddlProcedure.DataBind();
                        ddlProcedure.Items.Insert(0, "Please select Procedure");
                    }

                    if (i < dt.Rows.Count - 1)
                    {
                        //RowNumberId.Text = dt.Rows[i]["RowNumberId"].ToString();
                        RowId.Value = dt.Rows[i]["PatientProcedureID"].ToString();
                        hfProcedureID.Value = dt.Rows[i]["ProcedureID"].ToString();
                        ProcedureDescription.Text = dt.Rows[i]["ProcedureDescription"].ToString();
                        ProcedureAmount.Text = dt.Rows[i]["ProcedureAmount"].ToString();
                        //Set the Previous Selected Items on Each DropDownList  on Postbacks   
                        ddlProcedure.ClearSelection();
                        ddlProcedure.Items.FindByValue(dt.Rows[i]["ProcedureID"].ToString()).Selected = true;
                    }

                    rowIndex++;
                }
            }
        }
    }

    protected void ButtonProceedureAdd_Click(object sender, EventArgs e)
    {
        AddNewProceedureRowToGrid();
    }

    protected void gvProceedurePrev_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        DropDownList ddlProcedure = (e.Item.FindControl("ddlProcedure") as DropDownList);

        var dp = (from u in db.tblProcedures
                  orderby u.ProcedureName ascending
                  select new
                  {
                      u.ProcedureName,
                      u.ProcedureID
                  }).ToList();
        if (dp.Count() > 0)
        {
            var myAsc = dp.OrderBy(p => p.ProcedureName);
            ddlProcedure.DataSource = myAsc;
            ddlProcedure.DataTextField = "ProcedureName";
            ddlProcedure.DataValueField = "ProcedureID";
            ddlProcedure.DataBind();
            ddlProcedure.Items.Insert(0, "Please select Procedure");
        }
    }
    protected void gvProceedurePrev_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.
            case ("Del"):
                ImageButton lb = (ImageButton)sender;
                ListViewItem gvRow = (ListViewItem)lb.NamingContainer;
                int rowID = gvRow.DataItemIndex;
                if (ViewState["CurrentTableProceedure"] != null)
                {
                    DataTable dt = (DataTable)ViewState["CurrentTableProceedure"];
                    if (dt.Rows.Count > 1)
                    {
                        if (gvRow.DataItemIndex < dt.Rows.Count - 1)
                        {
                            //Remove the Selected Row data and reset row number  
                            dt.Rows.Remove(dt.Rows[rowID]);
                            ResetRowID(dt);
                        }
                    }

                    //Store the current data in ViewState for future reference  
                    ViewState["CurrentTableProceedure"] = dt;

                    //Re bind the GridView for the updated data  
                    gvProceedure.DataSource = dt;
                    gvProceedure.DataBind();
                }

                //Set Previous Data on Postbacks  
                SetPreviousProceedureData();
                break;
        }
    }


    protected void InsertProcedureData(int ProcedureID, string ProcedureDescription, decimal ProcedureAmt)
    {

        if (Convert.ToInt32(StaffCatID) <= 3)
        {
            if (ProcedureID > 0 && !string.IsNullOrEmpty(ProcedureDescription))
            {
                try
                {
                    if (txtProceedureDate.Text == "")
                        txtProceedureDate.Text = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");

                    HttpCookie CookieValue = Request.Cookies["UserInfo"];

                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        //Always Check if Patient ID and PatientVisitation ID is Present on the page
                        if (!string.IsNullOrEmpty(ddlPatientVisitation.SelectedValue) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
                        {
                            var prc = (from d in db.tblPatientProcedures
                                       where d.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                                       && d.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                       && d.ProcedureID == ProcedureID
                                       select d).SingleOrDefault();
                            if (prc == null)
                            {
                                tblPatientProcedure pr = new tblPatientProcedure();
                                pr.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
                                pr.ProcedureDescription = ProcedureDescription;
                                pr.ProceedureDate = Convert.ToDateTime(txtProceedureDate.Text).Date;
                                pr.ProceedureDoctorId = Convert.ToInt32(ddlProceedureDoctor.SelectedValue);
                                pr.ProcedureID = ProcedureID;
                                pr.CreateeBy = Convert.ToInt32(staffID);
                                pr.CreatedDate = DateTime.UtcNow.AddHours(1).Date;

                                //pr.NoOfPrescription = Convert.ToInt32(ddlNumD.SelectedValue);
                                pr.ProcedureStatus = ddlProceedureStatus.SelectedValue;

                                var patxId = (from ua in db.Patients
                                              where ua.PatientId == Convert.ToInt32(Convert.ToInt32(ddlPatientName.SelectedValue))
                                              select ua).SingleOrDefault();

                                if (ddlPatientCat.SelectedValue == "3")
                                {
                                    if (patxId.PatientSchemeId > 0)
                                    {
                                        decimal tot = ProcedureAmt;
                                        decimal amt = Convert.ToDecimal(tot);
                                        int PId = Convert.ToInt32(pr.PatientId);
                                        decimal price = ProcedureAmt;

                                        pr.Total = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                        pr.Price = Convert.ToDecimal(GetHMOSchemeTotal(PId, price));
                                        pr.PaymentStatus = "Not Billed";
                                    }
                                }
                                else
                                {
                                    pr.Total = ProcedureAmt;
                                    pr.Price = ProcedureAmt;
                                    pr.PaymentStatus = "Not Billed";
                                }

                                //Compare if the visting record matches with the getVisitrecord function
                                var t = (from w in db.PatientVisitRecords
                                         where w.PatientVisitRecordId == Convert.ToInt32(PatientVisitationIdHide.Value)
                                         && w.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                                         select w).SingleOrDefault();

                                if (t != null)
                                {
                                    pr.PatientVisitRecordId = t.PatientVisitRecordId;
                                }

                                var pp = (from u in db.tblPatientProcedures
                                          where u.PatientVisitRecordId == pr.PatientVisitRecordId
                                          && u.ProcedureID == pr.ProcedureID
                                              && u.PatientId == pr.PatientId
                                          select u).SingleOrDefault();
                                if (pp == null)
                                {
                                    db.tblPatientProcedures.InsertOnSubmit(pr);
                                    db.SubmitChanges();

                                    string id = pr.PatientProcedureID.ToString();

                                    if (pr.PatientProcedureID > 0)
                                    {
                                        try
                                        {
                                            var dr = (from v in db.tblProcedures
                                                      where v.ProcedureID == ProcedureID
                                                      select v).SingleOrDefault();

                                            ////go and insert into patientbillstatement table
                                            PatientBillStatementDetail d = new PatientBillStatementDetail();

                                            d.Amount = pr.Total;
                                            d.BillDate = Convert.ToDateTime(pr.CreatedDate).ToString();
                                            d.BillingTypeId = 108;
                                            d.Description = Convert.ToString(dr.ProcedureName);
                                            d.ID = Convert.ToInt32(id);
                                            d.PatientVisitRecordId = pr.PatientVisitRecordId;
                                            d.PatientId = pr.PatientId;
                                            d.CreatedBy = EmployeeNumber;
                                            d.CreatedDate = Convert.ToDateTime(edate).ToString("yyyy-MM-dd");
                                            d.PaymentStatus = "Billed";

                                            var pbill = (from m in db.PatientBillStatementDetails
                                                         where m.BillDate == d.BillDate
                                                             && m.BillingTypeId == d.BillingTypeId
                                                             && m.PatientId == d.PatientId
                                                             && m.PatientVisitRecordId == d.PatientVisitRecordId
                                                             && m.ID == d.ID
                                                         select m).SingleOrDefault();
                                            if (pbill == null)
                                            {
                                                ///Let pharmacist generate the Bill for these.
                                                //No longer waiting for Pharmacist to generate bill for Procedure since there's an amount associated with each of the procedures.

                                                db.PatientBillStatementDetails.InsertOnSubmit(d);
                                                db.SubmitChanges();
                                            }
                                        }
                                        catch (Exception ex) { }
                                        //go and update audit trail 
                                        //UserAuditClass u = new UserAuditClass();
                                        //string fieldname, oldvalue, newvalue;
                                        //fieldname = oldvalue = newvalue = "";
                                        ////name & concatinate all the fields here
                                        //fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                                        //newvalue = pr.PrescriptionId.ToString() + ", " + pr.PrescriptionDate + ", " + pr.DrugPrescriptionId.ToString() + ", " + pr.PatientVisitRecordId.ToString() + ", " + pr.DrugId.ToString() + ", " + pr.NoOfPrescription.ToString() + ", " + pr.Drugs + ", " + pr.DoctorRemark + ", " + pr.PrescribedBy.ToString() + ", " + pr.PharmacistRemark + ", " + pr.PatientId.ToString() + ", " + pr.WFStatus + ", " + pr.PharmacistId.ToString() + ", " + pr.Collecteddate;
                                        //u.insertAtrail("Prescription", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                                        //end
                                        //end

                                        //lblMessage.Text = "Prescription record has been successfully saved.";
                                        string Message = lblMessage.Text;
                                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                                        btnSubmitPrescription.Visible = false;
                                        //
                                        ReadOnly();
                                    }
                                }
                            }
                        }
                    }
                }
                catch (Exception s)
                {
                    lblMessage.Text = "Unable to save prescription record, please try again.";
                    lblMessage.Focus();
                }
            }
            else
            {
                presV.Visible = false;
                Label1.Text = "You must select drug name and provide instruction..";
                Page.Focus();
            }
        }
    }

    protected void EditProcedureData(int ProcedureId, string ProcedureDesc, int PatientProcId, decimal procedureAmt)
    {
        if (ProcedureId > 0 && !string.IsNullOrEmpty(ProcedureDesc) && PatientProcId > 0)
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                //Always Check if Patient ID and PatientVisitation ID is Present on the page
                if (!string.IsNullOrEmpty(PatientVisitationIdHide.Value) && !string.IsNullOrEmpty(ddlPatientName.SelectedValue))
                {
                    var p = (from d in db.tblPatientProcedures
                             where d.PatientVisitRecordId == Convert.ToInt32(ddlPatientVisitation.SelectedValue)
                             && d.PatientId == Convert.ToInt32(ddlPatientName.SelectedValue)
                             && d.ProcedureID == ProcedureId
                             select d).SingleOrDefault();
                    if (p == null)
                    {
                        var au = (from i in db.tblPatientProcedures
                                  where i.PatientProcedureID == p.PatientProcedureID
                                  select i).ToList().SingleOrDefault();

                        string PrescriptionId = au.PatientProcedureID.ToString();
                        string PrescriptionDate = au.ProceedureDate.ToString();
                        string DrugPrescriptionId = au.ProcedureID.ToString();
                        string PatientVisitRecordId = au.PatientVisitRecordId.ToString();
                        string DrugId = au.ProcedureID.ToString();
                        string Drugs = au.ProcedureDescription;
                        string PrescribedBy = au.ProceedureDoctorId.ToString();
                        string PatientId = au.PatientId.ToString();
                        string WFStatus = au.ProcedureStatus;
                        try
                        {
                            p.ProcedureID = ProcedureId;
                            p.ProcedureDescription = ProcedureDesc;
                            p.ModifiedBy = Convert.ToInt32(staffID);
                            p.ModifiedDate = Convert.ToDateTime(edate);
                            db.SubmitChanges();
                        }
                        catch (Exception ex)
                        {
                            lblMessage.Text = "Unable to update Procedure record, please try again.";
                            lblMessage.Focus();
                        }
                        //end

                        try
                        {
                            var pd = (from i in db.PatientBillStatementDetails
                                      where i.ID == PatientProcId && i.BillingTypeId == 108
                                      select i).SingleOrDefault();

                            var pat = (from k in db.Patients
                                       where k.PatientId == p.PatientId
                                       select k).ToList().SingleOrDefault();

                            //Update Amount with Prescription Total
                            if (ddlPatientCat.SelectedValue == "3")
                            {
                                if (pat.PatientSchemeId > 0)
                                {
                                    decimal amt = procedureAmt;
                                    int PId = Convert.ToInt32(p.PatientId);
                                    pd.Amount = Convert.ToDecimal(GetHMOSchemeTotal(PId, amt));
                                }
                            }
                            else
                            {
                                pd.Amount = procedureAmt;
                            }

                            var proc = (from k in db.tblProcedures
                                        where k.ProcedureID == p.ProcedureID
                                        select k).ToList().SingleOrDefault();

                            pd.BillDate = edate;
                            pd.Description = Convert.ToString(proc.ProcedureName);
                            pd.PatientVisitRecordId = p.PatientVisitRecordId;
                            pd.ModifiedBy = EmployeeNumber;
                            pd.ModifiedDate = edate;
                            db.SubmitChanges();

                        }
                        catch (Exception ex)
                        {
                        }

                    }
                }
            }
        }

    }


    protected void InsertPatientAdmission(int patVisRec)
    {
        PatientAdmission lc = new PatientAdmission();
        lc.DoctorID = Convert.ToInt32(ddlDoctor.SelectedValue);
        lc.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
        lc.PatientId = Convert.ToInt32(ddlPatientName.SelectedValue);
        lc.AdmissionRemark = txtDoctorComment.Text;
        lc.AdimissionDate = DateTime.UtcNow.AddHours(1).Date;
        if (lc.WardRoomID > 0)
        {
            lc.WardRoomID = Convert.ToInt32(ddlRoomName.SelectedValue);
            lc.AdmissionStatus = "Admitted";
        }
        else
            lc.AdmissionStatus = "Waiting for Admission";
        lc.PatientVisitRecordId = patVisRec;

        var q = (from w in db.PatientAdmissions
                 where w.PatientId == lc.PatientId
                 && w.PatientVisitRecordId == lc.PatientVisitRecordId
                 select w).SingleOrDefault();
        if (q == null)
        {
            db.PatientAdmissions.InsertOnSubmit(lc);
            db.SubmitChanges();

            //go and update audit trail 
            UserAuditClass u = new UserAuditClass();
            string fieldname, oldvalue, newvalue;
            fieldname = oldvalue = newvalue = "";
            //name & concatinate all the fields here
            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
            newvalue = lc.AdmissionId.ToString() + ", ";
            u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
            //audit trail ends here
        }

    }

    protected void getPatientsOnAdmission()
    {
        //try
        //{
        var c = (from s in db.PatientInWaits
                 join pt in db.Patients on s.PatientID equals pt.PatientId
                 join w in db.wardrooms on s.WardRoomID equals w.WardRoomID into u
                 from k in u.DefaultIfEmpty()
                 where (s.Status == "Admission Room Assigned") && pt.INOUTPatient == "Inpatient"
                         && s.PatientVisitRecordId == s.PatientVisitRecordId
                 orderby s.PatientInWaitID ascending
                 select new
                 {
                     s.PatientInWaitID,
                     Name = pt.FirstName + " " + pt.LastName,
                     s.RoomNo,
                     s.PatientID,
                     Ward = k.wardcategory.WardCategoryDesc,
                     s.PatientVisitRecord.Description,
                     s.DoctorName,
                     s.Mobile,
                     WaitingDate = edate,
                     WaitingTime = s.DateAdmitted,
                     s.Status
                 }).ToList();
        if (c.Count() > 0)
        {
            grdPatientAdmission.DataSource = c;
            grdPatientAdmission.DataBind();
            Label1.Text = "";
            hidePatientAdmission.Visible = true;

            foreach (ListViewItem itm in grdPatientAdmission.Items)
            {
                LinkButton LinkButton1 = (LinkButton)itm.FindControl("LinkButton1");
                int PatVWId = Convert.ToInt32(LinkButton1.CommandArgument.ToString());

                var admit = (from i in db.PatientInWaits
                             where i.PatientInWaitID == PatVWId
                             && i.Status == "Admission Room Assigned"
                             select i).SingleOrDefault();
                if (admit != null)
                {
                    LinkButton1.Text = "View Admission History";
                }
            }
        }
        else
        {
            // Label1.Text = "No Patient on Admission found!";
            //Page.Focus();
        }
    }

    protected void PatientAdmissionAddEdit()
    {
        if (Convert.ToInt32(StaffCatID) <= 3)
        {
            try
            {
                if (string.IsNullOrEmpty(txtSearch.Text))
                {
                    int PatId = Convert.ToInt32(ddlPatientName.SelectedValue);

                    var pat = (from u in db.Patients
                               where u.PatientId == PatId
                               select u).SingleOrDefault();

                    PatientAdmission lc = new PatientAdmission();
                    lc.DoctorID = Convert.ToInt32(staffID);
                    lc.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    lc.CreatedBy = Convert.ToInt32(staffID);
                    lc.PatientId = PatId;
                    lc.AdmissionRemark = txtDoctorComment.Text;
                    lc.AdimissionDate = Convert.ToDateTime(txtDateAdmittedx.Text).Date;
                    if (ddlRoomName.SelectedItem.Text != "Select Room")
                        lc.WardRoomID = Convert.ToInt32(ddlRoomName.SelectedValue);
                    lc.PatientVisitRecordId = Convert.ToInt32(ddlPatientVisitation.SelectedValue);
                    lc.AdmissionStatus = "Waiting to be assigned a Room";

                    var q = (from w in db.PatientAdmissions
                             where w.PatientId == lc.PatientId
                             && w.PatientVisitRecordId == lc.PatientVisitRecordId
                             select w).SingleOrDefault();
                    if (q != null)
                    {
                        lblMessage.Text = "Patient already has an admission record for this visitation.";
                        lblMessage.Focus();

                        q.DoctorID = Convert.ToInt32(staffID);
                        q.ModifiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                        q.ModifiedBy = staffID;
                        q.AdmissionRemark = txtDoctorComment.Text;
                        q.AdimissionDate = Convert.ToDateTime(txtDateAdmittedx.Text).Date;
                        db.SubmitChanges();

                        //string Message = "Patient admission record was successfully updated.";
                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/MedicalDirectorP.aspx';</script>");
                    }
                    else
                    {
                        lblMessage.Text = "";
                        db.PatientAdmissions.InsertOnSubmit(lc);
                        db.SubmitChanges();

                        //string Message = "Patient admission record was successfully recorded.";
                        //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/MedicalDirectorP.aspx';</script>");
                    }
                }
            }
            catch (Exception s)
            {
                lblMessage.Text = "Unable to save Patient Admission record, please try again.";
                lblMessage.Focus();
            }
        }
        else
        {
            lblMessage.Text = "Patient admission process can only be initiated by a doctor.";
            string Message = lblMessage.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }

    }

    protected void ddlProcedure_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            DropDownList ddlProcedure = (DropDownList)sender;
            ListViewItem row = (ListViewItem)ddlProcedure.NamingContainer;
            TextBox ProcedureAmount = (TextBox)row.FindControl("ProcedureAmount");

            if (ddlProcedure.SelectedItem.Text != "Please select Procedure" || ddlProcedure.SelectedItem.Text != "Select Procedure")
            {
                int ProcedureID = Convert.ToInt32(ddlProcedure.SelectedValue);

                var dr = (from v in db.tblProcedures
                          where v.ProcedureID == ProcedureID
                          select v).SingleOrDefault();

                if (dr != null)
                {
                    if (dr.ProcedureAmount > 0)
                        ProcedureAmount.Text = string.Format("{0:N}", dr.ProcedureAmount).Replace(".00", "");
                    else
                        ProcedureAmount.Text = "0";
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
}