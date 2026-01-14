using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class PatientAdmissionAdduc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, StaffId;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                if (!IsPostBack)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];
                    StaffId = CookieValue.Values["StaffId"];

                    getPrevAdmsnData();
                    getdata();
                    loadingDropData();
                }

            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error";
            MessageLabel.Focus();
        }
    }

    protected void getPrevAdmsnData()
    {
        lvSameAdmssnPrevTreatmentComment.DataSource = null;
        lvSameAdmssnPrevTreatmentComment.DataBind();
        hidePrevTreatmentComment.Visible = false;

        if (Page.Request["Id"] != null)
        {
            int admId = Convert.ToInt32(Page.Request["Id"]);

            var prevTreatment = (from i in db.tblAdmissionTreatments
                                 where i.AdmissionId == admId
                                 orderby i.AdmissionTreatmentId ascending
                                 select new
                                 {
                                     i.AdmissionTreatmentId,
                                     TreatmentDate = getDate(i.TreatmentDate),
                                     i.TreatmentDescription,
                                     i.WardRoundObservation
                                 }).ToList();

            if (prevTreatment.Count() > 0)
            {
                lvSameAdmssnPrevTreatmentComment.DataSource = prevTreatment;
                lvSameAdmssnPrevTreatmentComment.DataBind();
                hidePrevTreatmentComment.Visible = true;
            }
        }
    }

    protected void getdata()
    {
        try
        {
            if (this.Page.Request["Id"] != null)
            {
                id = this.Page.Request["Id"];

                if (id != null)
                {
                    var o = (from a in db.PatientAdmissions
                             where a.AdmissionId == Convert.ToInt32(id)
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtDateAdmittedx.Text = Convert.ToDateTime(o.AdimissionDate).ToString("yyyy-MM-dd");
                        txtDoctorComment.Text = o.AdmissionRemark;
                        if (o.WardRoomID > 0)
                            ddlRoomName.SelectedValue = Convert.ToString(o.WardRoomID);

                        if (string.IsNullOrEmpty(txtSearch.Text))
                        {
                            var pat = (from u in db.Patients
                                       where u.PatientId == o.PatientId
                                       select u).SingleOrDefault();
                            txtSearch.Text = pat.FirstName + " " + pat.LastName;
                            lblPatientName.InnerText = txtSearch.Text.ToUpper() + "_" + pat.ReferenceCardNumber;
                            hfSearchId.Value = Convert.ToString(pat.PatientId);
                        }

                        ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorID);

                        SubmitButton.Text = "Edit";

                        txtDoctorComment.Enabled = false;
                        txtDoctorComment.BackColor = Color.White;
                        txtDoctorComment.CssClass = "form-control";

                        txtWardRoundObserv.Enabled = false;
                        txtWardRoundObserv.BackColor = Color.White;
                        txtWardRoundObserv.CssClass = "form-control";

                        SubmitButton.CausesValidation = false;

                        if (this.Page.Request["trtId"] != null)
                        {
                            int admsTrtId = Convert.ToInt32(Page.Request["trtId"]);

                            var chkTr = (from w in db.tblAdmissionTreatments
                                         where w.AdmissionTreatmentId == admsTrtId
                                         select w).SingleOrDefault();

                            if (chkTr != null)
                            {
                                if (!string.IsNullOrEmpty(chkTr.TreatmentDescription))
                                    txtDoctorComment.Text = chkTr.TreatmentDescription;
                                if (!string.IsNullOrEmpty(chkTr.WardRoundObservation))
                                    txtWardRoundObserv.Text = chkTr.WardRoundObservation;
                            }
                        }
                    }
                    else
                    {
                        MessageLabel.Text = "Ward category record not found.";
                        MessageLabel.Focus();
                    }

                    //Inserting a new admission treatment record but coming from view page.
                    if (lvSameAdmssnPrevTreatmentComment.Items.Count() > 0 && Page.Request["trtId"] == null)
                    {
                        txtDoctorComment.Text = string.Empty;
                        txtWardRoundObserv.Text = string.Empty;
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
                    StaffId = CookieValue.Values["StaffId"];

                    if (string.IsNullOrEmpty(txtSearch.Text))
                    {
                        int PatId = Convert.ToInt32(Request.Form[hfSearchId.UniqueID]);

                        var pat = (from u in db.Patients
                                   where u.PatientId == PatId
                                   select u).SingleOrDefault();

                        PatientAdmission lc = new PatientAdmission();
                        lc.DoctorID = Convert.ToInt32(StaffId);
                        lc.CreatedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                        lc.PatientId = Convert.ToInt32(hfSearchId.Value);
                        lc.AdmissionRemark = txtDoctorComment.Text;
                        lc.AdimissionDate = DateTime.UtcNow.AddHours(1).Date;
                        if (lc.WardRoomID > 0)
                        {
                            lc.WardRoomID = Convert.ToInt32(ddlRoomName.SelectedValue);
                            lc.AdmissionStatus = "Admitted";
                        }
                        else
                            lc.AdmissionStatus = "Waiting for Admission";

                        var q = (from w in db.PatientAdmissions
                                 where w.PatientId == lc.PatientId
                                 && w.PatientVisitRecordId == lc.PatientVisitRecordId
                                 && w.AdimissionDate == lc.AdimissionDate
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Patient admission record already exist for the selected date";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            MessageLabel.Text = "";

                            //Insert into tblAdmissionTreatment.
                            var chkAdms = (from w in db.PatientAdmissions
                                           where w.AdmissionRemark == txtDoctorComment.Text.Trim()
                                           && w.AdimissionDate == lc.AdimissionDate
                                           select w).SingleOrDefault();
                            if (chkAdms == null)
                            {
                                db.PatientAdmissions.InsertOnSubmit(lc);
                                db.SubmitChanges();
                            }

                            DateTime currDate = DateTime.UtcNow.AddHours(1).Date;
                            int admsnId = lc.AdmissionId;

                            //Insert into tblAdmissionTreatment.
                            var chk = (from w in db.tblAdmissionTreatments
                                       where w.AdmissionId == admsnId
                                       && w.TreatmentDescription == txtDoctorComment.Text.Trim()
                                       && w.CreatedDate == currDate
                                       select w).SingleOrDefault();

                            if (chk == null)
                            {
                                tblAdmissionTreatment tm = new tblAdmissionTreatment();
                                tm.AdmissionId = admsnId;
                                tm.TreatmentDate = currDate;
                                if (!string.IsNullOrEmpty(txtDoctorComment.Text))
                                    tm.TreatmentDescription = txtDoctorComment.Text.Trim();
                                if (!string.IsNullOrEmpty(txtWardRoundObserv.Text))
                                    tm.WardRoundObservation = txtWardRoundObserv.Text.Trim();
                                tm.CreatedBy = Convert.ToInt32(StaffId);
                                tm.CreatedDate = currDate;

                                db.tblAdmissionTreatments.InsertOnSubmit(tm);
                                db.SubmitChanges();
                            }

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.AdmissionId.ToString() + ", " + lc.AdmissionRemark;
                            u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            string Message = "Patient record has been saved, you will be redirected to view patient page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/PatientAdmissionView.aspx';</script>");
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
            txtDoctorComment.Enabled = true;
            txtWardRoundObserv.Enabled = true;
            ddlRoomName.Enabled = true;
            txtDateAdmittedx.Enabled = true;
            SubmitButton.CausesValidation = false;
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

                        id = (string)Page.Request["id"];
                        int admsnId = 0;
                        if (!string.IsNullOrEmpty(Page.Request["id"]))
                            admsnId = Convert.ToInt32(Page.Request["id"]);

                        var s = (from a in db.PatientAdmissions
                                 where a.AdmissionId.ToString() == id
                                 select a).SingleOrDefault();
                        var au = (from a in db.PatientAdmissions
                                  where a.AdmissionId.ToString() == id
                                  select a).SingleOrDefault();

                        string LabCatId = au.AdmissionId.ToString();
                        string LabCatDesc = au.PatientId.ToString();

                        var q = (from w in db.PatientAdmissions
                                 where w.AdmissionId.ToString() == id
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            if (!string.IsNullOrEmpty(txtDoctorComment.Text))
                                s.AdmissionRemark = txtDoctorComment.Text;
                            s.ModifiedDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                            s.WardRoomID = Convert.ToInt32(ddlRoomName.SelectedValue);
                            if (s.AdmissionStatus == "Waiting for Admission")
                                s.AdmissionStatus = "Admitted";

                            db.SubmitChanges();

                            DateTime currDate = DateTime.UtcNow.AddHours(1).Date;

                            //Check if trtId was pass as request to browser. If yes, existing treatment was being mod. so update instead of inserting into tblAdmissionTreatment table.
                            if (Page.Request["trtId"] != null)
                            {
                                int admsTrtId = Convert.ToInt32(Page.Request["trtId"]);
                                var chkTr = (from w in db.tblAdmissionTreatments
                                             where w.AdmissionTreatmentId == admsTrtId
                                             select w).SingleOrDefault();

                                if (chkTr != null)
                                {
                                    if (!string.IsNullOrEmpty(txtDoctorComment.Text))
                                        chkTr.TreatmentDescription = txtDoctorComment.Text.Trim();
                                    if (!string.IsNullOrEmpty(txtWardRoundObserv.Text))
                                        chkTr.WardRoundObservation = txtWardRoundObserv.Text.Trim();
                                    chkTr.ModifiedBy = Convert.ToInt32(StaffId);
                                    chkTr.ModifiedDate = currDate;
                                    db.SubmitChanges();
                                }
                            }
                            else
                            {
                                //Insert into tblAdmissionTreatment.
                                var chk = (from w in db.tblAdmissionTreatments
                                           where w.AdmissionId == admsnId
                                           && w.TreatmentDescription == txtDoctorComment.Text.Trim()
                                           && w.CreatedDate == currDate
                                           select w).SingleOrDefault();

                                if (chk == null)
                                {
                                    tblAdmissionTreatment tm = new tblAdmissionTreatment();
                                    tm.AdmissionId = admsnId;
                                    tm.TreatmentDate = currDate;
                                    if (!string.IsNullOrEmpty(txtDoctorComment.Text))
                                        tm.TreatmentDescription = txtDoctorComment.Text.Trim();
                                    if (!string.IsNullOrEmpty(txtWardRoundObserv.Text))
                                        tm.WardRoundObservation = txtWardRoundObserv.Text.Trim();
                                    tm.CreatedBy = Convert.ToInt32(StaffId);
                                    tm.CreatedDate = currDate;

                                    db.tblAdmissionTreatments.InsertOnSubmit(tm);
                                    db.SubmitChanges();
                                }
                            }

                            //Insert Generate Patient Bill for Admission
                            InsertAdmissionPaymentBillingDetails(s.AdimissionDate, s.AdmissionId, s.PatientVisitRecordId, s.PatientId);
                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = s.AdmissionId.ToString() + ", " + s.PatientId;
                            oldvalue = LabCatId + ", " + LabCatDesc;
                            u.insertAtrail("Ward Category", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                            //audit trail ends here

                            string Message = "Patient record has been updated, you will be redirected to view Patient Admission page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/PatientAdmissionView.aspx';</script>");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update Patient record with " + txtDoctorComment.Text + ", please try again.";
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

    protected string getWardName(int? WardId)
    {
        string wardName = string.Empty;

        var wrd = (from i in db.wardrooms
                   where i.WardRoomID == WardId
                   select i).SingleOrDefault();

        if (wrd != null)
        {
            var wrdCat = (from i in db.wardcategories
                          where i.WardCategoryid == wrd.WardCategoryID
                          select i).SingleOrDefault();

            if (wrdCat != null)
                wardName = wrd.RoomNumber + " " + wrdCat.WardCategoryDesc;
        }

        return wardName;
    }

    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
        {
            switch (e.CommandName)
            {
                //==== This case will fire when link button placed
                //==== inside Listview having command name "Delte" is clicked.

                case ("Del"):
                    //==== Getting id of the selelected record(We have passed on link button's command argument property).
                    int id = Convert.ToInt32(e.CommandArgument);
                    //==== Call delete method and pass id as argument.
                    deleteEmployee(id);

                    break;

                //==== This case will fire when link button placed
                //==== inside ListView having command name "Edt" is clicked.
                case ("Edt"):
                    //==== Getting id of the selelected record(We have passed on link button's command argument property).
                    id = Convert.ToInt32(e.CommandArgument);
                    Response.Redirect("/bcu/PatientAdmissionForm.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    void loadingDropData()
    {
        var a = (from i in db.Staffs
                 where i.StaffCatID == 1
                 select new
                 {
                     i.StaffID,
                     FullName = i.FirstName + " " + i.LastName,

                 }).ToList();
        if (a != null)
        {
            ddlDoctorName.DataSource = a;
            ddlDoctorName.DataTextField = "FullName";
            ddlDoctorName.DataValueField = "StaffID";
            ddlDoctorName.DataBind();
            ddlDoctorName.Items.Insert(0, "Select Doctor");
        }

        var c = (from i in db.wardrooms
                     //join f in db.wardcategories on i.WardCategoryID equals f.WardCategoryid
                 select new
                 {
                     i.WardRoomID,
                     FullName = i.RoomNumber
                 }).ToList();
        if (c != null)
        {
            ddlRoomName.DataSource = c;
            ddlRoomName.DataTextField = "FullName";
            ddlRoomName.DataValueField = "WardRoomID";
            ddlRoomName.DataBind();
            ddlRoomName.Items.Insert(0, "Select Room");
        }
    }
    void deleteEmployee(int id)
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

                var deleteWard = from details in db.wardcategories
                                 where details.WardCategoryid == (id)
                                 select details;
                foreach (var detail in deleteWard)
                {
                    db.wardcategories.DeleteOnSubmit(detail);
                }

                var au = (from y in db.wardcategories
                          where y.WardCategoryid == id
                          select y).SingleOrDefault();

                string WardId = au.WardCategoryid.ToString();
                string WardName = au.WardCategoryDesc;

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "WardId, WardName";
                oldvalue = WardId + ", " + WardName;
                u.insertAtrail("Ward", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ViewWard.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete ward record from the database, please try again.";
            MessageLabel.Focus();
        }
    }

    void InsertAdmissionPaymentBillingDetails(DateTime? BillDate, int AdmissionId, int? PatientVisitRecordId, int? PatientId)
    {
        decimal roomAmt = 0;
        int patRoom = Convert.ToInt32(ddlRoomName.SelectedValue);
        var a = (from i in db.wardcategories
                 join b in db.wardrooms on i.WardCategoryid equals b.WardCategoryID
                 where b.WardRoomID == patRoom
                 select i).SingleOrDefault();
        if (a != null)
        {
            roomAmt = Convert.ToDecimal(a.WardAmount);
        }
        string billDesc = "";
        var bill = (from i in db.BillingTypes
                    where i.BillingTypeId == 107
                    select i).SingleOrDefault();
        if (bill != null)
        {
            billDesc = bill.BillingTypeDesc;
        }

        //go and insert into patientbillstatement table
        PatientBillStatementDetail d = new PatientBillStatementDetail();
        d.Amount = Convert.ToDecimal(roomAmt);
        d.BillDate = Convert.ToDateTime(BillDate).ToString("yyyy-MM-dd");
        d.BillingTypeId = 107;
        d.Description = Convert.ToString(billDesc);
        d.ID = Convert.ToInt32(AdmissionId);
        d.PatientVisitRecordId = PatientVisitRecordId;
        d.PatientId = PatientId;
        d.CreatedBy = EmployeeNumber;
        d.CreatedDate = Convert.ToDateTime(BillDate).ToString("yyyy-MM-dd");
        d.PaymentStatus = "Billed";

        db.PatientBillStatementDetails.InsertOnSubmit(d);
        db.SubmitChanges();
    }

    void UpdateAdmissionDetails(int? PatientVisitRecordId, int? PatientId)
    {
        var admit = (from i in db.PatientInWaits
                     where i.PatientID == PatientId
                     && i.PatientVisitRecordId == PatientVisitRecordId
                     && i.Status == "Waiting for Admission"
                     select i).ToList().SingleOrDefault();
        if (admit != null)
        {
            admit.Status = "Admission Room Assigned";
            db.SubmitChanges();
        }
    }

    protected void lvSameAdmssnPrevTreatmentComment_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                int id = Convert.ToInt32(e.CommandArgument);
                if (Page.Request["Id"] != null)
                {
                    int admsnId = Convert.ToInt32(Page.Request["Id"]);
                    Response.Redirect("PatientAdmissionForm.aspx?Id=" + admsnId + "&trtId=" + id);
                }
                break;
        }
    }
}