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
public interface ItblFileUploadService : IDisposable
{
 IEnumerable<tblFileUpload> GettblFileUploads();
IQueryable<tblFileUpload> GettblFileUploads(Expression<Func<tblFileUpload, bool>> where);
tblFileUpload GettblFileUploadById(int id);
void InserttblFileUpload(tblFileUpload objtblFileUpload);
void InsertBulktblFileUpload(IEnumerable<tblFileUpload> objtblFileUpload);
void UpdatetblFileUpload(tblFileUpload objtblFileUpload);
void DeletetblFileUpload(tblFileUpload objtblFileUpload);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
