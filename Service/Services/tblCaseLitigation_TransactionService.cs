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
public class tblCaseLitigation_TransactionService : ItblCaseLitigation_TransactionService
{
private readonly ItblCaseLitigation_TransactionRepository _tblCaseLitigation_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigation_TransactionService(ItblCaseLitigation_TransactionRepository objtblCaseLitigation_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblCaseLitigation_TransactionRepository = objtblCaseLitigation_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigation_TransactionService Members
public IEnumerable<tblCaseLitigation_Transaction> GettblCaseLitigation_Transactions()
{
 return _tblCaseLitigation_TransactionRepository.GetAll();
}
public IQueryable<tblCaseLitigation_Transaction> GettblCaseLitigation_Transactions(Expression<Func<tblCaseLitigation_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigation_TransactionRepository.GetMany(where);
}
public tblCaseLitigation_Transaction GettblCaseLitigation_TransactionById(int id)
{
 return _tblCaseLitigation_TransactionRepository.GetById(id);
}
public void InserttblCaseLitigation_Transaction(tblCaseLitigation_Transaction objtblCaseLitigation_Transaction)
{
_tblCaseLitigation_TransactionRepository.Add(objtblCaseLitigation_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigation_Transaction(IEnumerable<tblCaseLitigation_Transaction> objtblCaseLitigation_Transaction)
{
foreach (var item in objtblCaseLitigation_Transaction)
{
 _tblCaseLitigation_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigation_Transaction(tblCaseLitigation_Transaction objtblCaseLitigation_Transaction)
{
   _tblCaseLitigation_TransactionRepository.Update(objtblCaseLitigation_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigation_Transaction(tblCaseLitigation_Transaction objtblCaseLitigation_Transaction)
{
    _tblCaseLitigation_TransactionRepository.Delete(objtblCaseLitigation_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigation_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigation_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigation_TransactionRepository != null)
       {
           _tblCaseLitigation_TransactionRepository.Dispose();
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
 ~tblCaseLitigation_TransactionService()
 {
     Dispose();
 }
}
}
