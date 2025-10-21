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
public interface IsqlmapoutputService : IDisposable
{
 IEnumerable<sqlmapoutput> Getsqlmapoutputs();
IQueryable<sqlmapoutput> Getsqlmapoutputs(Expression<Func<sqlmapoutput, bool>> where);
sqlmapoutput GetsqlmapoutputById(int id);
void Insertsqlmapoutput(sqlmapoutput objsqlmapoutput);
void InsertBulksqlmapoutput(IEnumerable<sqlmapoutput> objsqlmapoutput);
void Updatesqlmapoutput(sqlmapoutput objsqlmapoutput);
void Deletesqlmapoutput(sqlmapoutput objsqlmapoutput);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
