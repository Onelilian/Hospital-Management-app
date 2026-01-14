using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class include_SQLQueryPlatformuc : System.Web.UI.UserControl
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    private int count = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            //Do Nothing.
        }
    }

    protected void executeQuery()
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ACHMDBConnectionString"].ConnectionString);

        string cmdText = txtQuery.Text;

        SqlCommand cmd = new SqlCommand(cmdText, con);

        if (con.State == ConnectionState.Closed)
        {
            con.Open();
        }

        //===== Execute Query.
        cmd.ExecuteNonQuery();

        //===== close the connection.
        con.Close();
        count += 1;
    }

    private DataTable executeQueryData()
    {
        SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["ACHMDBConnectionString"].ConnectionString);

        string cmdText = txtQuery.Text;

        if (!string.IsNullOrEmpty(cmdText))
        {
            using (SqlCommand cmd = new SqlCommand(cmdText))
            {
                using (SqlDataAdapter sda = new SqlDataAdapter())
                {
                    cmd.Connection = con;
                    sda.SelectCommand = cmd;
                    using (DataTable dt = new DataTable())
                    {
                        sda.Fill(dt);
                        if (dt.Rows.Count > 0)
                        {
                            count += 1;
                            return dt;
                        }
                        else
                        {
                            return null;
                        }
                    }
                }
            }

        }
        else
        {
            return null;
        }
       
    }

    protected void ProcessButton_Click(object sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtQuery.Text))
        {
            if (txtQuery.Text.StartsWith("SELECT") || txtQuery.Text.StartsWith("select") || txtQuery.Text.StartsWith("Select") || txtQuery.Text.StartsWith("WITH") || txtQuery.Text.StartsWith("with") || txtQuery.Text.StartsWith("With"))
            {
                GridView1.DataSource = null;
                GridView1.DataBind();

                DataTable dt = null;

                //Populating a DataTable from database.
                dt = this.executeQueryData();

                if (dt != null)
                {
                    if (dt.Rows.Count > 0)
                    {
                        GridView1.DataSource = dt;
                        GridView1.DataBind();

                        hideGridviewData.Visible = true;
                    }

                }
            }
            else
            {
                hideGridviewData.Visible = false;

                executeQuery();
            }


        }

        if (count > 0)
        {
            MessageLabel.Text = "Query Completed Successfully";
            MessageLabel.Focus();
        }
    }
}