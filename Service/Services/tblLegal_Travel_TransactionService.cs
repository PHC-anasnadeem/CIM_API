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
public class tblLegal_Travel_TransactionService : ItblLegal_Travel_TransactionService
{
private readonly ItblLegal_Travel_TransactionRepository _tblLegal_Travel_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegal_Travel_TransactionService(ItblLegal_Travel_TransactionRepository objtblLegal_Travel_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLegal_Travel_TransactionRepository = objtblLegal_Travel_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegal_Travel_TransactionService Members
public IEnumerable<tblLegal_Travel_Transaction> GettblLegal_Travel_Transactions()
{
 return _tblLegal_Travel_TransactionRepository.GetAll();
}
public IQueryable<tblLegal_Travel_Transaction> GettblLegal_Travel_Transactions(Expression<Func<tblLegal_Travel_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegal_Travel_TransactionRepository.GetMany(where);
}
public tblLegal_Travel_Transaction GettblLegal_Travel_TransactionById(int id)
{
 return _tblLegal_Travel_TransactionRepository.GetById(id);
}
public void InserttblLegal_Travel_Transaction(tblLegal_Travel_Transaction objtblLegal_Travel_Transaction)
{
_tblLegal_Travel_TransactionRepository.Add(objtblLegal_Travel_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLegal_Travel_Transaction(IEnumerable<tblLegal_Travel_Transaction> objtblLegal_Travel_Transaction)
{
foreach (var item in objtblLegal_Travel_Transaction)
{
 _tblLegal_Travel_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegal_Travel_Transaction(tblLegal_Travel_Transaction objtblLegal_Travel_Transaction)
{
   _tblLegal_Travel_TransactionRepository.Update(objtblLegal_Travel_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLegal_Travel_Transaction(tblLegal_Travel_Transaction objtblLegal_Travel_Transaction)
{
    _tblLegal_Travel_TransactionRepository.Delete(objtblLegal_Travel_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegal_Travel_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegal_Travel_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegal_Travel_TransactionRepository != null)
       {
           _tblLegal_Travel_TransactionRepository.Dispose();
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
 ~tblLegal_Travel_TransactionService()
 {
     Dispose();
 }
}
}
