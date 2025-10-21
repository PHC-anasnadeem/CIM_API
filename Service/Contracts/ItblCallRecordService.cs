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
public interface ItblCallRecordService : IDisposable
{
 IEnumerable<tblCallRecord> GettblCallRecords();
IQueryable<tblCallRecord> GettblCallRecords(Expression<Func<tblCallRecord, bool>> where);
tblCallRecord GettblCallRecordById(int id);
void InserttblCallRecord(tblCallRecord objtblCallRecord);
void InsertBulktblCallRecord(IEnumerable<tblCallRecord> objtblCallRecord);
void UpdatetblCallRecord(tblCallRecord objtblCallRecord);
void DeletetblCallRecord(tblCallRecord objtblCallRecord);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
