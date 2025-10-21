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
public class tblCensusCompleteData_HistoryService : ItblCensusCompleteData_HistoryService
{
private readonly ItblCensusCompleteData_HistoryRepository _tblCensusCompleteData_HistoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblCensusCompleteData_HistoryService(ItblCensusCompleteData_HistoryRepository objtblCensusCompleteData_HistoryRepository, IUnitofWork unitOfWork)
{
 _tblCensusCompleteData_HistoryRepository = objtblCensusCompleteData_HistoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCensusCompleteData_HistoryService Members
public IEnumerable<tblCensusCompleteData_History> GettblCensusCompleteData_Historys()
{
 return _tblCensusCompleteData_HistoryRepository.GetAll();
}
public IQueryable<tblCensusCompleteData_History> GettblCensusCompleteData_Historys(Expression<Func<tblCensusCompleteData_History, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCensusCompleteData_HistoryRepository.GetMany(where);
}
public tblCensusCompleteData_History GettblCensusCompleteData_HistoryById(int id)
{
 return _tblCensusCompleteData_HistoryRepository.GetById(id);
}
public void InserttblCensusCompleteData_History(tblCensusCompleteData_History objtblCensusCompleteData_History)
{
_tblCensusCompleteData_HistoryRepository.Add(objtblCensusCompleteData_History);
_unitOfWork.Commit();
}
public void InsertBulktblCensusCompleteData_History(IEnumerable<tblCensusCompleteData_History> objtblCensusCompleteData_History)
{
foreach (var item in objtblCensusCompleteData_History)
{
 _tblCensusCompleteData_HistoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCensusCompleteData_History(tblCensusCompleteData_History objtblCensusCompleteData_History)
{
   _tblCensusCompleteData_HistoryRepository.Update(objtblCensusCompleteData_History);
   _unitOfWork.Commit();
 }
public void DeletetblCensusCompleteData_History(tblCensusCompleteData_History objtblCensusCompleteData_History)
{
    _tblCensusCompleteData_HistoryRepository.Delete(objtblCensusCompleteData_History);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCensusCompleteData_HistoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCensusCompleteData_HistoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCensusCompleteData_HistoryRepository != null)
       {
           _tblCensusCompleteData_HistoryRepository.Dispose();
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
 ~tblCensusCompleteData_HistoryService()
 {
     Dispose();
 }
}
}
