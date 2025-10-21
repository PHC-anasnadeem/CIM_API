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
public interface ItblHCEMappedWithCensuService : IDisposable
{
 IEnumerable<tblHCEMappedWithCensu> GettblHCEMappedWithCensus();
IQueryable<tblHCEMappedWithCensu> GettblHCEMappedWithCensus(Expression<Func<tblHCEMappedWithCensu, bool>> where);
tblHCEMappedWithCensu GettblHCEMappedWithCensuById(int id);
void InserttblHCEMappedWithCensu(tblHCEMappedWithCensu objtblHCEMappedWithCensu);
void InsertBulktblHCEMappedWithCensu(IEnumerable<tblHCEMappedWithCensu> objtblHCEMappedWithCensu);
void UpdatetblHCEMappedWithCensu(tblHCEMappedWithCensu objtblHCEMappedWithCensu);
void DeletetblHCEMappedWithCensu(tblHCEMappedWithCensu objtblHCEMappedWithCensu);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
