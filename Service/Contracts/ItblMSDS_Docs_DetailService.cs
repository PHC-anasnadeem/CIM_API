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
public interface ItblMSDS_Docs_DetailService : IDisposable
{
 IEnumerable<tblMSDS_Docs_Detail> GettblMSDS_Docs_Details();
IQueryable<tblMSDS_Docs_Detail> GettblMSDS_Docs_Details(Expression<Func<tblMSDS_Docs_Detail, bool>> where);
tblMSDS_Docs_Detail GettblMSDS_Docs_DetailById(int id);
void InserttblMSDS_Docs_Detail(tblMSDS_Docs_Detail objtblMSDS_Docs_Detail);
void InsertBulktblMSDS_Docs_Detail(IEnumerable<tblMSDS_Docs_Detail> objtblMSDS_Docs_Detail);
void UpdatetblMSDS_Docs_Detail(tblMSDS_Docs_Detail objtblMSDS_Docs_Detail);
void DeletetblMSDS_Docs_Detail(tblMSDS_Docs_Detail objtblMSDS_Docs_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
