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
public class vw_Print_PaymentChallan_LicensingService : Ivw_Print_PaymentChallan_LicensingService
{
private readonly Ivw_Print_PaymentChallan_LicensingRepository _vw_Print_PaymentChallan_LicensingRepository;
private readonly IUnitofWork _unitOfWork;
public vw_Print_PaymentChallan_LicensingService(Ivw_Print_PaymentChallan_LicensingRepository objvw_Print_PaymentChallan_LicensingRepository, IUnitofWork unitOfWork)
{
 _vw_Print_PaymentChallan_LicensingRepository = objvw_Print_PaymentChallan_LicensingRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_Print_PaymentChallan_LicensingService Members
public IEnumerable<vw_Print_PaymentChallan_Licensing> Getvw_Print_PaymentChallan_Licensings()
{
 return _vw_Print_PaymentChallan_LicensingRepository.GetAll();
}
public IQueryable<vw_Print_PaymentChallan_Licensing> Getvw_Print_PaymentChallan_Licensings(Expression<Func<vw_Print_PaymentChallan_Licensing, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_Print_PaymentChallan_LicensingRepository.GetMany(where);
}
public vw_Print_PaymentChallan_Licensing Getvw_Print_PaymentChallan_LicensingById(int id)
{
 return _vw_Print_PaymentChallan_LicensingRepository.GetById(id);
}
public void Insertvw_Print_PaymentChallan_Licensing(vw_Print_PaymentChallan_Licensing objvw_Print_PaymentChallan_Licensing)
{
_vw_Print_PaymentChallan_LicensingRepository.Add(objvw_Print_PaymentChallan_Licensing);
_unitOfWork.Commit();
}
public void InsertBulkvw_Print_PaymentChallan_Licensing(IEnumerable<vw_Print_PaymentChallan_Licensing> objvw_Print_PaymentChallan_Licensing)
{
foreach (var item in objvw_Print_PaymentChallan_Licensing)
{
 _vw_Print_PaymentChallan_LicensingRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_Print_PaymentChallan_Licensing(vw_Print_PaymentChallan_Licensing objvw_Print_PaymentChallan_Licensing)
{
   _vw_Print_PaymentChallan_LicensingRepository.Update(objvw_Print_PaymentChallan_Licensing);
   _unitOfWork.Commit();
 }
public void Deletevw_Print_PaymentChallan_Licensing(vw_Print_PaymentChallan_Licensing objvw_Print_PaymentChallan_Licensing)
{
    _vw_Print_PaymentChallan_LicensingRepository.Delete(objvw_Print_PaymentChallan_Licensing);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_Print_PaymentChallan_LicensingRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_Print_PaymentChallan_LicensingRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_Print_PaymentChallan_LicensingRepository != null)
       {
           _vw_Print_PaymentChallan_LicensingRepository.Dispose();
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
 ~vw_Print_PaymentChallan_LicensingService()
 {
     Dispose();
 }
}
}
