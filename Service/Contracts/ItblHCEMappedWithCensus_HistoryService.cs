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
public interface ItblHCEMappedWithCensus_HistoryService : IDisposable
{
 IEnumerable<tblHCEMappedWithCensus_History> GettblHCEMappedWithCensus_Historys();
IQueryable<tblHCEMappedWithCensus_History> GettblHCEMappedWithCensus_Historys(Expression<Func<tblHCEMappedWithCensus_History, bool>> where);
tblHCEMappedWithCensus_History GettblHCEMappedWithCensus_HistoryById(int id);
void InserttblHCEMappedWithCensus_History(tblHCEMappedWithCensus_History objtblHCEMappedWithCensus_History);
void InsertBulktblHCEMappedWithCensus_History(IEnumerable<tblHCEMappedWithCensus_History> objtblHCEMappedWithCensus_History);
void UpdatetblHCEMappedWithCensus_History(tblHCEMappedWithCensus_History objtblHCEMappedWithCensus_History);
void DeletetblHCEMappedWithCensus_History(tblHCEMappedWithCensus_History objtblHCEMappedWithCensus_History);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
