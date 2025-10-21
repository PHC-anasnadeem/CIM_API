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
public interface ItblNewsDocArchiveMasterService : IDisposable
{
 IEnumerable<tblNewsDocArchiveMaster> GettblNewsDocArchiveMasters();
IQueryable<tblNewsDocArchiveMaster> GettblNewsDocArchiveMasters(Expression<Func<tblNewsDocArchiveMaster, bool>> where);
tblNewsDocArchiveMaster GettblNewsDocArchiveMasterById(int id);
void InserttblNewsDocArchiveMaster(tblNewsDocArchiveMaster objtblNewsDocArchiveMaster);
void InsertBulktblNewsDocArchiveMaster(IEnumerable<tblNewsDocArchiveMaster> objtblNewsDocArchiveMaster);
void UpdatetblNewsDocArchiveMaster(tblNewsDocArchiveMaster objtblNewsDocArchiveMaster);
void DeletetblNewsDocArchiveMaster(tblNewsDocArchiveMaster objtblNewsDocArchiveMaster);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
