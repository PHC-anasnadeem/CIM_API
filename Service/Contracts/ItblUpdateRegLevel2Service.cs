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
public interface ItblUpdateRegLevel2Service : IDisposable
{
 IEnumerable<tblUpdateRegLevel2> GettblUpdateRegLevel2s();
IQueryable<tblUpdateRegLevel2> GettblUpdateRegLevel2s(Expression<Func<tblUpdateRegLevel2, bool>> where);
tblUpdateRegLevel2 GettblUpdateRegLevel2ById(int id);
void InserttblUpdateRegLevel2(tblUpdateRegLevel2 objtblUpdateRegLevel2);
void InsertBulktblUpdateRegLevel2(IEnumerable<tblUpdateRegLevel2> objtblUpdateRegLevel2);
void UpdatetblUpdateRegLevel2(tblUpdateRegLevel2 objtblUpdateRegLevel2);
void DeletetblUpdateRegLevel2(tblUpdateRegLevel2 objtblUpdateRegLevel2);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
