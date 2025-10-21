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
public interface Itbl_hce_address_censusService : IDisposable
{
 IEnumerable<tbl_hce_address_census> Gettbl_hce_address_censuss();
IQueryable<tbl_hce_address_census> Gettbl_hce_address_censuss(Expression<Func<tbl_hce_address_census, bool>> where);
tbl_hce_address_census Gettbl_hce_address_censusById(int id);
void Inserttbl_hce_address_census(tbl_hce_address_census objtbl_hce_address_census);
void InsertBulktbl_hce_address_census(IEnumerable<tbl_hce_address_census> objtbl_hce_address_census);
void Updatetbl_hce_address_census(tbl_hce_address_census objtbl_hce_address_census);
void Deletetbl_hce_address_census(tbl_hce_address_census objtbl_hce_address_census);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
