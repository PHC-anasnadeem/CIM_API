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
public interface ItblQuackSourceService : IDisposable
{
 IEnumerable<tblQuackSource> GettblQuackSources();
IQueryable<tblQuackSource> GettblQuackSources(Expression<Func<tblQuackSource, bool>> where);
tblQuackSource GettblQuackSourceById(int id);
void InserttblQuackSource(tblQuackSource objtblQuackSource);
void InsertBulktblQuackSource(IEnumerable<tblQuackSource> objtblQuackSource);
void UpdatetblQuackSource(tblQuackSource objtblQuackSource);
void DeletetblQuackSource(tblQuackSource objtblQuackSource);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
