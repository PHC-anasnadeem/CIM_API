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
public class tblCallRecord_TransactionService : ItblCallRecord_TransactionService
{
private readonly ItblCallRecord_TransactionRepository _tblCallRecord_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblCallRecord_TransactionService(ItblCallRecord_TransactionRepository objtblCallRecord_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblCallRecord_TransactionRepository = objtblCallRecord_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCallRecord_TransactionService Members
public IEnumerable<tblCallRecord_Transaction> GettblCallRecord_Transactions()
{
 return _tblCallRecord_TransactionRepository.GetAll();
}
public IQueryable<tblCallRecord_Transaction> GettblCallRecord_Transactions(Expression<Func<tblCallRecord_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCallRecord_TransactionRepository.GetMany(where);
}
public tblCallRecord_Transaction GettblCallRecord_TransactionById(int id)
{
 return _tblCallRecord_TransactionRepository.GetById(id);
}
public void InserttblCallRecord_Transaction(tblCallRecord_Transaction objtblCallRecord_Transaction)
{
_tblCallRecord_TransactionRepository.Add(objtblCallRecord_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblCallRecord_Transaction(IEnumerable<tblCallRecord_Transaction> objtblCallRecord_Transaction)
{
foreach (var item in objtblCallRecord_Transaction)
{
 _tblCallRecord_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCallRecord_Transaction(tblCallRecord_Transaction objtblCallRecord_Transaction)
{
   _tblCallRecord_TransactionRepository.Update(objtblCallRecord_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblCallRecord_Transaction(tblCallRecord_Transaction objtblCallRecord_Transaction)
{
    _tblCallRecord_TransactionRepository.Delete(objtblCallRecord_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCallRecord_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCallRecord_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCallRecord_TransactionRepository != null)
       {
           _tblCallRecord_TransactionRepository.Dispose();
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
 ~tblCallRecord_TransactionService()
 {
     Dispose();
 }
}
}
