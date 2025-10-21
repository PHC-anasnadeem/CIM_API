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
public class vw_GetLegalConselWiseStatsService : Ivw_GetLegalConselWiseStatsService
{
private readonly Ivw_GetLegalConselWiseStatsRepository _vw_GetLegalConselWiseStatsRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetLegalConselWiseStatsService(Ivw_GetLegalConselWiseStatsRepository objvw_GetLegalConselWiseStatsRepository, IUnitofWork unitOfWork)
{
 _vw_GetLegalConselWiseStatsRepository = objvw_GetLegalConselWiseStatsRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetLegalConselWiseStatsService Members
public IEnumerable<vw_GetLegalConselWiseStats> Getvw_GetLegalConselWiseStatss()
{
 return _vw_GetLegalConselWiseStatsRepository.GetAll();
}
public IQueryable<vw_GetLegalConselWiseStats> Getvw_GetLegalConselWiseStatss(Expression<Func<vw_GetLegalConselWiseStats, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetLegalConselWiseStatsRepository.GetMany(where);
}
public vw_GetLegalConselWiseStats Getvw_GetLegalConselWiseStatsById(int id)
{
 return _vw_GetLegalConselWiseStatsRepository.GetById(id);
}
public void Insertvw_GetLegalConselWiseStats(vw_GetLegalConselWiseStats objvw_GetLegalConselWiseStats)
{
_vw_GetLegalConselWiseStatsRepository.Add(objvw_GetLegalConselWiseStats);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetLegalConselWiseStats(IEnumerable<vw_GetLegalConselWiseStats> objvw_GetLegalConselWiseStats)
{
foreach (var item in objvw_GetLegalConselWiseStats)
{
 _vw_GetLegalConselWiseStatsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetLegalConselWiseStats(vw_GetLegalConselWiseStats objvw_GetLegalConselWiseStats)
{
   _vw_GetLegalConselWiseStatsRepository.Update(objvw_GetLegalConselWiseStats);
   _unitOfWork.Commit();
 }
public void Deletevw_GetLegalConselWiseStats(vw_GetLegalConselWiseStats objvw_GetLegalConselWiseStats)
{
    _vw_GetLegalConselWiseStatsRepository.Delete(objvw_GetLegalConselWiseStats);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetLegalConselWiseStatsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetLegalConselWiseStatsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetLegalConselWiseStatsRepository != null)
       {
           _vw_GetLegalConselWiseStatsRepository.Dispose();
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
 ~vw_GetLegalConselWiseStatsService()
 {
     Dispose();
 }
}
}
