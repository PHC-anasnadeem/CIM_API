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
public interface Ivw_GetHCEPaymentsVerifiedByFinanceService : IDisposable
{
 IEnumerable<vw_GetHCEPaymentsVerifiedByFinance> Getvw_GetHCEPaymentsVerifiedByFinances();
IQueryable<vw_GetHCEPaymentsVerifiedByFinance> Getvw_GetHCEPaymentsVerifiedByFinances(Expression<Func<vw_GetHCEPaymentsVerifiedByFinance, bool>> where);
vw_GetHCEPaymentsVerifiedByFinance Getvw_GetHCEPaymentsVerifiedByFinanceById(int id);
void Insertvw_GetHCEPaymentsVerifiedByFinance(vw_GetHCEPaymentsVerifiedByFinance objvw_GetHCEPaymentsVerifiedByFinance);
void InsertBulkvw_GetHCEPaymentsVerifiedByFinance(IEnumerable<vw_GetHCEPaymentsVerifiedByFinance> objvw_GetHCEPaymentsVerifiedByFinance);
void Updatevw_GetHCEPaymentsVerifiedByFinance(vw_GetHCEPaymentsVerifiedByFinance objvw_GetHCEPaymentsVerifiedByFinance);
void Deletevw_GetHCEPaymentsVerifiedByFinance(vw_GetHCEPaymentsVerifiedByFinance objvw_GetHCEPaymentsVerifiedByFinance);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
