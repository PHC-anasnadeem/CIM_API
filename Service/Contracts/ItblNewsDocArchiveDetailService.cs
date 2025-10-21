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
public interface ItblNewsDocArchiveDetailService : IDisposable
{
 IEnumerable<tblNewsDocArchiveDetail> GettblNewsDocArchiveDetails();
IQueryable<tblNewsDocArchiveDetail> GettblNewsDocArchiveDetails(Expression<Func<tblNewsDocArchiveDetail, bool>> where);
tblNewsDocArchiveDetail GettblNewsDocArchiveDetailById(int id);
void InserttblNewsDocArchiveDetail(tblNewsDocArchiveDetail objtblNewsDocArchiveDetail);
void InsertBulktblNewsDocArchiveDetail(IEnumerable<tblNewsDocArchiveDetail> objtblNewsDocArchiveDetail);
void UpdatetblNewsDocArchiveDetail(tblNewsDocArchiveDetail objtblNewsDocArchiveDetail);
void DeletetblNewsDocArchiveDetail(tblNewsDocArchiveDetail objtblNewsDocArchiveDetail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
