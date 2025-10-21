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
public interface ItblComplaint_unRegisteredService : IDisposable
{
 IEnumerable<tblComplaint_unRegistered> GettblComplaint_unRegistereds();
IQueryable<tblComplaint_unRegistered> GettblComplaint_unRegistereds(Expression<Func<tblComplaint_unRegistered, bool>> where);
tblComplaint_unRegistered GettblComplaint_unRegisteredById(int id);
void InserttblComplaint_unRegistered(tblComplaint_unRegistered objtblComplaint_unRegistered);
void InsertBulktblComplaint_unRegistered(IEnumerable<tblComplaint_unRegistered> objtblComplaint_unRegistered);
void UpdatetblComplaint_unRegistered(tblComplaint_unRegistered objtblComplaint_unRegistered);
void DeletetblComplaint_unRegistered(tblComplaint_unRegistered objtblComplaint_unRegistered);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
