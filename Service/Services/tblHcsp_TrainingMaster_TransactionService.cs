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
public class tblHcsp_TrainingMaster_TransactionService : ItblHcsp_TrainingMaster_TransactionService
{
private readonly ItblHcsp_TrainingMaster_TransactionRepository _tblHcsp_TrainingMaster_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblHcsp_TrainingMaster_TransactionService(ItblHcsp_TrainingMaster_TransactionRepository objtblHcsp_TrainingMaster_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblHcsp_TrainingMaster_TransactionRepository = objtblHcsp_TrainingMaster_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHcsp_TrainingMaster_TransactionService Members
public IEnumerable<tblHcsp_TrainingMaster_Transaction> GettblHcsp_TrainingMaster_Transactions()
{
 return _tblHcsp_TrainingMaster_TransactionRepository.GetAll();
}
public IQueryable<tblHcsp_TrainingMaster_Transaction> GettblHcsp_TrainingMaster_Transactions(Expression<Func<tblHcsp_TrainingMaster_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHcsp_TrainingMaster_TransactionRepository.GetMany(where);
}
public tblHcsp_TrainingMaster_Transaction GettblHcsp_TrainingMaster_TransactionById(int id)
{
 return _tblHcsp_TrainingMaster_TransactionRepository.GetById(id);
}
public void InserttblHcsp_TrainingMaster_Transaction(tblHcsp_TrainingMaster_Transaction objtblHcsp_TrainingMaster_Transaction)
{
_tblHcsp_TrainingMaster_TransactionRepository.Add(objtblHcsp_TrainingMaster_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblHcsp_TrainingMaster_Transaction(IEnumerable<tblHcsp_TrainingMaster_Transaction> objtblHcsp_TrainingMaster_Transaction)
{
foreach (var item in objtblHcsp_TrainingMaster_Transaction)
{
 _tblHcsp_TrainingMaster_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHcsp_TrainingMaster_Transaction(tblHcsp_TrainingMaster_Transaction objtblHcsp_TrainingMaster_Transaction)
{
   _tblHcsp_TrainingMaster_TransactionRepository.Update(objtblHcsp_TrainingMaster_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblHcsp_TrainingMaster_Transaction(tblHcsp_TrainingMaster_Transaction objtblHcsp_TrainingMaster_Transaction)
{
    _tblHcsp_TrainingMaster_TransactionRepository.Delete(objtblHcsp_TrainingMaster_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHcsp_TrainingMaster_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHcsp_TrainingMaster_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHcsp_TrainingMaster_TransactionRepository != null)
       {
           _tblHcsp_TrainingMaster_TransactionRepository.Dispose();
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
 ~tblHcsp_TrainingMaster_TransactionService()
 {
     Dispose();
 }
}
}
