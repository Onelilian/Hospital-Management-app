using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_patientAddx : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat;
    private int StaffCatID;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if(!IsPostBack)
            {
                getWaitingListData();
            }
        }
        catch(Exception ex)
        {

        }
    }

    protected void getWaitingListData()
    {
        try
        {
            var c = from s in db.PatientInWaits
                    join pt in db.Patients on s.PatientID equals pt.PatientId
                    join w in db.Wards on s.WardRoomID equals w.WardId into u
                    from k in u.DefaultIfEmpty()
                    orderby s.PatientInWaitID ascending
                    select new
                    {
                        Name = pt.FirstName + " " + pt.LastName,
                        s.RoomNo,
                        pt.UHIDNo,
                        s.PatientID,
                        Ward = k.WardName,
                        PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                        s.DoctorName,
                        s.Mobile,
                        s.DateAdmitted,
                        s.Status,
                        Age = pt.Years + " Yrs",
                        s.FileCategory
                    };
            if (c.Count() > 0)
            {
                GridWaitingPat.DataSource = c;
                GridWaitingPat.DataBind();
                Label1.Text = "";
            }
            else
            {
                Label1.Text = "No waiting patient found!";
                Page.Focus();
            }
        }
        catch (Exception ex)
        {

        }
    }
    
    protected void txtIDProof_TextChanged(object sender, EventArgs e)
    {

    }

    protected void ddlPatCategory_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnSubmitPatRegInfo_Click(object sender, EventArgs e)
    {

    }

    protected void btnSubmitHistory_Click(object sender, EventArgs e)
    {

    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {

    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {

    }

    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {

    }

    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {

    }

    protected void GridViewData2_ItemCommand(object sender, ListViewCommandEventArgs e)
    {

    }

    protected void GridViewData2_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {

    }

    protected void GridWaitingPat_ItemCommand(object sender, ListViewCommandEventArgs e)
    {

    }

    protected void GridWaitingPat_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {

    }

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var c = from s in db.PatientInWaits
                    join pt in db.Patients on s.PatientID equals pt.PatientId
                    join w in db.Wards on s.WardRoomID equals w.WardId into u
                    from k in u.DefaultIfEmpty()
                    where s.PatientID == StaffID && pt.PatientId == StaffID
                    select new
                    {
                        Name = pt.FirstName + " " + pt.LastName,
                        s.RoomNo,
                        pt.UHIDNo,
                        s.PatientID,
                        Ward = k.WardName,
                        PatientCat = getCatDesc(Convert.ToInt32(s.Patient.PatientCategoryId)),
                        s.DoctorName,
                        s.Mobile,
                        s.DateAdmitted,
                        s.Status,
                        Age = pt.Years + " Yrs",
                        s.FileCategory
                    };
            if (c.Count() > 0)
            {
                GridWaitingPat.DataSource = c;
                GridWaitingPat.DataBind();
                Label1.Text = "";

                GeneratePrescriptionRows(Convert.ToInt32(2));
                PrescriptionDiv.Visible = true;
            }
            else
            {
                GeneratePrescriptionRows(Convert.ToInt32(2));
                PrescriptionDiv.Visible = true;

                Label1.Text = "Patient below is not in the Waiting list. You may proceed to add patient's vitals.";
                Page.Focus();

                
            }
        }
        catch (Exception)
        {
            Label1.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            Label1.Focus();
        }
    }

    protected string getCatDesc(int patCat)
    {
        string catDesc;

        var cd = (from i in db.PatientCategories
                  where i.PatientCatId == patCat
                  select i).SingleOrDefault();

        catDesc = cd.Description;

        return catDesc;
    }

    protected void gvPrescription_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {
            var s = from k in db.Drugs
                    orderby k.DrugDescription ascending
                    select new
                    {
                        DrugDescription = k.DrugDescription.ToUpper(),
                        k.DrugId
                    };

            if (s.Count() > 0)
            {
                DropDownList ddldrug = (e.Item.FindControl("ddlDrug") as DropDownList);
                ddldrug.DataSource = s;
                ddldrug.DataTextField = "DrugDescription";
                ddldrug.DataValueField = "DrugId";
                ddldrug.DataBind();
                ddldrug.Items.Insert(0, new ListItem("Please select"));
            }
        }
        catch (Exception s)
        {
            //
        }
    }

    void GeneratePrescriptionRows(int intRowCout)
    {
        try
        {
            DataRow workRow;
            DataTable workTable = new DataTable();
            workTable.Columns.Add("DrugIdd", typeof(System.String));
            workTable.Columns.Add("dosagetxt", typeof(System.String));
            workTable.Columns.Add("PrescriptionId", typeof(System.String));
            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["DrugIdd"] = string.Empty;
                workRow["dosagetxt"] = string.Empty;
                workRow["PrescriptionId"] = string.Empty;
                workTable.Rows.Add(workRow);
            }
            gvPrescription.DataSource = workTable;
            gvPrescription.DataBind();
            PrescriptionDiv.Visible = true;
        }
        catch (Exception a)
        {
            MessageLabel.Text = "Rows could not be generated!";
            MessageLabel.Focus();
        }
    }
}