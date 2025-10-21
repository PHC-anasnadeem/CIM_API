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
public class tblHCEComplaintTransactionService : ItblHCEComplaintTransactionService
{
private readonly ItblHCEComplaintTransactionRepository _tblHCEComplaintTransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCEComplaintTransactionService(ItblHCEComplaintTransactionRepository objtblHCEComplaintTransactionRepository, IUnitofWork unitOfWork)
{
 _tblHCEComplaintTransactionRepository = objtblHCEComplaintTransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCEComplaintTransactionService Members
public IEnumerable<tblHCEComplaintTransaction> GettblHCEComplaintTransactions()
{
 return _tblHCEComplaintTransactionRepository.GetAll();
}
public IQueryable<tblHCEComplaintTransaction> GettblHCEComplaintTransactions(Expression<Func<tblHCEComplaintTransaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCEComplaintTransactionRepository.GetMany(where);
}
public tblHCEComplaintTransaction GettblHCEComplaintTransactionById(int id)
{
 return _tblHCEComplaintTransactionRepository.GetById(id);
}
public void InserttblHCEComplaintTransaction(tblHCEComplaintTransaction objtblHCEComplaintTransaction)
{
_tblHCEComplaintTransactionRepository.Add(objtblHCEComplaintTransaction);
_unitOfWork.Commit();
}
public void InsertBulktblHCEComplaintTransaction(IEnumerable<tblHCEComplaintTransaction> objtblHCEComplaintTransaction)
{
foreach (var item in objtblHCEComplaintTransaction)
{
 _tblHCEComplaintTransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCEComplaintTransaction(tblHCEComplaintTransaction objtblHCEComplaintTransaction)
{
   _tblHCEComplaintTransactionRepository.Update(objtblHCEComplaintTransaction);
   _unitOfWork.Commit();
 }
public void DeletetblHCEComplaintTransaction(tblHCEComplaintTransaction objtblHCEComplaintTransaction)
{
    _tblHCEComplaintTransactionRepository.Delete(objtblHCEComplaintTransaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCEComplaintTransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCEComplaintTransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCEComplaintTransactionRepository != null)
       {
           _tblHCEComplaintTransactionRepository.Dispose();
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
 ~tblHCEComplaintTransactionService()
 {
     Dispose();
 }
}
}
