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
public class vw_GetAggregatedPlanTeamWiseActionCountsService : Ivw_GetAggregatedPlanTeamWiseActionCountsService
{
private readonly Ivw_GetAggregatedPlanTeamWiseActionCountsRepository _vw_GetAggregatedPlanTeamWiseActionCountsRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAggregatedPlanTeamWiseActionCountsService(Ivw_GetAggregatedPlanTeamWiseActionCountsRepository objvw_GetAggregatedPlanTeamWiseActionCountsRepository, IUnitofWork unitOfWork)
{
 _vw_GetAggregatedPlanTeamWiseActionCountsRepository = objvw_GetAggregatedPlanTeamWiseActionCountsRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAggregatedPlanTeamWiseActionCountsService Members
public IEnumerable<vw_GetAggregatedPlanTeamWiseActionCounts> Getvw_GetAggregatedPlanTeamWiseActionCountss()
{
 return _vw_GetAggregatedPlanTeamWiseActionCountsRepository.GetAll();
}
public IQueryable<vw_GetAggregatedPlanTeamWiseActionCounts> Getvw_GetAggregatedPlanTeamWiseActionCountss(Expression<Func<vw_GetAggregatedPlanTeamWiseActionCounts, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAggregatedPlanTeamWiseActionCountsRepository.GetMany(where);
}
public vw_GetAggregatedPlanTeamWiseActionCounts Getvw_GetAggregatedPlanTeamWiseActionCountsById(int id)
{
 return _vw_GetAggregatedPlanTeamWiseActionCountsRepository.GetById(id);
}
public void Insertvw_GetAggregatedPlanTeamWiseActionCounts(vw_GetAggregatedPlanTeamWiseActionCounts objvw_GetAggregatedPlanTeamWiseActionCounts)
{
_vw_GetAggregatedPlanTeamWiseActionCountsRepository.Add(objvw_GetAggregatedPlanTeamWiseActionCounts);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAggregatedPlanTeamWiseActionCounts(IEnumerable<vw_GetAggregatedPlanTeamWiseActionCounts> objvw_GetAggregatedPlanTeamWiseActionCounts)
{
foreach (var item in objvw_GetAggregatedPlanTeamWiseActionCounts)
{
 _vw_GetAggregatedPlanTeamWiseActionCountsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAggregatedPlanTeamWiseActionCounts(vw_GetAggregatedPlanTeamWiseActionCounts objvw_GetAggregatedPlanTeamWiseActionCounts)
{
   _vw_GetAggregatedPlanTeamWiseActionCountsRepository.Update(objvw_GetAggregatedPlanTeamWiseActionCounts);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAggregatedPlanTeamWiseActionCounts(vw_GetAggregatedPlanTeamWiseActionCounts objvw_GetAggregatedPlanTeamWiseActionCounts)
{
    _vw_GetAggregatedPlanTeamWiseActionCountsRepository.Delete(objvw_GetAggregatedPlanTeamWiseActionCounts);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAggregatedPlanTeamWiseActionCountsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAggregatedPlanTeamWiseActionCountsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAggregatedPlanTeamWiseActionCountsRepository != null)
       {
           _vw_GetAggregatedPlanTeamWiseActionCountsRepository.Dispose();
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
 ~vw_GetAggregatedPlanTeamWiseActionCountsService()
 {
     Dispose();
 }
}
}
