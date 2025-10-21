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
public interface ItblAQCBulkUpload_LOGService : IDisposable
{
 IEnumerable<tblAQCBulkUpload_LOG> GettblAQCBulkUpload_LOGs();
IQueryable<tblAQCBulkUpload_LOG> GettblAQCBulkUpload_LOGs(Expression<Func<tblAQCBulkUpload_LOG, bool>> where);
tblAQCBulkUpload_LOG GettblAQCBulkUpload_LOGById(int id);
void InserttblAQCBulkUpload_LOG(tblAQCBulkUpload_LOG objtblAQCBulkUpload_LOG);
void InsertBulktblAQCBulkUpload_LOG(IEnumerable<tblAQCBulkUpload_LOG> objtblAQCBulkUpload_LOG);
void UpdatetblAQCBulkUpload_LOG(tblAQCBulkUpload_LOG objtblAQCBulkUpload_LOG);
void DeletetblAQCBulkUpload_LOG(tblAQCBulkUpload_LOG objtblAQCBulkUpload_LOG);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
