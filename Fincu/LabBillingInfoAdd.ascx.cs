using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_LabBillingInfoAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, edate, staffCat;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {
        //try
        //{
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            if (CookieValue != null)
            {
                EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                sname = CookieValue.Values["sname"];
                RoleDesc = CookieValue.Values["Rolename"];
                RoleId = CookieValue.Values["RoleId"];
                staffCat = CookieValue.Values["StaffCatDescr"];
                staffID = CookieValue.Values["StaffId"];
                StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);
                if (!IsPostBack)
                {
                    getData();
                ddlPatientCat.CssClass = "form-control";
                ddlPatientCat.BackColor = System.Drawing.Color.White; 
            }
            }
            else
            {
                Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
            }
        //}
        //catch (Exception s)
        //{
        //    string Message = "Server error. You will be redirected to view prescription page.";
        //    //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
        //}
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

    //For edit
    protected void getData()
    {
        if (this.Page.Request["Pid"] != null)
        {
            int Pid = Convert.ToInt32(Page.Request["Pid"]);
            string ReqDate = this.Page.Request["Reqdate"];

            SubmitButton.Text = "Edit";
            SubmitButton.CausesValidation = true;
            cloth.Visible = true;           

                    //Bind data to upper text boxes
                var pa = from s in db.Patients
                             where s.PatientId == Pid
                             select new
                             {
                                 Name = getPatientName(s.PatientId),
                                 s.PatientId
                             };
                    if (pa.Count() > 0)
                    {
                        ddlpatient.DataSource = pa;
                        ddlpatient.DataTextField = "Name";
                        ddlpatient.DataValueField = "PatientId";
                        ddlpatient.DataBind();
                    }

                    var pat = from aa in db.PatientTypes
                              join pt in db.Patients on aa.PatientTypeID equals pt.PatientTypeId
                              where aa.PatientTypeID == Convert.ToInt32(aa.PatientTypeID)
                              && pt.PatientId == Pid
                              select new
                              {
                                  Name = aa.TypeDescription,
                                  aa.PatientTypeID
                              };
                    if (pat.Count() > 0)
                    {
                        ddlPatientType.DataSource = pat;
                        ddlPatientType.DataTextField = "Name";
                        ddlPatientType.DataValueField = "PatientTypeID";
                        ddlPatientType.DataBind();
                    }

                    var cat = from j in db.PatientCategories
                              join pt in db.Patients on j.PatientCatId equals pt.PatientCategoryId
                              where j.PatientCatId == Convert.ToInt32(j.PatientCatId) && pt.PatientId == Pid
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
                    else
                    {
                        ddlPatientCat.Enabled = false;
                        ddlPatientCat.CssClass = "form-control";
                        ddlPatientCat.BackColor = System.Drawing.Color.White;
                    }
                    
            var pvs = from s in db.PatientVisitRecords
                             where s.PatientId == Pid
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
                    }
            
                    var c = (from i in db.LabBillingForms
                            where i.PatientId ==  Convert.ToInt32(Pid) 
                             && i.CreatedDate == Convert.ToDateTime(ReqDate.Trim()).ToString("yyyy-MM-dd")
                           // && i.PatientVisitRecordId == Convert.ToInt32(ddlsc.SelectedValue)
                            select new
                            {                                
                                quantity = i.Qty,
                                Price = i.Price,
                                Total = i.Total,
                                LabBillingFormId = i.LabBillingFormId,
                                i.InvestigationDesc
                            }).Distinct();
                    if (c.Count() > 0)
                    {
                        gvPrescription.DataSource = c;
                        gvPrescription.DataBind();

                        for (int u = 0; u <= gvPrescription.Items.Count - 1; u++)
                        {
                            HiddenField RowId = (gvPrescription.Items[u].FindControl("RowId") as HiddenField);
                            TextBox txtInV = (gvPrescription.Items[u].FindControl("txtInV") as TextBox);
                            TextBox txtQuantity = (gvPrescription.Items[u].FindControl("txtQuantity") as TextBox);
                            Label lblTotal = (gvPrescription.Items[u].FindControl("lblTotal") as Label);
                            TextBox txtUPrice = (gvPrescription.Items[u].FindControl("txtUPrice") as TextBox);

                            int rowidx = Convert.ToInt32(RowId.Value);
                            
                            var pd = (from i in db.LabBillingForms
                                      where i.LabBillingFormId == rowidx
                                      select i).SingleOrDefault();
                            if (pd != null)
                            {
                                txtInV.Text = pd.InvestigationDesc;
                                txtQuantity.Text = Convert.ToString(pd.Qty);
                                lblTotal.Text = Convert.ToString(pd.Total);
                                txtUPrice.Text = Convert.ToString(pd.Price);

                                ddlsc.SelectedValue = Convert.ToString(pd.PatientVisitRecordId);
                            }
                        }
                    }
                }           
        
    }

    //setting visiting record
    protected string getvisitRec()
    {
        string visitRec = "";
        var st = (from w in db.Patients
                  where w.PatientId.ToString() == ddlpatient.SelectedValue
                  select w).SingleOrDefault();
        if (st != null)
        {
            string date1 = DateTime.Now.ToString("yyyy-MM-dd");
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


    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            SubmitButton.CausesValidation = true;
        }
        else if (SubmitButton.Text == "Save")
        {
            try
            {
                if (this.Page.Request["Pid"] != null)
                {
                    int Pid = Convert.ToInt32(Page.Request["Pid"]);
                    string ReqDate = this.Page.Request["Reqdate"];
                    int i = 1, count = 0;
                    for (int u = 0; u <= gvPrescription.Items.Count - 1; u++)
                    {
                        HiddenField RowId = (gvPrescription.Items[u].FindControl("RowId") as HiddenField);
                        TextBox txtInV = (gvPrescription.Items[u].FindControl("txtInV") as TextBox);
                        TextBox txtQuantity = (gvPrescription.Items[u].FindControl("txtQuantity") as TextBox);
                        Label lblTotal = (gvPrescription.Items[u].FindControl("lblTotal") as Label);
                        TextBox txtUPrice = (gvPrescription.Items[u].FindControl("txtUPrice") as TextBox);

                        int rowidx = Convert.ToInt32(RowId.Value);

                        var pd = (from x in db.LabBillingForms
                                  where x.LabBillingFormId == rowidx
                                  select x).SingleOrDefault();
                        if (pd != null)
                        {
                            pd.Price = Convert.ToDecimal(txtUPrice.Text);
                            pd.Total = Convert.ToDecimal(lblTotal.Text);
                            pd.Qty = Convert.ToInt32(txtQuantity.Text);
                            pd.Remarks = txtRemark.Text;
                            pd.PatientVisitRecordId = Convert.ToInt32(ddlsc.SelectedValue);                       

                            //Compare if the visting record matches with the getVisitrecord function
                            var t = (from w in db.PatientVisitRecords
                                     where w.Description == getvisitRec() 
                                     && w.PatientId == Convert.ToInt32(ddlpatient.SelectedValue)
                                     select w).SingleOrDefault();

                            if (t != null)
                            {
                               // pd.PatientVisitRecordId = t.PatientVisitRecordId;
                            }
                            db.SubmitChanges();


                            string id = pd.LabTestRequestId.ToString();

                            var labreq = (from a in db.LabTestRequests
                                          where a.LabTestRequestId == pd.LabTestRequestId
                                              //&& a.PatientVisitRecordId == pd.PatientVisitRecordId
                                          select a).SingleOrDefault();

                            var billing = (from h in db.PatientBillStatementDetails
                                           where h.BillingTypeId == 100
                                               && h.ID == Convert.ToInt32(id)
                                               && h.PatientId == pd.PatientId 
                                               //&& h.PatientVisitRecordId == pd.PatientVisitRecordId
                                           select h).SingleOrDefault();
                            if (billing == null)
                            {
                                //go and insert into patientbillstatement table
                                PatientBillStatementDetail d = new PatientBillStatementDetail();
                                d.Amount = pd.Total;
                                d.BillDate = pd.CreatedDate;
                                d.BillingTypeId = 100;
                                if (labreq != null)
                                {
                                    d.Description = Convert.ToString(labreq.SpecimenDescr);
                                }
                                d.ID = Convert.ToInt32(id);
                                d.PatientVisitRecordId = pd.PatientVisitRecordId;
                                d.PatientId = pd.PatientId;
                                d.CreatedBy = EmployeeNumber;
                                d.CreatedDate = Convert.ToDateTime(ReqDate.Trim()).ToString("yyyy-MM-dd");

                                db.PatientBillStatementDetails.InsertOnSubmit(d);
                                db.SubmitChanges();
                            }
                            else
                            {
                                billing.Amount = pd.Total;
                                if (labreq != null)
                                {
                                    billing.Description = Convert.ToString(labreq.SpecimenDescr);
                                }
                                billing.PatientVisitRecordId = pd.PatientVisitRecordId;

                                db.SubmitChanges();
                            }

                            i = ++i;
                        }

                    }
                    int icount = i - 1;
                    MessageLabel.Text = ddlpatient.SelectedItem.Text + " Laboratory Billing record(s) successfully updated. Billing Statement has been generated for the patient. Number of rows affected are: " + icount.ToString();
                    string Message = MessageLabel.Text;
                    if (i >= count)
                    {
                        string url = "PatientBillStatementDetailsView.aspx";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='" + url + "';</script>");
                    }


                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to update payment record.";
                MessageLabel.Focus();
            }
        }

    }

    protected void gvPrescription_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {
           
        }
        catch (Exception s)
        {
            //
        }
    }

    protected void txtUPrice_TextChanged(object sender, EventArgs e)
    {
        foreach (ListViewItem gv in gvPrescription.Items)
        {
            TextBox txtUPrice = (TextBox)sender;
            ListViewItem row = (ListViewItem)txtUPrice.NamingContainer;
            Label lblTotal = (Label)row.FindControl("lblTotal");
            TextBox txtQuantity = (TextBox)row.FindControl("txtQuantity");
            if (!string.IsNullOrEmpty(txtQuantity.Text) && !string.IsNullOrEmpty(txtUPrice.Text))
            {
                int qty = Convert.ToInt32(txtQuantity.Text);

                decimal uPrice = 0, tot = 0;
                uPrice = Convert.ToDecimal(txtUPrice.Text);
                tot = qty * uPrice;

                lblTotal.Text = Convert.ToString(tot);
            }
        }
    }
}