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
public class ErrorService : IErrorService
{
private readonly IErrorRepository _ErrorRepository;
private readonly IUnitofWork _unitOfWork;
public ErrorService(IErrorRepository objErrorRepository, IUnitofWork unitOfWork)
{
 _ErrorRepository = objErrorRepository;
 _unitOfWork = unitOfWork;
}
#region IErrorService Members
public IEnumerable<Error> GetErrors()
{
 return _ErrorRepository.GetAll();
}
public IQueryable<Error> GetErrors(Expression<Func<Error, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ErrorRepository.GetMany(where);
}
public Error GetErrorById(int id)
{
 return _ErrorRepository.GetById(id);
}
public void InsertError(Error objError)
{
_ErrorRepository.Add(objError);
_unitOfWork.Commit();
}
public void InsertBulkError(IEnumerable<Error> objError)
{
foreach (var item in objError)
{
 _ErrorRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateError(Error objError)
{
   _ErrorRepository.Update(objError);
   _unitOfWork.Commit();
 }
public void DeleteError(Error objError)
{
    _ErrorRepository.Delete(objError);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ErrorRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ErrorRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ErrorRepository != null)
       {
           _ErrorRepository.Dispose();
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
 ~ErrorService()
 {
     Dispose();
 }
}
}
