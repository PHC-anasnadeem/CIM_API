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
public interface ItblCaseLitigationService : IDisposable
{
 IEnumerable<tblCaseLitigation> GettblCaseLitigations();
IQueryable<tblCaseLitigation> GettblCaseLitigations(Expression<Func<tblCaseLitigation, bool>> where);
tblCaseLitigation GettblCaseLitigationById(int id);
void InserttblCaseLitigation(tblCaseLitigation objtblCaseLitigation);
void InsertBulktblCaseLitigation(IEnumerable<tblCaseLitigation> objtblCaseLitigation);
void UpdatetblCaseLitigation(tblCaseLitigation objtblCaseLitigation);
void DeletetblCaseLitigation(tblCaseLitigation objtblCaseLitigation);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
