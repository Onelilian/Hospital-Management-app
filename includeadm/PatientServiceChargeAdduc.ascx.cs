using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
public partial class includeadm_PatientServiceChargeAdduc : System.Web.UI.UserControl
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
                    // txtname.BackColor = System.Drawing.Color.White;
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Unable to load page, you will be redirected to view service charge.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientServiceChargeView.aspx';</script>");
        }
    }

    protected void getData()
    {
        try
        {
            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var n = from a in db.PatientServiceCharges
                        join p in db.Patients on a.PatientID equals p.PatientId
                        where a.PatientServiceChargeID.ToString() == id
                        select new
                        {
                            Name = p.FirstName.ToUpper() + " " + p.LastName.ToUpper(),
                            a.PatientID
                        };
                if (n.Count() > 0)
                {
                    ddlpn.DataSource = n;
                    ddlpn.DataTextField = "Name";
                    ddlpn.DataValueField = "PatientID";
                    ddlpn.DataBind();
                }


            }

            var list = db.ServiceChargeLists.ToList();
            int i = 1;
            int index = list.Count() + i;

            var sc = from a in db.ServiceChargeLists
                     select new
                     {
                         a.ServiceChargeListId,
                         a.ServiceChargeDesc
                     };
            if (sc.Count() > 0)
            {
                ddlchargedesc.DataSource = sc;
                ddlchargedesc.DataTextField = "ServiceChargeDesc";
                ddlchargedesc.DataValueField = "ServiceChargeListId";
                ddlchargedesc.DataBind();
                ddlchargedesc.Items.Insert(0, "Select Service Charge Type");
                ddlchargedesc.Items.Insert(index, "Others");
            }


            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];

                var o = (from a in db.PatientServiceCharges
                         where a.PatientServiceChargeID.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtp.Text = Convert.ToString(o.Price);
                    ddlpn.SelectedValue = Convert.ToString(o.PatientID);
                    if (o.ServiceChargeListID != null && !string.IsNullOrEmpty(o.Description))
                    {
                        ddlchargedesc.SelectedValue = Convert.ToString(o.ServiceChargeListID);
                    }
                    else
                    {
                        txtothercharge.Text = o.Description;
                        // hideDesc.Visible = true;
                    }

                    if (o.PaymentStatus == "Paid")
                    {
                        lblStatus.Style.Add("color", "blue");
                    }
                    else if (o.PaymentStatus == "HMO Cleared")
                    {
                        lblStatus.Style.Add("color", "blue");
                    }

                    SubmitButton.Text = "Edit";
                    txtothercharge.ReadOnly = true;
                    txtothercharge.CssClass = "form-control";
                    txtothercharge.BackColor = Color.White;
                    ddlchargedesc.Enabled = false;
                    ddlchargedesc.CssClass = "form-control";
                    ddlchargedesc.BackColor = Color.White;
                    txtp.ReadOnly = true;
                    txtp.CssClass = "form-control";
                    txtp.BackColor = Color.White;
                    ddlpn.Enabled = false;
                    ddlpn.CssClass = "form-control";
                    ddlpn.BackColor = Color.White;

                    ddlPayStatus.Enabled = false;
                    ddlPayStatus.CssClass = "form-control";
                    ddlPayStatus.BackColor = Color.White;

                    SubmitButton.CausesValidation = false;
                }
                else
                {
                    MessageLabel.Text = "Selected patient service charge record not found!";
                    MessageLabel.Focus();
                }

                //Bind data to upper three textboxes
                var pt = (from a in db.PatientServiceCharges
                          join p in db.Patients on a.PatientID equals p.PatientId
                          where a.PatientServiceChargeID.ToString() == id
                          select new
                          {
                              Name = p.FirstName.ToUpper() + " " + p.LastName.ToUpper(),
                              a.PatientID,
                              p.DOB,
                              p.Gender
                          }).SingleOrDefault();
                if (pt != null)
                {
                    txtAge.Text = pt.DOB;
                    //txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                }
            }

            if (this.Page.Request["PId"] != null && this.Page.Request["PVId"] != null)
            {

                //Bind data to upper three textboxes
                int PId = Convert.ToInt32((string)this.Page.Request["PId"]);
                int PVId = Convert.ToInt32((string)this.Page.Request["PVId"]);
                var pt = (from p in db.Patients
                          where p.PatientId == PId
                          select new
                          {
                              Name = p.FirstName.ToUpper() + " " + p.LastName.ToUpper(),
                              p.PatientId,
                              p.DOB,
                              p.Gender
                          }).SingleOrDefault();
                if (pt != null)
                {
                    txtAge.Text = pt.DOB;
                   // txtname.Text = pt.Name;
                    if (pt.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    else if (pt.Gender == "F")
                    {
                        txtGender.Text = "FEMALE";
                    }
                }

                var pvs = from s in db.PatientVisitRecords
                          where s.PatientId == PId && s.PatientVisitRecordId == PVId
                          orderby s.PatientVisitRecordId descending
                          select new
                          {
                              s.Description,
                              s.PatientVisitRecordId
                          };
                if (pvs.Count() > 0)
                {
                    ddlsc.DataSource = pvs;
                    ddlsc.DataTextField = "Description";
                    ddlsc.DataValueField = "PatientVisitRecordId";
                    ddlsc.DataBind();
                    //ddlsc.Items.Insert(0, "Select Patient's Visitation");
                }

                var n = from p in db.Patients
                        where p.PatientId == PId
                        select new
                        {
                            Name = p.FirstName.ToUpper() + " " + p.LastName.ToUpper(),
                            p.PatientId
                        };
                if (n.Count() > 0)
                {
                    ddlpn.DataSource = n;
                    ddlpn.DataTextField = "Name";
                    ddlpn.DataValueField = "PatientId";
                    ddlpn.DataBind();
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
        try
        {
            if (SubmitButton.Text == "Submit")
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    PatientServiceCharge ps = new PatientServiceCharge();
                    if (ddlchargedesc.SelectedItem.Text == "Others")
                    {
                        if (!string.IsNullOrEmpty(txtothercharge.Text))
                        {
                            ps.Description = txtothercharge.Text;
                        }
                    }
                    else
                    {
                        ps.ServiceChargeListID = Convert.ToInt32(ddlchargedesc.SelectedValue);
                        if (!string.IsNullOrEmpty(txtothercharge.Text))
                        {
                            ps.Description = txtothercharge.Text;
                        }
                        else
                        {
                            ps.Description = ddlchargedesc.SelectedItem.Text;
                        }
                    }
                    ps.PatientID = Convert.ToInt32(ddlpn.SelectedValue);
                    ps.ServiceDate = DateTime.UtcNow.AddHours(1).ToString("yyyy-MM-dd");
                    ps.Price = Convert.ToDecimal(txtp.Text.Trim());
                    if (ddlsc.SelectedValue != "")
                    {
                        ps.PatientVisitRecordID = Convert.ToInt32(ddlsc.SelectedValue);
                    }
                    ps.PaymentStatus = ddlPayStatus.SelectedValue;

                    var au = (from a in db.PatientServiceCharges
                              where a.ServiceDate == ps.ServiceDate
                                  //&& a.PatientVisitRecordId == ps.PatientVisitRecordId
                              && a.PatientID == ps.PatientID
                              && a.Description == ps.Description
                              select a).SingleOrDefault();
                    if (au == null)
                    {
                        db.PatientServiceCharges.InsertOnSubmit(ps);
                        db.SubmitChanges();
                        //go and insert into patientbillstatement table

                        PatientBillStatementDetail d = new PatientBillStatementDetail();
                        d.Amount = ps.Price;
                        d.BillDate = ps.ServiceDate;
                        if (ddlchargedesc.SelectedItem.Text == "Others")
                            d.BillingTypeId = 103;
                        else
                            d.BillingTypeId = 101;
                        d.Description = ps.Description;
                        if (ps.ServiceChargeListID != null)
                            d.ID = ps.ServiceChargeListID;
                        else
                            d.ID = ps.PatientServiceChargeID;
                        if (ddlsc.SelectedValue != "")
                        {
                            d.PatientVisitRecordId = ps.PatientVisitRecordID;
                        }
                        d.PatientId = ps.PatientID;
                        d.CreatedDate = DateTime.Today.ToString("yyyy-MM-dd");

                        var pbill = (from m in db.PatientBillStatementDetails
                                     where m.BillDate == d.BillDate
                                         && m.BillingTypeId == d.BillingTypeId
                                         && m.PatientId == d.PatientId
                                         // && m.PatientVisitRecordId == d.PatientVisitRecordId
                                         && m.ID == d.ID
                                     select m).SingleOrDefault();
                        if (pbill == null)
                        {
                            db.PatientBillStatementDetails.InsertOnSubmit(d);
                            db.SubmitChanges();
                        }
                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientServiceChargeID, PatientVisitRecordID, PatientID, ServiceChargeListID, ServiceDate, Price, Description";
                        newvalue = ps.PatientServiceChargeID.ToString() + ", " + ps.PatientVisitRecordID.ToString() + ", " + ps.PatientID.ToString() + ", " + ps.ServiceChargeList + ", " + ps.ServiceDate + ", " + ps.Price + ", " + ps.Description;
                        u.insertAtrail("PatientServiceCharge", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        MessageLabel.Text = "Record is saved.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientServiceChargeView.aspx';</script>");
                    }
                }

            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                txtothercharge.ReadOnly = false;
                ddlchargedesc.Enabled = true;
                txtp.ReadOnly = false;
                ddlpn.Enabled = true;
                SubmitButton.CausesValidation = true;
            }
            else if (SubmitButton.Text == "Save")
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
                        var ps = (from a in db.PatientServiceCharges
                                  where a.PatientServiceChargeID.ToString() == id
                                  select a).SingleOrDefault();

                        var au = (from a in db.PatientServiceCharges
                                  where a.PatientServiceChargeID.ToString() == id
                                  select a).SingleOrDefault();

                        string PatientServiceChargeID = au.PatientServiceChargeID.ToString();
                        //string PatientVisitRecordID = au.PatientVisitRecordID.ToString();
                        string PatientID = au.PatientID.ToString();
                        string ServiceChargeListID = au.ServiceChargeListID.ToString();
                        string ServiceDate = au.ServiceDate;
                        string Price = au.Price.ToString();
                        string Description = au.Description;

                        if (ddlchargedesc.SelectedItem.Text == "Others")
                        {
                            ps.Description = txtothercharge.Text;
                        }
                        else
                        {
                            ps.ServiceChargeListID = Convert.ToInt32(ddlchargedesc.SelectedValue);
                            if (!string.IsNullOrEmpty(txtothercharge.Text))
                            {
                                ps.Description = txtothercharge.Text;
                            }
                        }
                        ps.PatientID = Convert.ToInt32(ddlpn.SelectedValue);
                        ps.ServiceDate = DateTime.Now.ToString("yyyy-MM-dd");
                        ps.Price = Convert.ToDecimal(txtp.Text);
                        ps.PaymentStatus = ddlPayStatus.SelectedValue;

                        db.SubmitChanges();

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "PatientServiceChargeID, PatientVisitRecordID, PatientID, ServiceChargeListID, ServiceDate, Price, Description";
                        newvalue = ps.PatientServiceChargeID.ToString() + ", " + ps.PatientVisitRecordID.ToString() + ", " + ps.PatientID.ToString() + ", " + ps.ServiceChargeList + ", " + ps.ServiceDate + ", " + ps.Price + ", " + ps.Description;
                        oldvalue = PatientServiceChargeID + ", " + null + ", " + PatientID + ", " + ServiceChargeListID + ", " + ServiceDate + ", " + Price + ", " + Description;
                        u.insertAtrail("PatientServiceCharge", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                        //audit trail ends here

                        MessageLabel.Text = "Record has been updated.";
                        string Message = MessageLabel.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientServiceChargeView.aspx';</script>");
                    }

                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to insert service charge record.";
            MessageLabel.Focus();
        }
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
                        Name = s.FirstName.ToUpper() + " " + s.LastName.ToUpper(),
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlpn.DataSource = c;
                ddlpn.DataTextField = "Name";
                ddlpn.DataValueField = "PatientId";
                ddlpn.DataBind();

                MessageLabel.Text = "";

                //Bind data to upper three textboxes
                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                   // txtname.Text = q.FirstName.ToUpper() + " " + q.LastName.ToUpper();
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;

                    var pvs = from s in db.PatientVisitRecords
                              where s.PatientId == StaffID
                              orderby s.PatientVisitRecordId descending
                              select new
                              {
                                  s.Description,
                                  s.PatientVisitRecordId
                              };
                    if (pvs.Count() > 0)
                    {
                        ddlsc.DataSource = pvs;
                        ddlsc.DataTextField = "Description";
                        ddlsc.DataValueField = "PatientVisitRecordId";
                        ddlsc.DataBind();
                        //ddlsc.Items.Insert(0, "Select Patient's Visitation");
                    }
                }
            }
            else
            {
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }
    }
    protected void ddlchargedesc_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlchargedesc.SelectedItem.Text != "Others" && ddlchargedesc.SelectedItem.Text != "Select Service Charge Type")
            {
                var sc = (from i in db.ServiceChargeLists
                          where i.ServiceChargeListId == Convert.ToInt32(ddlchargedesc.SelectedValue)
                          select i).SingleOrDefault();
                if (sc != null)
                {
                    txtp.Text = Convert.ToString(sc.ServiceChargeAmount);
                }
            }
            else if (ddlchargedesc.SelectedItem.Text == "Others")
            {
                //hideDesc.Visible = true;
            }
        }
        catch (Exception ex)
        {

        }
    }
}