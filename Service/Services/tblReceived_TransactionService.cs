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
public class tblReceived_TransactionService : ItblReceived_TransactionService
{
private readonly ItblReceived_TransactionRepository _tblReceived_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblReceived_TransactionService(ItblReceived_TransactionRepository objtblReceived_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblReceived_TransactionRepository = objtblReceived_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblReceived_TransactionService Members
public IEnumerable<tblReceived_Transaction> GettblReceived_Transactions()
{
 return _tblReceived_TransactionRepository.GetAll();
}
public IQueryable<tblReceived_Transaction> GettblReceived_Transactions(Expression<Func<tblReceived_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblReceived_TransactionRepository.GetMany(where);
}
public tblReceived_Transaction GettblReceived_TransactionById(int id)
{
 return _tblReceived_TransactionRepository.GetById(id);
}
public void InserttblReceived_Transaction(tblReceived_Transaction objtblReceived_Transaction)
{
_tblReceived_TransactionRepository.Add(objtblReceived_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblReceived_Transaction(IEnumerable<tblReceived_Transaction> objtblReceived_Transaction)
{
foreach (var item in objtblReceived_Transaction)
{
 _tblReceived_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblReceived_Transaction(tblReceived_Transaction objtblReceived_Transaction)
{
   _tblReceived_TransactionRepository.Update(objtblReceived_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblReceived_Transaction(tblReceived_Transaction objtblReceived_Transaction)
{
    _tblReceived_TransactionRepository.Delete(objtblReceived_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblReceived_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblReceived_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblReceived_TransactionRepository != null)
       {
           _tblReceived_TransactionRepository.Dispose();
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
 ~tblReceived_TransactionService()
 {
     Dispose();
 }
}
}
