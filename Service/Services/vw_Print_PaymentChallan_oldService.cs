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
public class vw_Print_PaymentChallan_oldService : Ivw_Print_PaymentChallan_oldService
{
private readonly Ivw_Print_PaymentChallan_oldRepository _vw_Print_PaymentChallan_oldRepository;
private readonly IUnitofWork _unitOfWork;
public vw_Print_PaymentChallan_oldService(Ivw_Print_PaymentChallan_oldRepository objvw_Print_PaymentChallan_oldRepository, IUnitofWork unitOfWork)
{
 _vw_Print_PaymentChallan_oldRepository = objvw_Print_PaymentChallan_oldRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_Print_PaymentChallan_oldService Members
public IEnumerable<vw_Print_PaymentChallan_old> Getvw_Print_PaymentChallan_olds()
{
 return _vw_Print_PaymentChallan_oldRepository.GetAll();
}
public IQueryable<vw_Print_PaymentChallan_old> Getvw_Print_PaymentChallan_olds(Expression<Func<vw_Print_PaymentChallan_old, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_Print_PaymentChallan_oldRepository.GetMany(where);
}
public vw_Print_PaymentChallan_old Getvw_Print_PaymentChallan_oldById(int id)
{
 return _vw_Print_PaymentChallan_oldRepository.GetById(id);
}
public void Insertvw_Print_PaymentChallan_old(vw_Print_PaymentChallan_old objvw_Print_PaymentChallan_old)
{
_vw_Print_PaymentChallan_oldRepository.Add(objvw_Print_PaymentChallan_old);
_unitOfWork.Commit();
}
public void InsertBulkvw_Print_PaymentChallan_old(IEnumerable<vw_Print_PaymentChallan_old> objvw_Print_PaymentChallan_old)
{
foreach (var item in objvw_Print_PaymentChallan_old)
{
 _vw_Print_PaymentChallan_oldRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_Print_PaymentChallan_old(vw_Print_PaymentChallan_old objvw_Print_PaymentChallan_old)
{
   _vw_Print_PaymentChallan_oldRepository.Update(objvw_Print_PaymentChallan_old);
   _unitOfWork.Commit();
 }
public void Deletevw_Print_PaymentChallan_old(vw_Print_PaymentChallan_old objvw_Print_PaymentChallan_old)
{
    _vw_Print_PaymentChallan_oldRepository.Delete(objvw_Print_PaymentChallan_old);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_Print_PaymentChallan_oldRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_Print_PaymentChallan_oldRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_Print_PaymentChallan_oldRepository != null)
       {
           _vw_Print_PaymentChallan_oldRepository.Dispose();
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
 ~vw_Print_PaymentChallan_oldService()
 {
     Dispose();
 }
}
}
