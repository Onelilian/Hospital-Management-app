using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MyAccount : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
    }

    protected void FetchStaff()
    {
        //try
        //{
        //    var st = (from s in sd.Staffs
        //              where s.ICNO == UserName
        //              select new
        //              {
        //                  s.ICNO,
        //                  s.HomeTel,
        //                  s.Gender,
        //                  s.Email,
        //                  s.Address,
        //                  s.City,
        //                  s.DOB,
        //                  Name = s.FirstName + " " + s.LastName,
        //                  s.MaritalStatus,
        //                  s.Mobile,
        //                  s.Nationality,
        //                  s.Religion,
        //                  s.Password,
        //                  s.PostCode,
        //                  s.Role,
        //                  s.RoleDesc,
        //                  s.StaffID,
        //                  s.State,
        //                  s.staffqualification,
        //                  s.staffPosition,
        //                  s.staffcategoryid,
        //                  s.Staffcategory.description

        //              }).Distinct();

        //    gridCart.DataSource = st;
        //    gridCart.DataBind();
        //}
        //catch (Exception)
        //{
        //    //
        //}
    }
}