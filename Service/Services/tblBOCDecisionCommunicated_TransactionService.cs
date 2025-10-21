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
public class tblBOCDecisionCommunicated_TransactionService : ItblBOCDecisionCommunicated_TransactionService
{
private readonly ItblBOCDecisionCommunicated_TransactionRepository _tblBOCDecisionCommunicated_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblBOCDecisionCommunicated_TransactionService(ItblBOCDecisionCommunicated_TransactionRepository objtblBOCDecisionCommunicated_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblBOCDecisionCommunicated_TransactionRepository = objtblBOCDecisionCommunicated_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBOCDecisionCommunicated_TransactionService Members
public IEnumerable<tblBOCDecisionCommunicated_Transaction> GettblBOCDecisionCommunicated_Transactions()
{
 return _tblBOCDecisionCommunicated_TransactionRepository.GetAll();
}
public IQueryable<tblBOCDecisionCommunicated_Transaction> GettblBOCDecisionCommunicated_Transactions(Expression<Func<tblBOCDecisionCommunicated_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBOCDecisionCommunicated_TransactionRepository.GetMany(where);
}
public tblBOCDecisionCommunicated_Transaction GettblBOCDecisionCommunicated_TransactionById(int id)
{
 return _tblBOCDecisionCommunicated_TransactionRepository.GetById(id);
}
public void InserttblBOCDecisionCommunicated_Transaction(tblBOCDecisionCommunicated_Transaction objtblBOCDecisionCommunicated_Transaction)
{
_tblBOCDecisionCommunicated_TransactionRepository.Add(objtblBOCDecisionCommunicated_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblBOCDecisionCommunicated_Transaction(IEnumerable<tblBOCDecisionCommunicated_Transaction> objtblBOCDecisionCommunicated_Transaction)
{
foreach (var item in objtblBOCDecisionCommunicated_Transaction)
{
 _tblBOCDecisionCommunicated_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBOCDecisionCommunicated_Transaction(tblBOCDecisionCommunicated_Transaction objtblBOCDecisionCommunicated_Transaction)
{
   _tblBOCDecisionCommunicated_TransactionRepository.Update(objtblBOCDecisionCommunicated_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblBOCDecisionCommunicated_Transaction(tblBOCDecisionCommunicated_Transaction objtblBOCDecisionCommunicated_Transaction)
{
    _tblBOCDecisionCommunicated_TransactionRepository.Delete(objtblBOCDecisionCommunicated_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBOCDecisionCommunicated_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBOCDecisionCommunicated_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBOCDecisionCommunicated_TransactionRepository != null)
       {
           _tblBOCDecisionCommunicated_TransactionRepository.Dispose();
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
 ~tblBOCDecisionCommunicated_TransactionService()
 {
     Dispose();
 }
}
}
