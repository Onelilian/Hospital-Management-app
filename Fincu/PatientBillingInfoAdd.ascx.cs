using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientBillingInfoAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                var p = from i in db.Patients
                        select new
                        {
                            Name = i.FirstName + " " + i.LastName,
                            i.PatientId
                        };
                if (p.Count() > 0)
                {
                    ddlName.DataSource = p;
                    ddlName.DataTextField = "Name";
                    ddlName.DataValueField = "PatientId";
                    ddlName.DataBind();
                }
            }
        }
        catch(Exception ex)
        {
            MessageLabel.Text = "Server error.";
            MessageLabel.Focus();
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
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

                PatientBillingInfo pbi = new PatientBillingInfo();
                pbi.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                pbi.DOA = txtDOA.Text;
                pbi.DoctorRemark = TxtDR.Text;
                pbi.DOD = txtDOD.Text;
                pbi.ModifiedDate = DateTime.Now.ToString("yyyy-MM-dd");
                pbi.PharmacyRemark = txtPR.Text;
                pbi.PatientId = Convert.ToInt32(ddlName.SelectedValue);

                try
                {
                    db.PatientBillingInfos.InsertOnSubmit(pbi);
                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been saved successfully.";
                    MessageLabel.Focus();
                }
                catch(Exception s)
                {
                    MessageLabel.Text = "Unable to save patient billing record.";
                    MessageLabel.Focus();
                }

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "BillId, PatientId, DOD, DOA, PharmacyRemark, DoctorRemark";
                newvalue = pbi.BillId.ToString() + ", " + pbi.PatientId.ToString() + ", " + pbi.DOD + ", " + pbi.DOA + ", " + pbi.PharmacyRemark + ", " + pbi.DoctorRemark;
                u.insertAtrail("PatientBillingInfo", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                //audit trail ends here

            }
        }
        catch(Exception ex)
        {
            //MessageLabel.Text = "Unable to save patient billing record.";
            //MessageLabel.Focus();
        }
    }
}