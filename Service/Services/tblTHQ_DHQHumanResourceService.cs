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
public class tblTHQ_DHQHumanResourceService : ItblTHQ_DHQHumanResourceService
{
private readonly ItblTHQ_DHQHumanResourceRepository _tblTHQ_DHQHumanResourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQHumanResourceService(ItblTHQ_DHQHumanResourceRepository objtblTHQ_DHQHumanResourceRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQHumanResourceRepository = objtblTHQ_DHQHumanResourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQHumanResourceService Members
public IEnumerable<tblTHQ_DHQHumanResource> GettblTHQ_DHQHumanResources()
{
 return _tblTHQ_DHQHumanResourceRepository.GetAll();
}
public IQueryable<tblTHQ_DHQHumanResource> GettblTHQ_DHQHumanResources(Expression<Func<tblTHQ_DHQHumanResource, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQHumanResourceRepository.GetMany(where);
}
public tblTHQ_DHQHumanResource GettblTHQ_DHQHumanResourceById(int id)
{
 return _tblTHQ_DHQHumanResourceRepository.GetById(id);
}
public void InserttblTHQ_DHQHumanResource(tblTHQ_DHQHumanResource objtblTHQ_DHQHumanResource)
{
_tblTHQ_DHQHumanResourceRepository.Add(objtblTHQ_DHQHumanResource);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQHumanResource(IEnumerable<tblTHQ_DHQHumanResource> objtblTHQ_DHQHumanResource)
{
foreach (var item in objtblTHQ_DHQHumanResource)
{
 _tblTHQ_DHQHumanResourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQHumanResource(tblTHQ_DHQHumanResource objtblTHQ_DHQHumanResource)
{
   _tblTHQ_DHQHumanResourceRepository.Update(objtblTHQ_DHQHumanResource);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQHumanResource(tblTHQ_DHQHumanResource objtblTHQ_DHQHumanResource)
{
    _tblTHQ_DHQHumanResourceRepository.Delete(objtblTHQ_DHQHumanResource);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQHumanResourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQHumanResourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQHumanResourceRepository != null)
       {
           _tblTHQ_DHQHumanResourceRepository.Dispose();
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
 ~tblTHQ_DHQHumanResourceService()
 {
     Dispose();
 }
}
}
