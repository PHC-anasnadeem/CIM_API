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
public interface Ivw_GetAllDistrictGovtFieldOfficersService : IDisposable
{
 IEnumerable<vw_GetAllDistrictGovtFieldOfficers> Getvw_GetAllDistrictGovtFieldOfficerss();
IQueryable<vw_GetAllDistrictGovtFieldOfficers> Getvw_GetAllDistrictGovtFieldOfficerss(Expression<Func<vw_GetAllDistrictGovtFieldOfficers, bool>> where);
vw_GetAllDistrictGovtFieldOfficers Getvw_GetAllDistrictGovtFieldOfficersById(int id);
void Insertvw_GetAllDistrictGovtFieldOfficers(vw_GetAllDistrictGovtFieldOfficers objvw_GetAllDistrictGovtFieldOfficers);
void InsertBulkvw_GetAllDistrictGovtFieldOfficers(IEnumerable<vw_GetAllDistrictGovtFieldOfficers> objvw_GetAllDistrictGovtFieldOfficers);
void Updatevw_GetAllDistrictGovtFieldOfficers(vw_GetAllDistrictGovtFieldOfficers objvw_GetAllDistrictGovtFieldOfficers);
void Deletevw_GetAllDistrictGovtFieldOfficers(vw_GetAllDistrictGovtFieldOfficers objvw_GetAllDistrictGovtFieldOfficers);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
