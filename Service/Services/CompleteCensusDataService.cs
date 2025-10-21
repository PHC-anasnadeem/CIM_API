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
public class CompleteCensusDataService : ICompleteCensusDataService
{
private readonly ICompleteCensusDataRepository _CompleteCensusDataRepository;
private readonly IUnitofWork _unitOfWork;
public CompleteCensusDataService(ICompleteCensusDataRepository objCompleteCensusDataRepository, IUnitofWork unitOfWork)
{
 _CompleteCensusDataRepository = objCompleteCensusDataRepository;
 _unitOfWork = unitOfWork;
}
#region ICompleteCensusDataService Members
public IEnumerable<CompleteCensusData> GetCompleteCensusDatas()
{
 return _CompleteCensusDataRepository.GetAll();
}
public IQueryable<CompleteCensusData> GetCompleteCensusDatas(Expression<Func<CompleteCensusData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _CompleteCensusDataRepository.GetMany(where);
}
public CompleteCensusData GetCompleteCensusDataById(int id)
{
 return _CompleteCensusDataRepository.GetById(id);
}
public void InsertCompleteCensusData(CompleteCensusData objCompleteCensusData)
{
_CompleteCensusDataRepository.Add(objCompleteCensusData);
_unitOfWork.Commit();
}
public void InsertBulkCompleteCensusData(IEnumerable<CompleteCensusData> objCompleteCensusData)
{
foreach (var item in objCompleteCensusData)
{
 _CompleteCensusDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCompleteCensusData(CompleteCensusData objCompleteCensusData)
{
   _CompleteCensusDataRepository.Update(objCompleteCensusData);
   _unitOfWork.Commit();
 }
public void DeleteCompleteCensusData(CompleteCensusData objCompleteCensusData)
{
    _CompleteCensusDataRepository.Delete(objCompleteCensusData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _CompleteCensusDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _CompleteCensusDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_CompleteCensusDataRepository != null)
       {
           _CompleteCensusDataRepository.Dispose();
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
 ~CompleteCensusDataService()
 {
     Dispose();
 }
}
}
