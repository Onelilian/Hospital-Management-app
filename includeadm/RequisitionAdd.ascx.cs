using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_RequisitionAdd : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private string EmployeeNumber, sname, RoleDesc, staffID, RoleId, id, edate, staffCat;
    private int StaffCatID;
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
                    staffCat = CookieValue.Values["StaffCatDescr"];
                    staffID = CookieValue.Values["StaffId"];
                    StaffCatID = Convert.ToInt32(CookieValue.Values["StaffCatID"]);

                if (this.Page.Request["id"] == null)
                {
                    var c = from i in db.Requisitions
                            select new
                            {
                                Drugddl = "",
                                txtDescr = "",
                                txtqty = "",
                                txtUnit = "",
                                txtCost = "",
                                txtValue = "",
                                Drugddll = "",
                                Descrtxt = "",
                                qtytxt = "",
                                Unittxt = "",
                                Costtxt = "",
                                DrugIdd = "",
                                ReqId = ""
                            };
                    if (c.Count() > 0)
                    {
                        gvClotheReceived.DataSource = c;
                        gvClotheReceived.DataBind();
                    }
                    gvClotheReceived.Visible = true;
                    getdata();
                 }
                    else if (this.Page.Request["id"] != null)
                    {
                        getData();
                    }
                    if (RoleDesc == "Sadmin")
                    {
                        HeadPanel.Visible = true;
                        appro.Visible = true;
                    }                   
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login.aspx';</script>");
                }
            }
        }
        catch (Exception s)
        {
            string Message = "Error encountered while loading page, you will be redirected to view patient page.";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PatientView.aspx';</script>");
        }
    }

    //For edit
    protected void getData()
    {
        try
        {
            if (Page.Request["id"] != null)
            {
                id = (string)this.Page.Request["id"];
                SubmitButton.Text = "Edit";
                cloth.Visible = true;
                var req = (from i in db.Requisitions
                           where i.DrugRequistionId.ToString() == id
                           select i).ToList();
                if (req.Count() > 0)
                {
                    foreach (var a in req)
                    {
                        var mp = from um in db.Staffs
                                 where um.StaffID.ToString() == a.ApprovedBy.ToString()
                                 select new
                                 {
                                     Name = um.StaffCategory.StaffCatDescr + " " + um.FirstName + " " + um.LastName,
                                     um.StaffID
                                 };
                        if (mp.Count() > 0)
                        {
                            ddlapprove.DataSource = mp;
                            ddlapprove.DataTextField = "Name";
                            ddlapprove.DataValueField = "StaffID";
                            ddlapprove.DataBind();
                        }

                        var m = from um in db.Staffs
                                where um.StaffID.ToString() == a.RequestedBy.ToString()
                                select new
                                {
                                    Name = um.StaffCategory.StaffCatDescr + " " + um.FirstName + " " + um.LastName,
                                    um.StaffID
                                };
                        if (m.Count() > 0)
                        {
                            ddlreqby.DataSource = m;
                            ddlreqby.DataTextField = "Name";
                            ddlreqby.DataValueField = "StaffID";
                            ddlreqby.DataBind();
                        }

                        txtD.Text = a.RequisitionDate;
                        txtFrom.Text = a.FromWho;
                        txtTo.Text = a.ToWho;
                        txtDate.Text = a.ApprovedDate;
                        ddlclothcat.SelectedValue = Convert.ToString(a.NumOfDrugs);
                        ddlreqRem.SelectedValue = a.RequestedByRemark;
                        ddlRemarkApp.SelectedValue = a.ApprovedByRemark;

                        var c = from i in db.Requisitions
                                where i.DrugRequistionId.ToString() == id
                                select new
                                {
                                    Drugddl = i.Drug.DrugDescription,
                                    Descrtxt = i.Description,
                                    qtytxt = i.QuantityRequired,
                                    Unittxt = i.UnitsSupplied,
                                    Costtxt = i.CostPerUnitSupplied,
                                    DrugIdd = i.DrugId,
                                    ReqId = i.RequisitionId
                                };
                        if (c.Count() > 0)
                        {
                            gvClotheReceived.DataSource = c;
                            gvClotheReceived.DataBind();

                            for (int u = 0; u <= gvClotheReceived.Items.Count - 1; u++)
                            {
                                DropDownList ddlDrugs = (gvClotheReceived.Items[u].FindControl("ddlDrug") as DropDownList);
                                HiddenField drugtxt = (gvClotheReceived.Items[u].FindControl("txtDrugid") as HiddenField);
                                HiddenField RowId = (gvClotheReceived.Items[u].FindControl("ReqId") as HiddenField);
                                TextBox txtqty = (TextBox)gvClotheReceived.Items[u].FindControl("txtqty");
                                TextBox txtDescr = (TextBox)gvClotheReceived.Items[u].FindControl("txtDescr");
                                TextBox txtUnit = (TextBox)gvClotheReceived.Items[u].FindControl("txtUnit");
                                TextBox txtCost = (TextBox)gvClotheReceived.Items[u].FindControl("txtCost");

                                int did = Convert.ToInt32(drugtxt.Value);
                                int rowidx = Convert.ToInt32(RowId.Value);
                                var sp = from s in db.Drugs
                                         select new
                                         {
                                             s.DrugId,
                                             s.DrugDescription
                                         };
                                if (sp.Count() > 0)
                                { 
                                    ddlDrugs.DataSource = sp;
                                    ddlDrugs.DataTextField = "DrugDescription";
                                    ddlDrugs.DataValueField = "DrugId";
                                    ddlDrugs.DataBind();
                                    ddlDrugs.Items.Insert(0, "Select Drug");
                                    
                                }

                                var pd = (from i in db.Requisitions
                                where i.RequisitionId == rowidx
                                          select i).SingleOrDefault();
                                if (pd != null)
                                {
                                    ddlDrugs.SelectedValue = Convert.ToString(pd.DrugId);
                                    txtqty.Text = Convert.ToString(pd.QuantityRequired);
                                    ddlDrugs.SelectedValue = pd.DrugId.ToString();
                                    txtDescr.Text = Convert.ToString(pd.Description);
                                    txtUnit.Text = Convert.ToString(pd.UnitsSupplied);
                                    txtCost.Text = Convert.ToString(pd.CostPerUnitSupplied);
                                }
                            }
                        }
                    }
                }

            }
        }
        catch(Exception ex)
        {
            //
        }
    }  //end of edit
    protected void getdata()
    {
        try
        {
            var pr = from i in db.Staffs
                     where i.StaffCatID == StaffCatID
                     select new
                     {
                         name = i.StaffCategory.StaffCatDescr + " " + i.FirstName + " " + i.LastName,
                         i.StaffID
                     };
            if (pr.Count() > 0)
            {
                ddlreqby.DataSource = pr;
                ddlreqby.DataTextField = "name";
                ddlreqby.DataValueField = "StaffID";
                ddlreqby.DataBind();
            }
            
            var q = from w in db.Staffs
                     where w.StaffNumber == EmployeeNumber
                    select new
                    {
                        name = w.StaffCategory.StaffCatDescr + " " + w.FirstName + " " + w.LastName,
                        w.StaffID
                    };
            if (q.Count() > 0)
            {
                ddlapprove.DataSource = q;
                ddlapprove.DataTextField = "name";
                ddlapprove.DataValueField = "StaffID";
                ddlapprove.DataBind();
            }
        }
        catch (Exception u)
        {
            //MessageLabel.Text = "";
            //MessageLabel.Focus();
        }
    }
    protected void ContinueButton_Click(object sender, EventArgs e)
    {
        try {
            if (ddlclothcat.SelectedItem.Text != "Select No. of Drugs")
            {
                var c = from i in db.Requisitions
                        select new
                        {
                            Drugddl = "",
                            txtDescr = "",
                            txtqty = "",
                            txtUnit = "",
                            txtCost = "",
                            txtValue = "",
                            Drugddll = "",
                            Descrtxt = "",
                            qtytxt = "",
                            Unittxt = "",
                            Costtxt = "",
                            DrugIdd = "",
                            ReqId = ""
                        };
                if (c.Count() > 0)
                {
                    gvClotheReceived.DataSource = c;
                    gvClotheReceived.DataBind();
                }
                cloth.Visible = true;
                MessageLabel.Text = "";
                GenerateRows(Convert.ToInt32(ddlclothcat.SelectedValue));
                hideId.Text = DrugRequsitionId();
            }
            else
            {
                cloth.Visible = false;
                MessageLabel.Text = "Select Number of Drug(s)";
                string Message = MessageLabel.Text;
                Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
            }
        }
        catch (Exception)
        {
            //MessageLabel.Text = "";
        }
    }
    void GenerateRows(int intRowCout)
    {
        try
        {
            DataRow workRow;
            DataTable workTable = new DataTable();
            workTable.Columns.Add("ddlDrug", typeof(System.String));
            workTable.Columns.Add("ddlclothcat", typeof(System.String));
            workTable.Columns.Add("txtDescr", typeof(System.String));
            workTable.Columns.Add("txtqty", typeof(System.String));
            workTable.Columns.Add("txtUnit", typeof(System.String));
            workTable.Columns.Add("txtCost", typeof(System.String));
            workTable.Columns.Add("txtValue", typeof(System.String));
            workTable.Columns.Add("Drugddll", typeof(System.String));
            workTable.Columns.Add("Descrtxt", typeof(System.String));
            workTable.Columns.Add("qtytxt", typeof(System.String));
            workTable.Columns.Add("Unittxt", typeof(System.String));
            workTable.Columns.Add("Costtxt", typeof(System.String));
            workTable.Columns.Add("DrugIdd", typeof(System.String));
            workTable.Columns.Add("ReqId", typeof(System.String));
            for (int i = 1; i <= intRowCout; i++)
            {
                workRow = workTable.NewRow();
                workRow["ddlDrug"] = string.Empty;
                workRow["txtqty"] = string.Empty;
                workRow["txtDescr"] = string.Empty;
                workRow["txtUnit"] = string.Empty;
                workRow["txtCost"] = string.Empty;
                workRow["txtValue"] = string.Empty;
                workRow["ddlclothcat"] = string.Empty;
                workRow["Drugddll"] = string.Empty;
                workRow["Descrtxt"] = string.Empty;
                workRow["qtytxt"] = string.Empty;
                workRow["Unittxt"] = string.Empty;
                workRow["Costtxt"] = string.Empty;
                workRow["DrugIdd"] = string.Empty;
                workRow["ReqId"] = string.Empty;
                workTable.Rows.Add(workRow);
            }
            gvClotheReceived.DataSource = workTable;
            gvClotheReceived.DataBind();
        }
        catch (Exception a)
        {
            //MessageLabel.Text = "";
        }
    }
    protected void gvClotheReceived_ItemDataBound(object sender, ListViewItemEventArgs e)
    {
        try
        {
            if (this.Page.Request["id"] == null)
            {
                DropDownList ddlDrugs = (e.Item.FindControl("ddlDrug") as DropDownList);
                var sp = from s in db.Drugs
                         select new
                         {
                             s.DrugId,
                             s.DrugDescription
                         };
                if (sp.Count() > 0)
                {
                    ddlDrugs.DataSource = sp;
                    ddlDrugs.DataTextField = "DrugDescription";
                    ddlDrugs.DataValueField = "DrugId";
                    ddlDrugs.DataBind();
                    ddlDrugs.Items.Insert(0, "Select Drug");
                }
            }
        }
        catch(Exception ex)
        {
            //
        }
    }
    protected string DrugRequsitionId()
    {
        Random p = new Random();
        int id = p.Next(1, 800);
        string str = id.ToString("D4");
        string year = DateTime.Now.ToString("yy");
        string day = DateTime.Now.ToString("dd");
        string month = DateTime.Now.ToString("MM");
        string sid = year + day + month + str;//passes all the code to SID that makes a one time pass code for parents
        return sid;
    }
    protected void InsertData(string Descr, string unit, decimal cost, decimal value, int qty, int dId)
    {
        try
        {
            Requisition r = new Requisition();
            r.ApprovedBy = Convert.ToInt32(ddlapprove.SelectedValue);
            r.ApprovedByRemark = ddlRemarkApp.SelectedValue;
            r.ApprovedDate = txtD.Text;
            r.RequestedBy = Convert.ToInt32(ddlreqby.SelectedValue);
            r.RequestedByRemark = ddlreqRem.SelectedValue;
            r.RequisitionDate = txtDate.Text;
            r.RequestedDate = DateTime.Now.ToString("yyyy-MM-dd");
            r.ToWho = txtTo.Text;
            r.FromWho = txtFrom.Text;
            r.Description = Descr;
            r.DrugRequistionId = Convert.ToInt32(hideId.Text);
            r.NumOfDrugs = Convert.ToInt32(ddlclothcat.SelectedValue);
            r.UnitsSupplied = unit;
            r.QuantityRequired = Convert.ToInt32(qty);
            r.CostPerUnitSupplied = Convert.ToInt32(cost);
            r.ValueSupplied = Convert.ToString(value);
            r.DrugId = Convert.ToInt32(dId);

            db.Requisitions.InsertOnSubmit(r);
            db.SubmitChanges();

            //go and update audit trail 
            UserAuditClass u = new UserAuditClass();
            string fieldname, oldvalue, newvalue;
            fieldname = oldvalue = newvalue = "";
            //name & concatinate all the fields here
            fieldname = "RequisitionId, DrugRequisitionId, NumOfDrugs, RequisitionDate, FromWho, ToWhom, DrugId, Description, QuantityRequired, UnitsSupplied, CostPerUnitSupplied, ValueSupplied, RequestedBy, RequestedDate, RequestedByRemark, ApprovedBy, ApprovedByRemark, ApprovedDate";
            newvalue = r.RequisitionId.ToString() + ", " + r.DrugRequistionId.ToString() + ", " + r.NumOfDrugs.ToString() + ", " + r.RequisitionDate + ", " + r.FromWho + ", " + r.ToWho + ", " + r.DrugId.ToString() + ", " + r.Description + ", " + r.QuantityRequired.ToString() + ", " + r.UnitsSupplied + ", " + r.CostPerUnitSupplied.ToString() + ", " + r.ValueSupplied + ", " + r.RequestedBy.ToString() + ", " + r.RequestedDate + ", " + r.RequestedByRemark + ", " + r.ApprovedBy.ToString() + ", " + r.ApprovedByRemark + ", " + r.ApprovedDate;
            u.insertAtrail("Requisition", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
            //audit trail ends here
        }
        catch(Exception ex)
        {
            //MessageLabel.Text = "";
            //MessageLabel.Focus();
        }
    }
    protected void EditData(string Descr, string unit, decimal cost, decimal value, int qty, int dId, int did1)
    {
        try
        {
            if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                NoReadOnly();
            }
            else if (SubmitButton.Text == "Save")
            {
                if (Page.Request["id"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = (string)this.Page.Request["id"];

                        var req = (from i in db.Requisitions
                                   where i.RequisitionId == did1
                                   select i).ToList();
                        var au = (from i in db.Requisitions
                                  where i.RequisitionId == did1
                                  select i).SingleOrDefault();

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

                        if (req.Count() > 0)
                        {
                            foreach (var r in req)
                            {
                                r.ApprovedBy = Convert.ToInt32(ddlapprove.SelectedValue);
                                r.ApprovedByRemark = ddlRemarkApp.SelectedValue;
                                r.ApprovedDate = txtD.Text;
                                r.RequestedBy = Convert.ToInt32(ddlreqby.SelectedValue);
                                r.RequestedByRemark = ddlreqRem.SelectedValue;
                                r.RequisitionDate = txtDate.Text;
                                r.RequestedDate = DateTime.Now.ToString("yyyy-MM-dd");
                                r.ToWho = txtTo.Text;
                                r.FromWho = txtFrom.Text;
                                r.Description = Descr;
                                r.DrugRequistionId = Convert.ToInt32(dId);
                                r.NumOfDrugs = Convert.ToInt32(ddlclothcat.SelectedValue);
                                r.UnitsSupplied = unit;
                                r.QuantityRequired = Convert.ToInt32(qty);
                                r.CostPerUnitSupplied = Convert.ToInt32(cost);
                                r.ValueSupplied = Convert.ToString(value);
                                r.DrugId = Convert.ToInt32(dId);

                                db.SubmitChanges();

                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "RequisitionId, DrugRequisitionId, NumOfDrugs, RequisitionDate, FromWho, ToWhom, DrugId, Description, QuantityRequired, UnitsSupplied, CostPerUnitSupplied, ValueSupplied, RequestedBy, RequestedDate, RequestedByRemark, ApprovedBy, ApprovedByRemark, ApprovedDate";
                                newvalue = r.RequisitionId.ToString() + ", " + r.DrugRequistionId.ToString() + ", " + r.NumOfDrugs.ToString() + ", " + r.RequisitionDate + ", " + r.FromWho + ", " + r.ToWho + ", " + r.DrugId.ToString() + ", " + r.Description + ", " + r.QuantityRequired.ToString() + ", " + r.UnitsSupplied + ", " + r.CostPerUnitSupplied.ToString() + ", " + r.ValueSupplied + ", " + r.RequestedBy.ToString() + ", " + r.RequestedDate + ", " + r.RequestedByRemark + ", " + r.ApprovedBy.ToString() + ", " + r.ApprovedByRemark + ", " + r.ApprovedDate;
                                oldvalue = RequisitionId + ", " + DrugRequisitionId + ", " + NumOfDrugs + ", " + RequisitionDate + ", " + FromWho + ", " + ToWhom + ", " + DrugId + ", " + Description + ", " + QuantityRequired + ", " + UnitsSupplied + ", " + CostPerUnitSupplied + ", " + ValueSupplied + ", " + RequestedBy + ", " + RequestedDate + ", " + RequestedByRemark + ", " + ApprovedBy + ", " + ApprovedByRemark + ", " + ApprovedDate;
                                u.insertAtrail("Requisition", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here
                            }
                        }
                    }

                }
            }
        }
        catch(Exception ex)
        {
            //
        }
    }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        try
        {
            if (SubmitButton.Text == "Submit")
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

                        foreach (ListViewItem gv in gvClotheReceived.Items)
                        {
                            int dId = 0;
                            DropDownList drugddl = (DropDownList)gv.FindControl("ddlDrug");
                            dId = Convert.ToInt32(drugddl.SelectedValue);

                            string Descr = "";
                            TextBox Descrtxt = (TextBox)gv.FindControl("txtDescr");
                            Descr = Descrtxt.Text;

                            int qty = 0;
                            TextBox qtytxt = (TextBox)gv.FindControl("txtqty");
                            if (qtytxt.Text != "" || qty > 0)
                                qty = Convert.ToInt32(qtytxt.Text);
                            else
                            {
                                MessageLabel.Text = "Select quantity of Drug(s)";
                                string Mssg = MessageLabel.Text;
                                Response.Write("<script language='javascript'>window.alert('" + Mssg + "');</script>");
                            }

                            string unit = "";
                            TextBox Unittxt = (TextBox)gv.FindControl("txtUnit");
                            unit = Unittxt.Text;

                            decimal cost = 0;
                            TextBox Costtxt = (TextBox)gv.FindControl("txtCost");
                            cost = Convert.ToInt32(Costtxt.Text);

                            decimal value = 0;
                            value = Convert.ToDecimal(qty * cost);

                            InsertData(Descr, unit, cost, value, qty, dId);
                        }
                        string Message = "Requisition detail succefully added.";
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='RequisitionView.aspx';</script>");
                        //Response.Redirect("SalesAdd?passid=" + hideId.Text);
                    }
                }
                catch (Exception ex)
                {
                    MessageLabel.Text = "Unable to save requisition record, please try again later.";
                    MessageLabel.Focus();
                }

            }
            else if (SubmitButton.Text == "Edit")
            {
                SubmitButton.Text = "Save";
                NoReadOnly();
            }
            else if (SubmitButton.Text == "Save")
            {
                try
                {
                    foreach (ListViewItem gv in gvClotheReceived.Items)
                    {
                        HiddenField Iddetail = (gv.FindControl("ReqId") as HiddenField);
                        int did1 = Convert.ToInt32(Iddetail.Value);

                        int dId = 0;
                        DropDownList drugddl = (DropDownList)gv.FindControl("ddlDrug");
                        dId = Convert.ToInt32(drugddl.SelectedValue);

                        string Descr = "";
                        TextBox Descrtxt = (TextBox)gv.FindControl("txtDescr");
                        Descr = Descrtxt.Text;

                        int qty = 0;
                        TextBox qtytxt = (TextBox)gv.FindControl("txtqty");
                        if (qtytxt.Text != "" || qty > 0)
                            qty = Convert.ToInt32(qtytxt.Text);
                        else
                        {


                            MessageLabel.Text = "Select quantity of Drug(s)";
                            string Mssg = MessageLabel.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Mssg + "');</script>");
                        }

                        string unit = "";
                        TextBox Unittxt = (TextBox)gv.FindControl("txtUnit");
                        unit = Unittxt.Text;

                        decimal cost = 0;
                        TextBox Costtxt = (TextBox)gv.FindControl("txtCost");
                        cost = Convert.ToDecimal(Costtxt.Text);

                        decimal value = 0;
                        value = Convert.ToDecimal(qty * cost);

                        EditData(Descr, unit, cost, value, qty, dId, did1);
                    }
                    string Message = "Requisition Datail Successfully Updated.";
                    Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='RequisitionView.aspx';</script>");

                }
                catch (Exception s)
                {
                    MessageLabel.Text = "Unable to save requisition record, please try again.";
                    MessageLabel.Focus();
                }
            }
                
        }
        catch (Exception a)
        {
           // MessageLabel.Text = "Unable to submit";
        }
    }
    protected void NoReadOnly()
    {

    }
    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("RequisitionView.aspx");
        }
        catch(Exception ex)
        {
            string Message = "Page not found!";
            Response.Write("<script language='javascript'>window.alert('" + Message + "');</script>");
        }
    }

    protected void ddlDrug_SelectedIndexChanged(object sender, EventArgs e)
    {
         try
        {
        foreach (ListViewItem gv in gvClotheReceived.Items)
        {
            //HiddenField RowId = (gv.FindControl("ReqId") as HiddenField); 
            //HiddenField txtDrugid = (HiddenField)gv.FindControl("txtDrugid");

            //DropDownList ddldrug = (DropDownList)gv.FindControl("ddlDrug");           
            //TextBox txtqty = (TextBox)gv.FindControl("txtqty");
            //if (!string.IsNullOrEmpty(RowId.Value))
            //{
            //    int ReqIdx = Convert.ToInt32(RowId.Value);
            //}
            ////int drugid = Convert.ToInt32(ddldrug.SelectedValue);
            //if (!string.IsNullOrEmpty(txtqty.Text))
            //{
            //    int qty = Convert.ToInt32(txtqty.Text);
            //}

            //var ha = (from i in db.StockOnHands
            //          where i.ItemId == drugid
            //          select i).SingleOrDefault();
            //if (ha != null)
            //{
            //    if (ha.QtyOnHand > 0)
            //    {

            //    }
            //}

        }
        }
         catch (Exception s)
         {
             //string Message = "Server error. You will be redirected to view prescription page.";
             //Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='PrescriptionView.aspx';</script>");
         }
    }
}