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
public interface ItblStatuService : IDisposable
{
 IEnumerable<tblStatu> GettblStatus();
IQueryable<tblStatu> GettblStatus(Expression<Func<tblStatu, bool>> where);
tblStatu GettblStatuById(int id);
void InserttblStatu(tblStatu objtblStatu);
void InsertBulktblStatu(IEnumerable<tblStatu> objtblStatu);
void UpdatetblStatu(tblStatu objtblStatu);
void DeletetblStatu(tblStatu objtblStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
