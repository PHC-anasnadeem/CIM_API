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
public interface ILicenseStatuService : IDisposable
{
 IEnumerable<LicenseStatu> GetLicenseStatus();
IQueryable<LicenseStatu> GetLicenseStatus(Expression<Func<LicenseStatu, bool>> where);
LicenseStatu GetLicenseStatuById(int id);
void InsertLicenseStatu(LicenseStatu objLicenseStatu);
void InsertBulkLicenseStatu(IEnumerable<LicenseStatu> objLicenseStatu);
void UpdateLicenseStatu(LicenseStatu objLicenseStatu);
void DeleteLicenseStatu(LicenseStatu objLicenseStatu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
