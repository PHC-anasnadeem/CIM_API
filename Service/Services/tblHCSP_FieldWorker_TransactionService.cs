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
public class tblHCSP_FieldWorker_TransactionService : ItblHCSP_FieldWorker_TransactionService
{
private readonly ItblHCSP_FieldWorker_TransactionRepository _tblHCSP_FieldWorker_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCSP_FieldWorker_TransactionService(ItblHCSP_FieldWorker_TransactionRepository objtblHCSP_FieldWorker_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHCSP_FieldWorker_TransactionRepository = objtblHCSP_FieldWorker_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCSP_FieldWorker_TransactionService Members
public IEnumerable<tblHCSP_FieldWorker_Transaction> GettblHCSP_FieldWorker_Transactions()
{
 return _tblHCSP_FieldWorker_TransactionRepository.GetAll();
}
public IQueryable<tblHCSP_FieldWorker_Transaction> GettblHCSP_FieldWorker_Transactions(Expression<Func<tblHCSP_FieldWorker_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCSP_FieldWorker_TransactionRepository.GetMany(where);
}
public tblHCSP_FieldWorker_Transaction GettblHCSP_FieldWorker_TransactionById(int id)
{
 return _tblHCSP_FieldWorker_TransactionRepository.GetById(id);
}
public void InserttblHCSP_FieldWorker_Transaction(tblHCSP_FieldWorker_Transaction objtblHCSP_FieldWorker_Transaction)
{
_tblHCSP_FieldWorker_TransactionRepository.Add(objtblHCSP_FieldWorker_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHCSP_FieldWorker_Transaction(IEnumerable<tblHCSP_FieldWorker_Transaction> objtblHCSP_FieldWorker_Transaction)
{
foreach (var item in objtblHCSP_FieldWorker_Transaction)
{
 _tblHCSP_FieldWorker_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCSP_FieldWorker_Transaction(tblHCSP_FieldWorker_Transaction objtblHCSP_FieldWorker_Transaction)
{
   _tblHCSP_FieldWorker_TransactionRepository.Update(objtblHCSP_FieldWorker_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHCSP_FieldWorker_Transaction(tblHCSP_FieldWorker_Transaction objtblHCSP_FieldWorker_Transaction)
{
    _tblHCSP_FieldWorker_TransactionRepository.Delete(objtblHCSP_FieldWorker_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCSP_FieldWorker_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCSP_FieldWorker_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCSP_FieldWorker_TransactionRepository != null)
       {
           _tblHCSP_FieldWorker_TransactionRepository.Dispose();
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
 ~tblHCSP_FieldWorker_TransactionService()
 {
     Dispose();
 }
}
}
