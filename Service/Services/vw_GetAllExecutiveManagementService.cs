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
public class vw_GetAllExecutiveManagementService : Ivw_GetAllExecutiveManagementService
{
private readonly Ivw_GetAllExecutiveManagementRepository _vw_GetAllExecutiveManagementRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllExecutiveManagementService(Ivw_GetAllExecutiveManagementRepository objvw_GetAllExecutiveManagementRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllExecutiveManagementRepository = objvw_GetAllExecutiveManagementRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllExecutiveManagementService Members
public IEnumerable<vw_GetAllExecutiveManagement> Getvw_GetAllExecutiveManagements()
{
 return _vw_GetAllExecutiveManagementRepository.GetAll();
}
public IQueryable<vw_GetAllExecutiveManagement> Getvw_GetAllExecutiveManagements(Expression<Func<vw_GetAllExecutiveManagement, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllExecutiveManagementRepository.GetMany(where);
}
public vw_GetAllExecutiveManagement Getvw_GetAllExecutiveManagementById(int id)
{
 return _vw_GetAllExecutiveManagementRepository.GetById(id);
}
public void Insertvw_GetAllExecutiveManagement(vw_GetAllExecutiveManagement objvw_GetAllExecutiveManagement)
{
_vw_GetAllExecutiveManagementRepository.Add(objvw_GetAllExecutiveManagement);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllExecutiveManagement(IEnumerable<vw_GetAllExecutiveManagement> objvw_GetAllExecutiveManagement)
{
foreach (var item in objvw_GetAllExecutiveManagement)
{
 _vw_GetAllExecutiveManagementRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllExecutiveManagement(vw_GetAllExecutiveManagement objvw_GetAllExecutiveManagement)
{
   _vw_GetAllExecutiveManagementRepository.Update(objvw_GetAllExecutiveManagement);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllExecutiveManagement(vw_GetAllExecutiveManagement objvw_GetAllExecutiveManagement)
{
    _vw_GetAllExecutiveManagementRepository.Delete(objvw_GetAllExecutiveManagement);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllExecutiveManagementRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllExecutiveManagementRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllExecutiveManagementRepository != null)
       {
           _vw_GetAllExecutiveManagementRepository.Dispose();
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
 ~vw_GetAllExecutiveManagementService()
 {
     Dispose();
 }
}
}
