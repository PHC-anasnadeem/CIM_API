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
public class vw_GetAllUnRegisterDataFromCensus_OldService : Ivw_GetAllUnRegisterDataFromCensus_OldService
{
private readonly Ivw_GetAllUnRegisterDataFromCensus_OldRepository _vw_GetAllUnRegisterDataFromCensus_OldRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllUnRegisterDataFromCensus_OldService(Ivw_GetAllUnRegisterDataFromCensus_OldRepository objvw_GetAllUnRegisterDataFromCensus_OldRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllUnRegisterDataFromCensus_OldRepository = objvw_GetAllUnRegisterDataFromCensus_OldRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllUnRegisterDataFromCensus_OldService Members
public IEnumerable<vw_GetAllUnRegisterDataFromCensus_Old> Getvw_GetAllUnRegisterDataFromCensus_Olds()
{
 return _vw_GetAllUnRegisterDataFromCensus_OldRepository.GetAll();
}
public IQueryable<vw_GetAllUnRegisterDataFromCensus_Old> Getvw_GetAllUnRegisterDataFromCensus_Olds(Expression<Func<vw_GetAllUnRegisterDataFromCensus_Old, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllUnRegisterDataFromCensus_OldRepository.GetMany(where);
}
public vw_GetAllUnRegisterDataFromCensus_Old Getvw_GetAllUnRegisterDataFromCensus_OldById(int id)
{
 return _vw_GetAllUnRegisterDataFromCensus_OldRepository.GetById(id);
}
public void Insertvw_GetAllUnRegisterDataFromCensus_Old(vw_GetAllUnRegisterDataFromCensus_Old objvw_GetAllUnRegisterDataFromCensus_Old)
{
_vw_GetAllUnRegisterDataFromCensus_OldRepository.Add(objvw_GetAllUnRegisterDataFromCensus_Old);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllUnRegisterDataFromCensus_Old(IEnumerable<vw_GetAllUnRegisterDataFromCensus_Old> objvw_GetAllUnRegisterDataFromCensus_Old)
{
foreach (var item in objvw_GetAllUnRegisterDataFromCensus_Old)
{
 _vw_GetAllUnRegisterDataFromCensus_OldRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllUnRegisterDataFromCensus_Old(vw_GetAllUnRegisterDataFromCensus_Old objvw_GetAllUnRegisterDataFromCensus_Old)
{
   _vw_GetAllUnRegisterDataFromCensus_OldRepository.Update(objvw_GetAllUnRegisterDataFromCensus_Old);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllUnRegisterDataFromCensus_Old(vw_GetAllUnRegisterDataFromCensus_Old objvw_GetAllUnRegisterDataFromCensus_Old)
{
    _vw_GetAllUnRegisterDataFromCensus_OldRepository.Delete(objvw_GetAllUnRegisterDataFromCensus_Old);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllUnRegisterDataFromCensus_OldRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllUnRegisterDataFromCensus_OldRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllUnRegisterDataFromCensus_OldRepository != null)
       {
           _vw_GetAllUnRegisterDataFromCensus_OldRepository.Dispose();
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
 ~vw_GetAllUnRegisterDataFromCensus_OldService()
 {
     Dispose();
 }
}
}
