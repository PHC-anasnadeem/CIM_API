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
public class tblFileEnteredStatus_TransactionService : ItblFileEnteredStatus_TransactionService
{
private readonly ItblFileEnteredStatus_TransactionRepository _tblFileEnteredStatus_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblFileEnteredStatus_TransactionService(ItblFileEnteredStatus_TransactionRepository objtblFileEnteredStatus_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblFileEnteredStatus_TransactionRepository = objtblFileEnteredStatus_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblFileEnteredStatus_TransactionService Members
public IEnumerable<tblFileEnteredStatus_Transaction> GettblFileEnteredStatus_Transactions()
{
 return _tblFileEnteredStatus_TransactionRepository.GetAll();
}
public IQueryable<tblFileEnteredStatus_Transaction> GettblFileEnteredStatus_Transactions(Expression<Func<tblFileEnteredStatus_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblFileEnteredStatus_TransactionRepository.GetMany(where);
}
public tblFileEnteredStatus_Transaction GettblFileEnteredStatus_TransactionById(int id)
{
 return _tblFileEnteredStatus_TransactionRepository.GetById(id);
}
public void InserttblFileEnteredStatus_Transaction(tblFileEnteredStatus_Transaction objtblFileEnteredStatus_Transaction)
{
_tblFileEnteredStatus_TransactionRepository.Add(objtblFileEnteredStatus_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblFileEnteredStatus_Transaction(IEnumerable<tblFileEnteredStatus_Transaction> objtblFileEnteredStatus_Transaction)
{
foreach (var item in objtblFileEnteredStatus_Transaction)
{
 _tblFileEnteredStatus_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblFileEnteredStatus_Transaction(tblFileEnteredStatus_Transaction objtblFileEnteredStatus_Transaction)
{
   _tblFileEnteredStatus_TransactionRepository.Update(objtblFileEnteredStatus_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblFileEnteredStatus_Transaction(tblFileEnteredStatus_Transaction objtblFileEnteredStatus_Transaction)
{
    _tblFileEnteredStatus_TransactionRepository.Delete(objtblFileEnteredStatus_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblFileEnteredStatus_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblFileEnteredStatus_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblFileEnteredStatus_TransactionRepository != null)
       {
           _tblFileEnteredStatus_TransactionRepository.Dispose();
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
 ~tblFileEnteredStatus_TransactionService()
 {
     Dispose();
 }
}
}
