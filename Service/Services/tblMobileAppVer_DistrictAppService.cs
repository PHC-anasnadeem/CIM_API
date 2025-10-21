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
public class tblMobileAppVer_DistrictAppService : ItblMobileAppVer_DistrictAppService
{
private readonly ItblMobileAppVer_DistrictAppRepository _tblMobileAppVer_DistrictAppRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileAppVer_DistrictAppService(ItblMobileAppVer_DistrictAppRepository objtblMobileAppVer_DistrictAppRepository, IUnitofWork unitOfWork)
{
 _tblMobileAppVer_DistrictAppRepository = objtblMobileAppVer_DistrictAppRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileAppVer_DistrictAppService Members
public IEnumerable<tblMobileAppVer_DistrictApp> GettblMobileAppVer_DistrictApps()
{
 return _tblMobileAppVer_DistrictAppRepository.GetAll();
}
public IQueryable<tblMobileAppVer_DistrictApp> GettblMobileAppVer_DistrictApps(Expression<Func<tblMobileAppVer_DistrictApp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileAppVer_DistrictAppRepository.GetMany(where);
}
public tblMobileAppVer_DistrictApp GettblMobileAppVer_DistrictAppById(int id)
{
 return _tblMobileAppVer_DistrictAppRepository.GetById(id);
}
public void InserttblMobileAppVer_DistrictApp(tblMobileAppVer_DistrictApp objtblMobileAppVer_DistrictApp)
{
_tblMobileAppVer_DistrictAppRepository.Add(objtblMobileAppVer_DistrictApp);
_unitOfWork.Commit();
}
public void InsertBulktblMobileAppVer_DistrictApp(IEnumerable<tblMobileAppVer_DistrictApp> objtblMobileAppVer_DistrictApp)
{
foreach (var item in objtblMobileAppVer_DistrictApp)
{
 _tblMobileAppVer_DistrictAppRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileAppVer_DistrictApp(tblMobileAppVer_DistrictApp objtblMobileAppVer_DistrictApp)
{
   _tblMobileAppVer_DistrictAppRepository.Update(objtblMobileAppVer_DistrictApp);
   _unitOfWork.Commit();
 }
public void DeletetblMobileAppVer_DistrictApp(tblMobileAppVer_DistrictApp objtblMobileAppVer_DistrictApp)
{
    _tblMobileAppVer_DistrictAppRepository.Delete(objtblMobileAppVer_DistrictApp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileAppVer_DistrictAppRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileAppVer_DistrictAppRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileAppVer_DistrictAppRepository != null)
       {
           _tblMobileAppVer_DistrictAppRepository.Dispose();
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
 ~tblMobileAppVer_DistrictAppService()
 {
     Dispose();
 }
}
}
