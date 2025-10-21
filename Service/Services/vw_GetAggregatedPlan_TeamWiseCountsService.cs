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
public class vw_GetAggregatedPlan_TeamWiseCountsService : Ivw_GetAggregatedPlan_TeamWiseCountsService
{
private readonly Ivw_GetAggregatedPlan_TeamWiseCountsRepository _vw_GetAggregatedPlan_TeamWiseCountsRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAggregatedPlan_TeamWiseCountsService(Ivw_GetAggregatedPlan_TeamWiseCountsRepository objvw_GetAggregatedPlan_TeamWiseCountsRepository, IUnitofWork unitOfWork)
{
 _vw_GetAggregatedPlan_TeamWiseCountsRepository = objvw_GetAggregatedPlan_TeamWiseCountsRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAggregatedPlan_TeamWiseCountsService Members
public IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts> Getvw_GetAggregatedPlan_TeamWiseCountss()
{
 return _vw_GetAggregatedPlan_TeamWiseCountsRepository.GetAll();
}
public IQueryable<vw_GetAggregatedPlan_TeamWiseCounts> Getvw_GetAggregatedPlan_TeamWiseCountss(Expression<Func<vw_GetAggregatedPlan_TeamWiseCounts, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAggregatedPlan_TeamWiseCountsRepository.GetMany(where);
}
public vw_GetAggregatedPlan_TeamWiseCounts Getvw_GetAggregatedPlan_TeamWiseCountsById(int id)
{
 return _vw_GetAggregatedPlan_TeamWiseCountsRepository.GetById(id);
}
public void Insertvw_GetAggregatedPlan_TeamWiseCounts(vw_GetAggregatedPlan_TeamWiseCounts objvw_GetAggregatedPlan_TeamWiseCounts)
{
_vw_GetAggregatedPlan_TeamWiseCountsRepository.Add(objvw_GetAggregatedPlan_TeamWiseCounts);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAggregatedPlan_TeamWiseCounts(IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts> objvw_GetAggregatedPlan_TeamWiseCounts)
{
foreach (var item in objvw_GetAggregatedPlan_TeamWiseCounts)
{
 _vw_GetAggregatedPlan_TeamWiseCountsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAggregatedPlan_TeamWiseCounts(vw_GetAggregatedPlan_TeamWiseCounts objvw_GetAggregatedPlan_TeamWiseCounts)
{
   _vw_GetAggregatedPlan_TeamWiseCountsRepository.Update(objvw_GetAggregatedPlan_TeamWiseCounts);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAggregatedPlan_TeamWiseCounts(vw_GetAggregatedPlan_TeamWiseCounts objvw_GetAggregatedPlan_TeamWiseCounts)
{
    _vw_GetAggregatedPlan_TeamWiseCountsRepository.Delete(objvw_GetAggregatedPlan_TeamWiseCounts);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAggregatedPlan_TeamWiseCountsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAggregatedPlan_TeamWiseCountsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAggregatedPlan_TeamWiseCountsRepository != null)
       {
           _vw_GetAggregatedPlan_TeamWiseCountsRepository.Dispose();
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
 ~vw_GetAggregatedPlan_TeamWiseCountsService()
 {
     Dispose();
 }
}
}
