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
public class tblRegRequestFromMobileAppService : ItblRegRequestFromMobileAppService
{
private readonly ItblRegRequestFromMobileAppRepository _tblRegRequestFromMobileAppRepository;
private readonly IUnitofWork _unitOfWork;
public tblRegRequestFromMobileAppService(ItblRegRequestFromMobileAppRepository objtblRegRequestFromMobileAppRepository, IUnitofWork unitOfWork)
{
 _tblRegRequestFromMobileAppRepository = objtblRegRequestFromMobileAppRepository;
 _unitOfWork = unitOfWork;
}
#region ItblRegRequestFromMobileAppService Members
public IEnumerable<tblRegRequestFromMobileApp> GettblRegRequestFromMobileApps()
{
 return _tblRegRequestFromMobileAppRepository.GetAll();
}
public IQueryable<tblRegRequestFromMobileApp> GettblRegRequestFromMobileApps(Expression<Func<tblRegRequestFromMobileApp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblRegRequestFromMobileAppRepository.GetMany(where);
}
public tblRegRequestFromMobileApp GettblRegRequestFromMobileAppById(int id)
{
 return _tblRegRequestFromMobileAppRepository.GetById(id);
}
public void InserttblRegRequestFromMobileApp(tblRegRequestFromMobileApp objtblRegRequestFromMobileApp)
{
_tblRegRequestFromMobileAppRepository.Add(objtblRegRequestFromMobileApp);
_unitOfWork.Commit();
}
public void InsertBulktblRegRequestFromMobileApp(IEnumerable<tblRegRequestFromMobileApp> objtblRegRequestFromMobileApp)
{
foreach (var item in objtblRegRequestFromMobileApp)
{
 _tblRegRequestFromMobileAppRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblRegRequestFromMobileApp(tblRegRequestFromMobileApp objtblRegRequestFromMobileApp)
{
   _tblRegRequestFromMobileAppRepository.Update(objtblRegRequestFromMobileApp);
   _unitOfWork.Commit();
 }
public void DeletetblRegRequestFromMobileApp(tblRegRequestFromMobileApp objtblRegRequestFromMobileApp)
{
    _tblRegRequestFromMobileAppRepository.Delete(objtblRegRequestFromMobileApp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblRegRequestFromMobileAppRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblRegRequestFromMobileAppRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblRegRequestFromMobileAppRepository != null)
       {
           _tblRegRequestFromMobileAppRepository.Dispose();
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
 ~tblRegRequestFromMobileAppService()
 {
     Dispose();
 }
}
}
