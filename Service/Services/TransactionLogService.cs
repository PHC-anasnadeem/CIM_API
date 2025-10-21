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
public class TransactionLogService : ITransactionLogService
{
private readonly ITransactionLogRepository _TransactionLogRepository;
private readonly IUnitofWork _unitOfWork;
public TransactionLogService(ITransactionLogRepository objTransactionLogRepository, IUnitofWork unitOfWork)
{
 _TransactionLogRepository = objTransactionLogRepository;
 _unitOfWork = unitOfWork;
}
#region ITransactionLogService Members
public IEnumerable<TransactionLog> GetTransactionLogs()
{
 return _TransactionLogRepository.GetAll();
}
public IQueryable<TransactionLog> GetTransactionLogs(Expression<Func<TransactionLog, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _TransactionLogRepository.GetMany(where);
}
public TransactionLog GetTransactionLogById(int id)
{
 return _TransactionLogRepository.GetById(id);
}
public void InsertTransactionLog(TransactionLog objTransactionLog)
{
_TransactionLogRepository.Add(objTransactionLog);
_unitOfWork.Commit();
}
public void InsertBulkTransactionLog(IEnumerable<TransactionLog> objTransactionLog)
{
foreach (var item in objTransactionLog)
{
 _TransactionLogRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateTransactionLog(TransactionLog objTransactionLog)
{
   _TransactionLogRepository.Update(objTransactionLog);
   _unitOfWork.Commit();
 }
public void DeleteTransactionLog(TransactionLog objTransactionLog)
{
    _TransactionLogRepository.Delete(objTransactionLog);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _TransactionLogRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _TransactionLogRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_TransactionLogRepository != null)
       {
           _TransactionLogRepository.Dispose();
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
 ~TransactionLogService()
 {
     Dispose();
 }
}
}
