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
public interface ItblMSDS_Document_DetailService : IDisposable
{
 IEnumerable<tblMSDS_Document_Detail> GettblMSDS_Document_Details();
IQueryable<tblMSDS_Document_Detail> GettblMSDS_Document_Details(Expression<Func<tblMSDS_Document_Detail, bool>> where);
tblMSDS_Document_Detail GettblMSDS_Document_DetailById(int id);
void InserttblMSDS_Document_Detail(tblMSDS_Document_Detail objtblMSDS_Document_Detail);
void InsertBulktblMSDS_Document_Detail(IEnumerable<tblMSDS_Document_Detail> objtblMSDS_Document_Detail);
void UpdatetblMSDS_Document_Detail(tblMSDS_Document_Detail objtblMSDS_Document_Detail);
void DeletetblMSDS_Document_Detail(tblMSDS_Document_Detail objtblMSDS_Document_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
