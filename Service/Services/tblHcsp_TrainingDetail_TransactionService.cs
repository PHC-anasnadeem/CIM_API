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
public class tblHcsp_TrainingDetail_TransactionService : ItblHcsp_TrainingDetail_TransactionService
{
private readonly ItblHcsp_TrainingDetail_TransactionRepository _tblHcsp_TrainingDetail_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_TrainingDetail_TransactionService(ItblHcsp_TrainingDetail_TransactionRepository objtblHcsp_TrainingDetail_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_TrainingDetail_TransactionRepository = objtblHcsp_TrainingDetail_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_TrainingDetail_TransactionService Members
public IEnumerable<tblHcsp_TrainingDetail_Transaction> GettblHcsp_TrainingDetail_Transactions()
{
 return _tblHcsp_TrainingDetail_TransactionRepository.GetAll();
}
public IQueryable<tblHcsp_TrainingDetail_Transaction> GettblHcsp_TrainingDetail_Transactions(Expression<Func<tblHcsp_TrainingDetail_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_TrainingDetail_TransactionRepository.GetMany(where);
}
public tblHcsp_TrainingDetail_Transaction GettblHcsp_TrainingDetail_TransactionById(int id)
{
 return _tblHcsp_TrainingDetail_TransactionRepository.GetById(id);
}
public void InserttblHcsp_TrainingDetail_Transaction(tblHcsp_TrainingDetail_Transaction objtblHcsp_TrainingDetail_Transaction)
{
_tblHcsp_TrainingDetail_TransactionRepository.Add(objtblHcsp_TrainingDetail_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_TrainingDetail_Transaction(IEnumerable<tblHcsp_TrainingDetail_Transaction> objtblHcsp_TrainingDetail_Transaction)
{
foreach (var item in objtblHcsp_TrainingDetail_Transaction)
{
 _tblHcsp_TrainingDetail_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_TrainingDetail_Transaction(tblHcsp_TrainingDetail_Transaction objtblHcsp_TrainingDetail_Transaction)
{
   _tblHcsp_TrainingDetail_TransactionRepository.Update(objtblHcsp_TrainingDetail_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_TrainingDetail_Transaction(tblHcsp_TrainingDetail_Transaction objtblHcsp_TrainingDetail_Transaction)
{
    _tblHcsp_TrainingDetail_TransactionRepository.Delete(objtblHcsp_TrainingDetail_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_TrainingDetail_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_TrainingDetail_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_TrainingDetail_TransactionRepository != null)
       {
           _tblHcsp_TrainingDetail_TransactionRepository.Dispose();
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
 ~tblHcsp_TrainingDetail_TransactionService()
 {
     Dispose();
 }
}
}
