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
public class tblLegal_Payments_TransactionService : ItblLegal_Payments_TransactionService
{
private readonly ItblLegal_Payments_TransactionRepository _tblLegal_Payments_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegal_Payments_TransactionService(ItblLegal_Payments_TransactionRepository objtblLegal_Payments_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLegal_Payments_TransactionRepository = objtblLegal_Payments_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegal_Payments_TransactionService Members
public IEnumerable<tblLegal_Payments_Transaction> GettblLegal_Payments_Transactions()
{
 return _tblLegal_Payments_TransactionRepository.GetAll();
}
public IQueryable<tblLegal_Payments_Transaction> GettblLegal_Payments_Transactions(Expression<Func<tblLegal_Payments_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegal_Payments_TransactionRepository.GetMany(where);
}
public tblLegal_Payments_Transaction GettblLegal_Payments_TransactionById(int id)
{
 return _tblLegal_Payments_TransactionRepository.GetById(id);
}
public void InserttblLegal_Payments_Transaction(tblLegal_Payments_Transaction objtblLegal_Payments_Transaction)
{
_tblLegal_Payments_TransactionRepository.Add(objtblLegal_Payments_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLegal_Payments_Transaction(IEnumerable<tblLegal_Payments_Transaction> objtblLegal_Payments_Transaction)
{
foreach (var item in objtblLegal_Payments_Transaction)
{
 _tblLegal_Payments_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegal_Payments_Transaction(tblLegal_Payments_Transaction objtblLegal_Payments_Transaction)
{
   _tblLegal_Payments_TransactionRepository.Update(objtblLegal_Payments_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLegal_Payments_Transaction(tblLegal_Payments_Transaction objtblLegal_Payments_Transaction)
{
    _tblLegal_Payments_TransactionRepository.Delete(objtblLegal_Payments_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegal_Payments_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegal_Payments_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegal_Payments_TransactionRepository != null)
       {
           _tblLegal_Payments_TransactionRepository.Dispose();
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
 ~tblLegal_Payments_TransactionService()
 {
     Dispose();
 }
}
}
