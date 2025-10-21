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
public interface Ivw_PhoneCallService : IDisposable
{
 IEnumerable<vw_PhoneCall> Getvw_PhoneCalls();
IQueryable<vw_PhoneCall> Getvw_PhoneCalls(Expression<Func<vw_PhoneCall, bool>> where);
vw_PhoneCall Getvw_PhoneCallById(int id);
void Insertvw_PhoneCall(vw_PhoneCall objvw_PhoneCall);
void InsertBulkvw_PhoneCall(IEnumerable<vw_PhoneCall> objvw_PhoneCall);
void Updatevw_PhoneCall(vw_PhoneCall objvw_PhoneCall);
void Deletevw_PhoneCall(vw_PhoneCall objvw_PhoneCall);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
