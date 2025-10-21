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
public interface IHCEFileReceivedCount_TransactionService : IDisposable
{
 IEnumerable<HCEFileReceivedCount_Transaction> GetHCEFileReceivedCount_Transactions();
IQueryable<HCEFileReceivedCount_Transaction> GetHCEFileReceivedCount_Transactions(Expression<Func<HCEFileReceivedCount_Transaction, bool>> where);
HCEFileReceivedCount_Transaction GetHCEFileReceivedCount_TransactionById(int id);
void InsertHCEFileReceivedCount_Transaction(HCEFileReceivedCount_Transaction objHCEFileReceivedCount_Transaction);
void InsertBulkHCEFileReceivedCount_Transaction(IEnumerable<HCEFileReceivedCount_Transaction> objHCEFileReceivedCount_Transaction);
void UpdateHCEFileReceivedCount_Transaction(HCEFileReceivedCount_Transaction objHCEFileReceivedCount_Transaction);
void DeleteHCEFileReceivedCount_Transaction(HCEFileReceivedCount_Transaction objHCEFileReceivedCount_Transaction);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
