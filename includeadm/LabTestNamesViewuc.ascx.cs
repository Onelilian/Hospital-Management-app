using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_lLabTestNamesViewuc : System.Web.UI.UserControl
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
            var t = (from i in db.LaboratoryNames
                     select new
                     {
                         i.LaboratoryCategory.LaboratoryCategoryDesc,
                         i.LaboratoryName1,
                         i.LaboratoryNameId,
                         TestFee = getAmt(i.TestFee)
                     }).Distinct();
            if (t.Count() > 0)
            {
                ListViewData.DataSource = t;
                ListViewData.DataBind();

                foreach (ListViewItem lv in ListViewData.Items)
                {
                    LinkButton imgBtnEdit = (LinkButton)lv.FindControl("LinkButton1");

                    if (Convert.ToInt32(RoleId) > 1)
                        imgBtnEdit.Enabled = false;
                }
            }
            else
            {
                string Message = "No Lab test request found in the database.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabrequestTest.aspx';</script>");
            }
        }
        catch (Exception e)
        {
            MessageLabel.Text = "Unable to contact server, please try again later.";
            MessageLabel.Focus();
        }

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
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Del" is clicked.

            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.

                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("LabTestAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                break;

            case ("AddSub"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("LabTestAdd.aspx?id=" + id);
                //=== we will store id into hiddenfield so that we can use it later during update process.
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

            var p = (from i in db.LaboratoryNames
                     where i.LaboratoryNameId == Int32.Parse(SearchID)
                     select new
                     {
                         i.LaboratoryCategory.LaboratoryCategoryDesc,
                         i.LaboratoryName1,
                         i.LaboratoryNameId,
                         TestFee = getAmt(i.TestFee)
                     }).ToList();
            if (p.Count() > 0)
            {
                ListViewData.DataSource = p;
                ListViewData.DataBind();
                grid1.Visible = true;

                foreach (ListViewItem lv in ListViewData.Items)
                {
                    LinkButton imgBtnEdit = (LinkButton)lv.FindControl("LinkButton1");

                    if (Convert.ToInt32(RoleId) > 1)
                        imgBtnEdit.Enabled = false;
                }
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = "";
        }
    }
}