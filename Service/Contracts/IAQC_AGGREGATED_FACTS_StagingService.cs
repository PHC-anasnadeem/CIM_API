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
public interface IAQC_AGGREGATED_FACTS_StagingService : IDisposable
{
 IEnumerable<AQC_AGGREGATED_FACTS_Staging> GetAQC_AGGREGATED_FACTS_Stagings();
IQueryable<AQC_AGGREGATED_FACTS_Staging> GetAQC_AGGREGATED_FACTS_Stagings(Expression<Func<AQC_AGGREGATED_FACTS_Staging, bool>> where);
AQC_AGGREGATED_FACTS_Staging GetAQC_AGGREGATED_FACTS_StagingById(int id);
void InsertAQC_AGGREGATED_FACTS_Staging(AQC_AGGREGATED_FACTS_Staging objAQC_AGGREGATED_FACTS_Staging);
void InsertBulkAQC_AGGREGATED_FACTS_Staging(IEnumerable<AQC_AGGREGATED_FACTS_Staging> objAQC_AGGREGATED_FACTS_Staging);
void UpdateAQC_AGGREGATED_FACTS_Staging(AQC_AGGREGATED_FACTS_Staging objAQC_AGGREGATED_FACTS_Staging);
void DeleteAQC_AGGREGATED_FACTS_Staging(AQC_AGGREGATED_FACTS_Staging objAQC_AGGREGATED_FACTS_Staging);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
