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
public interface ItblUnRegisteredComplaintsCountService : IDisposable
{
 IEnumerable<tblUnRegisteredComplaintsCount> GettblUnRegisteredComplaintsCounts();
IQueryable<tblUnRegisteredComplaintsCount> GettblUnRegisteredComplaintsCounts(Expression<Func<tblUnRegisteredComplaintsCount, bool>> where);
tblUnRegisteredComplaintsCount GettblUnRegisteredComplaintsCountById(int id);
void InserttblUnRegisteredComplaintsCount(tblUnRegisteredComplaintsCount objtblUnRegisteredComplaintsCount);
void InsertBulktblUnRegisteredComplaintsCount(IEnumerable<tblUnRegisteredComplaintsCount> objtblUnRegisteredComplaintsCount);
void UpdatetblUnRegisteredComplaintsCount(tblUnRegisteredComplaintsCount objtblUnRegisteredComplaintsCount);
void DeletetblUnRegisteredComplaintsCount(tblUnRegisteredComplaintsCount objtblUnRegisteredComplaintsCount);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
