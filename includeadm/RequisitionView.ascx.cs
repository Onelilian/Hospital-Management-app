using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_RequisitionView : System.Web.UI.UserControl
{
    
    private string EmployeeNumber, sname, RoleDesc, RoleId, id;
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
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
            string Message = "Error encountered while loading page, you will be redirected from this page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
        }
    }
    void getdata()
    {
        try {
            var q = from o in db.Requisitions
                    join y in db.Staffs on o.RequestedBy equals y.StaffID
                    orderby o.RequisitionId descending
                    select new
                    {
                        DrugId = o.Drug.DrugDescription,
                        o.FromWho,
                        o.Description,
                        o.RequestedByRemark,
                        o.ApprovedByRemark,
                        o.RequisitionId,
                        o.DrugRequistionId,
                        CostPerUnitSupplied = string.Format("{0:c}", o.CostPerUnitSupplied),
                        o.ApprovedDate,
                        o.QuantityRequired,
                        RequestedBy = y.StaffCategory.StaffCatDescr + " " + y.FirstName + " " + y.LastName,
                        o.RequestedDate,
                        o.RequisitionDate,
                        o.ToWho,
                        o.UnitsSupplied,
                        o.ValueSupplied,
                        ApprovedBy = o.Staff.StaffCategory.StaffCatDescr + " " + o.Staff.FirstName + " " + o.Staff.LastName,
                    };
            if (q.Count() > 0)
            {
                GridViewData.DataSource = q;
                GridViewData.DataBind();
                grid1.Visible = true;
            }
            else
            {
                string Message = "No requisition record found.";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception)
        {
            MessageLabel.Text = "Database sever error, try again later.";
            MessageLabel.Focus();
        }
    }
    protected void Submit(object sender, EventArgs e)
    {
        try
        {
            string StaffName = Request.Form[txtSearch.UniqueID];
            int StaffID = Convert.ToInt32(Request.Form[hfStaffId.UniqueID]);

            var c = from o in db.Requisitions
                    join y in db.Staffs on o.RequestedBy equals y.StaffID
                    where o.RequestedBy == StaffID
                    select new
                    {
                        DrugId = o.Drug.DrugDescription,
                        o.FromWho,
                        o.Description,
                        o.RequestedByRemark,
                        o.ApprovedByRemark,
                        o.DrugRequistionId,
                        o.RequisitionId,
                        CostPerUnitSupplied = string.Format("{0:c}", o.CostPerUnitSupplied),
                        o.ApprovedDate,
                        o.QuantityRequired,
                        RequestedBy = y.StaffCategory.StaffCatDescr + " " + y.FirstName + " " + y.LastName,
                        o.RequestedDate,
                        o.RequisitionDate,
                        o.ToWho,
                        o.UnitsSupplied,
                        o.ValueSupplied,
                        ApprovedBy = o.Staff.StaffCategory.StaffCatDescr + " " + o.Staff.FirstName + " " + o.Staff.LastName,
                    };
            if (c != null)
            {
                GridViewData.DataSource = c;
                GridViewData.DataBind();
                GridViewData.Visible = true;
                grid1.Visible = true;
            }
            else
            { 
                string Message = "No requisition record found for selected patient!";
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception s)
        {
            //MessageLabel.Text = s.Message;
           // MessageLabel.Focus();
        }
    }
    protected void GridViewData_ItemCommand(object sender, ListViewCommandEventArgs e)
    {
        try
        {
            //    //This checks for the list of record in requisition table
            //    int id;
            //    var s = (from q in db.Requisitions
            //             select q).ToList();
            //    if(s.Count() > 0)
            //    {
            //        foreach(var w in s)
            //        {
            //            //passes the value of drugReqid to Id
            //           id = Convert.ToInt32(w.DrugRequistionId);

            //            switch (e.CommandName)
            //            {
            //                //==== This case will fire when link button placed
            //                //==== inside Listview having command name "Delte" is clicked.
            //                case ("Del"):
            //                    //==== Getting id of the selelected record(We have passed on link button's command argument property).

            //                    //==== Call delete method and pass id as argument.
            //                    deleteLab(id);
            //                    MessageLabel.Text = "Record has been removed from the database.";
            //                    string Message = MessageLabel.Text;
            //                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='RequisitionView.aspx';</script>");
            //                    break;
            //                    //==== This case will fire when link button placed
            //                    //==== inside ListView having command name "Edt" is clicked.
            //                    case ("Edt"):
            //                    //==== Getting id of the selelected record(We have passed on link button's command argument property).                       
            //                    Response.Redirect("RequisitionAdd.aspx?id=" + id);
            //                    //=== we will store id into hiddenfield so that we can use it later during update process.
            //                    break;
            //            }
            //        }
            //    }             
            switch (e.CommandName)
            {
                //==== This case will fire when link button placed
                //==== inside Listview having command name "Delte" is clicked.

                case ("Del"):
                    //==== Getting id of the selelected record(We have passed on link button's command argument property).
                    string id = Convert.ToString(e.CommandArgument);
                    //==== Call delete method and pass id as argument.
                    deleteLab(id);

                    break;

                //==== This case will fire when link button placed
                //==== inside ListView having command name "Edt" is clicked.
                case ("Edt"):
                    //==== Getting id of the selelected record(We have passed on link button's command argument property).
                    id = Convert.ToString(e.CommandArgument);
                    Response.Redirect("RequisitionAdd.aspx?id=" + id);
                    //=== we will store id into hiddenfield so that we can use it later during update process.
                    break;
            }
        }
        catch(Exception ex)
        {
            //
        }
    }
    void deleteLab(string id)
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

                var deleteLabDetails = from details in db.Requisitions
                                       where details.RequisitionId == Convert.ToInt32(id)
                                       select details;
                foreach (var detail in deleteLabDetails)
                {
                    db.Requisitions.DeleteOnSubmit(detail);
                }

                var au = (from i in db.Requisitions
                          where i.RequisitionId == Convert.ToInt32(id)
                          select i).SingleOrDefault();
                if (au != null)
                {
                    string RequisitionId = au.RequisitionId.ToString();
                    string DrugRequisitionId = au.DrugRequistionId.ToString();
                    string NumOfDrugs = au.NumOfDrugs.ToString();
                    string RequisitionDate = au.RequisitionDate;
                    string FromWho = au.FromWho;
                    string ToWhom = au.ToWho;
                    string DrugId = au.DrugId.ToString();
                    string Description = au.Description;
                    string QuantityRequired = au.QuantityRequired.ToString();
                    string UnitsSupplied = au.UnitsSupplied;
                    string CostPerUnitSupplied = au.CostPerUnitSupplied.ToString();
                    string ValueSupplied = au.ValueSupplied;
                    string RequestedBy = au.RequestedBy.ToString();
                    string RequestedDate = au.RequestedDate;
                    string RequestedByRemark = au.RequestedByRemark;
                    string ApprovedBy = au.ApprovedBy.ToString();
                    string ApprovedByRemark = au.ApprovedByRemark;
                    string ApprovedDate = au.ApprovedDate;

                    //go and update audit trail 
                    UserAuditClass u = new UserAuditClass();
                    string fieldname, oldvalue, newvalue;
                    fieldname = oldvalue = newvalue = "";
                    //name & concatinate all the fields here
                    fieldname = "RequisitionId, DrugRequisitionId, NumOfDrugs, RequisitionDate, FromWho, ToWhom, DrugId, Description, QuantityRequired, UnitsSupplied, CostPerUnitSupplied, ValueSupplied, RequestedBy, RequestedDate, RequestedByRemark, ApprovedBy, ApprovedByRemark, ApprovedDate";
                    oldvalue = RequisitionId + ", " + DrugRequisitionId + ", " + NumOfDrugs + ", " + RequisitionDate + ", " + FromWho + ", " + ToWhom + ", " + DrugId + ", " + Description + ", " + QuantityRequired + ", " + UnitsSupplied + ", " + CostPerUnitSupplied + ", " + ValueSupplied + ", " + RequestedBy + ", " + RequestedDate + ", " + RequestedByRemark + ", " + ApprovedBy + ", " + ApprovedByRemark + ", " + ApprovedDate;
                    u.insertAtrail("Requisition", "Delete", EmployeeNumber, fieldname, oldvalue, " ");
                    //audit trail ends here
                    db.SubmitChanges();
                    MessageLabel.Text = "Record has been removed from the database.";
                    string Message = MessageLabel.Text;
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='RequisitionView.aspx';</script>");
                    getdata();
                }
            }
        }
        catch (Exception ex)
        {
            MessageLabel.Text = "Unable to delete selected requisition record, please try again.";
            MessageLabel.Focus();
        }
    }
    protected void LVData_PagePropertiesChanging(object sender, PagePropertiesChangingEventArgs e)
    {
        DataPager1.SetPageProperties(e.StartRowIndex, e.MaximumRows, false);
        grid1.Visible = true;
        getdata();
    }
}