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
public interface ItblMSDS_Documents_Detail_OldService : IDisposable
{
 IEnumerable<tblMSDS_Documents_Detail_Old> GettblMSDS_Documents_Detail_Olds();
IQueryable<tblMSDS_Documents_Detail_Old> GettblMSDS_Documents_Detail_Olds(Expression<Func<tblMSDS_Documents_Detail_Old, bool>> where);
tblMSDS_Documents_Detail_Old GettblMSDS_Documents_Detail_OldById(int id);
void InserttblMSDS_Documents_Detail_Old(tblMSDS_Documents_Detail_Old objtblMSDS_Documents_Detail_Old);
void InsertBulktblMSDS_Documents_Detail_Old(IEnumerable<tblMSDS_Documents_Detail_Old> objtblMSDS_Documents_Detail_Old);
void UpdatetblMSDS_Documents_Detail_Old(tblMSDS_Documents_Detail_Old objtblMSDS_Documents_Detail_Old);
void DeletetblMSDS_Documents_Detail_Old(tblMSDS_Documents_Detail_Old objtblMSDS_Documents_Detail_Old);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
