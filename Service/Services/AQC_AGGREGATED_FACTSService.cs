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
public class AQC_AGGREGATED_FACTSService : IAQC_AGGREGATED_FACTSService
{
private readonly IAQC_AGGREGATED_FACTSRepository _AQC_AGGREGATED_FACTSRepository;
private readonly IUnitofWork _unitOfWork;
public AQC_AGGREGATED_FACTSService(IAQC_AGGREGATED_FACTSRepository objAQC_AGGREGATED_FACTSRepository, IUnitofWork unitOfWork)
{
 _AQC_AGGREGATED_FACTSRepository = objAQC_AGGREGATED_FACTSRepository;
 _unitOfWork = unitOfWork;
}
#region IAQC_AGGREGATED_FACTSService Members
public IEnumerable<AQC_AGGREGATED_FACTS> GetAQC_AGGREGATED_FACTSs()
{
 return _AQC_AGGREGATED_FACTSRepository.GetAll();
}
public IQueryable<AQC_AGGREGATED_FACTS> GetAQC_AGGREGATED_FACTSs(Expression<Func<AQC_AGGREGATED_FACTS, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _AQC_AGGREGATED_FACTSRepository.GetMany(where);
}
public AQC_AGGREGATED_FACTS GetAQC_AGGREGATED_FACTSById(int id)
{
 return _AQC_AGGREGATED_FACTSRepository.GetById(id);
}
public void InsertAQC_AGGREGATED_FACTS(AQC_AGGREGATED_FACTS objAQC_AGGREGATED_FACTS)
{
_AQC_AGGREGATED_FACTSRepository.Add(objAQC_AGGREGATED_FACTS);
_unitOfWork.Commit();
}
public void InsertBulkAQC_AGGREGATED_FACTS(IEnumerable<AQC_AGGREGATED_FACTS> objAQC_AGGREGATED_FACTS)
{
foreach (var item in objAQC_AGGREGATED_FACTS)
{
 _AQC_AGGREGATED_FACTSRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateAQC_AGGREGATED_FACTS(AQC_AGGREGATED_FACTS objAQC_AGGREGATED_FACTS)
{
   _AQC_AGGREGATED_FACTSRepository.Update(objAQC_AGGREGATED_FACTS);
   _unitOfWork.Commit();
 }
public void DeleteAQC_AGGREGATED_FACTS(AQC_AGGREGATED_FACTS objAQC_AGGREGATED_FACTS)
{
    _AQC_AGGREGATED_FACTSRepository.Delete(objAQC_AGGREGATED_FACTS);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _AQC_AGGREGATED_FACTSRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _AQC_AGGREGATED_FACTSRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_AQC_AGGREGATED_FACTSRepository != null)
       {
           _AQC_AGGREGATED_FACTSRepository.Dispose();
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
 ~AQC_AGGREGATED_FACTSService()
 {
     Dispose();
 }
}
}
