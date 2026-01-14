using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class InPatient_DischargeAddUC : System.Web.UI.UserControl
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

                    getdata();
                    getDataView();
                    loadingDropData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server encountered an error";
            MessageLabel.Focus();
        }
    }
    protected void getdata()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                if (id != null)
                {
                    var o = (from a in db.discharge_forms
                             where a.Dischargeid.ToString() == id
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        hideDischargeSec.Visible = true;

                        txtDateGive.Text = Convert.ToDateTime(o.DateDischarged).ToString("yyyy-MM-dd");
                        ddlDoctorName.SelectedValue = Convert.ToString(o.DoctorID);
                        ddlConsentType.SelectedValue = Convert.ToString(o.TypeOfDischarge);
                        hfStaffId.Value = Convert.ToString(o.PatientId);
                        txtSearch.Text = getPatientName(o.PatientId);
                        txtCommentDoctor.Text = o.Comment;
                        txtNumberOfDays.Text = Convert.ToString(o.NumbersOfDayAdmitted);
                        ddlRoomNumber.SelectedValue = Convert.ToString(o.WardRoomID);

                        SubmitButton.Text = "Edit";
                        txtCommentDoctor.Enabled = false;
                        txtNumberOfDays.BackColor = Color.White;
                        txtDateGive.CssClass = "form-control";

                        txtDateGive.Enabled = false;
                        txtDateGive.BackColor = Color.White;
                        txtDateGive.CssClass = "form-control";

                        txtNumberOfDays.Enabled = false;
                        txtNumberOfDays.BackColor = Color.White;
                        txtNumberOfDays.CssClass = "form-control";
                        SubmitButton.CausesValidation = false;
                        SubmitButton.Visible = true;
                    }
                    else
                    {
                        MessageLabel.Text = "Given consent not found.";
                        MessageLabel.Focus();
                    }

                }
            }
            else
            {
                txtDateGive.Text = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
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
        MessageLabel.Text = string.Empty;

        if (SubmitButton.Text == "Submit")
        {
            try
            {
                if (!string.IsNullOrEmpty(hfStaffId.Value))
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        discharge_form lc = new discharge_form();
                        lc.TypeOfDischarge = Convert.ToString(ddlConsentType.SelectedValue);
                        lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                        lc.PatientId = Convert.ToInt32(hfStaffId.Value);
                        lc.Comment = txtCommentDoctor.Text;
                        lc.DoctorID = Convert.ToInt32(ddlDoctorName.SelectedValue);
                        lc.WardRoomID = Convert.ToInt32(ddlRoomNumber.SelectedValue);
                        lc.DateDischarged = Convert.ToDateTime(txtDateGive.Text);
                        lc.NumbersOfDayAdmitted = Convert.ToInt32(txtNumberOfDays.Text);

                        var q = (from w in db.discharge_forms
                                 where w.Dischargeid == lc.Dischargeid
                                 select w).SingleOrDefault();
                        if (q != null)
                        {
                            MessageLabel.Text = "Patient Already Discharged with the same name already exist!";
                            MessageLabel.Focus();
                        }
                        else
                        {
                            MessageLabel.Text = "";
                            db.discharge_forms.InsertOnSubmit(lc);
                            db.SubmitChanges();

                            //go and update audit trail 
                            UserAuditClass u = new UserAuditClass();
                            string fieldname, oldvalue, newvalue;
                            fieldname = oldvalue = newvalue = "";
                            //name & concatinate all the fields here
                            fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                            newvalue = lc.Dischargeid.ToString() + ", " + lc.Patient.FirstName;
                            u.insertAtrail("Ward Category", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                            //audit trail ends here

                            string Message = "Consent record has been saved, you will be redirected to view Ward category page.";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DischargePage.aspx';</script>");
                        }
                    }
                }
                else
                {
                    MessageLabel.Text = "Please search and select a patient from the list of patients displayed.";
                    MessageLabel.Focus();
                }
            }
            catch (Exception s)
            {
                MessageLabel.Text = "Unable to insert " + txtSearch.Text + " Patient discharge record into the database, please try again.";
                MessageLabel.Focus();
            }

        }
        else if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            txtNumberOfDays.Enabled = true;
            txtDateGive.Enabled = true;
            txtDateGive.Enabled = true;
            txtCommentDoctor.Enabled = true;
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                if (!string.IsNullOrEmpty(hfStaffId.Value))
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
                            var lc = (from a in db.discharge_forms
                                      where a.Dischargeid.ToString() == id
                                      select a).SingleOrDefault();
                            var au = (from a in db.discharge_forms
                                      where a.Dischargeid.ToString() == id
                                      select a).SingleOrDefault();

                            string LabCatId = au.Dischargeid.ToString();
                            string LabCatDesc = au.PatientId.ToString();


                            var q = (from w in db.discharge_forms
                                     where w.Dischargeid.ToString() == LabCatDesc
                                     select w).SingleOrDefault();
                            if (q != null)
                            {

                                MessageLabel.Text = "Ward Category with the same name already exist!";
                                MessageLabel.Focus();
                            }
                            else
                            {

                                lc.TypeOfDischarge = Convert.ToString(ddlConsentType.SelectedValue);
                                lc.CreatedDate = DateTime.UtcNow.AddDays(1);
                                lc.PatientId = Convert.ToInt32(hfStaffId.Value);
                                lc.Comment = txtCommentDoctor.Text;
                                lc.WardRoomID = Convert.ToInt16(ddlRoomNumber.SelectedValue);
                                lc.NumbersOfDayAdmitted = Convert.ToInt32(txtNumberOfDays.Text);
                                lc.ModifiedDate = DateTime.UtcNow.AddDays(1);
                                lc.DateDischarged = Convert.ToDateTime(txtDateGive.Text);
                                lc.DoctorID = Convert.ToInt32(ddlDoctorName.SelectedValue);


                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "LaboratoryCategoryId, LaboratoryCategoryDescription";
                                newvalue = lc.Dischargeid.ToString() + ", " + lc.PatientId;
                                oldvalue = LabCatId + ", " + LabCatDesc;
                                u.insertAtrail("Ward Category", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here

                                string Message = "Ward category record has been updated, you will be redirected to view Ward category page.";
                                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DischargePage.aspx';</script>");
                            }
                        }
                    }
                }
                else
                {
                    MessageLabel.Text = "Patient Id not found. Please contact technical team for support.";
                    MessageLabel.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update discharge record for Patient: " + txtSearch.Text + ", please try again.";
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
            var b = (from a in db.discharge_forms
                     join c in db.Patients on a.PatientId equals c.PatientId
                     join d in db.doctors on a.DoctorID equals d.Doctorid
                     join e in db.wardrooms on a.WardRoomID equals e.WardRoomID

                     orderby a.Dischargeid descending
                     select new
                     {
                         a.DateDischarged,
                         a.NumbersOfDayAdmitted,
                         a.Comment,
                         DoctorID = d.FirstName + " " + d.LastName,
                         PatientID = c.FirstName + " " + c.LastName,
                         a.WardRoomID,


                     }).AsEnumerable().Select(p => new
                     {
                         p.PatientID,
                         p.DoctorID,
                         p.Comment,
                         DateDischarged = getDate(p.DateDischarged),
                         p.NumbersOfDayAdmitted,


                     }).ToList();
            if (b.Count() > 0)
            {
                ListViewData.DataSource = b;
                ListViewData.DataBind();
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
                    Response.Redirect("DischargePage.aspx?id=" + id);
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
        var a = (from i in db.doctors
                 select new
                 {
                     i.Doctorid,
                     FullName = i.FirstName + " " + i.LastName,
                 }).ToList();
        if (a != null)
        {
            ddlDoctorName.DataSource = a;
            ddlDoctorName.DataTextField = "FullName";
            ddlDoctorName.DataValueField = "Doctorid";
            ddlDoctorName.DataBind();
            ddlDoctorName.Items.Insert(0, "Select Doctor");
        }

        var c = (from i in db.wardrooms
                 select new
                 {
                     i.WardRoomID,
                     FullName = i.RoomNumber
                 }).ToList();
        if (c != null)
        {
            ddlRoomNumber.DataSource = c;
            ddlRoomNumber.DataTextField = "FullName";
            ddlRoomNumber.DataValueField = "WardRoomID";
            ddlRoomNumber.DataBind();
            ddlRoomNumber.Items.Insert(0, "Select Room");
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
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='DischargePage.aspx';</script>");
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

    protected void txtSearch_TextChanged(object sender, EventArgs e)
    {
        try
        {
            hideDischargeSec.Visible = false;
            SubmitButton.Visible = false;

            string StaffName = Request.Form[txtSearch.UniqueID];

            if (!string.IsNullOrEmpty(hfStaffId.Value))
            {
                hideDischargeSec.Visible = true;
                SubmitButton.Visible = true;
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
}