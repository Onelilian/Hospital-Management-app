using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for UserAuditClass
/// </summary>
public class UserAuditClass
{
    BCMSDataClassesDataContext rd = new BCMSDataClassesDataContext();
	public UserAuditClass()
	{
		//
		// TODO: Add constructor logic here
		//
	}
    public void inserUserAppraisal(int sid, int acaid, int ap)
    {

    }
    public void insertAtrailHistory(string tn, string op, int aid, string fd1, string fd2, string fd3, string fd4, string fd5, string fd6, string fd7, string fd8, string fd9, string fd10, string fd11, string fd12, string fd13, string fd14, string fd15, string fd16, string fd17, string fd18, string fd19, string fd20)
    {
        try
        {
            audithostrylog h = new audithostrylog();
            h.audittrailId = aid;
            h.OperationType = op;
            h.TableName = tn;
            h.CreatedDate = HttpContext.Current.Timestamp;
            h.Field1 = fd1;
            h.Field2 = fd2;
            h.Field3 = fd3;
            h.Field4 = fd4;
            h.Field5 = fd5;
            h.Field6 = fd6;
            h.Field7 = fd7;
            h.Field8 = fd8;
            h.Field9 = fd9;
            h.Field10 = fd10;
            h.Field11 = fd11;
            h.Field12 = fd12;
            h.Field13 = fd13;
            h.Field14 = fd14;
            h.Field15 = fd15;
            h.Field16 = fd16;
            h.Field17 = fd17;
            h.Field18 = fd18;
            h.Field19 = fd19;
            h.Field20 = fd20;

            rd.audithostrylogs.InsertOnSubmit(h);
            rd.SubmitChanges();

        }

        catch (Exception c)
        {

        }

    }

    public void insertAtrailHistory10(string tn, string op, int aid, string fd1, string fd2, string fd3, string fd4, string fd5, string fd6, string fd7, string fd8, string fd9, string fd10)
    {
        try
        {
            audithostrylog h = new audithostrylog();
            h.audittrailId = aid;
            h.OperationType = op;
            h.TableName = tn;
            h.CreatedDate = HttpContext.Current.Timestamp;

            h.Field1 = fd1;
            h.Field2 = fd2;
            h.Field3 = fd3;
            h.Field4 = fd4;
            h.Field5 = fd5;
            h.Field6 = fd6;
            h.Field7 = fd7;
            h.Field8 = fd8;
            h.Field9 = fd9;
            h.Field10 = fd10;
            rd.audithostrylogs.InsertOnSubmit(h);
            rd.SubmitChanges();

        }

        catch (Exception c)
        {

        }

    }
    public void insertAtrailHistory8(string tn, string op, int aid, string fd1, string fd2, string fd4, string fd5, string fd6)
    {
        try
        {
            audithostrylog h = new audithostrylog();
            h.audittrailId = aid;
            h.OperationType = op;
            h.TableName = tn;
            h.CreatedDate = DateTime.Now;
            h.Field1 = fd1;
            h.Field2 = fd2;
            h.Field4 = fd4;
            h.Field5 = fd5;
            h.Field6 = fd6;
            rd.audithostrylogs.InsertOnSubmit(h);
            rd.SubmitChanges();

        }

        catch (Exception c)
        {

        }

    }

    public void insertAtrail(string tbname, string op, string userid, string fname, string oldv, string newv)
    {
        try
        {
            var u = (from h in rd.Staffs
                     where h.StaffNumber == Convert.ToString(userid)
                     select h).SingleOrDefault();

            string mytime = Convert.ToString(DateTime.Now.TimeOfDay);
            string mydate = Convert.ToString(DateTime.Now.Date);
            audittrail a = new audittrail();
            a.tablename = tbname;
            a.operation = op;
            a.fieldname = fname;
            a.occurreddate = Convert.ToDateTime(mydate).ToString("yyyy-MM-dd");
            a.timeoccurred = mytime;
            a.performedbyname = u.FirstName + " " + u.LastName;
            a.performedbyid = Convert.ToString(userid);
            a.oldvalue = oldv;
            a.newvalue = newv;

            rd.audittrails.InsertOnSubmit(a);
            rd.SubmitChanges();
        }
        catch (Exception c)
        {

        }
    }
}