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
public interface Itblcomplaints_17june19Service : IDisposable
{
 IEnumerable<tblcomplaints_17june19> Gettblcomplaints_17june19s();
IQueryable<tblcomplaints_17june19> Gettblcomplaints_17june19s(Expression<Func<tblcomplaints_17june19, bool>> where);
tblcomplaints_17june19 Gettblcomplaints_17june19ById(int id);
void Inserttblcomplaints_17june19(tblcomplaints_17june19 objtblcomplaints_17june19);
void InsertBulktblcomplaints_17june19(IEnumerable<tblcomplaints_17june19> objtblcomplaints_17june19);
void Updatetblcomplaints_17june19(tblcomplaints_17june19 objtblcomplaints_17june19);
void Deletetblcomplaints_17june19(tblcomplaints_17june19 objtblcomplaints_17june19);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
