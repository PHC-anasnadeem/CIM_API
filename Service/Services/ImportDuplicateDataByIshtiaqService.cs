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
public class ImportDuplicateDataByIshtiaqService : IImportDuplicateDataByIshtiaqService
{
private readonly IImportDuplicateDataByIshtiaqRepository _ImportDuplicateDataByIshtiaqRepository;
private readonly IUnitofWork _unitOfWork;
public ImportDuplicateDataByIshtiaqService(IImportDuplicateDataByIshtiaqRepository objImportDuplicateDataByIshtiaqRepository, IUnitofWork unitOfWork)
{
 _ImportDuplicateDataByIshtiaqRepository = objImportDuplicateDataByIshtiaqRepository;
 _unitOfWork = unitOfWork;
}
#region IImportDuplicateDataByIshtiaqService Members
public IEnumerable<ImportDuplicateDataByIshtiaq> GetImportDuplicateDataByIshtiaqs()
{
 return _ImportDuplicateDataByIshtiaqRepository.GetAll();
}
public IQueryable<ImportDuplicateDataByIshtiaq> GetImportDuplicateDataByIshtiaqs(Expression<Func<ImportDuplicateDataByIshtiaq, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ImportDuplicateDataByIshtiaqRepository.GetMany(where);
}
public ImportDuplicateDataByIshtiaq GetImportDuplicateDataByIshtiaqById(int id)
{
 return _ImportDuplicateDataByIshtiaqRepository.GetById(id);
}
public void InsertImportDuplicateDataByIshtiaq(ImportDuplicateDataByIshtiaq objImportDuplicateDataByIshtiaq)
{
_ImportDuplicateDataByIshtiaqRepository.Add(objImportDuplicateDataByIshtiaq);
_unitOfWork.Commit();
}
public void InsertBulkImportDuplicateDataByIshtiaq(IEnumerable<ImportDuplicateDataByIshtiaq> objImportDuplicateDataByIshtiaq)
{
foreach (var item in objImportDuplicateDataByIshtiaq)
{
 _ImportDuplicateDataByIshtiaqRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateImportDuplicateDataByIshtiaq(ImportDuplicateDataByIshtiaq objImportDuplicateDataByIshtiaq)
{
   _ImportDuplicateDataByIshtiaqRepository.Update(objImportDuplicateDataByIshtiaq);
   _unitOfWork.Commit();
 }
public void DeleteImportDuplicateDataByIshtiaq(ImportDuplicateDataByIshtiaq objImportDuplicateDataByIshtiaq)
{
    _ImportDuplicateDataByIshtiaqRepository.Delete(objImportDuplicateDataByIshtiaq);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ImportDuplicateDataByIshtiaqRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ImportDuplicateDataByIshtiaqRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ImportDuplicateDataByIshtiaqRepository != null)
       {
           _ImportDuplicateDataByIshtiaqRepository.Dispose();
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
 ~ImportDuplicateDataByIshtiaqService()
 {
     Dispose();
 }
}
}
