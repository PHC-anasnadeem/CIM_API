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
public class tblMobileFieldOfficersSealRepotsReceiving_HistoryService : ItblMobileFieldOfficersSealRepotsReceiving_HistoryService
{
private readonly ItblMobileFieldOfficersSealRepotsReceiving_HistoryRepository _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileFieldOfficersSealRepotsReceiving_HistoryService(ItblMobileFieldOfficersSealRepotsReceiving_HistoryRepository objtblMobileFieldOfficersSealRepotsReceiving_HistoryRepository, IUnitofWork unitOfWork)
{
 _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository = objtblMobileFieldOfficersSealRepotsReceiving_HistoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileFieldOfficersSealRepotsReceiving_HistoryService Members
public IEnumerable<tblMobileFieldOfficersSealRepotsReceiving_History> GettblMobileFieldOfficersSealRepotsReceiving_Historys()
{
 return _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.GetAll();
}
public IQueryable<tblMobileFieldOfficersSealRepotsReceiving_History> GettblMobileFieldOfficersSealRepotsReceiving_Historys(Expression<Func<tblMobileFieldOfficersSealRepotsReceiving_History, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.GetMany(where);
}
public tblMobileFieldOfficersSealRepotsReceiving_History GettblMobileFieldOfficersSealRepotsReceiving_HistoryById(int id)
{
 return _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.GetById(id);
}
public void InserttblMobileFieldOfficersSealRepotsReceiving_History(tblMobileFieldOfficersSealRepotsReceiving_History objtblMobileFieldOfficersSealRepotsReceiving_History)
{
_tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.Add(objtblMobileFieldOfficersSealRepotsReceiving_History);
_unitOfWork.Commit();
}
public void InsertBulktblMobileFieldOfficersSealRepotsReceiving_History(IEnumerable<tblMobileFieldOfficersSealRepotsReceiving_History> objtblMobileFieldOfficersSealRepotsReceiving_History)
{
foreach (var item in objtblMobileFieldOfficersSealRepotsReceiving_History)
{
 _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileFieldOfficersSealRepotsReceiving_History(tblMobileFieldOfficersSealRepotsReceiving_History objtblMobileFieldOfficersSealRepotsReceiving_History)
{
   _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.Update(objtblMobileFieldOfficersSealRepotsReceiving_History);
   _unitOfWork.Commit();
 }
public void DeletetblMobileFieldOfficersSealRepotsReceiving_History(tblMobileFieldOfficersSealRepotsReceiving_History objtblMobileFieldOfficersSealRepotsReceiving_History)
{
    _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.Delete(objtblMobileFieldOfficersSealRepotsReceiving_History);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository != null)
       {
           _tblMobileFieldOfficersSealRepotsReceiving_HistoryRepository.Dispose();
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
 ~tblMobileFieldOfficersSealRepotsReceiving_HistoryService()
 {
     Dispose();
 }
}
}
