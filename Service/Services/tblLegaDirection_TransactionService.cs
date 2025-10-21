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
public class tblLegaDirection_TransactionService : ItblLegaDirection_TransactionService
{
private readonly ItblLegaDirection_TransactionRepository _tblLegaDirection_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegaDirection_TransactionService(ItblLegaDirection_TransactionRepository objtblLegaDirection_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLegaDirection_TransactionRepository = objtblLegaDirection_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegaDirection_TransactionService Members
public IEnumerable<tblLegaDirection_Transaction> GettblLegaDirection_Transactions()
{
 return _tblLegaDirection_TransactionRepository.GetAll();
}
public IQueryable<tblLegaDirection_Transaction> GettblLegaDirection_Transactions(Expression<Func<tblLegaDirection_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegaDirection_TransactionRepository.GetMany(where);
}
public tblLegaDirection_Transaction GettblLegaDirection_TransactionById(int id)
{
 return _tblLegaDirection_TransactionRepository.GetById(id);
}
public void InserttblLegaDirection_Transaction(tblLegaDirection_Transaction objtblLegaDirection_Transaction)
{
_tblLegaDirection_TransactionRepository.Add(objtblLegaDirection_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLegaDirection_Transaction(IEnumerable<tblLegaDirection_Transaction> objtblLegaDirection_Transaction)
{
foreach (var item in objtblLegaDirection_Transaction)
{
 _tblLegaDirection_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegaDirection_Transaction(tblLegaDirection_Transaction objtblLegaDirection_Transaction)
{
   _tblLegaDirection_TransactionRepository.Update(objtblLegaDirection_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLegaDirection_Transaction(tblLegaDirection_Transaction objtblLegaDirection_Transaction)
{
    _tblLegaDirection_TransactionRepository.Delete(objtblLegaDirection_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegaDirection_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegaDirection_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegaDirection_TransactionRepository != null)
       {
           _tblLegaDirection_TransactionRepository.Dispose();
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
 ~tblLegaDirection_TransactionService()
 {
     Dispose();
 }
}
}
