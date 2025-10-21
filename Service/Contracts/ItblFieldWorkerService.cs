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
public interface ItblFieldWorkerService : IDisposable
{
 IEnumerable<tblFieldWorker> GettblFieldWorkers();
IQueryable<tblFieldWorker> GettblFieldWorkers(Expression<Func<tblFieldWorker, bool>> where);
tblFieldWorker GettblFieldWorkerById(int id);
void InserttblFieldWorker(tblFieldWorker objtblFieldWorker);
void InsertBulktblFieldWorker(IEnumerable<tblFieldWorker> objtblFieldWorker);
void UpdatetblFieldWorker(tblFieldWorker objtblFieldWorker);
void DeletetblFieldWorker(tblFieldWorker objtblFieldWorker);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
