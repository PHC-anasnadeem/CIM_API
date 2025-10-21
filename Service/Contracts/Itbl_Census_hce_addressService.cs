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
public interface Itbl_Census_hce_addressService : IDisposable
{
 IEnumerable<tbl_Census_hce_address> Gettbl_Census_hce_addresss();
IQueryable<tbl_Census_hce_address> Gettbl_Census_hce_addresss(Expression<Func<tbl_Census_hce_address, bool>> where);
tbl_Census_hce_address Gettbl_Census_hce_addressById(int id);
void Inserttbl_Census_hce_address(tbl_Census_hce_address objtbl_Census_hce_address);
void InsertBulktbl_Census_hce_address(IEnumerable<tbl_Census_hce_address> objtbl_Census_hce_address);
void Updatetbl_Census_hce_address(tbl_Census_hce_address objtbl_Census_hce_address);
void Deletetbl_Census_hce_address(tbl_Census_hce_address objtbl_Census_hce_address);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
