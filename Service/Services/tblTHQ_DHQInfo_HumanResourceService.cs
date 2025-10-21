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
public class tblTHQ_DHQInfo_HumanResourceService : ItblTHQ_DHQInfo_HumanResourceService
{
private readonly ItblTHQ_DHQInfo_HumanResourceRepository _tblTHQ_DHQInfo_HumanResourceRepository;
private readonly IUnitofWork _unitOfWork;
public tblTHQ_DHQInfo_HumanResourceService(ItblTHQ_DHQInfo_HumanResourceRepository objtblTHQ_DHQInfo_HumanResourceRepository, IUnitofWork unitOfWork)
{
 _tblTHQ_DHQInfo_HumanResourceRepository = objtblTHQ_DHQInfo_HumanResourceRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTHQ_DHQInfo_HumanResourceService Members
public IEnumerable<tblTHQ_DHQInfo_HumanResource> GettblTHQ_DHQInfo_HumanResources()
{
 return _tblTHQ_DHQInfo_HumanResourceRepository.GetAll();
}
public IQueryable<tblTHQ_DHQInfo_HumanResource> GettblTHQ_DHQInfo_HumanResources(Expression<Func<tblTHQ_DHQInfo_HumanResource, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTHQ_DHQInfo_HumanResourceRepository.GetMany(where);
}
public tblTHQ_DHQInfo_HumanResource GettblTHQ_DHQInfo_HumanResourceById(int id)
{
 return _tblTHQ_DHQInfo_HumanResourceRepository.GetById(id);
}
public void InserttblTHQ_DHQInfo_HumanResource(tblTHQ_DHQInfo_HumanResource objtblTHQ_DHQInfo_HumanResource)
{
_tblTHQ_DHQInfo_HumanResourceRepository.Add(objtblTHQ_DHQInfo_HumanResource);
_unitOfWork.Commit();
}
public void InsertBulktblTHQ_DHQInfo_HumanResource(IEnumerable<tblTHQ_DHQInfo_HumanResource> objtblTHQ_DHQInfo_HumanResource)
{
foreach (var item in objtblTHQ_DHQInfo_HumanResource)
{
 _tblTHQ_DHQInfo_HumanResourceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTHQ_DHQInfo_HumanResource(tblTHQ_DHQInfo_HumanResource objtblTHQ_DHQInfo_HumanResource)
{
   _tblTHQ_DHQInfo_HumanResourceRepository.Update(objtblTHQ_DHQInfo_HumanResource);
   _unitOfWork.Commit();
 }
public void DeletetblTHQ_DHQInfo_HumanResource(tblTHQ_DHQInfo_HumanResource objtblTHQ_DHQInfo_HumanResource)
{
    _tblTHQ_DHQInfo_HumanResourceRepository.Delete(objtblTHQ_DHQInfo_HumanResource);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTHQ_DHQInfo_HumanResourceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTHQ_DHQInfo_HumanResourceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTHQ_DHQInfo_HumanResourceRepository != null)
       {
           _tblTHQ_DHQInfo_HumanResourceRepository.Dispose();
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
 ~tblTHQ_DHQInfo_HumanResourceService()
 {
     Dispose();
 }
}
}
