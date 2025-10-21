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
public class vw_GetDataFromCensusForNewAppService : Ivw_GetDataFromCensusForNewAppService
{
private readonly Ivw_GetDataFromCensusForNewAppRepository _vw_GetDataFromCensusForNewAppRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetDataFromCensusForNewAppService(Ivw_GetDataFromCensusForNewAppRepository objvw_GetDataFromCensusForNewAppRepository, IUnitofWork unitOfWork)
{
 _vw_GetDataFromCensusForNewAppRepository = objvw_GetDataFromCensusForNewAppRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetDataFromCensusForNewAppService Members
public IEnumerable<vw_GetDataFromCensusForNewApp> Getvw_GetDataFromCensusForNewApps()
{
 return _vw_GetDataFromCensusForNewAppRepository.GetAll();
}
public IQueryable<vw_GetDataFromCensusForNewApp> Getvw_GetDataFromCensusForNewApps(Expression<Func<vw_GetDataFromCensusForNewApp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetDataFromCensusForNewAppRepository.GetMany(where);
}
public vw_GetDataFromCensusForNewApp Getvw_GetDataFromCensusForNewAppById(int id)
{
 return _vw_GetDataFromCensusForNewAppRepository.GetById(id);
}
public void Insertvw_GetDataFromCensusForNewApp(vw_GetDataFromCensusForNewApp objvw_GetDataFromCensusForNewApp)
{
_vw_GetDataFromCensusForNewAppRepository.Add(objvw_GetDataFromCensusForNewApp);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetDataFromCensusForNewApp(IEnumerable<vw_GetDataFromCensusForNewApp> objvw_GetDataFromCensusForNewApp)
{
foreach (var item in objvw_GetDataFromCensusForNewApp)
{
 _vw_GetDataFromCensusForNewAppRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetDataFromCensusForNewApp(vw_GetDataFromCensusForNewApp objvw_GetDataFromCensusForNewApp)
{
   _vw_GetDataFromCensusForNewAppRepository.Update(objvw_GetDataFromCensusForNewApp);
   _unitOfWork.Commit();
 }
public void Deletevw_GetDataFromCensusForNewApp(vw_GetDataFromCensusForNewApp objvw_GetDataFromCensusForNewApp)
{
    _vw_GetDataFromCensusForNewAppRepository.Delete(objvw_GetDataFromCensusForNewApp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetDataFromCensusForNewAppRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetDataFromCensusForNewAppRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetDataFromCensusForNewAppRepository != null)
       {
           _vw_GetDataFromCensusForNewAppRepository.Dispose();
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
 ~vw_GetDataFromCensusForNewAppService()
 {
     Dispose();
 }
}
}
