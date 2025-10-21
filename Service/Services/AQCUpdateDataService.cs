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
public class AQCUpdateDataService : IAQCUpdateDataService
{
private readonly IAQCUpdateDataRepository _AQCUpdateDataRepository;
private readonly IUnitofWork _unitOfWork;
public AQCUpdateDataService(IAQCUpdateDataRepository objAQCUpdateDataRepository, IUnitofWork unitOfWork)
{
 _AQCUpdateDataRepository = objAQCUpdateDataRepository;
 _unitOfWork = unitOfWork;
}
#region IAQCUpdateDataService Members
public IEnumerable<AQCUpdateData> GetAQCUpdateDatas()
{
 return _AQCUpdateDataRepository.GetAll();
}
public IQueryable<AQCUpdateData> GetAQCUpdateDatas(Expression<Func<AQCUpdateData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQCUpdateDataRepository.GetMany(where);
}
public AQCUpdateData GetAQCUpdateDataById(int id)
{
 return _AQCUpdateDataRepository.GetById(id);
}
public void InsertAQCUpdateData(AQCUpdateData objAQCUpdateData)
{
_AQCUpdateDataRepository.Add(objAQCUpdateData);
_unitOfWork.Commit();
}
public void InsertBulkAQCUpdateData(IEnumerable<AQCUpdateData> objAQCUpdateData)
{
foreach (var item in objAQCUpdateData)
{
 _AQCUpdateDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQCUpdateData(AQCUpdateData objAQCUpdateData)
{
   _AQCUpdateDataRepository.Update(objAQCUpdateData);
   _unitOfWork.Commit();
 }
public void DeleteAQCUpdateData(AQCUpdateData objAQCUpdateData)
{
    _AQCUpdateDataRepository.Delete(objAQCUpdateData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQCUpdateDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQCUpdateDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQCUpdateDataRepository != null)
       {
           _AQCUpdateDataRepository.Dispose();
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
 ~AQCUpdateDataService()
 {
     Dispose();
 }
}
}
