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
public interface ItblMSDS_RequestTypeService : IDisposable
{
 IEnumerable<tblMSDS_RequestType> GettblMSDS_RequestTypes();
IQueryable<tblMSDS_RequestType> GettblMSDS_RequestTypes(Expression<Func<tblMSDS_RequestType, bool>> where);
tblMSDS_RequestType GettblMSDS_RequestTypeById(int id);
void InserttblMSDS_RequestType(tblMSDS_RequestType objtblMSDS_RequestType);
void InsertBulktblMSDS_RequestType(IEnumerable<tblMSDS_RequestType> objtblMSDS_RequestType);
void UpdatetblMSDS_RequestType(tblMSDS_RequestType objtblMSDS_RequestType);
void DeletetblMSDS_RequestType(tblMSDS_RequestType objtblMSDS_RequestType);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
