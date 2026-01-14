using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class includeadm_TestGridRowAdd : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if(!IsPostBack)
        {
            InitializeGrid();

            GridView1.DataBind();
        }

    }
    private void InitializeGrid()
    {
        try
        {
            ViewState["applicationDetail"] = null;

            DataTable dt = new DataTable();
            dt.Columns.AddRange(new DataColumn[]
        { 
        new DataColumn("Id", typeof(int)),
        new DataColumn("FirstEntry", typeof(string)),
        new DataColumn("SecondEntry",typeof(string)),
        new DataColumn("FirstTextBox", typeof(string)),
        new DataColumn("SecondTextBox", typeof(string))

        });

            DataRow drRow = dt.NewRow();
            drRow["Id"] = 1;
            drRow["FirstEntry"] = string.Empty;
            drRow["SecondEntry"] = string.Empty;
            drRow["FirstTextBox"] = string.Empty;
            drRow["SecondTextBox"] = string.Empty;
            dt.Rows.Add(drRow);

            ViewState["applicationDetail"] = dt;
            GridView1.DataSource = ViewState["applicationDetail"];
        }
        catch (Exception ex)
        {
            throw;
        }
    }


    protected void btnNewRow_Click(object sender, EventArgs e)
    {
        try
        {
            AddNewRowToGrid();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void AddNewRowToGrid()
    {
        try
        {
            int rowIndex = 0;
            if (ViewState["applicationDetail"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["applicationDetail"];

                DataRow drCurrentRow = null;

                if (dtCurrentTable.Rows.Count > 0)
                {

                    for (int i = 1; i <= dtCurrentTable.Rows.Count; i++)
                    {
                        //extract the TextBox values  _lblGuestId
                        DropDownList ddl1 = GridView1.Rows[rowIndex].FindControl("ddlFirstEntry") as DropDownList;
                        DropDownList ddl2 = GridView1.Rows[rowIndex].FindControl("ddlSecondEntry") as DropDownList;
                        TextBox txt1 = GridView1.Rows[rowIndex].FindControl("txtFirstTextBox") as TextBox;
                        TextBox txt2 = GridView1.Rows[rowIndex].FindControl("txtSecondTextBox") as TextBox;

                        drCurrentRow = dtCurrentTable.NewRow();
                        drCurrentRow["RowNumber"] = i + 1;

                        dtCurrentTable.Rows[i - 1]["FirstEntry"] = ddl1.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["SecondEntry"] = ddl2.SelectedValue;
                        dtCurrentTable.Rows[i - 1]["FirstTextBox"] = txt1.Text;
                        dtCurrentTable.Rows[i - 1]["SecondTextBox"] = txt2.Text;
                        rowIndex++;
                    }

                    dtCurrentTable.Rows.Add(drCurrentRow);
                    ViewState["applicationDetail"] = dtCurrentTable;
                    GridView1.DataSource = dtCurrentTable;
                    GridView1.DataBind();
                }
            }
            else
            {
                Response.Write("ViewState is null");
            }

            //Set Previous Data on Postbacks
            SetPreviousData();
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    private void SetPreviousData()
    {
        try
        {
            int rowIndex = 0;
            if (ViewState["applicationDetail"] != null)
            {
                DataTable dtCurrentTable = (DataTable)ViewState["applicationDetail"];
                if (dtCurrentTable.Rows.Count > 0)
                {
                    for (int i = 0; i < dtCurrentTable.Rows.Count; i++)
                    {
                        DropDownList ddl1 = GridView1.Rows[rowIndex].FindControl("ddlFirstEntry") as DropDownList;
                        DropDownList ddl2 = GridView1.Rows[rowIndex].FindControl("ddlSecondEntry") as DropDownList;
                        TextBox txt1 = GridView1.Rows[rowIndex].FindControl("txtFirstTextBox") as TextBox;
                        TextBox txt2 = GridView1.Rows[rowIndex].FindControl("txtSecondTextBox") as TextBox;

                        ddl1.SelectedValue = dtCurrentTable.Rows[i]["FirstEntry"].ToString();
                        ddl2.SelectedValue = dtCurrentTable.Rows[i]["SecondEntry"].ToString();
                        txt1.Text = dtCurrentTable.Rows[i]["FirstTextBox"].ToString();
                        txt2.Text = dtCurrentTable.Rows[i]["SecondTextBox"].ToString();
                        rowIndex++;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    protected void GridView1_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            DropDownList ddl1 = (e.Row.FindControl("ddlFirstEntry") as DropDownList);
            Label lbl1 = (e.Row.FindControl("lblFirstEntry") as Label);

            DropDownList ddl2 = (e.Row.FindControl("ddlSecondEntry") as DropDownList);
            Label lbl2 = (e.Row.FindControl("lblSecondEntry") as Label);


            ddl1.Items.Clear();
            ddl1.AppendDataBoundItems = true;
            ddl1.Items.Add(new ListItem("-Select-", "-1"));

            ddl1.DataSource = ViewState["ddl1datasourse"];
            ddl1.DataTextField = "Value";
            ddl1.DataValueField = "Id";
            ddl1.DataBind();
            if (ddl1.SelectedValue != string.Empty && lbl1.Text != null)
                ddl1.SelectedValue = lbl1.Text.Trim();
            else
                ddl1.SelectedValue = "-1";

            ddl2.Items.Clear();
            ddl2.AppendDataBoundItems = true;
            ddl2.Items.Add(new ListItem("-Select-", "-1"));

            ddl2.DataSource = ViewState["ddl2datasourse"];
            ddl2.DataTextField = "Value";
            ddl2.DataValueField = "Id";
            ddl2.DataBind();
            if (ddl2.SelectedValue != string.Empty && lbl2.Text != null)
                ddl2.SelectedValue = lbl2.Text.Trim();
            else
                ddl2.SelectedValue = "-1";

        }
        catch (Exception ex)
        {
            throw ex;
        }
    }
    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }
}