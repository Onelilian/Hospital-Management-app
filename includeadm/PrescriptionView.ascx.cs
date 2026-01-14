using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PrescriptionView : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id, edate;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                if (!IsPostBack)
                {

                    getdata();
                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                }

            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            string Message = "Server encountered an error.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
        }
    }
    void getdata()
    {
        try
        {
            ddlPatientCat.Enabled = false;
            ddlPatientCat.CssClass = "form-control";
            ddlPatientCat.BackColor = System.Drawing.Color.White;

            var q = from o in db.Prescriptions
                    join pt in db.Patients on o.PatientId equals pt.PatientId
                    where o.WFStatus == "Dispensed"
                    orderby o.PrescriptionId descending
                    select new
                    {
                        o.PrescriptionId,
                        o.PaymentStatus,
                        o.DrugPrescriptionId,
                        o.Drugs,
                        o.PrescriptionDate,
                        o.PharmacistRemark,
                        o.Quantity,
                        o.PatientVisitRecordId,
                        o.Price,
                        o.Total,
                        DoctorRemark = o.Drugs,//Used Drugs to save the Prescriber's comment
                        DrugDescription = o.Drug.DrugDescription,
                        Sname = o.Staff.StaffCategory.StaffCatDescr + " " + o.Staff.FirstName + " " + o.Staff.LastName,
                        Pname = getPatientName(pt.PatientId),
                    };
            if (q.Count() > 0)
            {
                var myAsc = q.OrderByDescending(p => p.PrescriptionId);

                LVData.DataSource = myAsc;
                LVData.DataBind();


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
                    ddlPatientCat.BackColor = System.Drawing.Color.White;
                }

                var setting = (from k in db.tblSettings
                               select k).Take(1).ToList().SingleOrDefault();

                if (setting.PaymentPattern == "Before Service")
                {
                    for (int u = 0; u <= LVData.Items.Count - 1; u++)
                    {
                        LinkButton Edtt = (LVData.Items[u].FindControl("LinkButton1") as LinkButton);
                        LinkButton Edt = (LVData.Items[u].FindControl("imgBtnEdit") as LinkButton);

                        int prid = Convert.ToInt32(Edt.CommandArgument);

                        var pp = (from i in db.Prescriptions
                                  where i.PrescriptionId == prid
                                  select i).SingleOrDefault();
                        if (pp != null)
                        {
                            if (pp.PaymentStatus == "Not Billed")
                            {
                                Edt.Enabled = true;
                                Edtt.Enabled = true;

                                Edtt.ForeColor = System.Drawing.Color.Red;
                            }
                            else if (pp.PaymentStatus == "Billed")
                            {
                                Edtt.Enabled = true;
                                if (setting.PaymentPattern == "Before Service")
                                    Edt.Enabled = false;
                                else if (setting.PaymentPattern == "After Service")
                                    Edt.Enabled = true;

                                Edtt.ToolTip = "Payment billed and unpaid.";
                            }
                            else if (pp.PaymentStatus == "Paid")
                            {
                                Edtt.Enabled = true;
                                if (setting.PaymentPattern == "Before Service")
                                    Edt.Enabled = false;
                                else if (setting.PaymentPattern == "After Service")
                                    Edt.Enabled = true;

                                Edtt.ForeColor = System.Drawing.Color.Blue;

                                Edtt.ToolTip = "Payment billed and paid.";
                            }

                            if (pp.WFStatus == "Dispensed")
                            {
                                Edtt.Enabled = false;
                                Edt.Enabled = false;

                                Edtt.Font.Underline = false;
                                Edt.Font.Underline = false;
                                Edt.ToolTip = "Drug dispensed.";
                                Edtt.ToolTip = "Payment billed and paid.";
                            }
                        }

                    }
                }
                else if (setting.PaymentPattern == "After Service")
                {
                    for (int u = 0; u <= LVData.Items.Count - 1; u++)
                    {
                        LinkButton Edtt = (LVData.Items[u].FindControl("LinkButton1") as LinkButton);
                        LinkButton Edt = (LVData.Items[u].FindControl("imgBtnEdit") as LinkButton);

                        int prid = Convert.ToInt32(Edt.CommandArgument);

                        var pp = (from i in db.Prescriptions
                                  where i.PrescriptionId == prid
                                  select i).SingleOrDefault();
                        if (pp != null)
                        {
                            if (pp.PaymentStatus == "Not Billed")
                            {
                                Edt.Enabled = true;
                                Edtt.Enabled = true;

                                Edtt.ForeColor = System.Drawing.Color.Red;
                            }
                            else if (pp.PaymentStatus == "Billed")
                            {
                                Edtt.Enabled = true;
                                Edt.Enabled = true;

                                Edtt.ToolTip = "Payment billed and unpaid.";
                            }
                            else if (pp.PaymentStatus == "Paid")
                            {
                                Edtt.Enabled = true;
                                Edt.Enabled = true;

                                Edtt.ForeColor = System.Drawing.Color.Blue;

                                Edtt.ToolTip = "Payment billed and paid.";
                            }

                            if (pp.WFStatus == "Dispensed")
                            {
                                Edtt.Enabled = false;
                                Edt.Enabled = false;

                                Edtt.Font.Underline = false;
                                Edt.Font.Underline = false;
                                Edt.ToolTip = "Drug dispensed.";
                                if (pp.PaymentStatus == "Paid")
                                    Edtt.ToolTip = "Payment billed and paid.";
                                else
                                    Edtt.ToolTip = "Payment billed and unpaid.";
                            }
                        }

                    }
                }

            }
            else
            {
                string Message = "No prescription record found! You will be redirected to add prescription page.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionAdd.aspx';</script>");
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Error loading prescription record, please try again.";
            MessageLabel.Focus();
        }
    }

    protected string getPatientName(int id)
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

    protected void LVData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.

            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteLab(id);

                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("PrescriptionAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
            case ("Edtt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("PrescriptionAdd.aspx?prid=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;
        }
    }
    void deleteLab(int id)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            //edate = Convert.ToDateTime(DateTime.Now).ToString("yyyy-MM-dd");
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];

                var deleteLabDetails = from details in db.Prescriptions
                                       where details.PrescriptionId == (id)
                                       select details;
                foreach (var detail in deleteLabDetails)
                {
                    db.Prescriptions.DeleteOnSubmit(detail);
                }

                //id = (string)this.Page.Request["id"];
                var au = (from i in db.Prescriptions
                          where i.PrescriptionId == id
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

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "PrescriptionId, PrescriptionDate, DrugPrescriptionId, PatientVisitRecordId, DrugId, NoOfPrescription, Drugs, DoctorRemark, PrescribedBy, PharmacistRemark, PatientId, WFStatus, PharmacistId, CollectedDate";
                oldvalue = PrescriptionId + ", " + PrescriptionDate + ", " + DrugPrescriptionId + ", " + PatientVisitRecordId + ", " + DrugId + ", " + NoOfPrescription + ", " + Drugs + ", " + DoctorRemark + ", " + PrescribedBy + ", " + PharmacistRemark + ", " + PatientId + ", " + WFStatus + ", " + PharmacistId + ", " + CollectedDate;
                u.insertAtrail("Prescription", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
                getdata();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete prescription record, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void LVData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        getdata();
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            LVData.DataSource = null;
            LVData.DataBind();

            var r = from o in db.Prescriptions
                    join pt in db.Patients on o.PatientId equals pt.PatientId
                    where o.PatientId == StaffID
                    orderby o.PrescriptionId descending
                    select new
                    {
                        o.PrescriptionId,
                        o.Drugs,
                        o.DrugPrescriptionId,
                        o.PatientVisitRecordId,
                        o.PaymentStatus,
                        o.PrescriptionDate,
                        o.PharmacistRemark,
                        DoctorRemark = o.Drugs,//Used Drugs to save the Prescriber's comment
                        DrugDescription = o.Drug.DrugDescription,
                        Sname = o.Staff.StaffCategory.StaffCatDescr + " " + o.Staff.FirstName + " " + o.Staff.LastName,
                        Pname = getPatientName(pt.PatientId),
                    };
            if (r.Count() > 0)
            {
                var myAsc = r.OrderByDescending(p => p.PrescriptionId);

                LVData.DataSource = myAsc;
                LVData.DataBind();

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
                    ddlPatientCat.BackColor = System.Drawing.Color.White;
                }

                for (int u = 0; u <= LVData.Items.Count - 1; u++)
                {
                    LinkButton Edtt = (LVData.Items[u].FindControl("LinkButton1") as LinkButton);
                    LinkButton Edt = (LVData.Items[u].FindControl("imgBtnEdit") as LinkButton);

                    int prid = Convert.ToInt32(Edt.CommandArgument);

                    var pp = (from i in db.Prescriptions
                              where i.PrescriptionId == prid
                              select i).SingleOrDefault();
                    if (pp != null)
                    {
                        if (pp.PaymentStatus == "Not Billed")
                        {
                            Edt.Enabled = true;
                            Edtt.Enabled = true;

                            Edtt.ForeColor = System.Drawing.Color.Red;
                        }
                        else if (pp.PaymentStatus == "Billed")
                        {
                            Edtt.Enabled = true;
                            Edt.Enabled = false;

                            Edtt.ToolTip = "Payment billed and unpaid.";
                        }
                        else if (pp.PaymentStatus == "Paid")
                        {
                            Edtt.Enabled = false;
                            Edt.Enabled = true;

                            Edtt.ForeColor = System.Drawing.Color.Blue;

                            Edtt.ToolTip = "Payment billed and paid.";
                        }

                        if (pp.WFStatus == "Dispensed")
                        {
                            Edtt.Enabled = false;
                            Edt.Enabled = false;

                            Edtt.Font.Underline = false;
                            Edt.Font.Underline = false;
                            Edt.ToolTip = "Drug dispensed.";
                            Edtt.ToolTip = "Payment billed and paid.";
                        }
                    }

                }
            }

            var q = (from s in db.Patients
                     where s.PatientId == StaffID
                     select s).SingleOrDefault();

            if (q != null)
            {
                //txtname.Text = q.FirstName + " " + q.LastName;
                if (q.Gender == "F")
                {
                    txtGender.Text = "FEMALE";
                }
                else if (q.Gender == "M")
                {
                    txtGender.Text = "MALE";
                }
                txtAge.Text = q.DOB;
                if (q.PatientCategoryId > 0)
                {
                    ddlPatientCat.SelectedValue = Convert.ToString(q.PatientCategoryId);
                }
            }
            else
            {
                MessageLabel.Text = "No prescription record for Patient";
                MessageLabel.Focus();
            }
        }
        catch (Exception)
        {
            // MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            //MessageLabel.Focus();
        }
    }
}

