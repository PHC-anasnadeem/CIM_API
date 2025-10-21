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
public class AQC_DASHBOARD_AGGREGATESService : IAQC_DASHBOARD_AGGREGATESService
{
private readonly IAQC_DASHBOARD_AGGREGATESRepository _AQC_DASHBOARD_AGGREGATESRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_DASHBOARD_AGGREGATESService(IAQC_DASHBOARD_AGGREGATESRepository objAQC_DASHBOARD_AGGREGATESRepository, IUnitofWork unitOfWork)
{
 _AQC_DASHBOARD_AGGREGATESRepository = objAQC_DASHBOARD_AGGREGATESRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_DASHBOARD_AGGREGATESService Members
public IEnumerable<AQC_DASHBOARD_AGGREGATES> GetAQC_DASHBOARD_AGGREGATESs()
{
 return _AQC_DASHBOARD_AGGREGATESRepository.GetAll();
}
public IQueryable<AQC_DASHBOARD_AGGREGATES> GetAQC_DASHBOARD_AGGREGATESs(Expression<Func<AQC_DASHBOARD_AGGREGATES, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_DASHBOARD_AGGREGATESRepository.GetMany(where);
}
public AQC_DASHBOARD_AGGREGATES GetAQC_DASHBOARD_AGGREGATESById(int id)
{
 return _AQC_DASHBOARD_AGGREGATESRepository.GetById(id);
}
public void InsertAQC_DASHBOARD_AGGREGATES(AQC_DASHBOARD_AGGREGATES objAQC_DASHBOARD_AGGREGATES)
{
_AQC_DASHBOARD_AGGREGATESRepository.Add(objAQC_DASHBOARD_AGGREGATES);
_unitOfWork.Commit();
}
public void InsertBulkAQC_DASHBOARD_AGGREGATES(IEnumerable<AQC_DASHBOARD_AGGREGATES> objAQC_DASHBOARD_AGGREGATES)
{
foreach (var item in objAQC_DASHBOARD_AGGREGATES)
{
 _AQC_DASHBOARD_AGGREGATESRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_DASHBOARD_AGGREGATES(AQC_DASHBOARD_AGGREGATES objAQC_DASHBOARD_AGGREGATES)
{
   _AQC_DASHBOARD_AGGREGATESRepository.Update(objAQC_DASHBOARD_AGGREGATES);
   _unitOfWork.Commit();
 }
public void DeleteAQC_DASHBOARD_AGGREGATES(AQC_DASHBOARD_AGGREGATES objAQC_DASHBOARD_AGGREGATES)
{
    _AQC_DASHBOARD_AGGREGATESRepository.Delete(objAQC_DASHBOARD_AGGREGATES);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_DASHBOARD_AGGREGATESRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_DASHBOARD_AGGREGATESRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_DASHBOARD_AGGREGATESRepository != null)
       {
           _AQC_DASHBOARD_AGGREGATESRepository.Dispose();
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
 ~AQC_DASHBOARD_AGGREGATESService()
 {
     Dispose();
 }
}
}
