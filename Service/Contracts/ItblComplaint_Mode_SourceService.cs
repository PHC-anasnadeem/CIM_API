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
public interface ItblComplaint_Mode_SourceService : IDisposable
{
 IEnumerable<tblComplaint_Mode_Source> GettblComplaint_Mode_Sources();
IQueryable<tblComplaint_Mode_Source> GettblComplaint_Mode_Sources(Expression<Func<tblComplaint_Mode_Source, bool>> where);
tblComplaint_Mode_Source GettblComplaint_Mode_SourceById(int id);
void InserttblComplaint_Mode_Source(tblComplaint_Mode_Source objtblComplaint_Mode_Source);
void InsertBulktblComplaint_Mode_Source(IEnumerable<tblComplaint_Mode_Source> objtblComplaint_Mode_Source);
void UpdatetblComplaint_Mode_Source(tblComplaint_Mode_Source objtblComplaint_Mode_Source);
void DeletetblComplaint_Mode_Source(tblComplaint_Mode_Source objtblComplaint_Mode_Source);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
