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
public interface ItblMobileCurrentStatuService : IDisposable
{
 IEnumerable<tblMobileCurrentStatu> GettblMobileCurrentStatus();
IQueryable<tblMobileCurrentStatu> GettblMobileCurrentStatus(Expression<Func<tblMobileCurrentStatu, bool>> where);
tblMobileCurrentStatu GettblMobileCurrentStatuById(int id);
void InserttblMobileCurrentStatu(tblMobileCurrentStatu objtblMobileCurrentStatu);
void InsertBulktblMobileCurrentStatu(IEnumerable<tblMobileCurrentStatu> objtblMobileCurrentStatu);
void UpdatetblMobileCurrentStatu(tblMobileCurrentStatu objtblMobileCurrentStatu);
void DeletetblMobileCurrentStatu(tblMobileCurrentStatu objtblMobileCurrentStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
