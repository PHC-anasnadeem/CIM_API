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
public interface ItblJobChallanUpload_DetailService : IDisposable
{
 IEnumerable<tblJobChallanUpload_Detail> GettblJobChallanUpload_Details();
IQueryable<tblJobChallanUpload_Detail> GettblJobChallanUpload_Details(Expression<Func<tblJobChallanUpload_Detail, bool>> where);
tblJobChallanUpload_Detail GettblJobChallanUpload_DetailById(int id);
void InserttblJobChallanUpload_Detail(tblJobChallanUpload_Detail objtblJobChallanUpload_Detail);
void InsertBulktblJobChallanUpload_Detail(IEnumerable<tblJobChallanUpload_Detail> objtblJobChallanUpload_Detail);
void UpdatetblJobChallanUpload_Detail(tblJobChallanUpload_Detail objtblJobChallanUpload_Detail);
void DeletetblJobChallanUpload_Detail(tblJobChallanUpload_Detail objtblJobChallanUpload_Detail);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
