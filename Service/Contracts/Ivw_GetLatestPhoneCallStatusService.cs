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
public interface Ivw_GetLatestPhoneCallStatusService : IDisposable
{
 IEnumerable<vw_GetLatestPhoneCallStatus> Getvw_GetLatestPhoneCallStatuss();
IQueryable<vw_GetLatestPhoneCallStatus> Getvw_GetLatestPhoneCallStatuss(Expression<Func<vw_GetLatestPhoneCallStatus, bool>> where);
vw_GetLatestPhoneCallStatus Getvw_GetLatestPhoneCallStatusById(int id);
void Insertvw_GetLatestPhoneCallStatus(vw_GetLatestPhoneCallStatus objvw_GetLatestPhoneCallStatus);
void InsertBulkvw_GetLatestPhoneCallStatus(IEnumerable<vw_GetLatestPhoneCallStatus> objvw_GetLatestPhoneCallStatus);
void Updatevw_GetLatestPhoneCallStatus(vw_GetLatestPhoneCallStatus objvw_GetLatestPhoneCallStatus);
void Deletevw_GetLatestPhoneCallStatus(vw_GetLatestPhoneCallStatus objvw_GetLatestPhoneCallStatus);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
