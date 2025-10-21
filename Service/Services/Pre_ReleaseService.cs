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
public class Pre_ReleaseService : IPre_ReleaseService
{
private readonly IPre_ReleaseRepository _Pre_ReleaseRepository;
private readonly IUnitofWork _unitOfWork;
public Pre_ReleaseService(IPre_ReleaseRepository objPre_ReleaseRepository, IUnitofWork unitOfWork)
{
 _Pre_ReleaseRepository = objPre_ReleaseRepository;
 _unitOfWork = unitOfWork;
}
#region IPre_ReleaseService Members
public IEnumerable<Pre_Release> GetPre_Releases()
{
 return _Pre_ReleaseRepository.GetAll();
}
public IQueryable<Pre_Release> GetPre_Releases(Expression<Func<Pre_Release, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Pre_ReleaseRepository.GetMany(where);
}
public Pre_Release GetPre_ReleaseById(int id)
{
 return _Pre_ReleaseRepository.GetById(id);
}
public void InsertPre_Release(Pre_Release objPre_Release)
{
_Pre_ReleaseRepository.Add(objPre_Release);
_unitOfWork.Commit();
}
public void InsertBulkPre_Release(IEnumerable<Pre_Release> objPre_Release)
{
foreach (var item in objPre_Release)
{
 _Pre_ReleaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatePre_Release(Pre_Release objPre_Release)
{
   _Pre_ReleaseRepository.Update(objPre_Release);
   _unitOfWork.Commit();
 }
public void DeletePre_Release(Pre_Release objPre_Release)
{
    _Pre_ReleaseRepository.Delete(objPre_Release);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Pre_ReleaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Pre_ReleaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Pre_ReleaseRepository != null)
       {
           _Pre_ReleaseRepository.Dispose();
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
 ~Pre_ReleaseService()
 {
     Dispose();
 }
}
}
