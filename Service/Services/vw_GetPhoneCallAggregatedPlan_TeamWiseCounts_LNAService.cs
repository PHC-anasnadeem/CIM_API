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
public class vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAService : Ivw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAService
{
private readonly Ivw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAService(Ivw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository, IUnitofWork unitOfWork)
{
 _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository = objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAService Members
public IEnumerable<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA> Getvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAs()
{
 return _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.GetAll();
}
public IQueryable<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA> Getvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAs(Expression<Func<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.GetMany(where);
}
public vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA Getvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAById(int id)
{
 return _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.GetById(id);
}
public void Insertvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA(vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA)
{
_vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.Add(objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA(IEnumerable<vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA> objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA)
{
foreach (var item in objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA)
{
 _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA(vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA)
{
   _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.Update(objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA);
   _unitOfWork.Commit();
 }
public void Deletevw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA(vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA)
{
    _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.Delete(objvw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNA);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository != null)
       {
           _vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNARepository.Dispose();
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
 ~vw_GetPhoneCallAggregatedPlan_TeamWiseCounts_LNAService()
 {
     Dispose();
 }
}
}
