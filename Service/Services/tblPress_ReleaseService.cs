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
public class tblPress_ReleaseService : ItblPress_ReleaseService
{
private readonly ItblPress_ReleaseRepository _tblPress_ReleaseRepository;
private readonly IUnitofWork _unitOfWork;
public tblPress_ReleaseService(ItblPress_ReleaseRepository objtblPress_ReleaseRepository, IUnitofWork unitOfWork)
{
 _tblPress_ReleaseRepository = objtblPress_ReleaseRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPress_ReleaseService Members
public IEnumerable<tblPress_Release> GettblPress_Releases()
{
 return _tblPress_ReleaseRepository.GetAll();
}
public IQueryable<tblPress_Release> GettblPress_Releases(Expression<Func<tblPress_Release, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPress_ReleaseRepository.GetMany(where);
}
public tblPress_Release GettblPress_ReleaseById(int id)
{
 return _tblPress_ReleaseRepository.GetById(id);
}
public void InserttblPress_Release(tblPress_Release objtblPress_Release)
{
_tblPress_ReleaseRepository.Add(objtblPress_Release);
_unitOfWork.Commit();
}
public void InsertBulktblPress_Release(IEnumerable<tblPress_Release> objtblPress_Release)
{
foreach (var item in objtblPress_Release)
{
 _tblPress_ReleaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPress_Release(tblPress_Release objtblPress_Release)
{
   _tblPress_ReleaseRepository.Update(objtblPress_Release);
   _unitOfWork.Commit();
 }
public void DeletetblPress_Release(tblPress_Release objtblPress_Release)
{
    _tblPress_ReleaseRepository.Delete(objtblPress_Release);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPress_ReleaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPress_ReleaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPress_ReleaseRepository != null)
       {
           _tblPress_ReleaseRepository.Dispose();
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
 ~tblPress_ReleaseService()
 {
     Dispose();
 }
}
}
