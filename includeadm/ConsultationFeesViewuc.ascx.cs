using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_ConsultationFeesViewuc : System.Web.UI.UserControl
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
                    getData();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }
        }
        catch (Exception k)
        {
           
        }
    }
    protected void getData()
    {
        try
        {
            var p = (from i in db.tblConsultations
                     orderby i.ConsultationID descending
                     select new
                     {                        
                         i.ConsultationID,
                         i.ConsultationFee,   
                         i.Description, 
                         i.CreatedDate
                     });
            if (p.Count() > 0)
            {
                GridViewData.DataSource = p;
                GridViewData.DataBind();
            }
            else
            {
                string Message = "No consultation fee record found, you will be redirected to add consultation fee.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsultationFeesView.aspx';</script>");
            }
        }
        catch (Exception s)
        {
            MessageLabel.Text = "Unable to contact database server, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            //==== This case will fire when link button placed
            //==== inside Listview having command name "Delte" is clicked.
            case ("Del"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                int id = Convert.ToInt32(e.CommandArgument);
                //==== Call delete method and pass id as argument.
                deleteEmployee(id);
                
                break;

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):
                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                id = Convert.ToInt32(e.CommandArgument);
                Response.Redirect("ConsultationFeeAdd.aspx?id=" + id);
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
    void deleteEmployee(int id)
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

                var deleteStudentDetails =
               from details in db.tblConsultations
               where details.ConsultationID == (id)
               select details;
                foreach (var detail in deleteStudentDetails)
                {
                    db.tblConsultations.DeleteOnSubmit(detail);
                }

                var au = (from a in db.tblConsultations
                          where a.ConsultationID == id
                          select a).SingleOrDefault();

                string ConsultationID = au.ConsultationID.ToString();
                string Description = au.Description;
                string ConsultationFee = au.ConsultationFee.ToString();

                //go and update audit trail 
                UserAuditClass u = new UserAuditClass();
                string fieldname, oldvalue, newvalue;
                fieldname = oldvalue = newvalue = "";
                //name & concatinate all the fields here
                fieldname = "ConsultationID, Description, ConsultationFee";
                oldvalue = ConsultationID + ", " + Description + ", " + ConsultationFee;
                u.insertAtrail("tblConsultations", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                //audit trail ends here
                db.SubmitChanges();
                MessageLabel.Text = "Record has been removed from the database.";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='ConsultationFeesView.aspx';</script>");
                getData();
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected service charge list record.";
            MessageLabel.Focus();
        }
    }
}