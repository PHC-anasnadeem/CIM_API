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
public class LAP_tblLicenseFeeService : ILAP_tblLicenseFeeService
{
private readonly ILAP_tblLicenseFeeRepository _LAP_tblLicenseFeeRepository;
private readonly IUnitofWork _unitOfWork;
public LAP_tblLicenseFeeService(ILAP_tblLicenseFeeRepository objLAP_tblLicenseFeeRepository, IUnitofWork unitOfWork)
{
 _LAP_tblLicenseFeeRepository = objLAP_tblLicenseFeeRepository;
 _unitOfWork = unitOfWork;
}
#region ILAP_tblLicenseFeeService Members
public IEnumerable<LAP_tblLicenseFee> GetLAP_tblLicenseFees()
{
 return _LAP_tblLicenseFeeRepository.GetAll();
}
public IQueryable<LAP_tblLicenseFee> GetLAP_tblLicenseFees(Expression<Func<LAP_tblLicenseFee, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _LAP_tblLicenseFeeRepository.GetMany(where);
}
public LAP_tblLicenseFee GetLAP_tblLicenseFeeById(int id)
{
 return _LAP_tblLicenseFeeRepository.GetById(id);
}
public void InsertLAP_tblLicenseFee(LAP_tblLicenseFee objLAP_tblLicenseFee)
{
_LAP_tblLicenseFeeRepository.Add(objLAP_tblLicenseFee);
_unitOfWork.Commit();
}
public void InsertBulkLAP_tblLicenseFee(IEnumerable<LAP_tblLicenseFee> objLAP_tblLicenseFee)
{
foreach (var item in objLAP_tblLicenseFee)
{
 _LAP_tblLicenseFeeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateLAP_tblLicenseFee(LAP_tblLicenseFee objLAP_tblLicenseFee)
{
   _LAP_tblLicenseFeeRepository.Update(objLAP_tblLicenseFee);
   _unitOfWork.Commit();
 }
public void DeleteLAP_tblLicenseFee(LAP_tblLicenseFee objLAP_tblLicenseFee)
{
    _LAP_tblLicenseFeeRepository.Delete(objLAP_tblLicenseFee);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _LAP_tblLicenseFeeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _LAP_tblLicenseFeeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_LAP_tblLicenseFeeRepository != null)
       {
           _LAP_tblLicenseFeeRepository.Dispose();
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
 ~LAP_tblLicenseFeeService()
 {
     Dispose();
 }
}
}
