using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItblMSDS_RequestService : IDisposable
{
 IEnumerable<tblMSDS_Request> GettblMSDS_Requests();
IQueryable<tblMSDS_Request> GettblMSDS_Requests(Expression<Func<tblMSDS_Request, bool>> where);
tblMSDS_Request GettblMSDS_RequestById(int id);
void InserttblMSDS_Request(tblMSDS_Request objtblMSDS_Request);
void InsertBulktblMSDS_Request(IEnumerable<tblMSDS_Request> objtblMSDS_Request);
void UpdatetblMSDS_Request(tblMSDS_Request objtblMSDS_Request);
void DeletetblMSDS_Request(tblMSDS_Request objtblMSDS_Request);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
