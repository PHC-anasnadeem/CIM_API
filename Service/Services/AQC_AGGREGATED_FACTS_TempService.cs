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
public class AQC_AGGREGATED_FACTS_TempService : IAQC_AGGREGATED_FACTS_TempService
{
private readonly IAQC_AGGREGATED_FACTS_TempRepository _AQC_AGGREGATED_FACTS_TempRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_AGGREGATED_FACTS_TempService(IAQC_AGGREGATED_FACTS_TempRepository objAQC_AGGREGATED_FACTS_TempRepository, IUnitofWork unitOfWork)
{
 _AQC_AGGREGATED_FACTS_TempRepository = objAQC_AGGREGATED_FACTS_TempRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_AGGREGATED_FACTS_TempService Members
public IEnumerable<AQC_AGGREGATED_FACTS_Temp> GetAQC_AGGREGATED_FACTS_Temps()
{
 return _AQC_AGGREGATED_FACTS_TempRepository.GetAll();
}
public IQueryable<AQC_AGGREGATED_FACTS_Temp> GetAQC_AGGREGATED_FACTS_Temps(Expression<Func<AQC_AGGREGATED_FACTS_Temp, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_AGGREGATED_FACTS_TempRepository.GetMany(where);
}
public AQC_AGGREGATED_FACTS_Temp GetAQC_AGGREGATED_FACTS_TempById(int id)
{
 return _AQC_AGGREGATED_FACTS_TempRepository.GetById(id);
}
public void InsertAQC_AGGREGATED_FACTS_Temp(AQC_AGGREGATED_FACTS_Temp objAQC_AGGREGATED_FACTS_Temp)
{
_AQC_AGGREGATED_FACTS_TempRepository.Add(objAQC_AGGREGATED_FACTS_Temp);
_unitOfWork.Commit();
}
public void InsertBulkAQC_AGGREGATED_FACTS_Temp(IEnumerable<AQC_AGGREGATED_FACTS_Temp> objAQC_AGGREGATED_FACTS_Temp)
{
foreach (var item in objAQC_AGGREGATED_FACTS_Temp)
{
 _AQC_AGGREGATED_FACTS_TempRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_AGGREGATED_FACTS_Temp(AQC_AGGREGATED_FACTS_Temp objAQC_AGGREGATED_FACTS_Temp)
{
   _AQC_AGGREGATED_FACTS_TempRepository.Update(objAQC_AGGREGATED_FACTS_Temp);
   _unitOfWork.Commit();
 }
public void DeleteAQC_AGGREGATED_FACTS_Temp(AQC_AGGREGATED_FACTS_Temp objAQC_AGGREGATED_FACTS_Temp)
{
    _AQC_AGGREGATED_FACTS_TempRepository.Delete(objAQC_AGGREGATED_FACTS_Temp);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_AGGREGATED_FACTS_TempRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_AGGREGATED_FACTS_TempRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_AGGREGATED_FACTS_TempRepository != null)
       {
           _AQC_AGGREGATED_FACTS_TempRepository.Dispose();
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
 ~AQC_AGGREGATED_FACTS_TempService()
 {
     Dispose();
 }
}
}
