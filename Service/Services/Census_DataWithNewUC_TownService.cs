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
public class Census_DataWithNewUC_TownService : ICensus_DataWithNewUC_TownService
{
private readonly ICensus_DataWithNewUC_TownRepository _Census_DataWithNewUC_TownRepository;
private readonly IUnitofWork _unitOfWork;
public Census_DataWithNewUC_TownService(ICensus_DataWithNewUC_TownRepository objCensus_DataWithNewUC_TownRepository, IUnitofWork unitOfWork)
{
 _Census_DataWithNewUC_TownRepository = objCensus_DataWithNewUC_TownRepository;
 _unitOfWork = unitOfWork;
}
#region ICensus_DataWithNewUC_TownService Members
public IEnumerable<Census_DataWithNewUC_Town> GetCensus_DataWithNewUC_Towns()
{
 return _Census_DataWithNewUC_TownRepository.GetAll();
}
public IQueryable<Census_DataWithNewUC_Town> GetCensus_DataWithNewUC_Towns(Expression<Func<Census_DataWithNewUC_Town, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Census_DataWithNewUC_TownRepository.GetMany(where);
}
public Census_DataWithNewUC_Town GetCensus_DataWithNewUC_TownById(int id)
{
 return _Census_DataWithNewUC_TownRepository.GetById(id);
}
public void InsertCensus_DataWithNewUC_Town(Census_DataWithNewUC_Town objCensus_DataWithNewUC_Town)
{
_Census_DataWithNewUC_TownRepository.Add(objCensus_DataWithNewUC_Town);
_unitOfWork.Commit();
}
public void InsertBulkCensus_DataWithNewUC_Town(IEnumerable<Census_DataWithNewUC_Town> objCensus_DataWithNewUC_Town)
{
foreach (var item in objCensus_DataWithNewUC_Town)
{
 _Census_DataWithNewUC_TownRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCensus_DataWithNewUC_Town(Census_DataWithNewUC_Town objCensus_DataWithNewUC_Town)
{
   _Census_DataWithNewUC_TownRepository.Update(objCensus_DataWithNewUC_Town);
   _unitOfWork.Commit();
 }
public void DeleteCensus_DataWithNewUC_Town(Census_DataWithNewUC_Town objCensus_DataWithNewUC_Town)
{
    _Census_DataWithNewUC_TownRepository.Delete(objCensus_DataWithNewUC_Town);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Census_DataWithNewUC_TownRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Census_DataWithNewUC_TownRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Census_DataWithNewUC_TownRepository != null)
       {
           _Census_DataWithNewUC_TownRepository.Dispose();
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
 ~Census_DataWithNewUC_TownService()
 {
     Dispose();
 }
}
}
