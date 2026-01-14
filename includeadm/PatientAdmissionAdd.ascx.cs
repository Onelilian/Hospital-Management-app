using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_PatientAdmissionAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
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
                    getDataView();
                    loadingDropData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        //}
        //catch (Exception s)
        //{
        //    MessageLabel.Text = "Server encountered an error";
        //    MessageLabel.Focus();
        //}
    }
    protected void getdata()
    {
        //try
        //{
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                if (id != null)
                {
                    var o = (from a in db.PatientAdmissions
                             where a.AdmissionId.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        txtDateAdmittedx.Text =Convert.ToString(o.AdimissionDate);
                        txtDoctorComment.Text = o.AdmissionRemark;
                        if (o.WardRoomID >0)
                        ddlRoomNumbers.SelectedValue = Convert.ToString(o.WardRoomID);

                        if (string.IsNullOrEmpty(txtSearch.Text))
                        {
                            var pat = (from u in db.Patients
                                       where u.PatientId == o.PatientId
                                       select u).SingleOrDefault();
                            txtSearch.Text = pat.FirstName + " " + pat.LastName;
                            hfStaffId.Value = Convert.ToString(pat.PatientId);
                        }
                        ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorID);

                        SubmitButton.Text = "Edit";
                        txtDoctorComment.Enabled = false;
                        txtDoctorComment.BackColor = Color.White;
                        txtDoctorComment.CssClass = "form-control";

                        txtDoctorComment.Enabled = false;
                        txtDoctorComment.BackColor = Color.White;
                        txtDoctorComment.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Ward category record not found.";
                        MessageLabel.Focus();
                    }

                }
            }
        //}
        //catch (Exception ex)
        //{
        //    MessageLabel.Text = "Unable to contact database server, please try again.";
        //    MessageLabel.Focus();
        //}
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

                    if (string.IsNullOrEmpty(txtSearch.Text))
                    {
                        int PatId = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                        var pat = (from u in db.Patients
                                   where u.PatientId == PatId
                                   select u).SingleOrDefault();

                        PatientAdmission lc = new PatientAdmission();
                        lc.DoctorID = Convert.ToInt32(ddlDoctorName.SelectedValue);
                        lc.CreatedDate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");
                        lc.PatientId = Convert.ToInt32(PatId);
                        lc.AdmissionRemark = txtDoctorComment.Text;
                        lc.AdimissionDate = Convert.ToDateTime(txtDateAdmittedx.Text).Date;
                        lc.WardRoomID = Convert.ToInt32(ddlRoomNumbers.SelectedValue);

                        var q = (from w in db.PatientAdmissions
                                 where w.PatientId == lc.PatientId
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Ward Category with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            MessageLabel.Text = "";
                            db.PatientAdmissions.InsertOnSubmit(lc);
                            db.SubmitChanges();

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
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientAdmissionForm.aspx';</script>");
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
            ddlRoomNumbers.Enabled = true;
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

                        id = (string)this.Page.Request["id"];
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
                            s.ModifiedDate = Convert.ToDateTime(DateTime.UtcNow.AddHours(1)).ToString("yyyy-MM-dd");                           
                            s.WardRoomID = Convert.ToInt32(ddlRoomNumbers.SelectedValue);
                            db.SubmitChanges();

                            //Insert Generate Patient Bill for Admission
                            InsertAdmissionPaymentBillingDetails(s.AdimissionDate,s.AdmissionId,s.PatientVisitRecordId,s.PatientId);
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
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientAdmissionForm.aspx';</script>");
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
    void getDataView()
    {
        try
        {
            var b = (from a in db.PatientAdmissions
                     join c in db.Patients on a.PatientId equals c.PatientId
                     join d in db.Staffs on a.DoctorID equals d.StaffID
                     orderby a.AdmissionId descending
                     select new
                     {
                         a.AdmissionId,
                         a.AdimissionDate,
                         a.AdmissionRemark,
                         DoctorID = d.FirstName + " " + d.LastName,
                         PatientId = c.FirstName + " " + c.LastName,
                         a.WardRoomID
                     }).AsEnumerable().Select(p => new
                     {
                         p.PatientId,
                         p.DoctorID,
                         p.AdmissionId,
                         DateAdmitted=getDate(p.AdimissionDate),
                         p.AdmissionRemark,
                         p.WardRoomID


                     }).ToList();
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                //string Message = "No ward record found, you will be redirected to add ward page.";
                //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='AddWard.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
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
                    Response.Redirect("PatientAdmissionForm.aspx?id=" + id);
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
                     FullName= i.FirstName + " " + i.LastName,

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
                 join f in db.wardcategories on i.WardCategoryID equals f.WardCategoryid
                 select new
                 {
                     i.WardRoomID,
                     FullName = i.RoomNumber + " " + f.WardCategoryDesc,

                 }).ToList();
        if (c != null)
        {
            ddlRoomNumbers.DataSource = c;
            ddlRoomNumbers.DataTextField = "FullName";
            ddlRoomNumbers.DataValueField = "WardRoomID";
            ddlRoomNumbers.DataBind();
            ddlRoomNumbers.Items.Insert(0, "Select Room");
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
                getDataView();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete ward record from the database, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void ListViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getDataView();
    }

    void InsertAdmissionPaymentBillingDetails( DateTime? BillDate, int AdmissionId, int? PatientVisitRecordId, int? PatientId)
    {
        decimal roomAmt = 0;
        int patRoom = Convert.ToInt32(ddlRoomNumbers.SelectedValue);
        var a = (from i in db.wardcategories
                 join b  in db.wardrooms on i.WardCategoryid equals b.WardCategoryID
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
}