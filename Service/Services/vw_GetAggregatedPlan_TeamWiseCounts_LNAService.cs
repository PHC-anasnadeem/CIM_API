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
public class vw_GetAggregatedPlan_TeamWiseCounts_LNAService : Ivw_GetAggregatedPlan_TeamWiseCounts_LNAService
{
private readonly Ivw_GetAggregatedPlan_TeamWiseCounts_LNARepository _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAggregatedPlan_TeamWiseCounts_LNAService(Ivw_GetAggregatedPlan_TeamWiseCounts_LNARepository objvw_GetAggregatedPlan_TeamWiseCounts_LNARepository, IUnitofWork unitOfWork)
{
 _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository = objvw_GetAggregatedPlan_TeamWiseCounts_LNARepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAggregatedPlan_TeamWiseCounts_LNAService Members
public IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts_LNA> Getvw_GetAggregatedPlan_TeamWiseCounts_LNAs()
{
 return _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.GetAll();
}
public IQueryable<vw_GetAggregatedPlan_TeamWiseCounts_LNA> Getvw_GetAggregatedPlan_TeamWiseCounts_LNAs(Expression<Func<vw_GetAggregatedPlan_TeamWiseCounts_LNA, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.GetMany(where);
}
public vw_GetAggregatedPlan_TeamWiseCounts_LNA Getvw_GetAggregatedPlan_TeamWiseCounts_LNAById(int id)
{
 return _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.GetById(id);
}
public void Insertvw_GetAggregatedPlan_TeamWiseCounts_LNA(vw_GetAggregatedPlan_TeamWiseCounts_LNA objvw_GetAggregatedPlan_TeamWiseCounts_LNA)
{
_vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.Add(objvw_GetAggregatedPlan_TeamWiseCounts_LNA);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAggregatedPlan_TeamWiseCounts_LNA(IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts_LNA> objvw_GetAggregatedPlan_TeamWiseCounts_LNA)
{
foreach (var item in objvw_GetAggregatedPlan_TeamWiseCounts_LNA)
{
 _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAggregatedPlan_TeamWiseCounts_LNA(vw_GetAggregatedPlan_TeamWiseCounts_LNA objvw_GetAggregatedPlan_TeamWiseCounts_LNA)
{
   _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.Update(objvw_GetAggregatedPlan_TeamWiseCounts_LNA);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAggregatedPlan_TeamWiseCounts_LNA(vw_GetAggregatedPlan_TeamWiseCounts_LNA objvw_GetAggregatedPlan_TeamWiseCounts_LNA)
{
    _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.Delete(objvw_GetAggregatedPlan_TeamWiseCounts_LNA);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAggregatedPlan_TeamWiseCounts_LNARepository != null)
       {
           _vw_GetAggregatedPlan_TeamWiseCounts_LNARepository.Dispose();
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
 ~vw_GetAggregatedPlan_TeamWiseCounts_LNAService()
 {
     Dispose();
 }
}
}
