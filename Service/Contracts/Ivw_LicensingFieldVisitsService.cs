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
public interface Ivw_LicensingFieldVisitsService : IDisposable
{
 IEnumerable<vw_LicensingFieldVisits> Getvw_LicensingFieldVisitss();
IQueryable<vw_LicensingFieldVisits> Getvw_LicensingFieldVisitss(Expression<Func<vw_LicensingFieldVisits, bool>> where);
vw_LicensingFieldVisits Getvw_LicensingFieldVisitsById(int id);
void Insertvw_LicensingFieldVisits(vw_LicensingFieldVisits objvw_LicensingFieldVisits);
void InsertBulkvw_LicensingFieldVisits(IEnumerable<vw_LicensingFieldVisits> objvw_LicensingFieldVisits);
void Updatevw_LicensingFieldVisits(vw_LicensingFieldVisits objvw_LicensingFieldVisits);
void Deletevw_LicensingFieldVisits(vw_LicensingFieldVisits objvw_LicensingFieldVisits);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
