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
public class VerifyByFinanceService : IVerifyByFinanceService
{
private readonly IVerifyByFinanceRepository _VerifyByFinanceRepository;
private readonly IUnitofWork _unitOfWork;
public VerifyByFinanceService(IVerifyByFinanceRepository objVerifyByFinanceRepository, IUnitofWork unitOfWork)
{
 _VerifyByFinanceRepository = objVerifyByFinanceRepository;
 _unitOfWork = unitOfWork;
}
#region IVerifyByFinanceService Members
public IEnumerable<VerifyByFinance> GetVerifyByFinances()
{
 return _VerifyByFinanceRepository.GetAll();
}
public IQueryable<VerifyByFinance> GetVerifyByFinances(Expression<Func<VerifyByFinance, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _VerifyByFinanceRepository.GetMany(where);
}
public VerifyByFinance GetVerifyByFinanceById(int id)
{
 return _VerifyByFinanceRepository.GetById(id);
}
public void InsertVerifyByFinance(VerifyByFinance objVerifyByFinance)
{
_VerifyByFinanceRepository.Add(objVerifyByFinance);
_unitOfWork.Commit();
}
public void InsertBulkVerifyByFinance(IEnumerable<VerifyByFinance> objVerifyByFinance)
{
foreach (var item in objVerifyByFinance)
{
 _VerifyByFinanceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateVerifyByFinance(VerifyByFinance objVerifyByFinance)
{
   _VerifyByFinanceRepository.Update(objVerifyByFinance);
   _unitOfWork.Commit();
 }
public void DeleteVerifyByFinance(VerifyByFinance objVerifyByFinance)
{
    _VerifyByFinanceRepository.Delete(objVerifyByFinance);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _VerifyByFinanceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _VerifyByFinanceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_VerifyByFinanceRepository != null)
       {
           _VerifyByFinanceRepository.Dispose();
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
 ~VerifyByFinanceService()
 {
     Dispose();
 }
}
}
