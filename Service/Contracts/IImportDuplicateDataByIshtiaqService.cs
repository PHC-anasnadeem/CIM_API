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
public interface IImportDuplicateDataByIshtiaqService : IDisposable
{
 IEnumerable<ImportDuplicateDataByIshtiaq> GetImportDuplicateDataByIshtiaqs();
IQueryable<ImportDuplicateDataByIshtiaq> GetImportDuplicateDataByIshtiaqs(Expression<Func<ImportDuplicateDataByIshtiaq, bool>> where);
ImportDuplicateDataByIshtiaq GetImportDuplicateDataByIshtiaqById(int id);
void InsertImportDuplicateDataByIshtiaq(ImportDuplicateDataByIshtiaq objImportDuplicateDataByIshtiaq);
void InsertBulkImportDuplicateDataByIshtiaq(IEnumerable<ImportDuplicateDataByIshtiaq> objImportDuplicateDataByIshtiaq);
void UpdateImportDuplicateDataByIshtiaq(ImportDuplicateDataByIshtiaq objImportDuplicateDataByIshtiaq);
void DeleteImportDuplicateDataByIshtiaq(ImportDuplicateDataByIshtiaq objImportDuplicateDataByIshtiaq);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
