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
public class vw_GetMobileLatestHCEBasicInfo_LocationService : Ivw_GetMobileLatestHCEBasicInfo_LocationService
{
private readonly Ivw_GetMobileLatestHCEBasicInfo_LocationRepository _vw_GetMobileLatestHCEBasicInfo_LocationRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetMobileLatestHCEBasicInfo_LocationService(Ivw_GetMobileLatestHCEBasicInfo_LocationRepository objvw_GetMobileLatestHCEBasicInfo_LocationRepository, IUnitofWork unitOfWork)
{
 _vw_GetMobileLatestHCEBasicInfo_LocationRepository = objvw_GetMobileLatestHCEBasicInfo_LocationRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetMobileLatestHCEBasicInfo_LocationService Members
public IEnumerable<vw_GetMobileLatestHCEBasicInfo_Location> Getvw_GetMobileLatestHCEBasicInfo_Locations()
{
 return _vw_GetMobileLatestHCEBasicInfo_LocationRepository.GetAll();
}
public IQueryable<vw_GetMobileLatestHCEBasicInfo_Location> Getvw_GetMobileLatestHCEBasicInfo_Locations(Expression<Func<vw_GetMobileLatestHCEBasicInfo_Location, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetMobileLatestHCEBasicInfo_LocationRepository.GetMany(where);
}
public vw_GetMobileLatestHCEBasicInfo_Location Getvw_GetMobileLatestHCEBasicInfo_LocationById(int id)
{
 return _vw_GetMobileLatestHCEBasicInfo_LocationRepository.GetById(id);
}
public void Insertvw_GetMobileLatestHCEBasicInfo_Location(vw_GetMobileLatestHCEBasicInfo_Location objvw_GetMobileLatestHCEBasicInfo_Location)
{
_vw_GetMobileLatestHCEBasicInfo_LocationRepository.Add(objvw_GetMobileLatestHCEBasicInfo_Location);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetMobileLatestHCEBasicInfo_Location(IEnumerable<vw_GetMobileLatestHCEBasicInfo_Location> objvw_GetMobileLatestHCEBasicInfo_Location)
{
foreach (var item in objvw_GetMobileLatestHCEBasicInfo_Location)
{
 _vw_GetMobileLatestHCEBasicInfo_LocationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetMobileLatestHCEBasicInfo_Location(vw_GetMobileLatestHCEBasicInfo_Location objvw_GetMobileLatestHCEBasicInfo_Location)
{
   _vw_GetMobileLatestHCEBasicInfo_LocationRepository.Update(objvw_GetMobileLatestHCEBasicInfo_Location);
   _unitOfWork.Commit();
 }
public void Deletevw_GetMobileLatestHCEBasicInfo_Location(vw_GetMobileLatestHCEBasicInfo_Location objvw_GetMobileLatestHCEBasicInfo_Location)
{
    _vw_GetMobileLatestHCEBasicInfo_LocationRepository.Delete(objvw_GetMobileLatestHCEBasicInfo_Location);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetMobileLatestHCEBasicInfo_LocationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetMobileLatestHCEBasicInfo_LocationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetMobileLatestHCEBasicInfo_LocationRepository != null)
       {
           _vw_GetMobileLatestHCEBasicInfo_LocationRepository.Dispose();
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
 ~vw_GetMobileLatestHCEBasicInfo_LocationService()
 {
     Dispose();
 }
}
}
