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
public interface ItblUpdateRegLevel1Service : IDisposable
{
 IEnumerable<tblUpdateRegLevel1> GettblUpdateRegLevel1s();
IQueryable<tblUpdateRegLevel1> GettblUpdateRegLevel1s(Expression<Func<tblUpdateRegLevel1, bool>> where);
tblUpdateRegLevel1 GettblUpdateRegLevel1ById(int id);
void InserttblUpdateRegLevel1(tblUpdateRegLevel1 objtblUpdateRegLevel1);
void InsertBulktblUpdateRegLevel1(IEnumerable<tblUpdateRegLevel1> objtblUpdateRegLevel1);
void UpdatetblUpdateRegLevel1(tblUpdateRegLevel1 objtblUpdateRegLevel1);
void DeletetblUpdateRegLevel1(tblUpdateRegLevel1 objtblUpdateRegLevel1);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
