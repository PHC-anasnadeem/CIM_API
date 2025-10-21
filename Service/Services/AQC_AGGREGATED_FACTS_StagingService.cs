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
public class AQC_AGGREGATED_FACTS_StagingService : IAQC_AGGREGATED_FACTS_StagingService
{
private readonly IAQC_AGGREGATED_FACTS_StagingRepository _AQC_AGGREGATED_FACTS_StagingRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_AGGREGATED_FACTS_StagingService(IAQC_AGGREGATED_FACTS_StagingRepository objAQC_AGGREGATED_FACTS_StagingRepository, IUnitofWork unitOfWork)
{
 _AQC_AGGREGATED_FACTS_StagingRepository = objAQC_AGGREGATED_FACTS_StagingRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_AGGREGATED_FACTS_StagingService Members
public IEnumerable<AQC_AGGREGATED_FACTS_Staging> GetAQC_AGGREGATED_FACTS_Stagings()
{
 return _AQC_AGGREGATED_FACTS_StagingRepository.GetAll();
}
public IQueryable<AQC_AGGREGATED_FACTS_Staging> GetAQC_AGGREGATED_FACTS_Stagings(Expression<Func<AQC_AGGREGATED_FACTS_Staging, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_AGGREGATED_FACTS_StagingRepository.GetMany(where);
}
public AQC_AGGREGATED_FACTS_Staging GetAQC_AGGREGATED_FACTS_StagingById(int id)
{
 return _AQC_AGGREGATED_FACTS_StagingRepository.GetById(id);
}
public void InsertAQC_AGGREGATED_FACTS_Staging(AQC_AGGREGATED_FACTS_Staging objAQC_AGGREGATED_FACTS_Staging)
{
_AQC_AGGREGATED_FACTS_StagingRepository.Add(objAQC_AGGREGATED_FACTS_Staging);
_unitOfWork.Commit();
}
public void InsertBulkAQC_AGGREGATED_FACTS_Staging(IEnumerable<AQC_AGGREGATED_FACTS_Staging> objAQC_AGGREGATED_FACTS_Staging)
{
foreach (var item in objAQC_AGGREGATED_FACTS_Staging)
{
 _AQC_AGGREGATED_FACTS_StagingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_AGGREGATED_FACTS_Staging(AQC_AGGREGATED_FACTS_Staging objAQC_AGGREGATED_FACTS_Staging)
{
   _AQC_AGGREGATED_FACTS_StagingRepository.Update(objAQC_AGGREGATED_FACTS_Staging);
   _unitOfWork.Commit();
 }
public void DeleteAQC_AGGREGATED_FACTS_Staging(AQC_AGGREGATED_FACTS_Staging objAQC_AGGREGATED_FACTS_Staging)
{
    _AQC_AGGREGATED_FACTS_StagingRepository.Delete(objAQC_AGGREGATED_FACTS_Staging);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_AGGREGATED_FACTS_StagingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_AGGREGATED_FACTS_StagingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_AGGREGATED_FACTS_StagingRepository != null)
       {
           _AQC_AGGREGATED_FACTS_StagingRepository.Dispose();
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
 ~AQC_AGGREGATED_FACTS_StagingService()
 {
     Dispose();
 }
}
}
