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
public class tblCensusCompleteDataService : ItblCensusCompleteDataService
{
private readonly ItblCensusCompleteDataRepository _tblCensusCompleteDataRepository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteDataService(ItblCensusCompleteDataRepository objtblCensusCompleteDataRepository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteDataRepository = objtblCensusCompleteDataRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteDataService Members
public IEnumerable<tblCensusCompleteData> GettblCensusCompleteDatas()
{
 return _tblCensusCompleteDataRepository.GetAll();
}
public IQueryable<tblCensusCompleteData> GettblCensusCompleteDatas(Expression<Func<tblCensusCompleteData, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteDataRepository.GetMany(where);
}
public tblCensusCompleteData GettblCensusCompleteDataById(int id)
{
 return _tblCensusCompleteDataRepository.GetById(id);
}
public void InserttblCensusCompleteData(tblCensusCompleteData objtblCensusCompleteData)
{
_tblCensusCompleteDataRepository.Add(objtblCensusCompleteData);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData(IEnumerable<tblCensusCompleteData> objtblCensusCompleteData)
{
foreach (var item in objtblCensusCompleteData)
{
 _tblCensusCompleteDataRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData(tblCensusCompleteData objtblCensusCompleteData)
{
   _tblCensusCompleteDataRepository.Update(objtblCensusCompleteData);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData(tblCensusCompleteData objtblCensusCompleteData)
{
    _tblCensusCompleteDataRepository.Delete(objtblCensusCompleteData);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteDataRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteDataRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteDataRepository != null)
       {
           _tblCensusCompleteDataRepository.Dispose();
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
 ~tblCensusCompleteDataService()
 {
     Dispose();
 }
}
}
