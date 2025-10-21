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
public interface ItblNewsDocArchiveMaster_TransService : IDisposable
{
 IEnumerable<tblNewsDocArchiveMaster_Trans> GettblNewsDocArchiveMaster_Transs();
IQueryable<tblNewsDocArchiveMaster_Trans> GettblNewsDocArchiveMaster_Transs(Expression<Func<tblNewsDocArchiveMaster_Trans, bool>> where);
tblNewsDocArchiveMaster_Trans GettblNewsDocArchiveMaster_TransById(int id);
void InserttblNewsDocArchiveMaster_Trans(tblNewsDocArchiveMaster_Trans objtblNewsDocArchiveMaster_Trans);
void InsertBulktblNewsDocArchiveMaster_Trans(IEnumerable<tblNewsDocArchiveMaster_Trans> objtblNewsDocArchiveMaster_Trans);
void UpdatetblNewsDocArchiveMaster_Trans(tblNewsDocArchiveMaster_Trans objtblNewsDocArchiveMaster_Trans);
void DeletetblNewsDocArchiveMaster_Trans(tblNewsDocArchiveMaster_Trans objtblNewsDocArchiveMaster_Trans);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
