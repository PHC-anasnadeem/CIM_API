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
public interface Ivw_Print_PaymentChallanService : IDisposable
{
 IEnumerable<vw_Print_PaymentChallan> Getvw_Print_PaymentChallans();
IQueryable<vw_Print_PaymentChallan> Getvw_Print_PaymentChallans(Expression<Func<vw_Print_PaymentChallan, bool>> where);
vw_Print_PaymentChallan Getvw_Print_PaymentChallanById(int id);
void Insertvw_Print_PaymentChallan(vw_Print_PaymentChallan objvw_Print_PaymentChallan);
void InsertBulkvw_Print_PaymentChallan(IEnumerable<vw_Print_PaymentChallan> objvw_Print_PaymentChallan);
void Updatevw_Print_PaymentChallan(vw_Print_PaymentChallan objvw_Print_PaymentChallan);
void Deletevw_Print_PaymentChallan(vw_Print_PaymentChallan objvw_Print_PaymentChallan);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
