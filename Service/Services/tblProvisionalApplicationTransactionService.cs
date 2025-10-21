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
public class tblProvisionalApplicationTransactionService : ItblProvisionalApplicationTransactionService
{
private readonly ItblProvisionalApplicationTransactionRepository _tblProvisionalApplicationTransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblProvisionalApplicationTransactionService(ItblProvisionalApplicationTransactionRepository objtblProvisionalApplicationTransactionRepository, IUnitofWork unitOfWork)
{
 _tblProvisionalApplicationTransactionRepository = objtblProvisionalApplicationTransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblProvisionalApplicationTransactionService Members
public IEnumerable<tblProvisionalApplicationTransaction> GettblProvisionalApplicationTransactions()
{
 return _tblProvisionalApplicationTransactionRepository.GetAll();
}
public IQueryable<tblProvisionalApplicationTransaction> GettblProvisionalApplicationTransactions(Expression<Func<tblProvisionalApplicationTransaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblProvisionalApplicationTransactionRepository.GetMany(where);
}
public tblProvisionalApplicationTransaction GettblProvisionalApplicationTransactionById(int id)
{
 return _tblProvisionalApplicationTransactionRepository.GetById(id);
}
public void InserttblProvisionalApplicationTransaction(tblProvisionalApplicationTransaction objtblProvisionalApplicationTransaction)
{
_tblProvisionalApplicationTransactionRepository.Add(objtblProvisionalApplicationTransaction);
_unitOfWork.Commit();
}
public void InsertBulktblProvisionalApplicationTransaction(IEnumerable<tblProvisionalApplicationTransaction> objtblProvisionalApplicationTransaction)
{
foreach (var item in objtblProvisionalApplicationTransaction)
{
 _tblProvisionalApplicationTransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblProvisionalApplicationTransaction(tblProvisionalApplicationTransaction objtblProvisionalApplicationTransaction)
{
   _tblProvisionalApplicationTransactionRepository.Update(objtblProvisionalApplicationTransaction);
   _unitOfWork.Commit();
 }
public void DeletetblProvisionalApplicationTransaction(tblProvisionalApplicationTransaction objtblProvisionalApplicationTransaction)
{
    _tblProvisionalApplicationTransactionRepository.Delete(objtblProvisionalApplicationTransaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblProvisionalApplicationTransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblProvisionalApplicationTransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblProvisionalApplicationTransactionRepository != null)
       {
           _tblProvisionalApplicationTransactionRepository.Dispose();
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
 ~tblProvisionalApplicationTransactionService()
 {
     Dispose();
 }
}
}
