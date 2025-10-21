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
public class vw_GetHCEPaymentsVerifiedByFinanceService : Ivw_GetHCEPaymentsVerifiedByFinanceService
{
private readonly Ivw_GetHCEPaymentsVerifiedByFinanceRepository _vw_GetHCEPaymentsVerifiedByFinanceRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetHCEPaymentsVerifiedByFinanceService(Ivw_GetHCEPaymentsVerifiedByFinanceRepository objvw_GetHCEPaymentsVerifiedByFinanceRepository, IUnitofWork unitOfWork)
{
 _vw_GetHCEPaymentsVerifiedByFinanceRepository = objvw_GetHCEPaymentsVerifiedByFinanceRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetHCEPaymentsVerifiedByFinanceService Members
public IEnumerable<vw_GetHCEPaymentsVerifiedByFinance> Getvw_GetHCEPaymentsVerifiedByFinances()
{
 return _vw_GetHCEPaymentsVerifiedByFinanceRepository.GetAll();
}
public IQueryable<vw_GetHCEPaymentsVerifiedByFinance> Getvw_GetHCEPaymentsVerifiedByFinances(Expression<Func<vw_GetHCEPaymentsVerifiedByFinance, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetHCEPaymentsVerifiedByFinanceRepository.GetMany(where);
}
public vw_GetHCEPaymentsVerifiedByFinance Getvw_GetHCEPaymentsVerifiedByFinanceById(int id)
{
 return _vw_GetHCEPaymentsVerifiedByFinanceRepository.GetById(id);
}
public void Insertvw_GetHCEPaymentsVerifiedByFinance(vw_GetHCEPaymentsVerifiedByFinance objvw_GetHCEPaymentsVerifiedByFinance)
{
_vw_GetHCEPaymentsVerifiedByFinanceRepository.Add(objvw_GetHCEPaymentsVerifiedByFinance);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetHCEPaymentsVerifiedByFinance(IEnumerable<vw_GetHCEPaymentsVerifiedByFinance> objvw_GetHCEPaymentsVerifiedByFinance)
{
foreach (var item in objvw_GetHCEPaymentsVerifiedByFinance)
{
 _vw_GetHCEPaymentsVerifiedByFinanceRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetHCEPaymentsVerifiedByFinance(vw_GetHCEPaymentsVerifiedByFinance objvw_GetHCEPaymentsVerifiedByFinance)
{
   _vw_GetHCEPaymentsVerifiedByFinanceRepository.Update(objvw_GetHCEPaymentsVerifiedByFinance);
   _unitOfWork.Commit();
 }
public void Deletevw_GetHCEPaymentsVerifiedByFinance(vw_GetHCEPaymentsVerifiedByFinance objvw_GetHCEPaymentsVerifiedByFinance)
{
    _vw_GetHCEPaymentsVerifiedByFinanceRepository.Delete(objvw_GetHCEPaymentsVerifiedByFinance);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetHCEPaymentsVerifiedByFinanceRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetHCEPaymentsVerifiedByFinanceRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetHCEPaymentsVerifiedByFinanceRepository != null)
       {
           _vw_GetHCEPaymentsVerifiedByFinanceRepository.Dispose();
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
 ~vw_GetHCEPaymentsVerifiedByFinanceService()
 {
     Dispose();
 }
}
}
