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
public interface IAQC_AGGREGATED_FACTSService : IDisposable
{
 IEnumerable<AQC_AGGREGATED_FACTS> GetAQC_AGGREGATED_FACTSs();
IQueryable<AQC_AGGREGATED_FACTS> GetAQC_AGGREGATED_FACTSs(Expression<Func<AQC_AGGREGATED_FACTS, bool>> where);
AQC_AGGREGATED_FACTS GetAQC_AGGREGATED_FACTSById(int id);
void InsertAQC_AGGREGATED_FACTS(AQC_AGGREGATED_FACTS objAQC_AGGREGATED_FACTS);
void InsertBulkAQC_AGGREGATED_FACTS(IEnumerable<AQC_AGGREGATED_FACTS> objAQC_AGGREGATED_FACTS);
void UpdateAQC_AGGREGATED_FACTS(AQC_AGGREGATED_FACTS objAQC_AGGREGATED_FACTS);
void DeleteAQC_AGGREGATED_FACTS(AQC_AGGREGATED_FACTS objAQC_AGGREGATED_FACTS);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
