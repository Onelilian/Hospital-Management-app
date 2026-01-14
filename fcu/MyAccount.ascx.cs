using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class include_MyAccount : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, StaffId, sname, RoleDesc, RoleId, id;

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            HttpCookie user = Request.Cookies["UserInfo"];
            if (user != null)
            {
                RoleId = user.Values["RoleId"];
                sname = user.Values["sname"];
                EmployeeNumber = user.Values["EmployeeNumber"];
                RoleDesc = user.Values["Rolename"];
                StaffId = user.Values["StaffId"];

                if (!IsPostBack)
                {
                    getData();
                }
            }
            else
            {
                FormsAuthentication.RedirectToLoginPage();
            }
        }
        catch (Exception c)
        {
            //
        }
    }

    protected void getData()
    {
        try
        {
            var st = from s in db.Staffs
                     join c in db.StaffCategories on s.StaffCatID equals c.StaffCategoryID
                     join k in db.Roles on s.RoleId equals k.Roleid
                     where s.StaffID == Convert.ToInt32(StaffId)
                     orderby s.FirstName
                     select new
                     {
                         s.StaffNumber,
                         s.Gender,
                         s.Email,
                         s.Address,
                         StaffRole = k.RoleName,
                         StaffCategory = c.StaffCatDescr,
                         s.DOB,
                         s.FirstName,
                         s.LastName,
                         s.Mobile,
                         s.StaffID,
                     };

            if (st.Count() > 0)
            {
                StaffGridViewProfile.DataSource = st;
                StaffGridViewProfile.DataBind();
                grid1.Visible = true;
                panel1.Visible = true;

            }
            else
            {
                //
            }
        }
        catch (Exception e)
        {
            //
        }

    }

    protected void PrintPayrollButton_Click(object sender, EventArgs e)
    {
      //  PrintHelper.PrintWebControl(grid1);
    }

    protected void StaffGridViewProfile_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        //set current page startindex, max rows and rebind to false
        // lvDataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        //rebind List View
        getData();
        grid1.Visible = true;
    }

    //========= Edit,Delete buttons inside ListView.
    protected void StaffGridViewProfile_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        //====== Here we use switch state to distinguish which link button is clicked based 
        //====== on command name supplied to the link button.
        switch (e.CommandName)
        {

            //==== This case will fire when link button placed
            //==== inside ListView having command name "Edt" is clicked.
            case ("Edt"):

                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                //int id = Convert.ToInt32(e.CommandArgument);
                // Response.Redirect("Delegateuseruc.aspx?passid=" + id);
                //==== Call delete method and pass id as argument.
                // bindEmployeeDetailToEdit(id);

                //=== we will store id into hiddenfield so that we can use it later during update process.
                hfSelectedRecord.Value = id.ToString();

                break;
            case ("Sel"):

                //==== Getting id of the selelected record(We have passed on link button's command argument property).
                //id = Convert.ToInt32(e.CommandArgument);
                //=== we will store id into hiddenfield so that we can use it later during update process.
                hfSelectedRecord.Value = id.ToString();

                //Response.Redirect("Staffadd.aspx?passid=" + e.CommandArgument.ToString());

                break;
        }
    }

}