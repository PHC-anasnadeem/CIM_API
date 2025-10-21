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
public interface ItbBHUInfo_ResidenceStatusService : IDisposable
{
 IEnumerable<tbBHUInfo_ResidenceStatus> GettbBHUInfo_ResidenceStatuss();
IQueryable<tbBHUInfo_ResidenceStatus> GettbBHUInfo_ResidenceStatuss(Expression<Func<tbBHUInfo_ResidenceStatus, bool>> where);
tbBHUInfo_ResidenceStatus GettbBHUInfo_ResidenceStatusById(int id);
void InserttbBHUInfo_ResidenceStatus(tbBHUInfo_ResidenceStatus objtbBHUInfo_ResidenceStatus);
void InsertBulktbBHUInfo_ResidenceStatus(IEnumerable<tbBHUInfo_ResidenceStatus> objtbBHUInfo_ResidenceStatus);
void UpdatetbBHUInfo_ResidenceStatus(tbBHUInfo_ResidenceStatus objtbBHUInfo_ResidenceStatus);
void DeletetbBHUInfo_ResidenceStatus(tbBHUInfo_ResidenceStatus objtbBHUInfo_ResidenceStatus);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
