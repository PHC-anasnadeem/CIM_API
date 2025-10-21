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
public class AQCSealingeportsWithFinalIDService : IAQCSealingeportsWithFinalIDService
{
private readonly IAQCSealingeportsWithFinalIDRepository _AQCSealingeportsWithFinalIDRepository;
private readonly IUnitofWork _unitOfWork;
public AQCSealingeportsWithFinalIDService(IAQCSealingeportsWithFinalIDRepository objAQCSealingeportsWithFinalIDRepository, IUnitofWork unitOfWork)
{
 _AQCSealingeportsWithFinalIDRepository = objAQCSealingeportsWithFinalIDRepository;
 _unitOfWork = unitOfWork;
}
#region IAQCSealingeportsWithFinalIDService Members
public IEnumerable<AQCSealingeportsWithFinalID> GetAQCSealingeportsWithFinalIDs()
{
 return _AQCSealingeportsWithFinalIDRepository.GetAll();
}
public IQueryable<AQCSealingeportsWithFinalID> GetAQCSealingeportsWithFinalIDs(Expression<Func<AQCSealingeportsWithFinalID, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQCSealingeportsWithFinalIDRepository.GetMany(where);
}
public AQCSealingeportsWithFinalID GetAQCSealingeportsWithFinalIDById(int id)
{
 return _AQCSealingeportsWithFinalIDRepository.GetById(id);
}
public void InsertAQCSealingeportsWithFinalID(AQCSealingeportsWithFinalID objAQCSealingeportsWithFinalID)
{
_AQCSealingeportsWithFinalIDRepository.Add(objAQCSealingeportsWithFinalID);
_unitOfWork.Commit();
}
public void InsertBulkAQCSealingeportsWithFinalID(IEnumerable<AQCSealingeportsWithFinalID> objAQCSealingeportsWithFinalID)
{
foreach (var item in objAQCSealingeportsWithFinalID)
{
 _AQCSealingeportsWithFinalIDRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQCSealingeportsWithFinalID(AQCSealingeportsWithFinalID objAQCSealingeportsWithFinalID)
{
   _AQCSealingeportsWithFinalIDRepository.Update(objAQCSealingeportsWithFinalID);
   _unitOfWork.Commit();
 }
public void DeleteAQCSealingeportsWithFinalID(AQCSealingeportsWithFinalID objAQCSealingeportsWithFinalID)
{
    _AQCSealingeportsWithFinalIDRepository.Delete(objAQCSealingeportsWithFinalID);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQCSealingeportsWithFinalIDRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQCSealingeportsWithFinalIDRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQCSealingeportsWithFinalIDRepository != null)
       {
           _AQCSealingeportsWithFinalIDRepository.Dispose();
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
 ~AQCSealingeportsWithFinalIDService()
 {
     Dispose();
 }
}
}
