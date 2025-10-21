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
public class vw_Print_PaymentChallanService : Ivw_Print_PaymentChallanService
{
private readonly Ivw_Print_PaymentChallanRepository _vw_Print_PaymentChallanRepository;
private readonly IUnitofWork _unitOfWork;
public vw_Print_PaymentChallanService(Ivw_Print_PaymentChallanRepository objvw_Print_PaymentChallanRepository, IUnitofWork unitOfWork)
{
 _vw_Print_PaymentChallanRepository = objvw_Print_PaymentChallanRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_Print_PaymentChallanService Members
public IEnumerable<vw_Print_PaymentChallan> Getvw_Print_PaymentChallans()
{
 return _vw_Print_PaymentChallanRepository.GetAll();
}
public IQueryable<vw_Print_PaymentChallan> Getvw_Print_PaymentChallans(Expression<Func<vw_Print_PaymentChallan, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_Print_PaymentChallanRepository.GetMany(where);
}
public vw_Print_PaymentChallan Getvw_Print_PaymentChallanById(int id)
{
 return _vw_Print_PaymentChallanRepository.GetById(id);
}
public void Insertvw_Print_PaymentChallan(vw_Print_PaymentChallan objvw_Print_PaymentChallan)
{
_vw_Print_PaymentChallanRepository.Add(objvw_Print_PaymentChallan);
_unitOfWork.Commit();
}
public void InsertBulkvw_Print_PaymentChallan(IEnumerable<vw_Print_PaymentChallan> objvw_Print_PaymentChallan)
{
foreach (var item in objvw_Print_PaymentChallan)
{
 _vw_Print_PaymentChallanRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_Print_PaymentChallan(vw_Print_PaymentChallan objvw_Print_PaymentChallan)
{
   _vw_Print_PaymentChallanRepository.Update(objvw_Print_PaymentChallan);
   _unitOfWork.Commit();
 }
public void Deletevw_Print_PaymentChallan(vw_Print_PaymentChallan objvw_Print_PaymentChallan)
{
    _vw_Print_PaymentChallanRepository.Delete(objvw_Print_PaymentChallan);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_Print_PaymentChallanRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_Print_PaymentChallanRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_Print_PaymentChallanRepository != null)
       {
           _vw_Print_PaymentChallanRepository.Dispose();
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
 ~vw_Print_PaymentChallanService()
 {
     Dispose();
 }
}
}
