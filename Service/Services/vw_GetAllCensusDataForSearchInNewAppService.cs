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
public class vw_GetAllCensusDataForSearchInNewAppService : Ivw_GetAllCensusDataForSearchInNewAppService
{
private readonly Ivw_GetAllCensusDataForSearchInNewAppRepository _vw_GetAllCensusDataForSearchInNewAppRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllCensusDataForSearchInNewAppService(Ivw_GetAllCensusDataForSearchInNewAppRepository objvw_GetAllCensusDataForSearchInNewAppRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllCensusDataForSearchInNewAppRepository = objvw_GetAllCensusDataForSearchInNewAppRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllCensusDataForSearchInNewAppService Members
public IEnumerable<vw_GetAllCensusDataForSearchInNewApp> Getvw_GetAllCensusDataForSearchInNewApps()
{
 return _vw_GetAllCensusDataForSearchInNewAppRepository.GetAll();
}
public IQueryable<vw_GetAllCensusDataForSearchInNewApp> Getvw_GetAllCensusDataForSearchInNewApps(Expression<Func<vw_GetAllCensusDataForSearchInNewApp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllCensusDataForSearchInNewAppRepository.GetMany(where);
}
public vw_GetAllCensusDataForSearchInNewApp Getvw_GetAllCensusDataForSearchInNewAppById(int id)
{
 return _vw_GetAllCensusDataForSearchInNewAppRepository.GetById(id);
}
public void Insertvw_GetAllCensusDataForSearchInNewApp(vw_GetAllCensusDataForSearchInNewApp objvw_GetAllCensusDataForSearchInNewApp)
{
_vw_GetAllCensusDataForSearchInNewAppRepository.Add(objvw_GetAllCensusDataForSearchInNewApp);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllCensusDataForSearchInNewApp(IEnumerable<vw_GetAllCensusDataForSearchInNewApp> objvw_GetAllCensusDataForSearchInNewApp)
{
foreach (var item in objvw_GetAllCensusDataForSearchInNewApp)
{
 _vw_GetAllCensusDataForSearchInNewAppRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllCensusDataForSearchInNewApp(vw_GetAllCensusDataForSearchInNewApp objvw_GetAllCensusDataForSearchInNewApp)
{
   _vw_GetAllCensusDataForSearchInNewAppRepository.Update(objvw_GetAllCensusDataForSearchInNewApp);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllCensusDataForSearchInNewApp(vw_GetAllCensusDataForSearchInNewApp objvw_GetAllCensusDataForSearchInNewApp)
{
    _vw_GetAllCensusDataForSearchInNewAppRepository.Delete(objvw_GetAllCensusDataForSearchInNewApp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllCensusDataForSearchInNewAppRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllCensusDataForSearchInNewAppRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllCensusDataForSearchInNewAppRepository != null)
       {
           _vw_GetAllCensusDataForSearchInNewAppRepository.Dispose();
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
 ~vw_GetAllCensusDataForSearchInNewAppService()
 {
     Dispose();
 }
}
}
