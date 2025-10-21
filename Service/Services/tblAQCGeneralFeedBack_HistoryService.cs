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
public class tblAQCGeneralFeedBack_HistoryService : ItblAQCGeneralFeedBack_HistoryService
{
private readonly ItblAQCGeneralFeedBack_HistoryRepository _tblAQCGeneralFeedBack_HistoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblAQCGeneralFeedBack_HistoryService(ItblAQCGeneralFeedBack_HistoryRepository objtblAQCGeneralFeedBack_HistoryRepository, IUnitofWork unitOfWork)
{
 _tblAQCGeneralFeedBack_HistoryRepository = objtblAQCGeneralFeedBack_HistoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblAQCGeneralFeedBack_HistoryService Members
public IEnumerable<tblAQCGeneralFeedBack_History> GettblAQCGeneralFeedBack_Historys()
{
 return _tblAQCGeneralFeedBack_HistoryRepository.GetAll();
}
public IQueryable<tblAQCGeneralFeedBack_History> GettblAQCGeneralFeedBack_Historys(Expression<Func<tblAQCGeneralFeedBack_History, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblAQCGeneralFeedBack_HistoryRepository.GetMany(where);
}
public tblAQCGeneralFeedBack_History GettblAQCGeneralFeedBack_HistoryById(int id)
{
 return _tblAQCGeneralFeedBack_HistoryRepository.GetById(id);
}
public void InserttblAQCGeneralFeedBack_History(tblAQCGeneralFeedBack_History objtblAQCGeneralFeedBack_History)
{
_tblAQCGeneralFeedBack_HistoryRepository.Add(objtblAQCGeneralFeedBack_History);
_unitOfWork.Commit();
}
public void InsertBulktblAQCGeneralFeedBack_History(IEnumerable<tblAQCGeneralFeedBack_History> objtblAQCGeneralFeedBack_History)
{
foreach (var item in objtblAQCGeneralFeedBack_History)
{
 _tblAQCGeneralFeedBack_HistoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblAQCGeneralFeedBack_History(tblAQCGeneralFeedBack_History objtblAQCGeneralFeedBack_History)
{
   _tblAQCGeneralFeedBack_HistoryRepository.Update(objtblAQCGeneralFeedBack_History);
   _unitOfWork.Commit();
 }
public void DeletetblAQCGeneralFeedBack_History(tblAQCGeneralFeedBack_History objtblAQCGeneralFeedBack_History)
{
    _tblAQCGeneralFeedBack_HistoryRepository.Delete(objtblAQCGeneralFeedBack_History);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblAQCGeneralFeedBack_HistoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblAQCGeneralFeedBack_HistoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblAQCGeneralFeedBack_HistoryRepository != null)
       {
           _tblAQCGeneralFeedBack_HistoryRepository.Dispose();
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
 ~tblAQCGeneralFeedBack_HistoryService()
 {
     Dispose();
 }
}
}
