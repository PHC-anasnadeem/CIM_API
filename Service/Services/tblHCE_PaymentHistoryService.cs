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
public class tblHCE_PaymentHistoryService : ItblHCE_PaymentHistoryService
{
private readonly ItblHCE_PaymentHistoryRepository _tblHCE_PaymentHistoryRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_PaymentHistoryService(ItblHCE_PaymentHistoryRepository objtblHCE_PaymentHistoryRepository, IUnitofWork unitOfWork)
{
 _tblHCE_PaymentHistoryRepository = objtblHCE_PaymentHistoryRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_PaymentHistoryService Members
public IEnumerable<tblHCE_PaymentHistory> GettblHCE_PaymentHistorys()
{
 return _tblHCE_PaymentHistoryRepository.GetAll();
}
public IQueryable<tblHCE_PaymentHistory> GettblHCE_PaymentHistorys(Expression<Func<tblHCE_PaymentHistory, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_PaymentHistoryRepository.GetMany(where);
}
public tblHCE_PaymentHistory GettblHCE_PaymentHistoryById(int id)
{
 return _tblHCE_PaymentHistoryRepository.GetById(id);
}
public void InserttblHCE_PaymentHistory(tblHCE_PaymentHistory objtblHCE_PaymentHistory)
{
_tblHCE_PaymentHistoryRepository.Add(objtblHCE_PaymentHistory);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_PaymentHistory(IEnumerable<tblHCE_PaymentHistory> objtblHCE_PaymentHistory)
{
foreach (var item in objtblHCE_PaymentHistory)
{
 _tblHCE_PaymentHistoryRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_PaymentHistory(tblHCE_PaymentHistory objtblHCE_PaymentHistory)
{
   _tblHCE_PaymentHistoryRepository.Update(objtblHCE_PaymentHistory);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_PaymentHistory(tblHCE_PaymentHistory objtblHCE_PaymentHistory)
{
    _tblHCE_PaymentHistoryRepository.Delete(objtblHCE_PaymentHistory);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_PaymentHistoryRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_PaymentHistoryRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_PaymentHistoryRepository != null)
       {
           _tblHCE_PaymentHistoryRepository.Dispose();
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
 ~tblHCE_PaymentHistoryService()
 {
     Dispose();
 }
}
}
