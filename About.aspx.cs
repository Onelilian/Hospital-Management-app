using System;
using System.Web.Services;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class About : Page
{
    BCMSDataClassesDataContext db = new BCMSDataClassesDataContext();
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    [WebMethod]
    public static string[] GetHMOPatient(string prefix)
    {
        List<string> Patients = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select * from Patient where PatientCategoryId = 3 AND (FirstName like @SearchText + '%' OR LastName like @SearchText + '%' OR ReferenceCardNumber like @SearchText + '%' OR UHIDNo like @SearchText + '%') order by LastName ";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Patients.Add(string.Format("{0}-{1}", sdr["FirstName"] + " " + sdr["LastName"], sdr["PatientId"]));
                    }
                }
                conn.Close();
            }
        }
        return Patients.ToArray();
    }

    [WebMethod]
    public static string[] GetStaff(string prefix)
    {
        List<string> Staffs = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select * from Staff where (LastName like @SearchText + '%' OR FirstName like @SearchText + '%' OR FirstName + ' ' + LastName like '%' + @SearchText + '%' OR LastName + ' ' + FirstName like '%' + @SearchText + '%') order by LastName ";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Staffs.Add(string.Format("{0}-{1}", sdr["LastName"] + " " + sdr["FirstName"], sdr["StaffID"]));
                    }
                }
                conn.Close();
            }
        }
        return Staffs.ToArray();
    }

    [WebMethod]
    public static string[] GetConsultant(string prefix)
    {
        List<string> Staffs = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select * from Staff where StaffCatID = '1' AND (LastName like @SearchText + '%' OR FirstName like @SearchText + '%') order by LastName ";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Staffs.Add(string.Format("{0}-{1}", sdr["LastName"] + " " + sdr["FirstName"], sdr["StaffID"]));
                    }
                }
                conn.Close();
            }
        }
        return Staffs.ToArray();
    }

    [WebMethod]
    public static string[] GetDrug(string prefix)
    {
        List<string> Drug = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT * FROM Drug WHERE DrugDescription LIKE @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Drug.Add(string.Format("{0}-{1}", sdr["DrugDescription"], sdr["DrugId"]));
                    }
                }
                conn.Close();
            }
        }
        return Drug.ToArray();
    }

    [WebMethod]
    public static string[] GetItem(string prefix)
    {
        List<string> itm = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT ItemNameId, ItemName, ItemType FROM Item WHERE ItemName LIKE @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        itm.Add(string.Format("{0}-{1}", sdr["ItemName"] + " (" + sdr["ItemType"] + ")", sdr["ItemNameId"]));
                    }
                }
                conn.Close();
            }
        }
        return itm.ToArray();
    }

    [WebMethod]
    public static string[] GetPatient(string prefix)
    {
        List<string> Patients = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select * from Patient where (FirstName like @SearchText + '%' OR LastName like @SearchText + '%' OR ReferenceCardNumber like @SearchText + '%' OR UHIDNo like @SearchText + '%' OR FirstName + ' ' + LastName like '%' + @SearchText + '%' OR LastName + ' ' + FirstName like '%' + @SearchText + '%' OR FirstName + ' ' + MidleName + ' ' + LastName like '%' + @SearchText + '%') order by LastName";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();

                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Patients.Add(string.Format("{0}-{1}", sdr["LastName"] + " " + sdr["FirstName"] + " " + sdr["ReferenceCardNumber"], sdr["PatientId"]));
                    }
                }
                conn.Close();
            }
        }
        return Patients.ToArray();
    }

    [WebMethod]
    public static string[] GetPatientCategory(string prefix)
    {
        List<string> PatCat = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select * from PatientCategory where Description like @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        PatCat.Add(string.Format("{0}-{1}", sdr["Description"], sdr["PatientCatId"]));
                    }
                }
                conn.Close();
            }
        }
        return PatCat.ToArray();
    }

    [WebMethod]
    public static string[] GetPatientVisit(string prefix)
    {
        List<string> Patients = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select * from PatientVisitRecord pv, Patient p where p.PatientId = pv.PatientId AND (p.FirstName like @SearchText + '%' OR p.LastName like @SearchText + '%' OR p.ReferenceCardNumber like @SearchText + '%' OR FirstName + ' ' + LastName like '%' + @SearchText + '%' OR LastName + ' ' + FirstName like '%' + @SearchText + '%' OR FirstName + ' ' + MidleName + ' ' + LastName like '%' + @SearchText + '%') order by p.LastName";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Patients.Add(string.Format("{0}-{1}", sdr["LastName"] + " " + sdr["FirstName"] + " " + sdr["ReferenceCardNumber"], sdr["PatientId"]));
                    }
                }
                conn.Close();
            }
        }
        return Patients.ToArray();
    }

    [WebMethod]
    public static string[] GetPatientPrescription(string prefix)
    {
        List<string> Patients = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select distinct * from Patient p, Prescription pv where p.PatientId = pv.PatientId AND (p.FirstName like @SearchText + '%' OR p.LastName like @SearchText + '%' OR p.ReferenceCardNumber like @SearchText + '%') order by p.LastName";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Patients.Add(string.Format("{0}-{1}", sdr["LastName"] + " " + sdr["FirstName"], sdr["PatientId"]));
                    }
                }
                conn.Close();
            }
        }
        return Patients.ToArray();
    }

    [WebMethod]
    public static string[] GetPatientTreatment(string prefix)
    {
        List<string> Patients = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "Select distinct * from Patient p, Treatment pv where p.PatientId = pv.PatientId AND (p.FirstName like @SearchText + '%' OR p.LastName like @SearchText + '%' OR p.ReferenceCardNumber like @SearchText + '%' )order by p.LastName";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Patients.Add(string.Format("{0}-{1}", sdr["LastName"] + " " + sdr[""], sdr["PatientId"]));
                    }
                }
                conn.Close();
            }
        }
        return Patients.ToArray();
    }

    [WebMethod]
    public static string[] GetVaccine(string prefix)
    {
        List<string> Vaccine = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT  Replace(VaccinationName, '-', ' ') AS VaccinationName,VaccinationId, VaccinePrice FROM Vaccinations WHERE VaccinationName LIKE @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        Vaccine.Add(string.Format("{0}-{1}", sdr["VaccinationName"], sdr["VaccinationId"]));
                    }
                }
                conn.Close();
            }
        }
        return Vaccine.ToArray();
    }

    [WebMethod]
    public static string[] GetHMO(string prefix)
    {
        List<string> hmo = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT ln.HMOID, ln.HMOName + ' (' + ISNULL(ln.HMORegNumber, '') + ')' AS [HMOName]  FROM HMO ln WHERE HMOName LIKE @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        hmo.Add(string.Format("{0}-{1}", sdr["HMOName"], sdr["HMOID"]));
                    }
                }
                conn.Close();
            }
        }

        return hmo.ToArray();
    }

    public static string[] GetLabTest(string prefix)
    {
        List<string> labTest = new List<string>();
        using (SqlConnection conn = new SqlConnection())
        {
            conn.ConnectionString = ConfigurationManager.ConnectionStrings["BCMDBConnectionString"].ConnectionString;
            using (SqlCommand cmd = new SqlCommand())
            {
                cmd.CommandText = "SELECT ln.LaboratoryName + ' (' + lc.LaboratoryCategoryDesc + ')' AS [LabName], LaboratoryNameId  FROM LaboratoryName ln INNER JOIN LaboratoryCategory lc ON ln.LaboratoryCategoryId = lc.LaboratoryCategoryId WHERE LaboratoryName LIKE @SearchText + '%'";
                cmd.Parameters.AddWithValue("@SearchText", prefix);
                cmd.Connection = conn;
                conn.Open();
                using (SqlDataReader sdr = cmd.ExecuteReader())
                {
                    while (sdr.Read())
                    {
                        labTest.Add(string.Format("{0}-{1}", sdr["LabName"], sdr["LaboratoryNameId"]));
                    }
                }
                conn.Close();
            }
        }

        return labTest.ToArray();
    }
}
