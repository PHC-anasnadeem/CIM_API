using System.Collections.Generic;
using DataAccess.BLL;
using DataAccess.DAL;
using DataAccess.RepositoryContracts;
using Microsoft.Data.SqlClient;
using System.Collections;
using Service.Contracts;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
using System;
namespace Service.Services
{
public class ImportDataWithOutDuplicateByIshtiaqService : IImportDataWithOutDuplicateByIshtiaqService
{
private readonly IImportDataWithOutDuplicateByIshtiaqRepository _ImportDataWithOutDuplicateByIshtiaqRepository;
private readonly IUnitofWork _unitOfWork;
public ImportDataWithOutDuplicateByIshtiaqService(IImportDataWithOutDuplicateByIshtiaqRepository objImportDataWithOutDuplicateByIshtiaqRepository, IUnitofWork unitOfWork)
{
 _ImportDataWithOutDuplicateByIshtiaqRepository = objImportDataWithOutDuplicateByIshtiaqRepository;
 _unitOfWork = unitOfWork;
}
#region IImportDataWithOutDuplicateByIshtiaqService Members
public IEnumerable<ImportDataWithOutDuplicateByIshtiaq> GetImportDataWithOutDuplicateByIshtiaqs()
{
 return _ImportDataWithOutDuplicateByIshtiaqRepository.GetAll();
}
public IQueryable<ImportDataWithOutDuplicateByIshtiaq> GetImportDataWithOutDuplicateByIshtiaqs(Expression<Func<ImportDataWithOutDuplicateByIshtiaq, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ImportDataWithOutDuplicateByIshtiaqRepository.GetMany(where);
}
public ImportDataWithOutDuplicateByIshtiaq GetImportDataWithOutDuplicateByIshtiaqById(int id)
{
 return _ImportDataWithOutDuplicateByIshtiaqRepository.GetById(id);
}
public void InsertImportDataWithOutDuplicateByIshtiaq(ImportDataWithOutDuplicateByIshtiaq objImportDataWithOutDuplicateByIshtiaq)
{
_ImportDataWithOutDuplicateByIshtiaqRepository.Add(objImportDataWithOutDuplicateByIshtiaq);
_unitOfWork.Commit();
}
public void InsertBulkImportDataWithOutDuplicateByIshtiaq(IEnumerable<ImportDataWithOutDuplicateByIshtiaq> objImportDataWithOutDuplicateByIshtiaq)
{
foreach (var item in objImportDataWithOutDuplicateByIshtiaq)
{
 _ImportDataWithOutDuplicateByIshtiaqRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateImportDataWithOutDuplicateByIshtiaq(ImportDataWithOutDuplicateByIshtiaq objImportDataWithOutDuplicateByIshtiaq)
{
   _ImportDataWithOutDuplicateByIshtiaqRepository.Update(objImportDataWithOutDuplicateByIshtiaq);
   _unitOfWork.Commit();
 }
public void DeleteImportDataWithOutDuplicateByIshtiaq(ImportDataWithOutDuplicateByIshtiaq objImportDataWithOutDuplicateByIshtiaq)
{
    _ImportDataWithOutDuplicateByIshtiaqRepository.Delete(objImportDataWithOutDuplicateByIshtiaq);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ImportDataWithOutDuplicateByIshtiaqRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ImportDataWithOutDuplicateByIshtiaqRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ImportDataWithOutDuplicateByIshtiaqRepository != null)
       {
           _ImportDataWithOutDuplicateByIshtiaqRepository.Dispose();
       }
       if (_unitOfWork != null)
       {
           _unitOfWork.Dispose();
       }
   }
 }
 public void Dispose()
 {
     Dispose(true);
    GC.SuppressFinalize(this);
}
 ~ImportDataWithOutDuplicateByIshtiaqService()
 {
     Dispose();
 }
}
}
