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
public class CensusUnRegDataService : ICensusUnRegDataService
{
private readonly ICensusUnRegDataRepository _CensusUnRegDataRepository;
private readonly IUnitofWork _unitOfWork;
public CensusUnRegDataService(ICensusUnRegDataRepository objCensusUnRegDataRepository, IUnitofWork unitOfWork)
{
 _CensusUnRegDataRepository = objCensusUnRegDataRepository;
 _unitOfWork = unitOfWork;
}
#region ICensusUnRegDataService Members
public IEnumerable<CensusUnRegData> GetCensusUnRegDatas()
{
 return _CensusUnRegDataRepository.GetAll();
}
public IQueryable<CensusUnRegData> GetCensusUnRegDatas(Expression<Func<CensusUnRegData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _CensusUnRegDataRepository.GetMany(where);
}
public CensusUnRegData GetCensusUnRegDataById(int id)
{
 return _CensusUnRegDataRepository.GetById(id);
}
public void InsertCensusUnRegData(CensusUnRegData objCensusUnRegData)
{
_CensusUnRegDataRepository.Add(objCensusUnRegData);
_unitOfWork.Commit();
}
public void InsertBulkCensusUnRegData(IEnumerable<CensusUnRegData> objCensusUnRegData)
{
foreach (var item in objCensusUnRegData)
{
 _CensusUnRegDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCensusUnRegData(CensusUnRegData objCensusUnRegData)
{
   _CensusUnRegDataRepository.Update(objCensusUnRegData);
   _unitOfWork.Commit();
 }
public void DeleteCensusUnRegData(CensusUnRegData objCensusUnRegData)
{
    _CensusUnRegDataRepository.Delete(objCensusUnRegData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _CensusUnRegDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _CensusUnRegDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_CensusUnRegDataRepository != null)
       {
           _CensusUnRegDataRepository.Dispose();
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
 ~CensusUnRegDataService()
 {
     Dispose();
 }
}
}
