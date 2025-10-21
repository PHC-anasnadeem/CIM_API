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
public class tblTender_TransactionService : ItblTender_TransactionService
{
private readonly ItblTender_TransactionRepository _tblTender_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblTender_TransactionService(ItblTender_TransactionRepository objtblTender_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblTender_TransactionRepository = objtblTender_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTender_TransactionService Members
public IEnumerable<tblTender_Transaction> GettblTender_Transactions()
{
 return _tblTender_TransactionRepository.GetAll();
}
public IQueryable<tblTender_Transaction> GettblTender_Transactions(Expression<Func<tblTender_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTender_TransactionRepository.GetMany(where);
}
public tblTender_Transaction GettblTender_TransactionById(int id)
{
 return _tblTender_TransactionRepository.GetById(id);
}
public void InserttblTender_Transaction(tblTender_Transaction objtblTender_Transaction)
{
_tblTender_TransactionRepository.Add(objtblTender_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblTender_Transaction(IEnumerable<tblTender_Transaction> objtblTender_Transaction)
{
foreach (var item in objtblTender_Transaction)
{
 _tblTender_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTender_Transaction(tblTender_Transaction objtblTender_Transaction)
{
   _tblTender_TransactionRepository.Update(objtblTender_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblTender_Transaction(tblTender_Transaction objtblTender_Transaction)
{
    _tblTender_TransactionRepository.Delete(objtblTender_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTender_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTender_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTender_TransactionRepository != null)
       {
           _tblTender_TransactionRepository.Dispose();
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
 ~tblTender_TransactionService()
 {
     Dispose();
 }
}
}
