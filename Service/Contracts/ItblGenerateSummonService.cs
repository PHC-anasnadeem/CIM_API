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
public interface ItblGenerateSummonService : IDisposable
{
 IEnumerable<tblGenerateSummon> GettblGenerateSummons();
IQueryable<tblGenerateSummon> GettblGenerateSummons(Expression<Func<tblGenerateSummon, bool>> where);
tblGenerateSummon GettblGenerateSummonById(int id);
void InserttblGenerateSummon(tblGenerateSummon objtblGenerateSummon);
void InsertBulktblGenerateSummon(IEnumerable<tblGenerateSummon> objtblGenerateSummon);
void UpdatetblGenerateSummon(tblGenerateSummon objtblGenerateSummon);
void DeletetblGenerateSummon(tblGenerateSummon objtblGenerateSummon);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
