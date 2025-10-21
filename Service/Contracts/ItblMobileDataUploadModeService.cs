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
public interface ItblMobileDataUploadModeService : IDisposable
{
 IEnumerable<tblMobileDataUploadMode> GettblMobileDataUploadModes();
IQueryable<tblMobileDataUploadMode> GettblMobileDataUploadModes(Expression<Func<tblMobileDataUploadMode, bool>> where);
tblMobileDataUploadMode GettblMobileDataUploadModeById(int id);
void InserttblMobileDataUploadMode(tblMobileDataUploadMode objtblMobileDataUploadMode);
void InsertBulktblMobileDataUploadMode(IEnumerable<tblMobileDataUploadMode> objtblMobileDataUploadMode);
void UpdatetblMobileDataUploadMode(tblMobileDataUploadMode objtblMobileDataUploadMode);
void DeletetblMobileDataUploadMode(tblMobileDataUploadMode objtblMobileDataUploadMode);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
