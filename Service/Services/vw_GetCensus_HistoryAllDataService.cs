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
public class vw_GetCensus_HistoryAllDataService : Ivw_GetCensus_HistoryAllDataService
{
private readonly Ivw_GetCensus_HistoryAllDataRepository _vw_GetCensus_HistoryAllDataRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensus_HistoryAllDataService(Ivw_GetCensus_HistoryAllDataRepository objvw_GetCensus_HistoryAllDataRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensus_HistoryAllDataRepository = objvw_GetCensus_HistoryAllDataRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensus_HistoryAllDataService Members
public IEnumerable<vw_GetCensus_HistoryAllData> Getvw_GetCensus_HistoryAllDatas()
{
 return _vw_GetCensus_HistoryAllDataRepository.GetAll();
}
public IQueryable<vw_GetCensus_HistoryAllData> Getvw_GetCensus_HistoryAllDatas(Expression<Func<vw_GetCensus_HistoryAllData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensus_HistoryAllDataRepository.GetMany(where);
}
public vw_GetCensus_HistoryAllData Getvw_GetCensus_HistoryAllDataById(int id)
{
 return _vw_GetCensus_HistoryAllDataRepository.GetById(id);
}
public void Insertvw_GetCensus_HistoryAllData(vw_GetCensus_HistoryAllData objvw_GetCensus_HistoryAllData)
{
_vw_GetCensus_HistoryAllDataRepository.Add(objvw_GetCensus_HistoryAllData);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensus_HistoryAllData(IEnumerable<vw_GetCensus_HistoryAllData> objvw_GetCensus_HistoryAllData)
{
foreach (var item in objvw_GetCensus_HistoryAllData)
{
 _vw_GetCensus_HistoryAllDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensus_HistoryAllData(vw_GetCensus_HistoryAllData objvw_GetCensus_HistoryAllData)
{
   _vw_GetCensus_HistoryAllDataRepository.Update(objvw_GetCensus_HistoryAllData);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensus_HistoryAllData(vw_GetCensus_HistoryAllData objvw_GetCensus_HistoryAllData)
{
    _vw_GetCensus_HistoryAllDataRepository.Delete(objvw_GetCensus_HistoryAllData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensus_HistoryAllDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensus_HistoryAllDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensus_HistoryAllDataRepository != null)
       {
           _vw_GetCensus_HistoryAllDataRepository.Dispose();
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
 ~vw_GetCensus_HistoryAllDataService()
 {
     Dispose();
 }
}
}
