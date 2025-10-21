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
public class tblQuackSource_TransactionService : ItblQuackSource_TransactionService
{
private readonly ItblQuackSource_TransactionRepository _tblQuackSource_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackSource_TransactionService(ItblQuackSource_TransactionRepository objtblQuackSource_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblQuackSource_TransactionRepository = objtblQuackSource_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackSource_TransactionService Members
public IEnumerable<tblQuackSource_Transaction> GettblQuackSource_Transactions()
{
 return _tblQuackSource_TransactionRepository.GetAll();
}
public IQueryable<tblQuackSource_Transaction> GettblQuackSource_Transactions(Expression<Func<tblQuackSource_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackSource_TransactionRepository.GetMany(where);
}
public tblQuackSource_Transaction GettblQuackSource_TransactionById(int id)
{
 return _tblQuackSource_TransactionRepository.GetById(id);
}
public void InserttblQuackSource_Transaction(tblQuackSource_Transaction objtblQuackSource_Transaction)
{
_tblQuackSource_TransactionRepository.Add(objtblQuackSource_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblQuackSource_Transaction(IEnumerable<tblQuackSource_Transaction> objtblQuackSource_Transaction)
{
foreach (var item in objtblQuackSource_Transaction)
{
 _tblQuackSource_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackSource_Transaction(tblQuackSource_Transaction objtblQuackSource_Transaction)
{
   _tblQuackSource_TransactionRepository.Update(objtblQuackSource_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblQuackSource_Transaction(tblQuackSource_Transaction objtblQuackSource_Transaction)
{
    _tblQuackSource_TransactionRepository.Delete(objtblQuackSource_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackSource_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackSource_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackSource_TransactionRepository != null)
       {
           _tblQuackSource_TransactionRepository.Dispose();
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
 ~tblQuackSource_TransactionService()
 {
     Dispose();
 }
}
}
