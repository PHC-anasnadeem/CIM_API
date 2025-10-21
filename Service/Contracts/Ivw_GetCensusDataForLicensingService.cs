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
public interface Ivw_GetCensusDataForLicensingService : IDisposable
{
 IEnumerable<vw_GetCensusDataForLicensing> Getvw_GetCensusDataForLicensings();
IQueryable<vw_GetCensusDataForLicensing> Getvw_GetCensusDataForLicensings(Expression<Func<vw_GetCensusDataForLicensing, bool>> where);
vw_GetCensusDataForLicensing Getvw_GetCensusDataForLicensingById(int id);
void Insertvw_GetCensusDataForLicensing(vw_GetCensusDataForLicensing objvw_GetCensusDataForLicensing);
void InsertBulkvw_GetCensusDataForLicensing(IEnumerable<vw_GetCensusDataForLicensing> objvw_GetCensusDataForLicensing);
void Updatevw_GetCensusDataForLicensing(vw_GetCensusDataForLicensing objvw_GetCensusDataForLicensing);
void Deletevw_GetCensusDataForLicensing(vw_GetCensusDataForLicensing objvw_GetCensusDataForLicensing);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
