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
public class tblCaseLitigationStage_TransactionService : ItblCaseLitigationStage_TransactionService
{
private readonly ItblCaseLitigationStage_TransactionRepository _tblCaseLitigationStage_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblCaseLitigationStage_TransactionService(ItblCaseLitigationStage_TransactionRepository objtblCaseLitigationStage_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblCaseLitigationStage_TransactionRepository = objtblCaseLitigationStage_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCaseLitigationStage_TransactionService Members
public IEnumerable<tblCaseLitigationStage_Transaction> GettblCaseLitigationStage_Transactions()
{
 return _tblCaseLitigationStage_TransactionRepository.GetAll();
}
public IQueryable<tblCaseLitigationStage_Transaction> GettblCaseLitigationStage_Transactions(Expression<Func<tblCaseLitigationStage_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCaseLitigationStage_TransactionRepository.GetMany(where);
}
public tblCaseLitigationStage_Transaction GettblCaseLitigationStage_TransactionById(int id)
{
 return _tblCaseLitigationStage_TransactionRepository.GetById(id);
}
public void InserttblCaseLitigationStage_Transaction(tblCaseLitigationStage_Transaction objtblCaseLitigationStage_Transaction)
{
_tblCaseLitigationStage_TransactionRepository.Add(objtblCaseLitigationStage_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblCaseLitigationStage_Transaction(IEnumerable<tblCaseLitigationStage_Transaction> objtblCaseLitigationStage_Transaction)
{
foreach (var item in objtblCaseLitigationStage_Transaction)
{
 _tblCaseLitigationStage_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCaseLitigationStage_Transaction(tblCaseLitigationStage_Transaction objtblCaseLitigationStage_Transaction)
{
   _tblCaseLitigationStage_TransactionRepository.Update(objtblCaseLitigationStage_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblCaseLitigationStage_Transaction(tblCaseLitigationStage_Transaction objtblCaseLitigationStage_Transaction)
{
    _tblCaseLitigationStage_TransactionRepository.Delete(objtblCaseLitigationStage_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCaseLitigationStage_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCaseLitigationStage_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCaseLitigationStage_TransactionRepository != null)
       {
           _tblCaseLitigationStage_TransactionRepository.Dispose();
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
 ~tblCaseLitigationStage_TransactionService()
 {
     Dispose();
 }
}
}
