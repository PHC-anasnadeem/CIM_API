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
public interface Ivw_GetAllExecutiveManagementService : IDisposable
{
 IEnumerable<vw_GetAllExecutiveManagement> Getvw_GetAllExecutiveManagements();
IQueryable<vw_GetAllExecutiveManagement> Getvw_GetAllExecutiveManagements(Expression<Func<vw_GetAllExecutiveManagement, bool>> where);
vw_GetAllExecutiveManagement Getvw_GetAllExecutiveManagementById(int id);
void Insertvw_GetAllExecutiveManagement(vw_GetAllExecutiveManagement objvw_GetAllExecutiveManagement);
void InsertBulkvw_GetAllExecutiveManagement(IEnumerable<vw_GetAllExecutiveManagement> objvw_GetAllExecutiveManagement);
void Updatevw_GetAllExecutiveManagement(vw_GetAllExecutiveManagement objvw_GetAllExecutiveManagement);
void Deletevw_GetAllExecutiveManagement(vw_GetAllExecutiveManagement objvw_GetAllExecutiveManagement);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
