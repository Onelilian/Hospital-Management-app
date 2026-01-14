using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientNewPage : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat, RelativePatientName;
    private int StaffCatID, RelativePatientID;
    private DateTime patDOB, currDate;

    protected void Page_Load(object sender, EventArgs e)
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
            }
            if(!IsPostBack)
            {
                getData();
            }
        }
        catch (Exception ex)
        {

        }
    }

    protected void getData()
    {
        try
        {
            txtYears.BackColor = System.Drawing.Color.White;
            txtMonths.BackColor = System.Drawing.Color.White;
            txtDays.BackColor = System.Drawing.Color.White;
                       

            var pac = (from i in db.PatientCategories
                       where i.Description == "TPA/HMO"
                      orderby i.PatientCatId ascending
                      select new
                      {
                          i.PatientCatId,
                          i.Description
                      });
            if (pac.Count() > 0)
            {
                ddlPatCategory.DataSource = pac;
                ddlPatCategory.DataTextField = "Description";
                ddlPatCategory.DataValueField = "PatientCatId";
                ddlPatCategory.DataBind();
                ddlPatCategory.Items.Insert(0, "Select Patient Category to Begin");
            }

            var sc = (from i in db.SchemePriceCategories
                      orderby i.SchemePriceCategoryId ascending
                      select new
                      {
                          i.SchemePriceCategoryId,
                          i.SchemeName
                      });
            if(sc.Count() > 0)
            {
                ddlScheme.DataSource = sc;
                ddlScheme.DataTextField = "SchemeName";
                ddlScheme.DataValueField = "SchemePriceCategoryId";
                ddlScheme.DataBind();
                ddlScheme.Items.Insert(0, "Select Scheme");
            }

             var hmo = (from i in db.HMOs
                      orderby i.HMOID ascending
                      select new
                      {
                          i.HMOID,
                          i.HMOName
                      });
             if (hmo.Count() > 0)
            {
                ddlHMO.DataSource = hmo;
                ddlHMO.DataTextField = "HMOName";
                ddlHMO.DataValueField = "HMOID";
                ddlHMO.DataBind();
                ddlHMO.Items.Insert(0, "Select HMO");
            }

            

            var pt = (from i in db.PatientTypes
                      orderby i.PatientTypeID ascending
                      select new
                      {
                          i.PatientTypeID,
                          i.TypeDescription
                      });
            if (pt.Count() > 0)
            {
                ddlPatientType.DataSource = pt;
                ddlPatientType.DataTextField = "TypeDescription";
                ddlPatientType.DataValueField = "PatientTypeID";
                ddlPatientType.DataBind();
                ddlPatientType.Items.Insert(0, "Select Patient Type");
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                var o = (from a in db.Patients
                         where a.PatientId.ToString() == id
                         select a).SingleOrDefault();
                if (o != null)
                {
                    txtFirstName.Text = o.FirstName;
                    txtLastName.Text = o.LastName;
                    txtPhoneNo.Text = o.Mobile;
                    ddlReligion.SelectedValue = o.Religion;
                    txtRefNo.Text = o.ReferenceCardNumber;
                    txtIDProof.Text = o.IDProof;
                    txtUHIDNo.Text = o.UHIDNo;
                    ddlPatCategory.SelectedValue = Convert.ToString(o.PatientCategoryId);
                    ddlPatientType.SelectedValue = Convert.ToString(o.PatientTypeId);
                    ddlGender.SelectedValue = o.Gender;
                    ddlSalutation.SelectedValue = o.Title;
                    ddlMaritalStatus.SelectedValue = o.MaritalStatus;
                    ddlReligion.SelectedValue = o.Religion;
                    ddlNationality.SelectedValue = o.Nationality;
                    txtDOB.Text = o.DOB;
                    txtYears.Text = Convert.ToString(o.Years);
                    txtMonths.Text = Convert.ToString(o.Months);
                    txtDays.Text = Convert.ToString(o.Days);
                    txtAddress.Text = o.Address;
                    ddlStateOfOrigin.SelectedValue = o.AddressState;
                    txtEmailAddress.Text = o.EmailAddress;
                    txtOccupation.Text = o.Occupation;
                    ddlBloodGroup.SelectedValue = o.BloodGroup;
                    txtWeight.Text = o.Weight;
                    txtHeight.Text = o.Height;
                    txtAllergy.Text = o.Allergy;
                    txtFoodAllergy.Text = o.FoodAllergy;
                    txtDrugAllergy.Text = o.DrugAllergy;
                    if (!string.IsNullOrEmpty(o.RelativeID))
                    {
                        hfStaffId.Value = o.RelativeID;
                    }
                    if (!string.IsNullOrEmpty(o.RelativeName))
                    {
                        txtRelativeName.Text = o.RelativeName;
                        ddlRelationship.SelectedValue = o.Relationship;
                    }

                    if (!string.IsNullOrEmpty(o.NextOfKin))
                    {
                        txtNextofKinName.Text = o.NextOfKin;
                    }
                    if (!string.IsNullOrEmpty(o.NextOfKinMobile))
                    {
                       txtNextofKinPhoneNo.Text = o.NextOfKinMobile;
                    }
                    if (!string.IsNullOrEmpty(o.NextofKinAddress))
                    {
                       txtNextofKinAddress.Text = o.NextofKinAddress;
                    }

                    txtPinCode.Text = o.PINCode;
                    txtRefDoc.Text = o.ReferenceDoctor;
                    ddlSpecialization.SelectedValue = o.Specialization;
                    ddlSpecialist.SelectedValue = o.Specialist;
                    txtTokenNo.Text = o.TokenNo;
                    txtClaimID.Text = o.ClaimId;
                    txtEmpIDTPAHMONo.Text = o.EmailPanelIdTPAIdHMO;
                    
                    if (o.TPANo_CardNo != null)
                    {
                        txtTPAHMONo.Text = o.TPANo_CardNo;
                        txtTPAHMONo.Visible = true;
                    }
                    if (o.PatientSchemeId > 0)
                        ddlScheme.SelectedValue = Convert.ToString(o.PatientSchemeId);
                    
                    var pp = (from k in db.PatientTPAHMOs
                                              where k.PatientId == o.PatientId
                                              select k).SingleOrDefault();
                    if (pp != null)
                    {
                        ddlHMO.SelectedValue = Convert.ToString(pp.HMOID);
                    }

                    if (ddlPatCategory.SelectedValue == "3")
                    {
                        hideTPAHMONo.Visible = true;
                        patRegHeader.InnerText = "TPA/HMO - ";
                        hideScheme.Visible = true;//Show scheme dropdownlist

                        HideHMO.Visible = true;
                    }
                    else if (ddlPatCategory.SelectedValue == "2")
                    {
                        hideTPAHMONo.Visible = false;
                        patRegHeader.InnerText = "Private Patient - ".ToUpper();
                        hideScheme.Visible = false;//Hide scheme dropdownlist
                        HideHMO.Visible = false;
                    }
                    //else
                    //{
                    //    hideTPAHMONo.Visible = false;
                    //    ddlPatCategory.SelectedValue = "1";
                    //    patRegHeader.InnerText = "In-Patient Department - ".ToUpper();
                    //    hideScheme.Visible = false;//Hide scheme dropdownlist
                    //}
                    int idx = Convert.ToInt32(id);
                }


                SubmitButton.Text = "Edit";
                SubmitButton.CausesValidation = false;
                CancelButton.CausesValidation = false;
            }
            else
            {
            //Generate GridviewRows
            //SetInitialRow();
                int stid = 0;
                int id = 1;

                var pa = (from k in db.Patients
                          where k.ReferenceCardNumber.Contains("ACHM")
                          orderby k.PatientId descending
                          select k.PatientId).Max();
                if (pa != null)
                {
                    stid = Convert.ToInt32(pa);

                    int val = 0;
                    var pp = (from u in db.Patients
                              where u.PatientId == stid
                              select u).SingleOrDefault();
                    if (pp != null)
                    {
                        if (pp.ReferenceCardNumber.Contains("ACHM"))
                        {
                            int submid = 0;
                            var output = Regex.Replace(pp.ReferenceCardNumber, "[^0-9]+", string.Empty);

                            val = Convert.ToInt32(output);
                            submid = (val + id);
                            txtRefNo.Text = "ACHM" + submid;
                            txtUHIDNo.Text = Convert.ToString(submid);
                        }
                        else
                        {

                            txtRefNo.Text = "ACHM"+ "0001";
                            txtUHIDNo.Text =  "0001";

                        }
                    }
                    else
                    {

                        txtRefNo.Text = "ACHM"  + "0001";
                        txtUHIDNo.Text =  "0001";

                    }
                }
                else
                {
                    DateTime dt = (DateTime.Now);
                    string yr = dt.ToString("yy");

                    txtRefNo.Text = "ACHM" + yr + "0001";
                    txtUHIDNo.Text = yr + "0001";

                }
                
            
            }

           
        }
        catch(Exception ex)
        {

        }
    }

    public string GetLast(string source, int length)
    {
        if (length >= source.Length)
            return source;
        return source.Substring(source.Length - length);
    }

    protected void txtIDProof_TextChanged(object sender, EventArgs e)
    {

    }

    protected void ddlPatCategory_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (ddlPatCategory.SelectedValue == "3")
            {
                hideTPAHMONo.Visible = true;
                patRegHeader.InnerText = "TPA/HMO - ";
                hideScheme.Visible = true;//Show scheme dropdownlist
                HideHMO.Visible = true;
            }
            else if (ddlPatCategory.SelectedValue == "2")
            {
                hideTPAHMONo.Visible = false;
                patRegHeader.InnerText = "Private Patient - ".ToUpper();
                hideScheme.Visible = false;//Hide scheme dropdownlist
                HideHMO.Visible = false;
            }
            else
            {
                //
            }
        }
        catch (Exception ex)
        {
            //
        }
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        //try
        //{
            if (SubmitButton.Text == "Submit")
            {
                //if (ddlSpecialist.SelectedItem.Text != "Select")
                //{
                    if (ddlRelationship.SelectedItem.Text != "Select Type")
                    {

                        Patient pt = new Patient();
                        PatientTPAHMO pm = new PatientTPAHMO();

                        pt.FirstName = txtFirstName.Text;
                        pt.LastName = txtLastName.Text;
                        pt.Mobile = txtPhoneNo.Text;
                        if (!string.IsNullOrEmpty(ddlReligion.SelectedValue))
                            pt.Religion = ddlReligion.SelectedValue;
                        if (!string.IsNullOrEmpty(txtRefNo.Text))
                            pt.ReferenceCardNumber = txtRefNo.Text;
                        if (!string.IsNullOrEmpty(txtIDProof.Text))
                            pt.IDProof = txtIDProof.Text;
                        if (!string.IsNullOrEmpty(txtUHIDNo.Text))
                            pt.UHIDNo = txtUHIDNo.Text;
                        pt.PatientCategoryId = Convert.ToInt32(ddlPatCategory.SelectedValue);
                        pt.Gender = ddlGender.SelectedValue;
                        pt.Title = ddlSalutation.SelectedValue;
                        pt.MaritalStatus = ddlMaritalStatus.SelectedValue;
                        if (!string.IsNullOrEmpty(ddlNationality.SelectedValue))
                            pt.Nationality = ddlNationality.SelectedValue;
                        if (!string.IsNullOrEmpty(txtDOB.Text))
                        {
                            pt.Years = Convert.ToInt32(txtYears.Text);
                            pt.Months = Convert.ToInt32(txtMonths.Text);
                            pt.Days = Convert.ToInt32(txtDays.Text);
                            pt.DOB = txtDOB.Text;
                        }
                        pt.Address = txtAddress.Text;
                        pt.AddressState = ddlStateOfOrigin.SelectedValue;
                        pt.EmailAddress = txtEmailAddress.Text;
                        pt.Occupation = txtOccupation.Text;
                        pt.BloodGroup = ddlBloodGroup.SelectedValue;
                        if (!string.IsNullOrEmpty(txtWeight.Text))
                            pt.Weight = txtWeight.Text;
                        if (!string.IsNullOrEmpty(txtHeight.Text))
                            pt.Height = txtHeight.Text;
                        if (!string.IsNullOrEmpty(txtAllergy.Text))
                            pt.Allergy = txtAllergy.Text;
                        if (!string.IsNullOrEmpty(txtFoodAllergy.Text))
                            pt.FoodAllergy = txtFoodAllergy.Text;
                        if (!string.IsNullOrEmpty(txtDrugAllergy.Text))
                            pt.DrugAllergy = txtDrugAllergy.Text;

                        //Get Next of Kin details
                        if (!string.IsNullOrEmpty(txtNextofKinName.Text))
                        {
                            pt.NextOfKin = txtNextofKinName.Text;
                        }
                        if (!string.IsNullOrEmpty(txtNextofKinPhoneNo.Text))
                        {
                            pt.NextOfKinMobile = txtNextofKinPhoneNo.Text;
                        }
                        if (!string.IsNullOrEmpty(txtNextofKinAddress.Text))
                        {
                            pt.NextofKinAddress = txtNextofKinAddress.Text;
                        }


                        if (!string.IsNullOrEmpty(txtRelativeName.Text))
                        {
                            pt.RelativeName = txtRelativeName.Text;
                        }
                        if (!string.IsNullOrEmpty(hfStaffId.Value))
                        {
                            pt.RelativeID = hfStaffId.Value;
                        }

                        if (ddlScheme.SelectedItem.Text != "Select Scheme")
                        {
                            pt.PatientSchemeId = Convert.ToInt32(ddlScheme.SelectedValue);
                        }

                        if (ddlRelationship.SelectedItem.Text != "Select Type")
                        {
                            pt.Relationship = ddlRelationship.SelectedValue;
                        }

                        if (!string.IsNullOrEmpty(txtPinCode.Text))
                            pt.PINCode = txtPinCode.Text;
                        if (!string.IsNullOrEmpty(txtRefDoc.Text))
                            pt.ReferenceDoctor = txtRefDoc.Text;
                        if (ddlSpecialization.SelectedItem.Text != "Select Specialization")
                            pt.Specialization = ddlSpecialization.SelectedValue;
                        if (ddlSpecialist.SelectedItem.Text != "Select")
                            pt.Specialist = ddlSpecialist.SelectedValue;
                        //pt.TokenNo = txtTokenNo.Text;
                        //pt.ClaimId = txtClaimID.Text;
                        //pt.EmailPanelIdTPAIdHMO = txtEmpIDTPAHMONo.Text;
                        pt.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                        pt.CreatedBy = EmployeeNumber;
                        pt.PatientTypeId = Convert.ToInt32(ddlPatientType.SelectedValue);

                        if (!string.IsNullOrEmpty(txtTPAHMONo.Text))
                        {
                            pt.TPANo_CardNo = txtTPAHMONo.Text;
                        }


                        //try
                        //{
                        var pat = (from i in db.Patients
                                   where i.ReferenceCardNumber == pt.ReferenceCardNumber
                                   select i).SingleOrDefault();
                        if (pat == null)
                        {
                            db.Patients.InsertOnSubmit(pt);
                            db.SubmitChanges();


                            if (pt.PatientId > 0)
                            {
                                var ptt = (from i in db.Patients
                                           where i.PatientId == Convert.ToInt32(pt.PatientId)
                                           select i).SingleOrDefault();
                                if (ptt != null)
                                {
                                    ptt.ReferenceCardNumber = "ACHM" + Convert.ToString(ptt.PatientId);
                                    db.SubmitChanges();
                                }

                                var regfee = (from ba in db.ServiceChargeLists
                                              join ha in db.BillingTypes on ba.BillingTypeId equals ha.BillingTypeId
                                              where ba.BillingTypeId == ha.BillingTypeId && ha.BillingTypeId == 104 //Registration Fee
                                              select ba).SingleOrDefault();

                                ////go and insert into patientbillstatement table
                                PatientBillStatementDetail d = new PatientBillStatementDetail();
                                d.Amount = Convert.ToDecimal(regfee.ServiceChargeAmount);
                                d.BillDate = pt.CreatedDate;
                                d.BillingTypeId = 104;
                                d.Description = regfee.ServiceChargeDesc;
                                d.ID = regfee.ServiceChargeListId;
                                d.PatientVisitRecordId = null;
                                d.PatientId = pt.PatientId;
                                d.CreatedBy = EmployeeNumber;
                                d.CreatedDate = pt.CreatedDate;
                                d.PaymentStatus = "HMO Uncleared";

                                var pbill = (from m in db.PatientBillStatementDetails
                                             where m.BillingTypeId == d.BillingTypeId
                                                 && m.PatientId == d.PatientId
                                             select m).SingleOrDefault();
                                if (pbill == null)
                                {
                                    db.PatientBillStatementDetails.InsertOnSubmit(d);
                                    db.SubmitChanges();
                                }

                                if (!string.IsNullOrEmpty(hfStaffId.Value))
                                {
                                    int familyHeadId = Convert.ToInt32(hfStaffId.Value);

                                    var fam = (from u in db.FamilyRelations
                                               where u.FamilyRelations_PatientId == pt.PatientId
                                               select u).SingleOrDefault();
                                    if (fam == null)
                                    {
                                        FamilyRelation fm = new FamilyRelation();
                                        fm.FamilyHead_PatientId = familyHeadId;
                                        fm.FamilyRelations_PatientId = pt.PatientId;
                                        fm.CreatedDate = DateTime.Now.Date;

                                        db.FamilyRelations.InsertOnSubmit(fm);
                                        db.SubmitChanges();

                                    }

                                }

                                if (HideHMO.Visible == true)
                                {

                                    var pp = (from k in db.PatientTPAHMOs
                                              where k.PatientId == pt.PatientId
                                              select k).SingleOrDefault();
                                    if (pp == null)
                                    {
                                        if (!string.IsNullOrEmpty(txtTPAHMONo.Text))
                                        {
                                            //Add record to TPAHMO table
                                            pm.PatientId = pt.PatientId;
                                            pm.TPAHMONo = txtTPAHMONo.Text;
                                            pm.HMOID = Convert.ToInt32(ddlHMO.SelectedValue);
                                        }

                                        db.PatientTPAHMOs.InsertOnSubmit(pm);
                                        db.SubmitChanges();
                                    }
                                }
                            }
                        }

                        if (pt.PatientId > 0)
                        {
                            string Message = txtFirstName.Text.ToUpper() + " " + txtLastName.Text.ToUpper() + " record saved successfully, you will be redirected to view patient details page";
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
                        }
                        //}
                        //catch (Exception ex)
                        //{
                        //    string Message = "Unable to save patient information, please try again.";
                        //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                        //}
                    }
                    else
                    {
                        string Message = "Please select one family relationship type.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                        ddlRelationship.Focus();
                    }
                //}
                //else
                //{
                //    string Message = "Please select either Yes or No for Specialist.";
                //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                //    ddlSpecialist.Focus();
                //}
            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                SubmitButton.CausesValidation = true;
            }
            else if (SubmitButton.Text == "Save")
            {
                //if (ddlSpecialist.SelectedItem.Text != "Select")
                //{
                if (ddlRelationship.SelectedItem.Text != "Select Type")
                {
                    id = (string)this.Page.Request["id"];
                    var pt = (from i in db.Patients
                              where i.PatientId == Convert.ToInt32(id)
                              select i).SingleOrDefault();

                    pt.FirstName = txtFirstName.Text;
                    pt.LastName = txtLastName.Text;
                    pt.Mobile = txtPhoneNo.Text;
                    if (!string.IsNullOrEmpty(ddlReligion.SelectedValue))
                        pt.Religion = ddlReligion.SelectedValue;
                    if (!string.IsNullOrEmpty(txtRefNo.Text))
                        pt.ReferenceCardNumber = txtRefNo.Text;
                    if (!string.IsNullOrEmpty(txtIDProof.Text))
                        pt.IDProof = txtIDProof.Text;
                    if (!string.IsNullOrEmpty(txtUHIDNo.Text))
                        pt.UHIDNo = txtUHIDNo.Text;
                    pt.PatientCategoryId = Convert.ToInt32(ddlPatCategory.SelectedValue);
                    pt.Gender = ddlGender.SelectedValue;
                    pt.Title = ddlSalutation.SelectedValue;
                    pt.MaritalStatus = ddlMaritalStatus.SelectedValue;
                    if (!string.IsNullOrEmpty(ddlNationality.SelectedValue))
                        pt.Nationality = ddlNationality.SelectedValue;
                    if (!string.IsNullOrEmpty(txtDOB.Text))
                    {
                        pt.Years = Convert.ToInt32(txtYears.Text);
                        pt.Months = Convert.ToInt32(txtMonths.Text);
                        pt.Days = Convert.ToInt32(txtDays.Text);
                        pt.DOB = txtDOB.Text;
                    }
                    pt.Address = txtAddress.Text;
                    pt.AddressState = ddlStateOfOrigin.SelectedValue;
                    pt.EmailAddress = txtEmailAddress.Text;
                    pt.Occupation = txtOccupation.Text;
                    if (!string.IsNullOrEmpty(ddlBloodGroup.SelectedValue))
                        pt.BloodGroup = ddlBloodGroup.SelectedValue;
                    if (!string.IsNullOrEmpty(txtWeight.Text))
                        pt.Weight = txtWeight.Text;
                    if (!string.IsNullOrEmpty(txtHeight.Text))
                        pt.Height = txtHeight.Text;
                    if (!string.IsNullOrEmpty(txtAllergy.Text))
                        pt.Allergy = txtAllergy.Text;
                    if (!string.IsNullOrEmpty(txtFoodAllergy.Text))
                        pt.FoodAllergy = txtFoodAllergy.Text;
                    if (!string.IsNullOrEmpty(txtDrugAllergy.Text))
                        pt.DrugAllergy = txtDrugAllergy.Text;

                    //Get Next of Kin details
                    if (!string.IsNullOrEmpty(txtNextofKinName.Text))
                    {
                        pt.NextOfKin = txtNextofKinName.Text;
                    }
                    if (!string.IsNullOrEmpty(txtNextofKinPhoneNo.Text))
                    {
                        pt.NextOfKinMobile = txtNextofKinPhoneNo.Text;
                    }
                    if (!string.IsNullOrEmpty(txtNextofKinAddress.Text))
                    {
                        pt.NextofKinAddress = txtNextofKinAddress.Text;
                    }


                    if (!string.IsNullOrEmpty(txtRelativeName.Text))
                    {
                        pt.RelativeName = txtRelativeName.Text;
                    }
                    if (!string.IsNullOrEmpty(hfStaffId.Value))
                    {
                        pt.RelativeID = hfStaffId.Value;
                    }

                    if (ddlScheme.SelectedItem.Text != "Select Scheme")
                    {
                        pt.PatientSchemeId = Convert.ToInt32(ddlScheme.SelectedValue);
                    }

                    if (ddlRelationship.SelectedItem.Text != "Select Type")
                    {
                        pt.Relationship = ddlRelationship.SelectedValue;
                    }
                    if (!string.IsNullOrEmpty(hfStaffId.Value))
                    {
                        pt.RelativeID = hfStaffId.Value;

                        if (!string.IsNullOrEmpty(txtRelativeName.Text))
                            pt.RelativeName = txtRelativeName.Text;
                    }

                    if (ddlScheme.SelectedItem.Text != "Select Scheme")
                    {
                          
                        pt.PatientSchemeId = Convert.ToInt32(ddlScheme.SelectedValue);
                    }

                    if (!string.IsNullOrEmpty(txtPinCode.Text))
                        pt.PINCode = txtPinCode.Text;
                    if (!string.IsNullOrEmpty(txtRefDoc.Text))
                        pt.ReferenceDoctor = txtRefDoc.Text;
                    if (ddlSpecialization.SelectedItem.Text != "Select Specialization")
                        pt.Specialization = ddlSpecialization.SelectedValue;
                    if (ddlSpecialist.SelectedItem.Text != "Select")
                        pt.Specialist = ddlSpecialist.SelectedValue;
                    //pt.Specialist = ddlSpecialist.SelectedValue;
                    // pt.TokenNo = txtTokenNo.Text;
                    //pt.ClaimId = txtClaimID.Text;
                    pt.PatientTypeId = Convert.ToInt32(ddlPatientType.SelectedValue);
                    //pt.EmailPanelIdTPAIdHMO = txtEmpIDTPAHMONo.Text;
                    pt.ModifiedBy = EmployeeNumber;
                    pt.ModiefiedDate = DateTime.Now.ToString("yyyy-MM-dd");

                    if (!string.IsNullOrEmpty(txtTPAHMONo.Text))
                    {
                        pt.TPANo_CardNo = txtTPAHMONo.Text;

                        //Add record to TPAHMO table
                        var pm = (from k in db.PatientTPAHMOs
                                  where k.PatientId == pt.PatientId
                                  select k).SingleOrDefault();
                        if (pm != null)
                        {
                            pm.PatientId = pt.PatientId;
                            pm.TPAHMONo = txtTPAHMONo.Text;

                            if (HideHMO.Visible == true)
                            {
                                pm.HMOID = Convert.ToInt32(ddlHMO.SelectedValue);

                            }
                        }
                        else
                        {
                            PatientTPAHMO pp = new PatientTPAHMO();
                            pp.PatientId = pt.PatientId;
                            pp.TPAHMONo = txtTPAHMONo.Text;

                            if (HideHMO.Visible == true)
                            {
                                pp.HMOID = Convert.ToInt32(ddlHMO.SelectedValue);

                                db.PatientTPAHMOs.InsertOnSubmit(pp);
                                db.SubmitChanges();
                            }
                        }
                    }

                    try
                    {
                        db.SubmitChanges();

                        if (!string.IsNullOrEmpty(hfStaffId.Value))
                        {
                            int familyHeadId = Convert.ToInt32(hfStaffId.Value);

                            var fam = (from u in db.FamilyRelations
                                       where u.FamilyRelations_PatientId == pt.PatientId
                                       select u).SingleOrDefault();
                            if (fam == null)
                            {
                                FamilyRelation fm = new FamilyRelation();
                                fm.FamilyHead_PatientId = familyHeadId;
                                fm.FamilyRelationsID = pt.PatientId;
                                fm.CreatedDate = DateTime.Now.Date;

                                db.FamilyRelations.InsertOnSubmit(fm);
                                db.SubmitChanges();

                            }

                        }

                        string Message = txtFirstName.Text.ToUpper() + " " + txtLastName.Text.ToUpper() + " record updated successfully, you will be redirected to view patient details page";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
                    }
                    catch (Exception ex)
                    {
                        string Message = "Unable to update patient information, please try again.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    }

                }
                else
                {
                    string Message = "Please select one family relationship type.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                    ddlRelationship.Focus();
                }

                //    }
                //    else
                //{
                //    string Message = "Please select either Yes or No for Specialist.";
                //    Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
                //    ddlSpecialist.Focus();
                //}
            }
            
        //}
        //catch(Exception ex)
        //{
        //    //
        //}
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        Response.Redirect("PatientView.aspx");
    }

    private string CalculateYourAge(DateTime Dob)
    {
        DateTime Now = DateTime.Now;
        int Years = new DateTime(DateTime.Now.Subtract(Dob).Ticks).Year - 1;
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

        txtYears.Text = Convert.ToString(Years);
        txtMonths.Text = Convert.ToString(Months);
        txtDays.Text = Convert.ToString(Days);

        return String.Format("Age: {0} Year(s) {1} Month(s) {2} Day(s)",
        Years, Months, Days);
    }

    protected void txtDOB_TextChanged(object sender, EventArgs e)
    {
        patDOB = Convert.ToDateTime(txtDOB.Text).Date;

        currDate = DateTime.Now.Date;
        DateTime begindate = new DateTime(patDOB.Year, patDOB.Month, patDOB.Day);
        int daysDiff = ((TimeSpan)(currDate - begindate)).Days;

        CalculateYourAge(patDOB);
        //currDate = DateTime.Now.Date;

        //DateTime begindate = new DateTime(patDOB.Year, patDOB.Month, patDOB.Day);
        //int daysDiff = ((TimeSpan)(currDate - begindate)).Days;

        //DateTime PastYearDate = currDate.AddYears(daysDiff);

        //int Months = 0;
        //for (int i = 1; i <= 12; i++)
        //{
        //    if (PastYearDate.AddMonths(i) == currDate)
        //    {
        //        Months = i;
        //        break;
        //    }
        //    else if (PastYearDate.AddMonths(i) >= currDate)
        //    {
        //        Months = i - 1;
        //        break;
        //    }
        //}

        //int Days = currDate.Subtract(PastYearDate.AddMonths(Months)).Days;
        //int Hours = currDate.Subtract(PastYearDate).Hours;
        //int Minutes = currDate.Subtract(PastYearDate).Minutes;
        //int Seconds = currDate.Subtract(PastYearDate).Seconds;
        
        
    }

    protected void txtRelID_TextChanged(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrEmpty(Request.Form[hfStaffId.UniqueID]))
            {
                RelativePatientName = Request.Form[txtRelativeName.UniqueID];
                RelativePatientID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

                txtRelativeName.Text = RelativePatientName;
            }
        }
        catch(Exception ex)
        {

        }
    }
    protected void ddlScheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        var hm = (from m in db.HMOs
                  where m.HMOName == ddlScheme.SelectedItem.Text
                  select m).SingleOrDefault();
        if(hm != null)
        {
            ddlHMO.SelectedValue = Convert.ToString(hm.HMOID);
        }
    }
    protected void ddlRelationship_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(ddlRelationship.SelectedValue == "Family Head")
        {
            RelativIdDiv.Visible = false;
        }
        else
        {
            RelativIdDiv.Visible = true;
        }
    }
}