using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_LabSubDetailAdd : System.Web.UI.UserControl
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
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    getdata();
                }
                else
                {
                    Response.Write("<script language='javascript'>window.alert('Please login with valid credentials to proceed otherwise contact the administrator..');window.location='../Login';</script>");
                }
            }           
        }        
        catch (Exception s)
        {
            lblMessage.Text = "Server returned an error.";
            lblMessage.Focus();
        }
    }
 protected void getdata()
    {
        try
        {
            var ln = from i in db.LaboratoryCategories
                     select new
                     {
                         i.LaboratoryCategoryDesc,
                         i.LaboratoryCategoryId
                     };
            if (ln.Count() > 0)
            {
                ddlLC.DataSource = ln;
                ddlLC.DataTextField = "LaboratoryCategoryDesc";
                ddlLC.DataValueField = "LaboratoryCategoryId";
                ddlLC.DataBind();
            }

            if (this.Page.Request["id"] != null)
            {
                id = this.Page.Request["id"];
                int tid = Convert.ToInt32(id);

                var o = (from y in db.LaboratoryNames
                         where y.LaboratoryNameId.ToString() == id
                         select y).SingleOrDefault();
                if (o != null)
                {
                    ddlLC.SelectedValue = Convert.ToString(o.LaboratoryCategoryId);
                    txtLabN.Text = o.LaboratoryName1;

                    SubmitButton.Text = "Edit";
                    ReadOnly();
                    SubmitButton.CausesValidation = false;
                }

                //Fetch Sub Lab Details
                FetchGridData(tid);

            }
        }
        catch(Exception ex)
        {
            lblMessage.Text = "Unable to contact database server, please try again later.";
            lblMessage.Focus();
        }
    }

 protected void FetchGridData(int Id)
 {
     try
     {
         if (this.Page.Request["id"] != null)
         {
             var lab = (from a in db.LaboratoryNames
                        where a.LaboratoryNameId == Id
                        select a).SingleOrDefault();
             if (lab != null)
             {
                 int i = 1;
                 var pab = (from k in db.LaboratoryNameSubDetails
                            where k.LaboratoryNameId == Id 
                            orderby k.LaboratoryNameSubDetailID descending
                            select new
                            {
                                k.CreatedDate,
                                k.MaleRefValue,
                                k.FemaleRefValue,
                                k.ChildRefValue,
                                k.BabyRefValue,
                                k.LaboratoryCategoryId,
                                k.LaboratoryNameId,
                               RowId = k.LaboratoryNameSubDetailID,
                                RowNumber = i
                            }).ToList();
                 if (pab.Count > 0)
                 {
                   gvRecord.DataSource = pab;
                   gvRecord.DataBind();
                   LabDiv.Visible = true;
                   hideRow.Visible = false;

                   foreach (ListViewItem gv in gvRecord.Items)
                     {
                         HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                         TextBox txtSubcat = (TextBox)gv.FindControl("txtSubcat");
                         TextBox txtMaleNR = (TextBox)gv.FindControl("txtMaleNR");
                         TextBox txtFemaleNR = (TextBox)gv.FindControl("txtFemaleNR");
                         TextBox txtChildNR = (TextBox)gv.FindControl("txtChildNR");
                         TextBox txtBabyNR = (TextBox)gv.FindControl("txtBabyNR");

                         int tId = Convert.ToInt32(RowId.Value);

                         var labd = (from k in db.LaboratoryNameSubDetails
                                     where k.LaboratoryNameId == Id
                                     && k.LaboratoryNameSubDetailID == tId
                                     select k).SingleOrDefault();
                         if (labd != null)
                         {
                             txtSubcat.Text = labd.LaboratoryNameSubDetail1;
                             txtMaleNR.Text = labd.MaleRefValue;
                             txtFemaleNR.Text = labd.FemaleRefValue;
                             txtChildNR.Text = labd.ChildRefValue;
                             txtBabyNR.Text = labd.BabyRefValue;
                             txtLabN.Text = lab.LaboratoryName1;
                             txtInvFee.Text = Convert.ToString(lab.TestFee);

                             var ln = from k in db.LaboratoryCategories
                                     select new
                                     {
                                         k.LaboratoryCategoryDesc,
                                         k.LaboratoryCategoryId
                                     };
                            if (ln.Count() > 0)
                            {
                                ddlLC.DataSource = ln;
                                ddlLC.DataTextField = "LaboratoryCategoryDesc";
                                ddlLC.DataValueField = "LaboratoryCategoryId";
                                ddlLC.DataBind();
                                ddlLC.SelectedValue = Convert.ToString(lab.LaboratoryCategoryId);
                            }
                                 
                           
                         }

                     }
                 }
                 else
                 {
                     GeneratePrescriptionRows();
                     LabDiv.Visible = true;
                     hideRow.Visible = true;
                 }
             }

         }
     }
     catch (Exception ex)
     {

     }
 }

 protected void InsertLabSubDetail(int LabCatId, int lnameid, string LabNameSubDesc, string MaleValue, string FemaleValue, string ChildValue, string BabyValue)
    {
        LaboratoryNameSubDetail sb = new LaboratoryNameSubDetail();

         sb.LaboratoryCategoryId = LabCatId;
         sb.LaboratoryNameId = lnameid;
         sb.LaboratoryNameSubDetail1 = LabNameSubDesc;
         sb.MaleRefValue = MaleValue;
         sb.FemaleRefValue = FemaleValue;
         sb.ChildRefValue = ChildValue;
         sb.BabyRefValue = BabyValue;


     var pp = (from d in db.LaboratoryNameSubDetails
               where d.LaboratoryNameSubDetail1 == LabNameSubDesc
               && d.LaboratoryNameId == lnameid
               && d.LaboratoryCategoryId == LabCatId
               select d).SingleOrDefault();
     if (pp == null)
     {
         db.LaboratoryNameSubDetails.InsertOnSubmit(sb);
         db.SubmitChanges();
     }
 }
    protected void SubmitButton_Click(object sender, EventArgs e)
    {
        if (SubmitButton.Text == "Submit")
        {
            //try
            //{
                HttpCookie CookieValue = Request.Cookies["UserInfo"];
                if (CookieValue != null)
                {
                    EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                    sname = CookieValue.Values["sname"];
                    RoleDesc = CookieValue.Values["Rolename"];
                    RoleId = CookieValue.Values["RoleId"];

                    LaboratoryName ln = new LaboratoryName();

                    ln.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                    ln.LaboratoryName1 = txtLabN.Text;
                    ln.CreatedDate = DateTime.Now.ToString("yyyy-MM-dd");
                    ln.TestFee = Convert.ToDecimal(txtInvFee.Text);

                    var la = (from i in db.LaboratoryNames
                              where i.LaboratoryName1 == txtLabN.Text
                               && i.LaboratoryCategoryId == Convert.ToInt32(ddlLC.SelectedValue)
                              select i).SingleOrDefault();
                    if (la != null)
                    {

                        if (la.LaboratoryNameId > 0)
                        {
                            foreach (ListViewItem gv in gvRecord.Items)
                            {
                                //HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                                TextBox txtSubcat = (TextBox)gv.FindControl("txtSubcat");
                                TextBox txtMaleNR = (TextBox)gv.FindControl("txtMaleNR");
                                TextBox txtFemaleNR = (TextBox)gv.FindControl("txtFemaleNR");
                                TextBox txtChildNR = (TextBox)gv.FindControl("txtChildNR");
                                TextBox txtBabyNR = (TextBox)gv.FindControl("txtBabyNR");

                                if (txtSubcat.Text == null || txtSubcat.Text == string.Empty)
                                {
                                    lblMessage.Text = "key in Sub Laboratory Name";
                                    string mssg = lblMessage.Text;
                                    Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                  Page.SetFocus(txtLabN);
                                }
                                else if (!string.IsNullOrEmpty(txtSubcat.Text) && (!string.IsNullOrEmpty(txtMaleNR.Text) || !string.IsNullOrEmpty(txtFemaleNR.Text) || !string.IsNullOrEmpty(txtChildNR.Text) || !string.IsNullOrEmpty(txtBabyNR.Text)))
                                {
                                    //Insert Parameters
                                    InsertLabSubDetail(Convert.ToInt32(ddlLC.SelectedValue), Convert.ToInt32(ln.LaboratoryNameId), txtSubcat.Text, txtMaleNR.Text, txtFemaleNR.Text, txtChildNR.Text, txtBabyNR.Text);
                                }
                                else if (string.IsNullOrEmpty(txtMaleNR.Text) && string.IsNullOrEmpty(txtFemaleNR.Text) && string.IsNullOrEmpty(txtChildNR.Text) && string.IsNullOrEmpty(txtBabyNR.Text))
                                {
                                    lblMessage.Text = "key in Reference Value";
                                    string mssg = lblMessage.Text;
                                    Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                   Page.SetFocus(txtMaleNR);
                                }
                            }
                            
                        }
                    }
                    else
                    {
                        db.LaboratoryNames.InsertOnSubmit(ln);
                        db.SubmitChanges();
                        
                        if (ln.LaboratoryNameId > 0)
                        {
                        foreach (ListViewItem gv in gvRecord.Items)
                        {
                            LaboratoryNameSubDetail sub = new LaboratoryNameSubDetail();

                            //HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                            TextBox txtSubcat = (TextBox)gv.FindControl("txtSubcat");
                            TextBox txtMaleNR = (TextBox)gv.FindControl("txtMaleNR");
                            TextBox txtFemaleNR = (TextBox)gv.FindControl("txtFemaleNR");
                            TextBox txtChildNR = (TextBox)gv.FindControl("txtChildNR");
                            TextBox txtBabyNR = (TextBox)gv.FindControl("txtBabyNR");
                           
                                if (string.IsNullOrEmpty(txtSubcat.Text))
                                {
                                    lblMessage.Text = "key in Sub Laboratory Name";
                                    string mssg = lblMessage.Text;
                                    Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                    Page.SetFocus(txtLabN);
                                }
                                else if (!string.IsNullOrEmpty(txtSubcat.Text) && (!string.IsNullOrEmpty(txtMaleNR.Text) || !string.IsNullOrEmpty(txtFemaleNR.Text) || !string.IsNullOrEmpty(txtChildNR.Text) || !string.IsNullOrEmpty(txtBabyNR.Text)))
                                {
                                    //Foreach loop keep adding the same item to the list > Error: cannot insert Entity already exists in database > Use a function instead like below
                                    //Insert Parameters
                                    InsertLabSubDetail(Convert.ToInt32(ddlLC.SelectedValue), Convert.ToInt32(ln.LaboratoryNameId), txtSubcat.Text, txtMaleNR.Text, txtFemaleNR.Text, txtChildNR.Text, txtBabyNR.Text);
                                }
                                else if (string.IsNullOrEmpty(txtMaleNR.Text) && string.IsNullOrEmpty(txtFemaleNR.Text) && string.IsNullOrEmpty(txtChildNR.Text) && string.IsNullOrEmpty(txtBabyNR.Text))
                                {
                                    lblMessage.Text = "key in Reference Value";
                                    string mssg = lblMessage.Text;
                                    Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                    Page.SetFocus(txtMaleNR);
                                }
                            }
                       
                        }

                        

                        //go and update audit trail 
                        UserAuditClass u = new UserAuditClass();
                        string fieldname, oldvalue, newvalue;
                        fieldname = oldvalue = newvalue = "";
                        //name & concatinate all the fields here
                        fieldname = "LaboratoryCategoryId, LaboratoryName, LaboratoryNameId";
                        newvalue = ln.LaboratoryCategoryId.ToString() + ", " + ln.LaboratoryName1 + ", " + ln.LaboratoryNameId.ToString();
                        u.insertAtrail("LaboratoryName", "Insertion", EmployeeNumber, fieldname, " ", newvalue);
                        //audit trail ends here

                        lblMessage.Text = txtLabN.Text + " investigation record has been saved.";
                        string Message = lblMessage.Text;
                        Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
                    }
                }
            //}
            //catch(Exception ex)
            //{
            //    lblMessage.Text = "Unable to insert record into the database, please try again.";
            //    lblMessage.Focus();
            //}
            
        }
        else if(SubmitButton.Text == "Edit")
        {
            SubmitButton.Text = "Save";
            NoReadOnly();
            SubmitButton.CausesValidation = true;
        }
        else if(SubmitButton.Text == "Save")
        {
            //try
            //{
                if (this.Page.Request["id"] != null)
                {
                    HttpCookie CookieValue = Request.Cookies["UserInfo"];
                    if (CookieValue != null)
                    {
                        EmployeeNumber = CookieValue.Values["EmployeeNumber"];
                        sname = CookieValue.Values["sname"];
                        RoleDesc = CookieValue.Values["Rolename"];
                        RoleId = CookieValue.Values["RoleId"];

                        id = this.Page.Request["id"];
                        var o = (from y in db.LaboratoryNames
                                 where y.LaboratoryNameId.ToString() == id
                                 select y).SingleOrDefault();
                        var au = (from y in db.LaboratoryNames
                                  where y.LaboratoryNameId.ToString() == id
                                  select y).SingleOrDefault();

                        string LabCatId = au.LaboratoryCategoryId.ToString();
                        string LabName = au.LaboratoryName1;
                        string LabNameId = au.LaboratoryNameId.ToString();

                        var la = (from i in db.LaboratoryNames
                                  where i.LaboratoryName1 == txtLabN.Text
                                  && i.LaboratoryCategoryId == Convert.ToInt32(ddlLC.SelectedValue)
                                  select i.LaboratoryName1).SingleOrDefault();
                        if (la != null)
                        {
                            //lblMessage.Text = "Laboratory investigation exist in the database.";
                            //lblMessage.Focus();


                            if (o.LaboratoryNameId > 0)
                            {
                                foreach (ListViewItem gv in gvRecord.Items)
                                {
                                    LaboratoryNameSubDetail sub = new LaboratoryNameSubDetail();

                                    HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                                    TextBox txtSubcat = (TextBox)gv.FindControl("txtSubcat");
                                    TextBox txtMaleNR = (TextBox)gv.FindControl("txtMaleNR");
                                    TextBox txtFemaleNR = (TextBox)gv.FindControl("txtFemaleNR");
                                    TextBox txtChildNR = (TextBox)gv.FindControl("txtChildNR");
                                    TextBox txtBabyNR = (TextBox)gv.FindControl("txtBabyNR");

                                    if (!string.IsNullOrEmpty(RowId.Value))
                                    {
                                        int RowI = Convert.ToInt32(RowId.Value);

                                        var sb = (from m in db.LaboratoryNameSubDetails
                                                  where m.LaboratoryNameSubDetailID == RowI
                                                  select m).SingleOrDefault();
                                        if (sb != null)
                                        {
                                            if (string.IsNullOrEmpty(txtSubcat.Text))
                                            {
                                                lblMessage.Text = "key in Sub Laboratory Name";
                                                string mssg = lblMessage.Text;
                                                Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                            }

                                            if (!string.IsNullOrEmpty(txtSubcat.Text) && !string.IsNullOrEmpty(txtMaleNR.Text) || !string.IsNullOrEmpty(txtFemaleNR.Text) || !string.IsNullOrEmpty(txtChildNR.Text) || !string.IsNullOrEmpty(txtBabyNR.Text))
                                            {
                                                //sb.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                                                //sb.LaboratoryNameId = Convert.ToInt32(o.LaboratoryNameId);
                                                sb.LaboratoryNameSubDetail1 = txtSubcat.Text;
                                                sb.MaleRefValue = txtMaleNR.Text;
                                                sb.FemaleRefValue = txtFemaleNR.Text;
                                                sb.ChildRefValue = txtChildNR.Text;
                                                sb.BabyRefValue = txtBabyNR.Text;

                                                db.SubmitChanges();

                                            }
                                            else if (string.IsNullOrEmpty(txtMaleNR.Text) && string.IsNullOrEmpty(txtFemaleNR.Text) && string.IsNullOrEmpty(txtChildNR.Text) && string.IsNullOrEmpty(txtBabyNR.Text))
                                            {
                                                lblMessage.Text = "key in Reference Value";
                                                string mssg = lblMessage.Text;
                                                Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                                txtMaleNR.Focus();
                                            }
                                        }
                                        else
                                        {
                                            if (string.IsNullOrEmpty(txtSubcat.Text))
                                            {
                                                lblMessage.Text = "key in Sub Laboratory Name";
                                                string mssg = lblMessage.Text;
                                                Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                            }
                                        }
                                    }

                                            if (!string.IsNullOrEmpty(txtSubcat.Text) && !string.IsNullOrEmpty(txtMaleNR.Text) || !string.IsNullOrEmpty(txtFemaleNR.Text) || !string.IsNullOrEmpty(txtChildNR.Text) || !string.IsNullOrEmpty(txtBabyNR.Text))
                                            {
                                                sub.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                                                sub.LaboratoryNameId = Convert.ToInt32(o.LaboratoryNameId);
                                                sub.LaboratoryNameSubDetail1 = txtSubcat.Text;
                                                sub.MaleRefValue = txtMaleNR.Text;
                                                sub.FemaleRefValue = txtFemaleNR.Text;
                                                sub.ChildRefValue = txtChildNR.Text;
                                                sub.BabyRefValue = txtBabyNR.Text;

                                                db.LaboratoryNameSubDetails.InsertOnSubmit(sub);
                                                db.SubmitChanges();

                                            }
                                            else if (string.IsNullOrEmpty(txtMaleNR.Text) && string.IsNullOrEmpty(txtFemaleNR.Text) && string.IsNullOrEmpty(txtChildNR.Text) && string.IsNullOrEmpty(txtBabyNR.Text))
                                            {
                                                lblMessage.Text = "key in Reference Value";
                                                string mssg = lblMessage.Text;
                                                Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                                txtMaleNR.Focus();
                                            }
                                        
                                    
                                }
                            }
                        }
                        else
                        {
                            o.LaboratoryName1 = txtLabN.Text;
                            o.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                            o.TestFee = Convert.ToDecimal(txtInvFee.Text);
                            db.SubmitChanges();

                           
                            if (o.LaboratoryNameId > 0)
                            {
                                foreach (ListViewItem gv in gvRecord.Items)
                                {
                                    HiddenField RowId = (gv.FindControl("RowId") as HiddenField);
                                    TextBox txtSubcat = (TextBox)gv.FindControl("txtSubcat");
                                    TextBox txtMaleNR = (TextBox)gv.FindControl("txtMaleNR");
                                    TextBox txtFemaleNR = (TextBox)gv.FindControl("txtFemaleNR");
                                    TextBox txtChildNR = (TextBox)gv.FindControl("txtChildNR");
                                    TextBox txtBabyNR = (TextBox)gv.FindControl("txtBabyNR");
                                    
                                    int RowI = Convert.ToInt32(RowId.Value);

                                    var sb = (from m in db.LaboratoryNameSubDetails
                                              where m.LaboratoryNameSubDetailID == RowI
                                              select m).SingleOrDefault();
                                    if (sb != null)
                                    {
                                        if (string.IsNullOrEmpty(txtSubcat.Text))
                                        {
                                            lblMessage.Text = "key in Sub Laboratory Name";
                                            string mssg = lblMessage.Text;
                                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                        }

                                        if (!string.IsNullOrEmpty(txtSubcat.Text) && !string.IsNullOrEmpty(txtMaleNR.Text) || !string.IsNullOrEmpty(txtFemaleNR.Text) || !string.IsNullOrEmpty(txtChildNR.Text) || !string.IsNullOrEmpty(txtBabyNR.Text))
                                        {
                                            //sb.LaboratoryCategoryId = Convert.ToInt32(ddlLC.SelectedValue);
                                            //sb.LaboratoryNameId = Convert.ToInt32(o.LaboratoryNameId);
                                            sb.LaboratoryNameSubDetail1 = txtSubcat.Text;
                                            sb.MaleRefValue = txtMaleNR.Text;
                                            sb.FemaleRefValue = txtFemaleNR.Text;
                                            sb.ChildRefValue = txtChildNR.Text;
                                            sb.BabyRefValue = txtBabyNR.Text;

                                            db.LaboratoryNameSubDetails.InsertOnSubmit(sb);
                                            db.SubmitChanges();

                                        }
                                        else if (string.IsNullOrEmpty(txtMaleNR.Text) && string.IsNullOrEmpty(txtFemaleNR.Text) && string.IsNullOrEmpty(txtChildNR.Text) && string.IsNullOrEmpty(txtBabyNR.Text))
                                        {
                                            lblMessage.Text = "key in Reference Value";
                                            string mssg = lblMessage.Text;
                                            Response.Write("<script language='javascript'>window.alert('" + mssg + "');</script>");
                                            txtMaleNR.Focus();
                                        }
                                    }
                                }
                            }

                            try
                            {
                                //go and update audit trail 
                                UserAuditClass u = new UserAuditClass();
                                string fieldname, oldvalue, newvalue;
                                fieldname = oldvalue = newvalue = "";
                                //name & concatinate all the fields here
                                fieldname = "LaboratoryCategoryId, LaboratoryName, LaboratoryNameId";
                                newvalue = o.LaboratoryCategoryId.ToString() + ", " + o.LaboratoryName1 + ", " + o.LaboratoryNameId.ToString();
                                oldvalue = LabCatId + ", " + LabName + ", " + LabNameId;
                                u.insertAtrail("LaboratoryName", "Update", EmployeeNumber, fieldname, oldvalue, newvalue);
                                //audit trail ends here
                            }
                            catch(Exception ex)
                            {

                            }
                            lblMessage.Text = txtLabN.Text + " investigation record has been updated";
                            string Message = lblMessage.Text;
                            Response.Write("<script language='javascript'>window.alert('" + Message + "');window.location='LabView.aspx';</script>");
                        }
                    }

                }
            //}
            //catch(Exception s)
            //{
            //    lblMessage.Text = "Unable to update laboratory record, please try again.";
            //    lblMessage.Focus();
            //}
        }
    }
    protected void ReadOnly()
    {
        txtLabN.Enabled = false;
        txtLabN.CssClass = "form-control";
        txtLabN.BackColor = Color.White;
        
        ddlLC.Enabled = false;
        ddlLC.CssClass = "form-control";
        ddlLC.BackColor = Color.White;
    }
    protected void NoReadOnly()
    {
        txtLabN.Enabled = true;
        ddlLC.Enabled = true;
    }

    protected void CancelButton_Click(object sender, EventArgs e)
    {
        try
        {
            Response.Redirect("LabView.aspx");
        }
        catch(Exception ex)
        {
            lblMessage.Text = "Unable to reach page at this moment, please try again later.";
            lblMessage.Focus();
        }
    }


    void GeneratePrescriptionRows()
    {
        try
        {
            DataTable dt = new DataTable();
            DataRow dr = null;
            dt.Columns.Add(new DataColumn("RowNumber", typeof(string)));
            dt.Columns.Add(new DataColumn("RowId", typeof(string)));
            dt.Columns.Add(new DataColumn("txtSubcat", typeof(string)));
            dt.Columns.Add(new DataColumn("txtMaleNR", typeof(string)));
            dt.Columns.Add(new DataColumn("txtFemaleNR", typeof(string)));
            dt.Columns.Add(new DataColumn("txtChildNR", typeof(string)));
            dt.Columns.Add(new DataColumn("txtBabyNR", typeof(string)));
            dt.Columns.Add(new DataColumn("txtInvFee", typeof(string)));

            dr = dt.NewRow();
            dr["RowNumber"] = 1;
            dr["RowId"] = string.Empty;
            dr["txtSubcat"] = string.Empty;
            dr["txtMaleNR"] = string.Empty;
            dr["txtFemaleNR"] = string.Empty;
            dr["txtChildNR"] = string.Empty;
            dr["txtBabyNR"] = string.Empty;
            dr["txtInvFee"] = string.Empty;

            dt.Rows.Add(dr);
            //Store the DataTable in ViewState
            ViewState["CurrentTablex"] = dt;
            gvRecord.DataSource = dt;
            gvRecord.DataBind();

            gvRecord.Visible = true;
            LabDiv.Visible = true;
        }
        catch (Exception a)
        {
            //lblMessage.Text = "Rows could not be generated!";
            //lblMessage.Focus();
        }
    }

    private void AddNewRowToGrid()
    {
        if (ViewState["CurrentTablex"] != null)
        {
            DataTable dtCurrentTable = (DataTable)ViewState["CurrentTablex"];
            DataRow drCurrentRow = null;
            if (dtCurrentTable.Rows.Count > 0)
            {
                for (int i = 0; i <= dtCurrentTable.Rows.Count - 1; i++)
                {
                    //extract the TextBox values
                    HiddenField RowId = (HiddenField)gvRecord.Items[i].FindControl("RowId");
                    TextBox txtSubcat = (TextBox)gvRecord.Items[i].FindControl("txtSubcat");
                    TextBox txtMaleNR = (TextBox)gvRecord.Items[i].FindControl("txtMaleNR");
                    TextBox txtFemaleNR = (TextBox)gvRecord.Items[i].FindControl("txtFemaleNR");
                    TextBox txtChildNR = (TextBox)gvRecord.Items[i].FindControl("txtChildNR");
                    TextBox txtBabyNR = (TextBox)gvRecord.Items[i].FindControl("txtBabyNR");
                    TextBox txtInvFee = (TextBox)gvRecord.Items[i].FindControl("txtInvFee");

                    drCurrentRow = dtCurrentTable.NewRow();
                    drCurrentRow["RowNumber"] = dtCurrentTable.Rows.Count + 1;
                    dtCurrentTable.Rows[i]["RowId"] = RowId.Value;
                    dtCurrentTable.Rows[i]["txtSubcat"] = txtSubcat.Text;
                    dtCurrentTable.Rows[i]["txtMaleNR"] = txtMaleNR.Text;
                    dtCurrentTable.Rows[i]["txtFemaleNR"] = txtFemaleNR.Text;
                    dtCurrentTable.Rows[i]["txtChildNR"] = txtChildNR.Text;
                    dtCurrentTable.Rows[i]["txtBabyNR"] = txtBabyNR.Text;
                    dtCurrentTable.Rows[i]["txtInvFee"] = txtInvFee.Text;

                }
                dtCurrentTable.Rows.Add(drCurrentRow);
                ViewState["CurrentTablex"] = dtCurrentTable;
                gvRecord.DataSource = dtCurrentTable;
                gvRecord.DataBind();

            }
        }
        else
        {
            Response.Write("ViewState is null");
        }
        //Set Previous Data on Postbacks
        SetPreviousData();
    }

    private void SetPreviousData()
    {
        int rowIndex = 0;
        if (ViewState["CurrentTablex"] != null)
        {
            DataTable dt = (DataTable)ViewState["CurrentTablex"];
            if (dt.Rows.Count > 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    HiddenField RowId = (HiddenField)gvRecord.Items[i].FindControl("RowId");
                    TextBox txtSubcat = (TextBox)gvRecord.Items[i].FindControl("txtSubcat");
                    TextBox txtMaleNR = (TextBox)gvRecord.Items[i].FindControl("txtMaleNR");
                    TextBox txtFemaleNR = (TextBox)gvRecord.Items[i].FindControl("txtFemaleNR");
                    TextBox txtChildNR = (TextBox)gvRecord.Items[i].FindControl("txtChildNR");
                    TextBox txtBabyNR = (TextBox)gvRecord.Items[i].FindControl("txtBabyNR");
                    TextBox txtInvFee = (TextBox)gvRecord.Items[i].FindControl("txtInvFee");

                    if (i < dt.Rows.Count - 1)
                    {
                        RowId.Value = dt.Rows[i]["RowId"].ToString();
                        txtSubcat.Text = dt.Rows[i]["txtSubcat"].ToString();
                        txtMaleNR.Text = dt.Rows[i]["txtMaleNR"].ToString();
                        txtFemaleNR.Text = dt.Rows[i]["txtFemaleNR"].ToString();
                        txtChildNR.Text = dt.Rows[i]["txtChildNR"].ToString();
                        txtBabyNR.Text = dt.Rows[i]["txtBabyNR"].ToString();
                        txtInvFee.Text = dt.Rows[i]["txtInvFee"].ToString();
                    }

                    rowIndex++;
                }
            }
        }
    }

    protected void gvRecord_ItemDataBound(object sender, ListViewItemEventArgs e)
    {

    }

    protected void ButtonAdd_Click(object sender, EventArgs e)
    {
        AddNewRowToGrid();
    }
    protected void ContinueButton_Click(object sender, EventArgs e)
    {
        GeneratePrescriptionRows();
        LabDiv.Visible = true;
    }
}