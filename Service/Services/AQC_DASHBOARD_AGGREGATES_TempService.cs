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
public class AQC_DASHBOARD_AGGREGATES_TempService : IAQC_DASHBOARD_AGGREGATES_TempService
{
private readonly IAQC_DASHBOARD_AGGREGATES_TempRepository _AQC_DASHBOARD_AGGREGATES_TempRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_DASHBOARD_AGGREGATES_TempService(IAQC_DASHBOARD_AGGREGATES_TempRepository objAQC_DASHBOARD_AGGREGATES_TempRepository, IUnitofWork unitOfWork)
{
 _AQC_DASHBOARD_AGGREGATES_TempRepository = objAQC_DASHBOARD_AGGREGATES_TempRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_DASHBOARD_AGGREGATES_TempService Members
public IEnumerable<AQC_DASHBOARD_AGGREGATES_Temp> GetAQC_DASHBOARD_AGGREGATES_Temps()
{
 return _AQC_DASHBOARD_AGGREGATES_TempRepository.GetAll();
}
public IQueryable<AQC_DASHBOARD_AGGREGATES_Temp> GetAQC_DASHBOARD_AGGREGATES_Temps(Expression<Func<AQC_DASHBOARD_AGGREGATES_Temp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_DASHBOARD_AGGREGATES_TempRepository.GetMany(where);
}
public AQC_DASHBOARD_AGGREGATES_Temp GetAQC_DASHBOARD_AGGREGATES_TempById(int id)
{
 return _AQC_DASHBOARD_AGGREGATES_TempRepository.GetById(id);
}
public void InsertAQC_DASHBOARD_AGGREGATES_Temp(AQC_DASHBOARD_AGGREGATES_Temp objAQC_DASHBOARD_AGGREGATES_Temp)
{
_AQC_DASHBOARD_AGGREGATES_TempRepository.Add(objAQC_DASHBOARD_AGGREGATES_Temp);
_unitOfWork.Commit();
}
public void InsertBulkAQC_DASHBOARD_AGGREGATES_Temp(IEnumerable<AQC_DASHBOARD_AGGREGATES_Temp> objAQC_DASHBOARD_AGGREGATES_Temp)
{
foreach (var item in objAQC_DASHBOARD_AGGREGATES_Temp)
{
 _AQC_DASHBOARD_AGGREGATES_TempRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_DASHBOARD_AGGREGATES_Temp(AQC_DASHBOARD_AGGREGATES_Temp objAQC_DASHBOARD_AGGREGATES_Temp)
{
   _AQC_DASHBOARD_AGGREGATES_TempRepository.Update(objAQC_DASHBOARD_AGGREGATES_Temp);
   _unitOfWork.Commit();
 }
public void DeleteAQC_DASHBOARD_AGGREGATES_Temp(AQC_DASHBOARD_AGGREGATES_Temp objAQC_DASHBOARD_AGGREGATES_Temp)
{
    _AQC_DASHBOARD_AGGREGATES_TempRepository.Delete(objAQC_DASHBOARD_AGGREGATES_Temp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_DASHBOARD_AGGREGATES_TempRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_DASHBOARD_AGGREGATES_TempRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_DASHBOARD_AGGREGATES_TempRepository != null)
       {
           _AQC_DASHBOARD_AGGREGATES_TempRepository.Dispose();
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
 ~AQC_DASHBOARD_AGGREGATES_TempService()
 {
     Dispose();
 }
}
}
