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
public interface ItblHCEService : IDisposable
{
 IEnumerable<tblHCE> GettblHCEs();
IQueryable<tblHCE> GettblHCEs(Expression<Func<tblHCE, bool>> where);
tblHCE GettblHCEById(int id);
void InserttblHCE(tblHCE objtblHCE);
void InsertBulktblHCE(IEnumerable<tblHCE> objtblHCE);
void UpdatetblHCE(tblHCE objtblHCE);
void DeletetblHCE(tblHCE objtblHCE);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
