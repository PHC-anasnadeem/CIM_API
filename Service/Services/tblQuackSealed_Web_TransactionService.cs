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
public class tblQuackSealed_Web_TransactionService : ItblQuackSealed_Web_TransactionService
{
private readonly ItblQuackSealed_Web_TransactionRepository _tblQuackSealed_Web_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSealed_Web_TransactionService(ItblQuackSealed_Web_TransactionRepository objtblQuackSealed_Web_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblQuackSealed_Web_TransactionRepository = objtblQuackSealed_Web_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSealed_Web_TransactionService Members
public IEnumerable<tblQuackSealed_Web_Transaction> GettblQuackSealed_Web_Transactions()
{
 return _tblQuackSealed_Web_TransactionRepository.GetAll();
}
public IQueryable<tblQuackSealed_Web_Transaction> GettblQuackSealed_Web_Transactions(Expression<Func<tblQuackSealed_Web_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSealed_Web_TransactionRepository.GetMany(where);
}
public tblQuackSealed_Web_Transaction GettblQuackSealed_Web_TransactionById(int id)
{
 return _tblQuackSealed_Web_TransactionRepository.GetById(id);
}
public void InserttblQuackSealed_Web_Transaction(tblQuackSealed_Web_Transaction objtblQuackSealed_Web_Transaction)
{
_tblQuackSealed_Web_TransactionRepository.Add(objtblQuackSealed_Web_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSealed_Web_Transaction(IEnumerable<tblQuackSealed_Web_Transaction> objtblQuackSealed_Web_Transaction)
{
foreach (var item in objtblQuackSealed_Web_Transaction)
{
 _tblQuackSealed_Web_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSealed_Web_Transaction(tblQuackSealed_Web_Transaction objtblQuackSealed_Web_Transaction)
{
   _tblQuackSealed_Web_TransactionRepository.Update(objtblQuackSealed_Web_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSealed_Web_Transaction(tblQuackSealed_Web_Transaction objtblQuackSealed_Web_Transaction)
{
    _tblQuackSealed_Web_TransactionRepository.Delete(objtblQuackSealed_Web_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSealed_Web_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSealed_Web_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSealed_Web_TransactionRepository != null)
       {
           _tblQuackSealed_Web_TransactionRepository.Dispose();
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
 ~tblQuackSealed_Web_TransactionService()
 {
     Dispose();
 }
}
}
