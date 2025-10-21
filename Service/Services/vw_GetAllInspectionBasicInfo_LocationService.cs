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
public class vw_GetAllInspectionBasicInfo_LocationService : Ivw_GetAllInspectionBasicInfo_LocationService
{
private readonly Ivw_GetAllInspectionBasicInfo_LocationRepository _vw_GetAllInspectionBasicInfo_LocationRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllInspectionBasicInfo_LocationService(Ivw_GetAllInspectionBasicInfo_LocationRepository objvw_GetAllInspectionBasicInfo_LocationRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllInspectionBasicInfo_LocationRepository = objvw_GetAllInspectionBasicInfo_LocationRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllInspectionBasicInfo_LocationService Members
public IEnumerable<vw_GetAllInspectionBasicInfo_Location> Getvw_GetAllInspectionBasicInfo_Locations()
{
 return _vw_GetAllInspectionBasicInfo_LocationRepository.GetAll();
}
public IQueryable<vw_GetAllInspectionBasicInfo_Location> Getvw_GetAllInspectionBasicInfo_Locations(Expression<Func<vw_GetAllInspectionBasicInfo_Location, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllInspectionBasicInfo_LocationRepository.GetMany(where);
}
public vw_GetAllInspectionBasicInfo_Location Getvw_GetAllInspectionBasicInfo_LocationById(int id)
{
 return _vw_GetAllInspectionBasicInfo_LocationRepository.GetById(id);
}
public void Insertvw_GetAllInspectionBasicInfo_Location(vw_GetAllInspectionBasicInfo_Location objvw_GetAllInspectionBasicInfo_Location)
{
_vw_GetAllInspectionBasicInfo_LocationRepository.Add(objvw_GetAllInspectionBasicInfo_Location);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllInspectionBasicInfo_Location(IEnumerable<vw_GetAllInspectionBasicInfo_Location> objvw_GetAllInspectionBasicInfo_Location)
{
foreach (var item in objvw_GetAllInspectionBasicInfo_Location)
{
 _vw_GetAllInspectionBasicInfo_LocationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllInspectionBasicInfo_Location(vw_GetAllInspectionBasicInfo_Location objvw_GetAllInspectionBasicInfo_Location)
{
   _vw_GetAllInspectionBasicInfo_LocationRepository.Update(objvw_GetAllInspectionBasicInfo_Location);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllInspectionBasicInfo_Location(vw_GetAllInspectionBasicInfo_Location objvw_GetAllInspectionBasicInfo_Location)
{
    _vw_GetAllInspectionBasicInfo_LocationRepository.Delete(objvw_GetAllInspectionBasicInfo_Location);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllInspectionBasicInfo_LocationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllInspectionBasicInfo_LocationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllInspectionBasicInfo_LocationRepository != null)
       {
           _vw_GetAllInspectionBasicInfo_LocationRepository.Dispose();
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
 ~vw_GetAllInspectionBasicInfo_LocationService()
 {
     Dispose();
 }
}
}
