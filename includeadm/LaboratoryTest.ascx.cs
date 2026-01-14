using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
public partial class include_LaboratoryTest : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, visitId, Patid, edate, staffCat;
    private int StaffCatID;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["Pid"] != null)
                {
                    int Pid = Convert.ToInt32((string)Page.Request["Pid"]);
                    string ReqDate = (string)this.Page.Request["Reqdate"];
                    //int ReqId = Convert.ToInt32(Request.QueryString["ReqId"]);
                    string PatVId = (string)this.Page.Request["PatVId"];
                    int PidVId = Convert.ToInt32(PatVId);
                    getModal(ReqDate, PidVId, Pid);
                }
            }
        }
        catch(Exception ex)
        {

        }
    }

    protected void getModal(string ReqDate, int PidVId, int Pid)
    {
        try
        {

            if (ReqDate != null)
            {
                Pid = Convert.ToInt32((string)Page.Request["Pid"]);
                ReqDate = (string)this.Page.Request["Reqdate"];
                string PatVId = (string)this.Page.Request["PatVId"];
                PidVId = Convert.ToInt32(PatVId);

                var ta = (from i in db.LabTestRequests
                          join pt in db.Patients on i.PatientId equals pt.PatientId
                          where i.PatientId == Pid
                          && i.ResultOutDate == ReqDate
                          && i.PatientVisitRecordId == PidVId
                          //orderby i.LabTestRequestId ascending
                          select i).Take(1).SingleOrDefault();

                int RqId = ta.LabTestRequestId;
                lblName.Text = getPatientName(ta.Patient.PatientId);

                var t = (from i in db.LabTestRequestDetails
                         join k in db.LabTestRequests on i.LabTestRequestId equals k.LabTestRequestId
                         join m in db.LaboratoryNameSubDetails on i.LaboratoryNameSubDetailID equals m.LaboratoryNameSubDetailID
                         where k.LabTestRequestId == RqId
                         select i).ToList();
                if (t.Count() > 0)
                {
                    foreach (var k in t)
                    {
                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Appearance"))
                            {
                                txtAppearance.Text = k.TestResult;
                            }
                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Glucose"))
                            {
                                txtGlucose.Text = k.TestResult;
                            }
                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Ketone"))
                            {
                                 txtKetone.Text = k.TestResult;
                            }
                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Protein"))
                            {
                               txtProtein.Text = k.TestResult;
                            }

                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Nitrate"))
                            {
                                txtNitrate.Text = k.TestResult;
                            }

                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Ascorbic Acid"))
                            {
                                txtAscorbic.Text = k.TestResult;
                            }

                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Urobilirubin"))
                            {
                               txtUrobilirubin.Text = k.TestResult;
                            }

                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Bilirubin"))
                            {
                                txtBilirubin.Text = k.TestResult;
                            }
                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Blood"))
                            {
                                txtBlood.Text = k.TestResult;
                            }

                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("LEUCOCYTES"))
                            {
                                txtLecocytes.Text = k.TestResult;
                            }

                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("PH"))
                            {
                                txtPH.Text = k.TestResult;
                            }
                            if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("Specific Gravity"))
                            {
                                txtSpecificGravity.Text = k.TestResult;
                            }

                        //}
                    }

                    foreach (var k in t)
                    {
                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("PUS CELLS"))
                        {
                            txtPUScells.Text = k.TestResult;
                        }
                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("EPITHELIA CELLS"))
                        {
                            txtEpithelia.Text = k.TestResult;
                        }
                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("BACTERIA CELLS"))
                        {
                            txtBacteria.Text = k.TestResult;
                        }
                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("YEAST CELLS"))
                        {
                            txtYeastCells.Text = k.TestResult;
                        }

                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("T.HEAMATOBIUM"))
                        {
                            txtHeamatobium.Text = k.TestResult;
                        }

                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("VAGINALIS"))
                        {
                            txtVaginalis.Text = k.TestResult;
                        }

                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("CRYSTALS"))
                        {
                            txtCrystals.Text = k.TestResult;
                        }

                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("CASTS"))
                        {
                            txtCasts.Text = k.TestResult;
                        }
                        if (k.LaboratoryNameSubDetail.LaboratoryNameSubDetail1.Contains("RBC"))
                        {
                            txtRBC.Text = k.TestResult;
                        }

                       

                        //}
                    }

                }
                else
                {

                }
            }
        }
        catch (Exception ex)
        {
            string Message = "Unable to contact database, please try again later.";
            Response.Write("<script language='javascript'>window.alert('" + Message + " Reason: " + ex.Message + "');</script>");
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


}