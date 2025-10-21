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
public class AQC_DASHBOARD_AGGREGATES_StagingService : IAQC_DASHBOARD_AGGREGATES_StagingService
{
private readonly IAQC_DASHBOARD_AGGREGATES_StagingRepository _AQC_DASHBOARD_AGGREGATES_StagingRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_DASHBOARD_AGGREGATES_StagingService(IAQC_DASHBOARD_AGGREGATES_StagingRepository objAQC_DASHBOARD_AGGREGATES_StagingRepository, IUnitofWork unitOfWork)
{
 _AQC_DASHBOARD_AGGREGATES_StagingRepository = objAQC_DASHBOARD_AGGREGATES_StagingRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_DASHBOARD_AGGREGATES_StagingService Members
public IEnumerable<AQC_DASHBOARD_AGGREGATES_Staging> GetAQC_DASHBOARD_AGGREGATES_Stagings()
{
 return _AQC_DASHBOARD_AGGREGATES_StagingRepository.GetAll();
}
public IQueryable<AQC_DASHBOARD_AGGREGATES_Staging> GetAQC_DASHBOARD_AGGREGATES_Stagings(Expression<Func<AQC_DASHBOARD_AGGREGATES_Staging, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_DASHBOARD_AGGREGATES_StagingRepository.GetMany(where);
}
public AQC_DASHBOARD_AGGREGATES_Staging GetAQC_DASHBOARD_AGGREGATES_StagingById(int id)
{
 return _AQC_DASHBOARD_AGGREGATES_StagingRepository.GetById(id);
}
public void InsertAQC_DASHBOARD_AGGREGATES_Staging(AQC_DASHBOARD_AGGREGATES_Staging objAQC_DASHBOARD_AGGREGATES_Staging)
{
_AQC_DASHBOARD_AGGREGATES_StagingRepository.Add(objAQC_DASHBOARD_AGGREGATES_Staging);
_unitOfWork.Commit();
}
public void InsertBulkAQC_DASHBOARD_AGGREGATES_Staging(IEnumerable<AQC_DASHBOARD_AGGREGATES_Staging> objAQC_DASHBOARD_AGGREGATES_Staging)
{
foreach (var item in objAQC_DASHBOARD_AGGREGATES_Staging)
{
 _AQC_DASHBOARD_AGGREGATES_StagingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_DASHBOARD_AGGREGATES_Staging(AQC_DASHBOARD_AGGREGATES_Staging objAQC_DASHBOARD_AGGREGATES_Staging)
{
   _AQC_DASHBOARD_AGGREGATES_StagingRepository.Update(objAQC_DASHBOARD_AGGREGATES_Staging);
   _unitOfWork.Commit();
 }
public void DeleteAQC_DASHBOARD_AGGREGATES_Staging(AQC_DASHBOARD_AGGREGATES_Staging objAQC_DASHBOARD_AGGREGATES_Staging)
{
    _AQC_DASHBOARD_AGGREGATES_StagingRepository.Delete(objAQC_DASHBOARD_AGGREGATES_Staging);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_DASHBOARD_AGGREGATES_StagingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_DASHBOARD_AGGREGATES_StagingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_DASHBOARD_AGGREGATES_StagingRepository != null)
       {
           _AQC_DASHBOARD_AGGREGATES_StagingRepository.Dispose();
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
 ~AQC_DASHBOARD_AGGREGATES_StagingService()
 {
     Dispose();
 }
}
}
