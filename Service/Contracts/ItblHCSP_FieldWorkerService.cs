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
public interface ItblHCSP_FieldWorkerService : IDisposable
{
 IEnumerable<tblHCSP_FieldWorker> GettblHCSP_FieldWorkers();
IQueryable<tblHCSP_FieldWorker> GettblHCSP_FieldWorkers(Expression<Func<tblHCSP_FieldWorker, bool>> where);
tblHCSP_FieldWorker GettblHCSP_FieldWorkerById(int id);
void InserttblHCSP_FieldWorker(tblHCSP_FieldWorker objtblHCSP_FieldWorker);
void InsertBulktblHCSP_FieldWorker(IEnumerable<tblHCSP_FieldWorker> objtblHCSP_FieldWorker);
void UpdatetblHCSP_FieldWorker(tblHCSP_FieldWorker objtblHCSP_FieldWorker);
void DeletetblHCSP_FieldWorker(tblHCSP_FieldWorker objtblHCSP_FieldWorker);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
