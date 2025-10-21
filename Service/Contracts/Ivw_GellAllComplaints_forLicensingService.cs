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
public interface Ivw_GellAllComplaints_forLicensingService : IDisposable
{
 IEnumerable<vw_GellAllComplaints_forLicensing> Getvw_GellAllComplaints_forLicensings();
IQueryable<vw_GellAllComplaints_forLicensing> Getvw_GellAllComplaints_forLicensings(Expression<Func<vw_GellAllComplaints_forLicensing, bool>> where);
vw_GellAllComplaints_forLicensing Getvw_GellAllComplaints_forLicensingById(int id);
void Insertvw_GellAllComplaints_forLicensing(vw_GellAllComplaints_forLicensing objvw_GellAllComplaints_forLicensing);
void InsertBulkvw_GellAllComplaints_forLicensing(IEnumerable<vw_GellAllComplaints_forLicensing> objvw_GellAllComplaints_forLicensing);
void Updatevw_GellAllComplaints_forLicensing(vw_GellAllComplaints_forLicensing objvw_GellAllComplaints_forLicensing);
void Deletevw_GellAllComplaints_forLicensing(vw_GellAllComplaints_forLicensing objvw_GellAllComplaints_forLicensing);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
