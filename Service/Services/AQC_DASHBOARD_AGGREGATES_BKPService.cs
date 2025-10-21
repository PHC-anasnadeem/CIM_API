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
public class AQC_DASHBOARD_AGGREGATES_BKPService : IAQC_DASHBOARD_AGGREGATES_BKPService
{
private readonly IAQC_DASHBOARD_AGGREGATES_BKPRepository _AQC_DASHBOARD_AGGREGATES_BKPRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_DASHBOARD_AGGREGATES_BKPService(IAQC_DASHBOARD_AGGREGATES_BKPRepository objAQC_DASHBOARD_AGGREGATES_BKPRepository, IUnitofWork unitOfWork)
{
 _AQC_DASHBOARD_AGGREGATES_BKPRepository = objAQC_DASHBOARD_AGGREGATES_BKPRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_DASHBOARD_AGGREGATES_BKPService Members
public IEnumerable<AQC_DASHBOARD_AGGREGATES_BKP> GetAQC_DASHBOARD_AGGREGATES_BKPs()
{
 return _AQC_DASHBOARD_AGGREGATES_BKPRepository.GetAll();
}
public IQueryable<AQC_DASHBOARD_AGGREGATES_BKP> GetAQC_DASHBOARD_AGGREGATES_BKPs(Expression<Func<AQC_DASHBOARD_AGGREGATES_BKP, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_DASHBOARD_AGGREGATES_BKPRepository.GetMany(where);
}
public AQC_DASHBOARD_AGGREGATES_BKP GetAQC_DASHBOARD_AGGREGATES_BKPById(int id)
{
 return _AQC_DASHBOARD_AGGREGATES_BKPRepository.GetById(id);
}
public void InsertAQC_DASHBOARD_AGGREGATES_BKP(AQC_DASHBOARD_AGGREGATES_BKP objAQC_DASHBOARD_AGGREGATES_BKP)
{
_AQC_DASHBOARD_AGGREGATES_BKPRepository.Add(objAQC_DASHBOARD_AGGREGATES_BKP);
_unitOfWork.Commit();
}
public void InsertBulkAQC_DASHBOARD_AGGREGATES_BKP(IEnumerable<AQC_DASHBOARD_AGGREGATES_BKP> objAQC_DASHBOARD_AGGREGATES_BKP)
{
foreach (var item in objAQC_DASHBOARD_AGGREGATES_BKP)
{
 _AQC_DASHBOARD_AGGREGATES_BKPRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_DASHBOARD_AGGREGATES_BKP(AQC_DASHBOARD_AGGREGATES_BKP objAQC_DASHBOARD_AGGREGATES_BKP)
{
   _AQC_DASHBOARD_AGGREGATES_BKPRepository.Update(objAQC_DASHBOARD_AGGREGATES_BKP);
   _unitOfWork.Commit();
 }
public void DeleteAQC_DASHBOARD_AGGREGATES_BKP(AQC_DASHBOARD_AGGREGATES_BKP objAQC_DASHBOARD_AGGREGATES_BKP)
{
    _AQC_DASHBOARD_AGGREGATES_BKPRepository.Delete(objAQC_DASHBOARD_AGGREGATES_BKP);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_DASHBOARD_AGGREGATES_BKPRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_DASHBOARD_AGGREGATES_BKPRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_DASHBOARD_AGGREGATES_BKPRepository != null)
       {
           _AQC_DASHBOARD_AGGREGATES_BKPRepository.Dispose();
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
 ~AQC_DASHBOARD_AGGREGATES_BKPService()
 {
     Dispose();
 }
}
}
