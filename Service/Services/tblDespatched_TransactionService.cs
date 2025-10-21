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
public class tblDespatched_TransactionService : ItblDespatched_TransactionService
{
private readonly ItblDespatched_TransactionRepository _tblDespatched_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblDespatched_TransactionService(ItblDespatched_TransactionRepository objtblDespatched_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblDespatched_TransactionRepository = objtblDespatched_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDespatched_TransactionService Members
public IEnumerable<tblDespatched_Transaction> GettblDespatched_Transactions()
{
 return _tblDespatched_TransactionRepository.GetAll();
}
public IQueryable<tblDespatched_Transaction> GettblDespatched_Transactions(Expression<Func<tblDespatched_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDespatched_TransactionRepository.GetMany(where);
}
public tblDespatched_Transaction GettblDespatched_TransactionById(int id)
{
 return _tblDespatched_TransactionRepository.GetById(id);
}
public void InserttblDespatched_Transaction(tblDespatched_Transaction objtblDespatched_Transaction)
{
_tblDespatched_TransactionRepository.Add(objtblDespatched_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblDespatched_Transaction(IEnumerable<tblDespatched_Transaction> objtblDespatched_Transaction)
{
foreach (var item in objtblDespatched_Transaction)
{
 _tblDespatched_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDespatched_Transaction(tblDespatched_Transaction objtblDespatched_Transaction)
{
   _tblDespatched_TransactionRepository.Update(objtblDespatched_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblDespatched_Transaction(tblDespatched_Transaction objtblDespatched_Transaction)
{
    _tblDespatched_TransactionRepository.Delete(objtblDespatched_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDespatched_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDespatched_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDespatched_TransactionRepository != null)
       {
           _tblDespatched_TransactionRepository.Dispose();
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
 ~tblDespatched_TransactionService()
 {
     Dispose();
 }
}
}
