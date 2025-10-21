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
public interface IComplaint_Update_8FEB2021Service : IDisposable
{
 IEnumerable<Complaint_Update_8FEB2021> GetComplaint_Update_8FEB2021s();
IQueryable<Complaint_Update_8FEB2021> GetComplaint_Update_8FEB2021s(Expression<Func<Complaint_Update_8FEB2021, bool>> where);
Complaint_Update_8FEB2021 GetComplaint_Update_8FEB2021ById(int id);
void InsertComplaint_Update_8FEB2021(Complaint_Update_8FEB2021 objComplaint_Update_8FEB2021);
void InsertBulkComplaint_Update_8FEB2021(IEnumerable<Complaint_Update_8FEB2021> objComplaint_Update_8FEB2021);
void UpdateComplaint_Update_8FEB2021(Complaint_Update_8FEB2021 objComplaint_Update_8FEB2021);
void DeleteComplaint_Update_8FEB2021(Complaint_Update_8FEB2021 objComplaint_Update_8FEB2021);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
