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
public interface IHCEStatuService : IDisposable
{
 IEnumerable<HCEStatu> GetHCEStatus();
IQueryable<HCEStatu> GetHCEStatus(Expression<Func<HCEStatu, bool>> where);
HCEStatu GetHCEStatuById(int id);
void InsertHCEStatu(HCEStatu objHCEStatu);
void InsertBulkHCEStatu(IEnumerable<HCEStatu> objHCEStatu);
void UpdateHCEStatu(HCEStatu objHCEStatu);
void DeleteHCEStatu(HCEStatu objHCEStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
