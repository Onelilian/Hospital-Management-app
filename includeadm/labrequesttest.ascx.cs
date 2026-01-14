using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Data.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;

public partial class scu_labrequesttest : System.Web.UI.UserControl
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

                    txtAge.BackColor = System.Drawing.Color.White;
                    txtGender.BackColor = System.Drawing.Color.White;
                    getdata();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Server error.";
            MessageLabel.Focus();
        }   
    }

    protected void getdata()
    {
        HttpCookie CookieValue = Request.Cookies["UserInfo"];
        if (CookieValue != null)
        {
            EmployeeNumber = CookieValue.Values["EmployeeNumber"];
            sname = CookieValue.Values["sname"];
            RoleDesc = CookieValue.Values["Rolename"];
            RoleId = CookieValue.Values["RoleId"];

            try
            {
                //var ls = from k in db.LaboratorySpecimens
                //         select new
                //         {
                //             k.LaboratorySpecimenDesc,
                //             k.LabSpecimenId
                //         };
                //if (ls.Count() > 0)
                //{
                //    ddlspecimen.DataSource = ls;
                //    ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                //    ddlspecimen.DataValueField = "LabSpecimenId";
                //    ddlspecimen.DataBind();
                //}

                var d = from i in db.Staffs
                        where i.StaffCatID == 1 && i.StaffNumber == EmployeeNumber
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

                //Editing Lab Test Request.
                if (this.Page.Request["id"] != null)
                {
                    id = this.Page.Request["id"];
                    var o = (from a in db.LabTestRequests
                             where a.LabTestRequestId == Convert.ToInt32(id)
                             select a).SingleOrDefault();
                    if (o != null)
                    {
                        ddlpatient.SelectedValue = Convert.ToString(o.PatientId.ToString());
                        ddlDoct.SelectedValue = Convert.ToString(o.RequestedDoctorId.ToString());
                        SubmitButton.Text = "Edit";
                        SubmitButton.CausesValidation = false;
                    }
                    else
                    {
                        MessageLabel.Text = "Laboratory request record not found.";
                        MessageLabel.Focus();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Unable to contact server.";
                MessageLabel.Focus();
            }
        }
    }

    protected void ContinueButton_Click(object sender, EventArgs e)
    {
        try
        {
            cloth.Visible = true;
            GenerateRows(Convert.ToInt32(ddlclothcat.SelectedValue));
        }
        catch(Exception ex)
        {
            //
        }        
    }

    void GenerateRows(int intRowCout)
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
            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["ddllabcat"] = string.Empty;
                workRow["ddllabname"] = string.Empty;
                workRow["ddllabcenter"] = string.Empty;
                workRow["ddlspecimen"] = string.Empty;
                workRow["txtSpec"] = string.Empty;
                workTable.Rows.Add(workRow);
            }
            gvRecord.DataSource = workTable;
            gvRecord.DataBind();
        }
        catch (Exception a)
        {
            MessageLabel.Text = "Unable to generate number of selected test rows.";
            MessageLabel.Focus();
        }
    }

    protected void gvClotheReceived_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {
            var f = from s in db.LaboratoryCategories
                    select new
                    {
                        s.LaboratoryCategoryId,
                        s.LaboratoryCategoryDesc
                    };
            if (f.Count() > 0)
            {
                DropDownList ddllabcat = (e.Item.FindControl("ddllabcat") as DropDownList);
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
                         s.LaboratoryCategoryId
                     };
            if (f.Count() > 0)
            {
                DropDownList ddllabname = (e.Item.FindControl("ddllabname") as DropDownList);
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
                DropDownList ddlspecimen = (e.Item.FindControl("ddlspecimen") as DropDownList);
                ddlspecimen.DataSource = sp;
                ddlspecimen.DataTextField = "LaboratorySpecimenDesc";
                ddlspecimen.DataValueField = "LabSpecimenId";
                ddlspecimen.DataBind();
                ddlspecimen.Items.Insert(0, new ListItem("Please select Specimen"));
            }
        }
        catch(Exception s)
        {
            //
        }
    }
    protected void gvRecord_SelectedIndexChanged(object sender, EventArgs e)
    {
        foreach (ListViewItem gv in gvRecord.Items)
        {
            DropDownList ddllabcat = (gv.FindControl("ddllabcat") as DropDownList);
            DropDownList ddlspecimen = (gv.FindControl("ddlspecimen") as DropDownList);

            var f = from s in db.LaboratoryNames
                    where s.LaboratoryCategoryId.ToString() == ddllabcat.SelectedValue
                    select new
                    {
                        s.LaboratoryNameId,
                        s.LaboratoryName1
                    };
            if (f.Count() > 0)
            {
                DropDownList ddllabname = (gv.FindControl("ddllabname") as DropDownList);
                ddllabname.DataSource = f;
                ddllabname.DataTextField = "LaboratoryName1";
                ddllabname.DataValueField = "LaboratoryNameId";
                ddllabname.DataBind();
            }

           
        }
    }

    protected void InsertData(string center, int lnameid, int specimenId, string specimen, string ospecimen)
    {
        try
        {
            LabTestRequest r = new LabTestRequest();
            r.LabCenterName = center;
            r.LaboratoryNameId = lnameid;
            r.Doc = Convert.ToString(specimenId);
           // r.Doc = ddlspecimen.SelectedValue;//specimen
            //string spe;
            //string selectedItems = String.Join(",",
            //       ddlspecimen.Items.OfType<ListItem>().Where(t => t.Selected)
            //     .Select(t => t.Text));
            //spe = selectedItems;
            if(!string.IsNullOrEmpty(ospecimen))
            {
                r.SpecimenDescr = specimen + ", " + ospecimen ;
            }
            else
            {
                r.SpecimenDescr = specimen;
            }
            r.LabSpecimenId = specimenId;
            r.RequestedDoctorId = Convert.ToInt32(ddlDoct.SelectedValue);
            r.PatientId = Convert.ToInt32(ddlpatient.SelectedValue);
            r.CreatedDate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");
            r.RequestDate = Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd");
            r.CreatedBy = sname;

            var pv = (from u in db.PatientVisitRecords
                      where u.PatientId == r.PatientId 
                      && u.VisitDate == Convert.ToDateTime(DateTime.Now.Date).ToString("yyyy-MM-dd")
                      select u).SingleOrDefault();
            if (pv != null)
            {
                r.PatientVisitRecordId = pv.PatientVisitRecordId;
            }
            else
            {
                var pvx = (from u in db.PatientVisitRecords
                          where u.PatientId == r.PatientId  
                          orderby u.PatientVisitRecordId descending
                          select u).Take(1).SingleOrDefault();
                if(pvx != null)
                {
                    r.PatientVisitRecordId = pvx.PatientVisitRecordId;
                }
            }

            db.LabTestRequests.InsertOnSubmit(r);
            db.SubmitChanges();

            
            MessageLabel.Text = "Record has been Saved.";
            string Message = MessageLabel.Text;
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='/bcu/LabtestRequestView.aspx';</script>");
        }
        catch (Exception c)
        {
            MessageLabel.Text = "Unable to insert laboratory test record into the database, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            foreach (ListViewItem gv in gvRecord.Items)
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

                string specimen, ospecimen=null;
                int specimenID = Convert.ToInt32(ddlspecimen.SelectedValue);
                specimen = ddlspecimen.SelectedItem.Text;
                if(txtSpec.Text != "")
                {
                    ospecimen = txtSpec.Text; 
                }

                InsertData(center, lnameid, specimenID, specimen, ospecimen);
            }

        }
        catch (Exception c)
        {
            //MessageLabel.Text = "Unable to";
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
                        Name = s.FirstName + " " + s.LastName,
                        s.ReferenceCardNumber,
                        s.PatientId
                    };
            if (c.Count() > 0)
            {
                ddlpatient.DataSource = c;
                ddlpatient.DataTextField = "Name";
                ddlpatient.DataValueField = "PatientId";
                ddlpatient.DataBind();

                MessageLabel.Text = "";

                var q = (from s in db.Patients
                         where s.PatientId == StaffID
                         select s).SingleOrDefault();

                if (q != null)
                {
                  //  txtname.Text = q.FirstName + " " + q.LastName;
                    if (q.Gender == "F")
                        txtGender.Text = "FEMALE";
                    else if (q.Gender == "M")
                    {
                        txtGender.Text = "MALE";
                    }
                    txtAge.Text = q.DOB;
                }
            }
            else
            {
                MessageLabel.Text = "Patient name does not exist, You can add new patient";
                Page.Focus();
            }
        }
        catch(Exception c)
        {
            MessageLabel.Text = "Enter mininum of 3 characters, if name pops up click to select patient name from list.";
            MessageLabel.Focus();
        }    
    }
}