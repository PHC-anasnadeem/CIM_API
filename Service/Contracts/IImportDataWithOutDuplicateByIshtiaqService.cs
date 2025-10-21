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
public interface IImportDataWithOutDuplicateByIshtiaqService : IDisposable
{
 IEnumerable<ImportDataWithOutDuplicateByIshtiaq> GetImportDataWithOutDuplicateByIshtiaqs();
IQueryable<ImportDataWithOutDuplicateByIshtiaq> GetImportDataWithOutDuplicateByIshtiaqs(Expression<Func<ImportDataWithOutDuplicateByIshtiaq, bool>> where);
ImportDataWithOutDuplicateByIshtiaq GetImportDataWithOutDuplicateByIshtiaqById(int id);
void InsertImportDataWithOutDuplicateByIshtiaq(ImportDataWithOutDuplicateByIshtiaq objImportDataWithOutDuplicateByIshtiaq);
void InsertBulkImportDataWithOutDuplicateByIshtiaq(IEnumerable<ImportDataWithOutDuplicateByIshtiaq> objImportDataWithOutDuplicateByIshtiaq);
void UpdateImportDataWithOutDuplicateByIshtiaq(ImportDataWithOutDuplicateByIshtiaq objImportDataWithOutDuplicateByIshtiaq);
void DeleteImportDataWithOutDuplicateByIshtiaq(ImportDataWithOutDuplicateByIshtiaq objImportDataWithOutDuplicateByIshtiaq);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
