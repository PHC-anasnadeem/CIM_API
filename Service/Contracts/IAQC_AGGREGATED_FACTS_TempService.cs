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
public interface IAQC_AGGREGATED_FACTS_TempService : IDisposable
{
 IEnumerable<AQC_AGGREGATED_FACTS_Temp> GetAQC_AGGREGATED_FACTS_Temps();
IQueryable<AQC_AGGREGATED_FACTS_Temp> GetAQC_AGGREGATED_FACTS_Temps(Expression<Func<AQC_AGGREGATED_FACTS_Temp, bool>> where);
AQC_AGGREGATED_FACTS_Temp GetAQC_AGGREGATED_FACTS_TempById(int id);
void InsertAQC_AGGREGATED_FACTS_Temp(AQC_AGGREGATED_FACTS_Temp objAQC_AGGREGATED_FACTS_Temp);
void InsertBulkAQC_AGGREGATED_FACTS_Temp(IEnumerable<AQC_AGGREGATED_FACTS_Temp> objAQC_AGGREGATED_FACTS_Temp);
void UpdateAQC_AGGREGATED_FACTS_Temp(AQC_AGGREGATED_FACTS_Temp objAQC_AGGREGATED_FACTS_Temp);
void DeleteAQC_AGGREGATED_FACTS_Temp(AQC_AGGREGATED_FACTS_Temp objAQC_AGGREGATED_FACTS_Temp);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
