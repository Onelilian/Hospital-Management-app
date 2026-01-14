using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_PatientProceureuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();

    private string EmployeeNumber, sname, RoleDesc, RoleId, id;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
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

                    getData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }

                getData();
            }
            catch (Exception ex)
            {
                MessageLabel.Text = "Server encountered an error.";
                MessageLabel.Focus();
            }
        }
    }

    protected void getData()
    {
        try
        {
            MessageLabel.Text = string.Empty;

            var t = (from i in db.tblPatientProcedures
                     join pcd in db.tblProcedures on i.ProcedureID equals pcd.ProcedureID
                     orderby i.PatientProcedureID descending
                     select new
                     {
                         i.PatientProcedureID,
                         pcd.ProcedureName,
                         PatientName = getPatientName(i.PatientId),
                         i.ProcedureDescription,
                         ProceedureDate = getDate(i.ProceedureDate),
                         i.PaymentStatus,
                         Total = getAmt(i.Total)
                     }).Distinct();
            if (t.Count() > 0)
            {
                var asc = t.OrderByDescending(p => p.PatientProcedureID);
                ListViewData.DataSource = asc;
                ListViewData.DataBind();
                grid1.Visible = true;

                //foreach (ListViewItem lv in ListViewData.Items)
                //{
                //    ImageButton imgBtnEdit = (ImageButton)lv.FindControl("imgBtnEdit");

                //    if (Convert.ToInt32(RoleId) > 1)
                //        imgBtnEdit.Enabled = false;
                //}
            }
            else
            {
                MessageLabel.Text = "No patient procedure record found in the database.";
                MessageLabel.Focus();
            }
        }
        catch (Exception e)
        {
            MessageLabel.Text = "Unable to contact server, please try again later.";
            MessageLabel.Focus();
        }
    }

    protected string getDate(DateTime? dt)
    {
        string dat = "";

        if(dt != null)
        {
            dat = Convert.ToDateTime(dt).ToString("MMM-dd-yyyy");
        }

        return dat;
    }

    protected string getAmt(decimal? amt)
    {
        string amount = "";

        if (amt > 0)
        {
            amount = string.Format("{0:N}", Convert.ToDecimal(amt));
        }

        return amount;
    }


    protected void ListViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Del"):
                int id = Convert.ToInt32(e.CommandArgument);
                break;

            case ("Edt"):
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("LabTestAdd.aspx?id=" + id);
                break;
        }
    }

    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        //rebind List View
        getData();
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

    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string LabTestName = Request.Form[txtSearch.UniqueID];
            string SearchID = Request.Form[hfSearchId.UniqueID];

            if (!string.IsNullOrEmpty(SearchID))
            {
                int PatId = Convert.ToInt32(SearchID);

                var t = (from i in db.tblPatientProcedures
                         join pcd in db.tblProcedures on i.ProcedureID equals pcd.ProcedureID
                         where i.PatientId == PatId
                         orderby i.PatientProcedureID descending
                         select new
                         {
                             i.PatientProcedureID,
                             pcd.ProcedureName,
                             PatientName = getPatientName(i.PatientId),
                             i.ProcedureDescription,
                             i.ProceedureDate,
                             i.PaymentStatus,
                             Total = getAmt(i.Total)
                         }).Distinct();
                if (t.Count() > 0)
                {
                    ListViewData.DataSource = t;
                    ListViewData.DataBind();
                    grid1.Visible = true;

                    //foreach (ListViewItem lv in ListViewData.Items)
                    //{
                    //    ImageButton imgBtnEdit = (ImageButton)lv.FindControl("imgBtnEdit");

                    //    if (Convert.ToInt32(RoleId) > 1)
                    //        imgBtnEdit.Enabled = false;
                    //}
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
        }
    }
}