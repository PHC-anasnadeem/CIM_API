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
public class CensusIDService : ICensusIDService
{
private readonly ICensusIDRepository _CensusIDRepository;
private readonly IUnitofWork _unitOfWork;
public CensusIDService(ICensusIDRepository objCensusIDRepository, IUnitofWork unitOfWork)
{
 _CensusIDRepository = objCensusIDRepository;
 _unitOfWork = unitOfWork;
}
#region ICensusIDService Members
public IEnumerable<CensusID> GetCensusIDs()
{
 return _CensusIDRepository.GetAll();
}
public IQueryable<CensusID> GetCensusIDs(Expression<Func<CensusID, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _CensusIDRepository.GetMany(where);
}
public CensusID GetCensusIDById(int id)
{
 return _CensusIDRepository.GetById(id);
}
public void InsertCensusID(CensusID objCensusID)
{
_CensusIDRepository.Add(objCensusID);
_unitOfWork.Commit();
}
public void InsertBulkCensusID(IEnumerable<CensusID> objCensusID)
{
foreach (var item in objCensusID)
{
 _CensusIDRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateCensusID(CensusID objCensusID)
{
   _CensusIDRepository.Update(objCensusID);
   _unitOfWork.Commit();
 }
public void DeleteCensusID(CensusID objCensusID)
{
    _CensusIDRepository.Delete(objCensusID);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _CensusIDRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _CensusIDRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_CensusIDRepository != null)
       {
           _CensusIDRepository.Dispose();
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
 ~CensusIDService()
 {
     Dispose();
 }
}
}
