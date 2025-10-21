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
public class tblComplaintTransactionService : ItblComplaintTransactionService
{
private readonly ItblComplaintTransactionRepository _tblComplaintTransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaintTransactionService(ItblComplaintTransactionRepository objtblComplaintTransactionRepository, IUnitofWork unitOfWork)
{
 _tblComplaintTransactionRepository = objtblComplaintTransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaintTransactionService Members
public IEnumerable<tblComplaintTransaction> GettblComplaintTransactions()
{
 return _tblComplaintTransactionRepository.GetAll();
}
public IQueryable<tblComplaintTransaction> GettblComplaintTransactions(Expression<Func<tblComplaintTransaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaintTransactionRepository.GetMany(where);
}
public tblComplaintTransaction GettblComplaintTransactionById(int id)
{
 return _tblComplaintTransactionRepository.GetById(id);
}
public void InserttblComplaintTransaction(tblComplaintTransaction objtblComplaintTransaction)
{
_tblComplaintTransactionRepository.Add(objtblComplaintTransaction);
_unitOfWork.Commit();
}
public void InsertBulktblComplaintTransaction(IEnumerable<tblComplaintTransaction> objtblComplaintTransaction)
{
foreach (var item in objtblComplaintTransaction)
{
 _tblComplaintTransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaintTransaction(tblComplaintTransaction objtblComplaintTransaction)
{
   _tblComplaintTransactionRepository.Update(objtblComplaintTransaction);
   _unitOfWork.Commit();
 }
public void DeletetblComplaintTransaction(tblComplaintTransaction objtblComplaintTransaction)
{
    _tblComplaintTransactionRepository.Delete(objtblComplaintTransaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaintTransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaintTransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaintTransactionRepository != null)
       {
           _tblComplaintTransactionRepository.Dispose();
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
 ~tblComplaintTransactionService()
 {
     Dispose();
 }
}
}
