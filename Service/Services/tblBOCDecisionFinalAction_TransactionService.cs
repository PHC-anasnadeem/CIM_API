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
public class tblBOCDecisionFinalAction_TransactionService : ItblBOCDecisionFinalAction_TransactionService
{
private readonly ItblBOCDecisionFinalAction_TransactionRepository _tblBOCDecisionFinalAction_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionFinalAction_TransactionService(ItblBOCDecisionFinalAction_TransactionRepository objtblBOCDecisionFinalAction_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionFinalAction_TransactionRepository = objtblBOCDecisionFinalAction_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionFinalAction_TransactionService Members
public IEnumerable<tblBOCDecisionFinalAction_Transaction> GettblBOCDecisionFinalAction_Transactions()
{
 return _tblBOCDecisionFinalAction_TransactionRepository.GetAll();
}
public IQueryable<tblBOCDecisionFinalAction_Transaction> GettblBOCDecisionFinalAction_Transactions(Expression<Func<tblBOCDecisionFinalAction_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionFinalAction_TransactionRepository.GetMany(where);
}
public tblBOCDecisionFinalAction_Transaction GettblBOCDecisionFinalAction_TransactionById(int id)
{
 return _tblBOCDecisionFinalAction_TransactionRepository.GetById(id);
}
public void InserttblBOCDecisionFinalAction_Transaction(tblBOCDecisionFinalAction_Transaction objtblBOCDecisionFinalAction_Transaction)
{
_tblBOCDecisionFinalAction_TransactionRepository.Add(objtblBOCDecisionFinalAction_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionFinalAction_Transaction(IEnumerable<tblBOCDecisionFinalAction_Transaction> objtblBOCDecisionFinalAction_Transaction)
{
foreach (var item in objtblBOCDecisionFinalAction_Transaction)
{
 _tblBOCDecisionFinalAction_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionFinalAction_Transaction(tblBOCDecisionFinalAction_Transaction objtblBOCDecisionFinalAction_Transaction)
{
   _tblBOCDecisionFinalAction_TransactionRepository.Update(objtblBOCDecisionFinalAction_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionFinalAction_Transaction(tblBOCDecisionFinalAction_Transaction objtblBOCDecisionFinalAction_Transaction)
{
    _tblBOCDecisionFinalAction_TransactionRepository.Delete(objtblBOCDecisionFinalAction_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionFinalAction_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionFinalAction_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionFinalAction_TransactionRepository != null)
       {
           _tblBOCDecisionFinalAction_TransactionRepository.Dispose();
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
 ~tblBOCDecisionFinalAction_TransactionService()
 {
     Dispose();
 }
}
}
