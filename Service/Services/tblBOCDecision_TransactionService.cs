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
public class tblBOCDecision_TransactionService : ItblBOCDecision_TransactionService
{
private readonly ItblBOCDecision_TransactionRepository _tblBOCDecision_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecision_TransactionService(ItblBOCDecision_TransactionRepository objtblBOCDecision_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecision_TransactionRepository = objtblBOCDecision_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecision_TransactionService Members
public IEnumerable<tblBOCDecision_Transaction> GettblBOCDecision_Transactions()
{
 return _tblBOCDecision_TransactionRepository.GetAll();
}
public IQueryable<tblBOCDecision_Transaction> GettblBOCDecision_Transactions(Expression<Func<tblBOCDecision_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecision_TransactionRepository.GetMany(where);
}
public tblBOCDecision_Transaction GettblBOCDecision_TransactionById(int id)
{
 return _tblBOCDecision_TransactionRepository.GetById(id);
}
public void InserttblBOCDecision_Transaction(tblBOCDecision_Transaction objtblBOCDecision_Transaction)
{
_tblBOCDecision_TransactionRepository.Add(objtblBOCDecision_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecision_Transaction(IEnumerable<tblBOCDecision_Transaction> objtblBOCDecision_Transaction)
{
foreach (var item in objtblBOCDecision_Transaction)
{
 _tblBOCDecision_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecision_Transaction(tblBOCDecision_Transaction objtblBOCDecision_Transaction)
{
   _tblBOCDecision_TransactionRepository.Update(objtblBOCDecision_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecision_Transaction(tblBOCDecision_Transaction objtblBOCDecision_Transaction)
{
    _tblBOCDecision_TransactionRepository.Delete(objtblBOCDecision_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecision_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecision_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecision_TransactionRepository != null)
       {
           _tblBOCDecision_TransactionRepository.Dispose();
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
 ~tblBOCDecision_TransactionService()
 {
     Dispose();
 }
}
}
