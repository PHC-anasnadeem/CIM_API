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
public interface Ivw_GetExecutiveManagement_RegionalService : IDisposable
{
 IEnumerable<vw_GetExecutiveManagement_Regional> Getvw_GetExecutiveManagement_Regionals();
IQueryable<vw_GetExecutiveManagement_Regional> Getvw_GetExecutiveManagement_Regionals(Expression<Func<vw_GetExecutiveManagement_Regional, bool>> where);
vw_GetExecutiveManagement_Regional Getvw_GetExecutiveManagement_RegionalById(int id);
void Insertvw_GetExecutiveManagement_Regional(vw_GetExecutiveManagement_Regional objvw_GetExecutiveManagement_Regional);
void InsertBulkvw_GetExecutiveManagement_Regional(IEnumerable<vw_GetExecutiveManagement_Regional> objvw_GetExecutiveManagement_Regional);
void Updatevw_GetExecutiveManagement_Regional(vw_GetExecutiveManagement_Regional objvw_GetExecutiveManagement_Regional);
void Deletevw_GetExecutiveManagement_Regional(vw_GetExecutiveManagement_Regional objvw_GetExecutiveManagement_Regional);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
