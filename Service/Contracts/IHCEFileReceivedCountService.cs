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
public interface IHCEFileReceivedCountService : IDisposable
{
 IEnumerable<HCEFileReceivedCount> GetHCEFileReceivedCounts();
IQueryable<HCEFileReceivedCount> GetHCEFileReceivedCounts(Expression<Func<HCEFileReceivedCount, bool>> where);
HCEFileReceivedCount GetHCEFileReceivedCountById(int id);
void InsertHCEFileReceivedCount(HCEFileReceivedCount objHCEFileReceivedCount);
void InsertBulkHCEFileReceivedCount(IEnumerable<HCEFileReceivedCount> objHCEFileReceivedCount);
void UpdateHCEFileReceivedCount(HCEFileReceivedCount objHCEFileReceivedCount);
void DeleteHCEFileReceivedCount(HCEFileReceivedCount objHCEFileReceivedCount);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
