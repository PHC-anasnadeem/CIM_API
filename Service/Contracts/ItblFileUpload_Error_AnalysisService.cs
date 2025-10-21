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
public interface ItblFileUpload_Error_AnalysisService : IDisposable
{
 IEnumerable<tblFileUpload_Error_Analysis> GettblFileUpload_Error_Analysiss();
IQueryable<tblFileUpload_Error_Analysis> GettblFileUpload_Error_Analysiss(Expression<Func<tblFileUpload_Error_Analysis, bool>> where);
tblFileUpload_Error_Analysis GettblFileUpload_Error_AnalysisById(int id);
void InserttblFileUpload_Error_Analysis(tblFileUpload_Error_Analysis objtblFileUpload_Error_Analysis);
void InsertBulktblFileUpload_Error_Analysis(IEnumerable<tblFileUpload_Error_Analysis> objtblFileUpload_Error_Analysis);
void UpdatetblFileUpload_Error_Analysis(tblFileUpload_Error_Analysis objtblFileUpload_Error_Analysis);
void DeletetblFileUpload_Error_Analysis(tblFileUpload_Error_Analysis objtblFileUpload_Error_Analysis);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
