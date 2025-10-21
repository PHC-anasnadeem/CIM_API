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
public interface ItblNewsDocArchiveDetail_TransService : IDisposable
{
 IEnumerable<tblNewsDocArchiveDetail_Trans> GettblNewsDocArchiveDetail_Transs();
IQueryable<tblNewsDocArchiveDetail_Trans> GettblNewsDocArchiveDetail_Transs(Expression<Func<tblNewsDocArchiveDetail_Trans, bool>> where);
tblNewsDocArchiveDetail_Trans GettblNewsDocArchiveDetail_TransById(int id);
void InserttblNewsDocArchiveDetail_Trans(tblNewsDocArchiveDetail_Trans objtblNewsDocArchiveDetail_Trans);
void InsertBulktblNewsDocArchiveDetail_Trans(IEnumerable<tblNewsDocArchiveDetail_Trans> objtblNewsDocArchiveDetail_Trans);
void UpdatetblNewsDocArchiveDetail_Trans(tblNewsDocArchiveDetail_Trans objtblNewsDocArchiveDetail_Trans);
void DeletetblNewsDocArchiveDetail_Trans(tblNewsDocArchiveDetail_Trans objtblNewsDocArchiveDetail_Trans);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
