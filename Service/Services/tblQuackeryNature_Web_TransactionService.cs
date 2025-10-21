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
public class tblQuackeryNature_Web_TransactionService : ItblQuackeryNature_Web_TransactionService
{
private readonly ItblQuackeryNature_Web_TransactionRepository _tblQuackeryNature_Web_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackeryNature_Web_TransactionService(ItblQuackeryNature_Web_TransactionRepository objtblQuackeryNature_Web_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblQuackeryNature_Web_TransactionRepository = objtblQuackeryNature_Web_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackeryNature_Web_TransactionService Members
public IEnumerable<tblQuackeryNature_Web_Transaction> GettblQuackeryNature_Web_Transactions()
{
 return _tblQuackeryNature_Web_TransactionRepository.GetAll();
}
public IQueryable<tblQuackeryNature_Web_Transaction> GettblQuackeryNature_Web_Transactions(Expression<Func<tblQuackeryNature_Web_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackeryNature_Web_TransactionRepository.GetMany(where);
}
public tblQuackeryNature_Web_Transaction GettblQuackeryNature_Web_TransactionById(int id)
{
 return _tblQuackeryNature_Web_TransactionRepository.GetById(id);
}
public void InserttblQuackeryNature_Web_Transaction(tblQuackeryNature_Web_Transaction objtblQuackeryNature_Web_Transaction)
{
_tblQuackeryNature_Web_TransactionRepository.Add(objtblQuackeryNature_Web_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblQuackeryNature_Web_Transaction(IEnumerable<tblQuackeryNature_Web_Transaction> objtblQuackeryNature_Web_Transaction)
{
foreach (var item in objtblQuackeryNature_Web_Transaction)
{
 _tblQuackeryNature_Web_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackeryNature_Web_Transaction(tblQuackeryNature_Web_Transaction objtblQuackeryNature_Web_Transaction)
{
   _tblQuackeryNature_Web_TransactionRepository.Update(objtblQuackeryNature_Web_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblQuackeryNature_Web_Transaction(tblQuackeryNature_Web_Transaction objtblQuackeryNature_Web_Transaction)
{
    _tblQuackeryNature_Web_TransactionRepository.Delete(objtblQuackeryNature_Web_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackeryNature_Web_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackeryNature_Web_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackeryNature_Web_TransactionRepository != null)
       {
           _tblQuackeryNature_Web_TransactionRepository.Dispose();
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
 ~tblQuackeryNature_Web_TransactionService()
 {
     Dispose();
 }
}
}
