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
public class tblMonitoringTransactionService : ItblMonitoringTransactionService
{
private readonly ItblMonitoringTransactionRepository _tblMonitoringTransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblMonitoringTransactionService(ItblMonitoringTransactionRepository objtblMonitoringTransactionRepository, IUnitofWork unitOfWork)
{
 _tblMonitoringTransactionRepository = objtblMonitoringTransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMonitoringTransactionService Members
public IEnumerable<tblMonitoringTransaction> GettblMonitoringTransactions()
{
 return _tblMonitoringTransactionRepository.GetAll();
}
public IQueryable<tblMonitoringTransaction> GettblMonitoringTransactions(Expression<Func<tblMonitoringTransaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMonitoringTransactionRepository.GetMany(where);
}
public tblMonitoringTransaction GettblMonitoringTransactionById(int id)
{
 return _tblMonitoringTransactionRepository.GetById(id);
}
public void InserttblMonitoringTransaction(tblMonitoringTransaction objtblMonitoringTransaction)
{
_tblMonitoringTransactionRepository.Add(objtblMonitoringTransaction);
_unitOfWork.Commit();
}
public void InsertBulktblMonitoringTransaction(IEnumerable<tblMonitoringTransaction> objtblMonitoringTransaction)
{
foreach (var item in objtblMonitoringTransaction)
{
 _tblMonitoringTransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMonitoringTransaction(tblMonitoringTransaction objtblMonitoringTransaction)
{
   _tblMonitoringTransactionRepository.Update(objtblMonitoringTransaction);
   _unitOfWork.Commit();
 }
public void DeletetblMonitoringTransaction(tblMonitoringTransaction objtblMonitoringTransaction)
{
    _tblMonitoringTransactionRepository.Delete(objtblMonitoringTransaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMonitoringTransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMonitoringTransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMonitoringTransactionRepository != null)
       {
           _tblMonitoringTransactionRepository.Dispose();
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
 ~tblMonitoringTransactionService()
 {
     Dispose();
 }
}
}
