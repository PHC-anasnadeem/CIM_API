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
public class tblBOCDecisionReminder_TransactionService : ItblBOCDecisionReminder_TransactionService
{
private readonly ItblBOCDecisionReminder_TransactionRepository _tblBOCDecisionReminder_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionReminder_TransactionService(ItblBOCDecisionReminder_TransactionRepository objtblBOCDecisionReminder_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionReminder_TransactionRepository = objtblBOCDecisionReminder_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionReminder_TransactionService Members
public IEnumerable<tblBOCDecisionReminder_Transaction> GettblBOCDecisionReminder_Transactions()
{
 return _tblBOCDecisionReminder_TransactionRepository.GetAll();
}
public IQueryable<tblBOCDecisionReminder_Transaction> GettblBOCDecisionReminder_Transactions(Expression<Func<tblBOCDecisionReminder_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionReminder_TransactionRepository.GetMany(where);
}
public tblBOCDecisionReminder_Transaction GettblBOCDecisionReminder_TransactionById(int id)
{
 return _tblBOCDecisionReminder_TransactionRepository.GetById(id);
}
public void InserttblBOCDecisionReminder_Transaction(tblBOCDecisionReminder_Transaction objtblBOCDecisionReminder_Transaction)
{
_tblBOCDecisionReminder_TransactionRepository.Add(objtblBOCDecisionReminder_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionReminder_Transaction(IEnumerable<tblBOCDecisionReminder_Transaction> objtblBOCDecisionReminder_Transaction)
{
foreach (var item in objtblBOCDecisionReminder_Transaction)
{
 _tblBOCDecisionReminder_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionReminder_Transaction(tblBOCDecisionReminder_Transaction objtblBOCDecisionReminder_Transaction)
{
   _tblBOCDecisionReminder_TransactionRepository.Update(objtblBOCDecisionReminder_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionReminder_Transaction(tblBOCDecisionReminder_Transaction objtblBOCDecisionReminder_Transaction)
{
    _tblBOCDecisionReminder_TransactionRepository.Delete(objtblBOCDecisionReminder_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionReminder_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionReminder_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionReminder_TransactionRepository != null)
       {
           _tblBOCDecisionReminder_TransactionRepository.Dispose();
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
 ~tblBOCDecisionReminder_TransactionService()
 {
     Dispose();
 }
}
}
