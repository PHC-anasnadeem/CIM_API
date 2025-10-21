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
public class tblPayment_Detail_TransactionService : ItblPayment_Detail_TransactionService
{
private readonly ItblPayment_Detail_TransactionRepository _tblPayment_Detail_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblPayment_Detail_TransactionService(ItblPayment_Detail_TransactionRepository objtblPayment_Detail_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblPayment_Detail_TransactionRepository = objtblPayment_Detail_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblPayment_Detail_TransactionService Members
public IEnumerable<tblPayment_Detail_Transaction> GettblPayment_Detail_Transactions()
{
 return _tblPayment_Detail_TransactionRepository.GetAll();
}
public IQueryable<tblPayment_Detail_Transaction> GettblPayment_Detail_Transactions(Expression<Func<tblPayment_Detail_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblPayment_Detail_TransactionRepository.GetMany(where);
}
public tblPayment_Detail_Transaction GettblPayment_Detail_TransactionById(int id)
{
 return _tblPayment_Detail_TransactionRepository.GetById(id);
}
public void InserttblPayment_Detail_Transaction(tblPayment_Detail_Transaction objtblPayment_Detail_Transaction)
{
_tblPayment_Detail_TransactionRepository.Add(objtblPayment_Detail_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblPayment_Detail_Transaction(IEnumerable<tblPayment_Detail_Transaction> objtblPayment_Detail_Transaction)
{
foreach (var item in objtblPayment_Detail_Transaction)
{
 _tblPayment_Detail_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblPayment_Detail_Transaction(tblPayment_Detail_Transaction objtblPayment_Detail_Transaction)
{
   _tblPayment_Detail_TransactionRepository.Update(objtblPayment_Detail_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblPayment_Detail_Transaction(tblPayment_Detail_Transaction objtblPayment_Detail_Transaction)
{
    _tblPayment_Detail_TransactionRepository.Delete(objtblPayment_Detail_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblPayment_Detail_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblPayment_Detail_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblPayment_Detail_TransactionRepository != null)
       {
           _tblPayment_Detail_TransactionRepository.Dispose();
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
 ~tblPayment_Detail_TransactionService()
 {
     Dispose();
 }
}
}
