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
public class tblComplaint_ConvictionTypeDetail_TransactionService : ItblComplaint_ConvictionTypeDetail_TransactionService
{
private readonly ItblComplaint_ConvictionTypeDetail_TransactionRepository _tblComplaint_ConvictionTypeDetail_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblComplaint_ConvictionTypeDetail_TransactionService(ItblComplaint_ConvictionTypeDetail_TransactionRepository objtblComplaint_ConvictionTypeDetail_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblComplaint_ConvictionTypeDetail_TransactionRepository = objtblComplaint_ConvictionTypeDetail_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblComplaint_ConvictionTypeDetail_TransactionService Members
public IEnumerable<tblComplaint_ConvictionTypeDetail_Transaction> GettblComplaint_ConvictionTypeDetail_Transactions()
{
 return _tblComplaint_ConvictionTypeDetail_TransactionRepository.GetAll();
}
public IQueryable<tblComplaint_ConvictionTypeDetail_Transaction> GettblComplaint_ConvictionTypeDetail_Transactions(Expression<Func<tblComplaint_ConvictionTypeDetail_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblComplaint_ConvictionTypeDetail_TransactionRepository.GetMany(where);
}
public tblComplaint_ConvictionTypeDetail_Transaction GettblComplaint_ConvictionTypeDetail_TransactionById(int id)
{
 return _tblComplaint_ConvictionTypeDetail_TransactionRepository.GetById(id);
}
public void InserttblComplaint_ConvictionTypeDetail_Transaction(tblComplaint_ConvictionTypeDetail_Transaction objtblComplaint_ConvictionTypeDetail_Transaction)
{
_tblComplaint_ConvictionTypeDetail_TransactionRepository.Add(objtblComplaint_ConvictionTypeDetail_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblComplaint_ConvictionTypeDetail_Transaction(IEnumerable<tblComplaint_ConvictionTypeDetail_Transaction> objtblComplaint_ConvictionTypeDetail_Transaction)
{
foreach (var item in objtblComplaint_ConvictionTypeDetail_Transaction)
{
 _tblComplaint_ConvictionTypeDetail_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblComplaint_ConvictionTypeDetail_Transaction(tblComplaint_ConvictionTypeDetail_Transaction objtblComplaint_ConvictionTypeDetail_Transaction)
{
   _tblComplaint_ConvictionTypeDetail_TransactionRepository.Update(objtblComplaint_ConvictionTypeDetail_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblComplaint_ConvictionTypeDetail_Transaction(tblComplaint_ConvictionTypeDetail_Transaction objtblComplaint_ConvictionTypeDetail_Transaction)
{
    _tblComplaint_ConvictionTypeDetail_TransactionRepository.Delete(objtblComplaint_ConvictionTypeDetail_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblComplaint_ConvictionTypeDetail_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblComplaint_ConvictionTypeDetail_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblComplaint_ConvictionTypeDetail_TransactionRepository != null)
       {
           _tblComplaint_ConvictionTypeDetail_TransactionRepository.Dispose();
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
 ~tblComplaint_ConvictionTypeDetail_TransactionService()
 {
     Dispose();
 }
}
}
