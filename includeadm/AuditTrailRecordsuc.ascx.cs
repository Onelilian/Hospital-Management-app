using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Config_AuditTrailRecords : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string userid;
    private int userprofileid;
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie CookieValue = Request.Cookies["UserInfo"];
            UserAuditClass u = new UserAuditClass();
            //(string tname, int UserID, string dept, int pid)
            if (CookieValue != null)
            {
                userid = CookieValue.Values["EmployeeNumber"].ToString();
                if (!IsPostBack)
                {
                    loaddatax();
                }
            }
            else
            {
                MessageLabel.Text = "You have no Capacity to View this Page!";
                MessageLabel.Visible = true;
                //Panel2.Visible = false;
                Panel1.Visible = false;
                FormsAuthentication.RedirectToLoginPage();
            }
                              
        }
        catch (Exception c)
        {
            MessageLabel.Text = "Unable to contact server, please try again later.";
            //MessageLabel.Visible = false;
        }
    }
    protected void loaddata()
    {
        try
        {
            auditGridView.DataSource = null;
            auditGridView.DataBind();

            string edate = Convert.ToDateTime(dateTextBox.Text).ToString("yyyy-MM-dd");
            string edatex = Convert.ToDateTime(dateTextBox.Text).ToString("dd/MM/yyyy");

            var aud = (from i in db.audittrails
                      where (i.occurreddate == edate || i.occurreddate == edatex)
                      orderby i.audittrailid descending
                      select new
                      {
                          i.audittrailid,
                          i.tablename,
                          i.operation,
                          // i.performedbyid,
                          i.performedbyname,
                          occurreddate = getDateTime(i.occurreddate, "Date"),
                          timeoccurred = getDateTime(i.timeoccurred, "Time"),
                          i.fieldname,
                          i.oldvalue,
                          i.newvalue
                      }).Distinct();
            if (aud.Count() > 0)
            {
                auditGridView.DataSource = aud;
                auditGridView.DataBind();
                Panel1.Visible = true;
                Panel2.Visible = true;
            }
            else
            {
                MessageLabel.Text = "No audit record found!";
                MessageLabel.Visible = true;
                Panel2.Visible = false;
            }
        }
        catch(Exception)
        {
            //MessageLabel.Text = "Unable to contact database server, please try again later.";
           // MessageLabel.Visible = true;
        }
    }
    protected void loaddatax()
    {
        try
        {
            var aud = from i in db.audittrails
                      orderby i.audittrailid descending
                      select new
                      {
                          i.audittrailid,
                          i.tablename,
                          i.operation,
                          // i.performedbyid,
                          i.performedbyname,
                          occurreddate = getDateTime(i.occurreddate, "Date"),
                          timeoccurred = getDateTime(i.timeoccurred, "Time"),
                          i.fieldname,
                          i.oldvalue,
                          i.newvalue
                      };
            if (aud.Count() > 0)
            {
                auditGridView.DataSource = aud;
                auditGridView.DataBind();
                Panel1.Visible = true;
                Panel2.Visible = true;
            }
        }
        catch(Exception)
        {
            MessageLabel.Text = "No audit record found!";
            MessageLabel.Visible = true;
        }
    }

    protected string getDateTime(string val, string type)
    {
        string value = string.Empty;

        if (type == "Date")
            value = Convert.ToDateTime(val).ToString("MMM-dd-yyyy");
        else
            value = Convert.ToDateTime(val).ToString("hh:mm tt");

        return value;
    }

    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            loaddata();
        }
        catch(Exception)
        {
            //
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        try
        {
            DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
            Panel1.Visible = true;
            loaddatax();
        }
        catch(Exception)
        {
            //
        }
    }
}