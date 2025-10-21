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
public class vw_GetCaseFilesAgainstFinalIDService : Ivw_GetCaseFilesAgainstFinalIDService
{
private readonly Ivw_GetCaseFilesAgainstFinalIDRepository _vw_GetCaseFilesAgainstFinalIDRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCaseFilesAgainstFinalIDService(Ivw_GetCaseFilesAgainstFinalIDRepository objvw_GetCaseFilesAgainstFinalIDRepository, IUnitofWork unitOfWork)
{
 _vw_GetCaseFilesAgainstFinalIDRepository = objvw_GetCaseFilesAgainstFinalIDRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCaseFilesAgainstFinalIDService Members
public IEnumerable<vw_GetCaseFilesAgainstFinalID> Getvw_GetCaseFilesAgainstFinalIDs()
{
 return _vw_GetCaseFilesAgainstFinalIDRepository.GetAll();
}
public IQueryable<vw_GetCaseFilesAgainstFinalID> Getvw_GetCaseFilesAgainstFinalIDs(Expression<Func<vw_GetCaseFilesAgainstFinalID, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCaseFilesAgainstFinalIDRepository.GetMany(where);
}
public vw_GetCaseFilesAgainstFinalID Getvw_GetCaseFilesAgainstFinalIDById(int id)
{
 return _vw_GetCaseFilesAgainstFinalIDRepository.GetById(id);
}
public void Insertvw_GetCaseFilesAgainstFinalID(vw_GetCaseFilesAgainstFinalID objvw_GetCaseFilesAgainstFinalID)
{
_vw_GetCaseFilesAgainstFinalIDRepository.Add(objvw_GetCaseFilesAgainstFinalID);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCaseFilesAgainstFinalID(IEnumerable<vw_GetCaseFilesAgainstFinalID> objvw_GetCaseFilesAgainstFinalID)
{
foreach (var item in objvw_GetCaseFilesAgainstFinalID)
{
 _vw_GetCaseFilesAgainstFinalIDRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCaseFilesAgainstFinalID(vw_GetCaseFilesAgainstFinalID objvw_GetCaseFilesAgainstFinalID)
{
   _vw_GetCaseFilesAgainstFinalIDRepository.Update(objvw_GetCaseFilesAgainstFinalID);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCaseFilesAgainstFinalID(vw_GetCaseFilesAgainstFinalID objvw_GetCaseFilesAgainstFinalID)
{
    _vw_GetCaseFilesAgainstFinalIDRepository.Delete(objvw_GetCaseFilesAgainstFinalID);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCaseFilesAgainstFinalIDRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCaseFilesAgainstFinalIDRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCaseFilesAgainstFinalIDRepository != null)
       {
           _vw_GetCaseFilesAgainstFinalIDRepository.Dispose();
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
 ~vw_GetCaseFilesAgainstFinalIDService()
 {
     Dispose();
 }
}
}
