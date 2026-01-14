using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

public partial class admin_StaffDeactivatex : System.Web.UI.UserControl
{
    SMSDataClassDataContext sd = new SMSDataClassDataContext();
    HttpCookie user = HttpContext.Current.Request.Cookies["UserInfo"];
    private string UserName, sname, RoleDesc, staffPosition, ICNO;
    private int RoleId, StaffID, TeacherLevelId, SchoolId;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (user != null)
        {
            RoleId = Convert.ToInt32(user.Values["RoleId"]);
            sname = user.Values["sname"];
            UserName = user.Values["UserName"];
            ICNO = user.Values["ICNO"];
            RoleDesc = user.Values["RoleDesc"];
            staffPosition = user.Values["staffPosition"];
            StaffID = Convert.ToInt32(user.Values["StaffID"]);
            SchoolId = Convert.ToInt32(user.Values["SchoolId"]);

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
    protected void getData()
    {
        if (UserName == "PAdmin" || RoleDesc == "HOS")
        {
            var st = from s in sd.Staffs
                     join t in sd.TeacherClassAssignments on s.StaffID equals t.StaffTeacherID
                     where t.LevelID <= 9
                     && (s.ICNO != "fma" || s.ICNO != "PAdmin" || s.ICNO != "HAdmin")
                     //&& (s.Status == "ACTIVE" || s.Status == "Active")
                  && s.SchoolId == SchoolId
                     select new
                     {
                         s.ICNO,
                         s.HomeTel,
                         s.Gender,
                         s.Email,
                         s.Address,
                         s.City,
                         s.DOB,
                         s.FirstName,
                         s.LastName,
                         s.MaritalStatus,
                         s.Mobile,
                         s.Nationality,
                         s.Religion,
                         s.Password,
                         s.PostCode,
                         s.Role,
                         s.RoleDesc,
                         s.StaffID,
                         s.State,
                         s.staffqualification,
                         s.staffPosition,
                         s.SchoolId,
                         s.staffcategoryid,
                         s.Staffcategory.description,
                         StaffStatus = s.Status
                     };
            if (st.Count() > 0)
            {
                GridViewData.DataSource = st;
                GridViewData.DataBind();
                grid1.Visible = true;

                xxx.Visible = true;
                TakeAction.Visible = true;
            }

        }
        else if (UserName == "HAdmin" || RoleDesc == "Principal")
        {
            var st = from s in sd.Staffs
                     join t in sd.TeacherClassAssignments on s.StaffID equals t.StaffTeacherID
                     where t.LevelID >= 10
                      && (s.ICNO != "fma" || s.ICNO != "PAdmin" || s.ICNO != "HAdmin")
                     //&& (s.Status == "ACTIVE" || s.Status == "Active")
                  && s.SchoolId == SchoolId
                     select new
                     {
                         s.ICNO,
                         s.HomeTel,
                         s.Gender,
                         s.Email,
                         s.Address,
                         s.City,
                         s.DOB,
                         s.FirstName,
                         s.LastName,
                         s.MaritalStatus,
                         s.Mobile,
                         s.Nationality,
                         s.Religion,
                         s.Password,
                         s.PostCode,
                         s.Role,
                         s.RoleDesc,
                         s.StaffID,
                         s.State,
                         s.staffqualification,
                         s.staffPosition,
                         s.SchoolId,
                         s.staffcategoryid,
                         s.Staffcategory.description,
                         StaffStatus = s.Status
                     };
            if (st.Count() > 0)
            {
                GridViewData.DataSource = st;
                GridViewData.DataBind();
                grid1.Visible = true;

                xxx.Visible = true;
                TakeAction.Visible = true;
            }

        }
        else
        {


            var st = from s in sd.Staffs
                     where (s.ICNO != "fma" || s.ICNO != "PAdmin" || s.ICNO != "HAdmin")
                     //&& (s.Status == "ACTIVE" || s.Status == "Active")
                  && s.SchoolId == SchoolId
                     select new
                     {
                         s.ICNO,
                         s.HomeTel,
                         s.Gender,
                         s.Email,
                         s.Address,
                         s.City,
                         s.DOB,
                         s.FirstName,
                         s.LastName,
                         s.MaritalStatus,
                         s.Mobile,
                         s.Nationality,
                         s.Religion,
                         s.Password,
                         s.PostCode,
                         s.Role,
                         s.RoleDesc,
                         s.StaffID,
                         s.State,
                         s.staffqualification,
                         s.staffPosition,
                         s.SchoolId,
                         s.staffcategoryid,
                         s.Staffcategory.description,
                         StaffStatus = s.Status
                     };
            if (st.Count() > 0)
            {
                GridViewData.DataSource = st;
                GridViewData.DataBind();
                grid1.Visible = true;

                xxx.Visible = true;

                TakeAction.Visible = true;
            }
        }
                     
        
        
    }
    protected void PrintPayrollButton_Click(object sender, EventArgs e)
    {
        PrintHelper.PrintWebControl(grid1);
    }
    protected void Submit(object sender, EventArgs e)
    {
        string FullName = Request.Form[txtSearch.UniqueID];
        string StaffID = Request.Form[hfStaffId.UniqueID];

        try
        {
            if (UserName == "PAdmin" || RoleDesc == "HOS")
            {
                var st = from s in sd.Staffs
                        join t in sd.TeacherClassAssignments on s.StaffID equals t.StaffTeacherID
                        where s.StaffID == Int32.Parse(StaffID) && t.LevelID <= 9
                        && (s.ICNO != "fma" || s.ICNO != "PAdmin" || s.ICNO != "HAdmin")
                        //&& (s.Status == "ACTIVE" || s.Status == "Active")
                     && s.SchoolId == SchoolId
                     select new
                     {
                         s.ICNO,
                         s.HomeTel,
                         s.Gender,
                         s.Email,
                         s.Address,
                         s.City,
                         s.DOB,
                         s.FirstName,
                         s.LastName,
                         s.MaritalStatus,
                         s.Mobile,
                         s.Nationality,
                         s.Religion,
                         s.Password,
                         s.PostCode,
                         s.Role,
                         s.RoleDesc,
                         s.StaffID,
                         s.State,
                         s.staffqualification,
                         s.staffPosition,
                         s.SchoolId,
                         s.staffcategoryid,
                         s.Staffcategory.description,
                         StaffStatus = s.Status
                     };
            if (st.Count() > 0)
            {
                GridViewData.DataSource = st;
                GridViewData.DataBind();
                grid1.Visible = true;
            }

                      }
            else if (UserName == "HAdmin" || RoleDesc == "Principal")
            {
                var st = from s in sd.Staffs
                        join t in sd.TeacherClassAssignments on s.StaffID equals t.StaffTeacherID
                        where s.StaffID == Int32.Parse(StaffID) && t.LevelID >= 10
                         && (s.ICNO != "fma" || s.ICNO != "PAdmin" || s.ICNO != "HAdmin")
                        //&& (s.Status == "ACTIVE" || s.Status == "Active")
                     && s.SchoolId == SchoolId
                        select new
                        {
                            s.ICNO,
                            s.HomeTel,
                            s.Gender,
                            s.Email,
                            s.Address,
                            s.City,
                            s.DOB,
                            s.FirstName,
                            s.LastName,
                            s.MaritalStatus,
                            s.Mobile,
                            s.Nationality,
                            s.Religion,
                            s.Password,
                            s.PostCode,
                            s.Role,
                            s.RoleDesc,
                            s.StaffID,
                            s.State,
                            s.staffqualification,
                            s.staffPosition,
                            s.SchoolId,
                            s.staffcategoryid,
                            s.Staffcategory.description,
                            StaffStatus = s.Status
                        };
                if (st.Count() > 0)
                {
                    GridViewData.DataSource = st;
                    GridViewData.DataBind();
                    grid1.Visible = true;
                }

            }
            else
            {


                var st = from s in sd.Staffs
                         where s.StaffID == Int32.Parse(StaffID)
                         && (s.ICNO != "fma" || s.ICNO != "PAdmin" || s.ICNO != "HAdmin")
                         //&& (s.Status == "ACTIVE" || s.Status == "Active")
                      && s.SchoolId == SchoolId
                         select new
                         {
                             s.ICNO,
                             s.HomeTel,
                             s.Gender,
                             s.Email,
                             s.Address,
                             s.City,
                             s.DOB,
                             s.FirstName,
                             s.LastName,
                             s.MaritalStatus,
                             s.Mobile,
                             s.Nationality,
                             s.Religion,
                             s.Password,
                             s.PostCode,
                             s.Role,
                             s.RoleDesc,
                             s.StaffID,
                             s.State,
                             s.staffqualification,
                             s.staffPosition,
                             s.SchoolId,
                             s.staffcategoryid,
                             s.Staffcategory.description,
                             StaffStatus = s.Status
                         };
                if (st.Count() > 0)
                {
                    GridViewData.DataSource = st;
                    GridViewData.DataBind();
                    grid1.Visible = true;
                }
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
            MessageLabel.Visible = true;
        }
    }
    protected void nameDropDownList4_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            var u = from s in sd.Staffs
                    where s.staffcategoryid == Convert.ToInt32(txtSearch.Text)
                    && s.ICNO != "fma"
                    && s.SchoolId == SchoolId
                    orderby s.FirstName
                    select new
                    {
                        s.ICNO,
                        s.HomeTel,
                        s.Gender,
                        s.Email,
                        s.Address,
                        s.City,
                        s.DOB,
                        s.FirstName,
                        s.LastName,
                        s.MaritalStatus,
                        s.Mobile,
                        s.Nationality,
                        s.Religion,
                        s.Password,
                        s.PostCode,
                        s.Role,
                        s.RoleDesc,
                        s.StaffID,
                        s.State,
                        s.staffqualification,
                        s.staffPosition,
                        s.SchoolId,
                        s.staffcategoryid,
                        s.Staffcategory.description,
                        StaffStatus = s.Status
                    };
            if (u != null)
            {
                GridViewData.DataSource = u;
                GridViewData.DataBind();
            }
        }
        catch (Exception c)
        {
            MessageLabel.Text = c.Message;
        }
    }
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        switch (e.CommandName)
        {
            case ("Edt"):
                string id = Convert.ToString(e.CommandArgument);
                hfSelectedRecord.Value = id;
                // Response.Redirect("StaffEdit?passid=" + e.CommandArgument.ToString());
                break;
        }
    }
    protected void GridViewData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        getData();
    }

    protected void StatusBtn_Click(object sender, EventArgs e)
    {
        try
        {
            getCHeckedBox();
        }
        catch (Exception ex)
        {
            string msg = ex.Message;
            if (msg.Contains("A connection attempt failed "))
            {
                Response.Write("<script language='javascript'>window.alert('We could not contact the email server. Order Email Notification failed to send.');</script>");
            }
        }
    }

    protected void GridViewData_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        foreach (ListViewItem row in GridViewData.Items)
        {
            HtmlInputCheckBox chk = (HtmlInputCheckBox)row.FindControl("StatuChk");
            Label Staffstatusid = (Label)row.FindControl("Staffstatusid");
            if (Staffstatusid.Text == "Active")
            {
                chk.Disabled = false;
            }
            else
            {
                chk.Disabled = true;
            }

        }

    }

    protected void getCHeckedBox()
    {

        foreach (ListViewItem row in GridViewData.Items)
        {
            HtmlInputCheckBox chk = (HtmlInputCheckBox)row.FindControl("StatuChk");
            ImageButton imgBtnEdit = (ImageButton)row.FindControl("imgBtnEdit");
            Label Staffstatusid = row.FindControl("Staffstatusid") as Label;
            if (chk != null && chk.Checked)
            {
                string status = Staffstatusid.Text;
                string Staffid = imgBtnEdit.CommandArgument.ToString();
                string StaffStatus = StatusRadioButtonList.SelectedValue;

                var sta = (from rd in sd.Staffs
                           where rd.StaffID == Convert.ToInt32(Staffid)
                           select rd).ToList().SingleOrDefault();
                if (sta != null)
                {
                    //NOTE: The Staff Status field in the database is used to store Active or Not Active.

                    sta.Status = StaffStatus;
                    sd.SubmitChanges();
                }

            }

        }
        string webexp = "Record(s) updated with: " + StatusRadioButtonList.SelectedValue + " Status";
        Response.Write("<script language='javascript'>window.alert('" + webexp + "');window.location='/Aadm/StaffView';</script>");

    }



}