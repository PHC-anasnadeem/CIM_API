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
public class tblLicensingAlerts_TransactionService : ItblLicensingAlerts_TransactionService
{
private readonly ItblLicensingAlerts_TransactionRepository _tblLicensingAlerts_TransactionRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicensingAlerts_TransactionService(ItblLicensingAlerts_TransactionRepository objtblLicensingAlerts_TransactionRepository, IUnitofWork unitOfWork)
{
 _tblLicensingAlerts_TransactionRepository = objtblLicensingAlerts_TransactionRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicensingAlerts_TransactionService Members
public IEnumerable<tblLicensingAlerts_Transaction> GettblLicensingAlerts_Transactions()
{
 return _tblLicensingAlerts_TransactionRepository.GetAll();
}
public IQueryable<tblLicensingAlerts_Transaction> GettblLicensingAlerts_Transactions(Expression<Func<tblLicensingAlerts_Transaction, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicensingAlerts_TransactionRepository.GetMany(where);
}
public tblLicensingAlerts_Transaction GettblLicensingAlerts_TransactionById(int id)
{
 return _tblLicensingAlerts_TransactionRepository.GetById(id);
}
public void InserttblLicensingAlerts_Transaction(tblLicensingAlerts_Transaction objtblLicensingAlerts_Transaction)
{
_tblLicensingAlerts_TransactionRepository.Add(objtblLicensingAlerts_Transaction);
_unitOfWork.Commit();
}
public void InsertBulktblLicensingAlerts_Transaction(IEnumerable<tblLicensingAlerts_Transaction> objtblLicensingAlerts_Transaction)
{
foreach (var item in objtblLicensingAlerts_Transaction)
{
 _tblLicensingAlerts_TransactionRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicensingAlerts_Transaction(tblLicensingAlerts_Transaction objtblLicensingAlerts_Transaction)
{
   _tblLicensingAlerts_TransactionRepository.Update(objtblLicensingAlerts_Transaction);
   _unitOfWork.Commit();
 }
public void DeletetblLicensingAlerts_Transaction(tblLicensingAlerts_Transaction objtblLicensingAlerts_Transaction)
{
    _tblLicensingAlerts_TransactionRepository.Delete(objtblLicensingAlerts_Transaction);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicensingAlerts_TransactionRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicensingAlerts_TransactionRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicensingAlerts_TransactionRepository != null)
       {
           _tblLicensingAlerts_TransactionRepository.Dispose();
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
 ~tblLicensingAlerts_TransactionService()
 {
     Dispose();
 }
}
}
