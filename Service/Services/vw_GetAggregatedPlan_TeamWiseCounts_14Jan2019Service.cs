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
public class vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Service : Ivw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Service
{
private readonly Ivw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Service(Ivw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository, IUnitofWork unitOfWork)
{
 _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository = objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Service Members
public IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019> Getvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019s()
{
 return _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.GetAll();
}
public IQueryable<vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019> Getvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019s(Expression<Func<vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.GetMany(where);
}
public vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019 Getvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019ById(int id)
{
 return _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.GetById(id);
}
public void Insertvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019(vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019 objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019)
{
_vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.Add(objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019(IEnumerable<vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019> objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019)
{
foreach (var item in objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019)
{
 _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAggregatedPlan_TeamWiseCounts_14Jan2019(vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019 objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019)
{
   _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.Update(objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAggregatedPlan_TeamWiseCounts_14Jan2019(vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019 objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019)
{
    _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.Delete(objvw_GetAggregatedPlan_TeamWiseCounts_14Jan2019);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository != null)
       {
           _vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Repository.Dispose();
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
 ~vw_GetAggregatedPlan_TeamWiseCounts_14Jan2019Service()
 {
     Dispose();
 }
}
}
