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
public interface Ivw_Print_PaymentChallan_oldService : IDisposable
{
 IEnumerable<vw_Print_PaymentChallan_old> Getvw_Print_PaymentChallan_olds();
IQueryable<vw_Print_PaymentChallan_old> Getvw_Print_PaymentChallan_olds(Expression<Func<vw_Print_PaymentChallan_old, bool>> where);
vw_Print_PaymentChallan_old Getvw_Print_PaymentChallan_oldById(int id);
void Insertvw_Print_PaymentChallan_old(vw_Print_PaymentChallan_old objvw_Print_PaymentChallan_old);
void InsertBulkvw_Print_PaymentChallan_old(IEnumerable<vw_Print_PaymentChallan_old> objvw_Print_PaymentChallan_old);
void Updatevw_Print_PaymentChallan_old(vw_Print_PaymentChallan_old objvw_Print_PaymentChallan_old);
void Deletevw_Print_PaymentChallan_old(vw_Print_PaymentChallan_old objvw_Print_PaymentChallan_old);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
