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
public class tblHcsp_PreAssessment_TransactionService : ItblHcsp_PreAssessment_TransactionService
{
private readonly ItblHcsp_PreAssessment_TransactionRepository _tblHcsp_PreAssessment_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_PreAssessment_TransactionService(ItblHcsp_PreAssessment_TransactionRepository objtblHcsp_PreAssessment_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_PreAssessment_TransactionRepository = objtblHcsp_PreAssessment_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_PreAssessment_TransactionService Members
public IEnumerable<tblHcsp_PreAssessment_Transaction> GettblHcsp_PreAssessment_Transactions()
{
 return _tblHcsp_PreAssessment_TransactionRepository.GetAll();
}
public IQueryable<tblHcsp_PreAssessment_Transaction> GettblHcsp_PreAssessment_Transactions(Expression<Func<tblHcsp_PreAssessment_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_PreAssessment_TransactionRepository.GetMany(where);
}
public tblHcsp_PreAssessment_Transaction GettblHcsp_PreAssessment_TransactionById(int id)
{
 return _tblHcsp_PreAssessment_TransactionRepository.GetById(id);
}
public void InserttblHcsp_PreAssessment_Transaction(tblHcsp_PreAssessment_Transaction objtblHcsp_PreAssessment_Transaction)
{
_tblHcsp_PreAssessment_TransactionRepository.Add(objtblHcsp_PreAssessment_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_PreAssessment_Transaction(IEnumerable<tblHcsp_PreAssessment_Transaction> objtblHcsp_PreAssessment_Transaction)
{
foreach (var item in objtblHcsp_PreAssessment_Transaction)
{
 _tblHcsp_PreAssessment_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_PreAssessment_Transaction(tblHcsp_PreAssessment_Transaction objtblHcsp_PreAssessment_Transaction)
{
   _tblHcsp_PreAssessment_TransactionRepository.Update(objtblHcsp_PreAssessment_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_PreAssessment_Transaction(tblHcsp_PreAssessment_Transaction objtblHcsp_PreAssessment_Transaction)
{
    _tblHcsp_PreAssessment_TransactionRepository.Delete(objtblHcsp_PreAssessment_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_PreAssessment_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_PreAssessment_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_PreAssessment_TransactionRepository != null)
       {
           _tblHcsp_PreAssessment_TransactionRepository.Dispose();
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
 ~tblHcsp_PreAssessment_TransactionService()
 {
     Dispose();
 }
}
}
