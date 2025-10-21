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
public class vw_GetAllHCEUpdateLocationByInspectionService : Ivw_GetAllHCEUpdateLocationByInspectionService
{
private readonly Ivw_GetAllHCEUpdateLocationByInspectionRepository _vw_GetAllHCEUpdateLocationByInspectionRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllHCEUpdateLocationByInspectionService(Ivw_GetAllHCEUpdateLocationByInspectionRepository objvw_GetAllHCEUpdateLocationByInspectionRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllHCEUpdateLocationByInspectionRepository = objvw_GetAllHCEUpdateLocationByInspectionRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllHCEUpdateLocationByInspectionService Members
public IEnumerable<vw_GetAllHCEUpdateLocationByInspection> Getvw_GetAllHCEUpdateLocationByInspections()
{
 return _vw_GetAllHCEUpdateLocationByInspectionRepository.GetAll();
}
public IQueryable<vw_GetAllHCEUpdateLocationByInspection> Getvw_GetAllHCEUpdateLocationByInspections(Expression<Func<vw_GetAllHCEUpdateLocationByInspection, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllHCEUpdateLocationByInspectionRepository.GetMany(where);
}
public vw_GetAllHCEUpdateLocationByInspection Getvw_GetAllHCEUpdateLocationByInspectionById(int id)
{
 return _vw_GetAllHCEUpdateLocationByInspectionRepository.GetById(id);
}
public void Insertvw_GetAllHCEUpdateLocationByInspection(vw_GetAllHCEUpdateLocationByInspection objvw_GetAllHCEUpdateLocationByInspection)
{
_vw_GetAllHCEUpdateLocationByInspectionRepository.Add(objvw_GetAllHCEUpdateLocationByInspection);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllHCEUpdateLocationByInspection(IEnumerable<vw_GetAllHCEUpdateLocationByInspection> objvw_GetAllHCEUpdateLocationByInspection)
{
foreach (var item in objvw_GetAllHCEUpdateLocationByInspection)
{
 _vw_GetAllHCEUpdateLocationByInspectionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllHCEUpdateLocationByInspection(vw_GetAllHCEUpdateLocationByInspection objvw_GetAllHCEUpdateLocationByInspection)
{
   _vw_GetAllHCEUpdateLocationByInspectionRepository.Update(objvw_GetAllHCEUpdateLocationByInspection);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllHCEUpdateLocationByInspection(vw_GetAllHCEUpdateLocationByInspection objvw_GetAllHCEUpdateLocationByInspection)
{
    _vw_GetAllHCEUpdateLocationByInspectionRepository.Delete(objvw_GetAllHCEUpdateLocationByInspection);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllHCEUpdateLocationByInspectionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllHCEUpdateLocationByInspectionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllHCEUpdateLocationByInspectionRepository != null)
       {
           _vw_GetAllHCEUpdateLocationByInspectionRepository.Dispose();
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
 ~vw_GetAllHCEUpdateLocationByInspectionService()
 {
     Dispose();
 }
}
}
