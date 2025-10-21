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
public interface ILicensing_DetailService : IDisposable
{
 IEnumerable<Licensing_Detail> GetLicensing_Details();
IQueryable<Licensing_Detail> GetLicensing_Details(Expression<Func<Licensing_Detail, bool>> where);
Licensing_Detail GetLicensing_DetailById(int id);
void InsertLicensing_Detail(Licensing_Detail objLicensing_Detail);
void InsertBulkLicensing_Detail(IEnumerable<Licensing_Detail> objLicensing_Detail);
void UpdateLicensing_Detail(Licensing_Detail objLicensing_Detail);
void DeleteLicensing_Detail(Licensing_Detail objLicensing_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
