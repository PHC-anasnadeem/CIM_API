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
public class tblQuackSealedRegisterTotal_HistoryService : ItblQuackSealedRegisterTotal_HistoryService
{
private readonly ItblQuackSealedRegisterTotal_HistoryRepository _tblQuackSealedRegisterTotal_HistoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSealedRegisterTotal_HistoryService(ItblQuackSealedRegisterTotal_HistoryRepository objtblQuackSealedRegisterTotal_HistoryRepository, IUnitofWork unitOfWork)
{
 _tblQuackSealedRegisterTotal_HistoryRepository = objtblQuackSealedRegisterTotal_HistoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSealedRegisterTotal_HistoryService Members
public IEnumerable<tblQuackSealedRegisterTotal_History> GettblQuackSealedRegisterTotal_Historys()
{
 return _tblQuackSealedRegisterTotal_HistoryRepository.GetAll();
}
public IQueryable<tblQuackSealedRegisterTotal_History> GettblQuackSealedRegisterTotal_Historys(Expression<Func<tblQuackSealedRegisterTotal_History, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSealedRegisterTotal_HistoryRepository.GetMany(where);
}
public tblQuackSealedRegisterTotal_History GettblQuackSealedRegisterTotal_HistoryById(int id)
{
 return _tblQuackSealedRegisterTotal_HistoryRepository.GetById(id);
}
public void InserttblQuackSealedRegisterTotal_History(tblQuackSealedRegisterTotal_History objtblQuackSealedRegisterTotal_History)
{
_tblQuackSealedRegisterTotal_HistoryRepository.Add(objtblQuackSealedRegisterTotal_History);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSealedRegisterTotal_History(IEnumerable<tblQuackSealedRegisterTotal_History> objtblQuackSealedRegisterTotal_History)
{
foreach (var item in objtblQuackSealedRegisterTotal_History)
{
 _tblQuackSealedRegisterTotal_HistoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSealedRegisterTotal_History(tblQuackSealedRegisterTotal_History objtblQuackSealedRegisterTotal_History)
{
   _tblQuackSealedRegisterTotal_HistoryRepository.Update(objtblQuackSealedRegisterTotal_History);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSealedRegisterTotal_History(tblQuackSealedRegisterTotal_History objtblQuackSealedRegisterTotal_History)
{
    _tblQuackSealedRegisterTotal_HistoryRepository.Delete(objtblQuackSealedRegisterTotal_History);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSealedRegisterTotal_HistoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSealedRegisterTotal_HistoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSealedRegisterTotal_HistoryRepository != null)
       {
           _tblQuackSealedRegisterTotal_HistoryRepository.Dispose();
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
 ~tblQuackSealedRegisterTotal_HistoryService()
 {
     Dispose();
 }
}
}
