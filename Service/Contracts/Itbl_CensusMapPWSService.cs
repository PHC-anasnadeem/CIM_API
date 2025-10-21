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
public interface Itbl_CensusMapPWSService : IDisposable
{
 IEnumerable<tbl_CensusMapPWS> Gettbl_CensusMapPWSs();
IQueryable<tbl_CensusMapPWS> Gettbl_CensusMapPWSs(Expression<Func<tbl_CensusMapPWS, bool>> where);
tbl_CensusMapPWS Gettbl_CensusMapPWSById(int id);
void Inserttbl_CensusMapPWS(tbl_CensusMapPWS objtbl_CensusMapPWS);
void InsertBulktbl_CensusMapPWS(IEnumerable<tbl_CensusMapPWS> objtbl_CensusMapPWS);
void Updatetbl_CensusMapPWS(tbl_CensusMapPWS objtbl_CensusMapPWS);
void Deletetbl_CensusMapPWS(tbl_CensusMapPWS objtbl_CensusMapPWS);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
