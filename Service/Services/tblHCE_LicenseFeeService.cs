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
public class tblHCE_LicenseFeeService : ItblHCE_LicenseFeeService
{
private readonly ItblHCE_LicenseFeeRepository _tblHCE_LicenseFeeRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_LicenseFeeService(ItblHCE_LicenseFeeRepository objtblHCE_LicenseFeeRepository, IUnitofWork unitOfWork)
{
 _tblHCE_LicenseFeeRepository = objtblHCE_LicenseFeeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_LicenseFeeService Members
public IEnumerable<tblHCE_LicenseFee> GettblHCE_LicenseFees()
{
 return _tblHCE_LicenseFeeRepository.GetAll();
}
public IQueryable<tblHCE_LicenseFee> GettblHCE_LicenseFees(Expression<Func<tblHCE_LicenseFee, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_LicenseFeeRepository.GetMany(where);
}
public tblHCE_LicenseFee GettblHCE_LicenseFeeById(int id)
{
 return _tblHCE_LicenseFeeRepository.GetById(id);
}
public void InserttblHCE_LicenseFee(tblHCE_LicenseFee objtblHCE_LicenseFee)
{
_tblHCE_LicenseFeeRepository.Add(objtblHCE_LicenseFee);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_LicenseFee(IEnumerable<tblHCE_LicenseFee> objtblHCE_LicenseFee)
{
foreach (var item in objtblHCE_LicenseFee)
{
 _tblHCE_LicenseFeeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_LicenseFee(tblHCE_LicenseFee objtblHCE_LicenseFee)
{
   _tblHCE_LicenseFeeRepository.Update(objtblHCE_LicenseFee);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_LicenseFee(tblHCE_LicenseFee objtblHCE_LicenseFee)
{
    _tblHCE_LicenseFeeRepository.Delete(objtblHCE_LicenseFee);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_LicenseFeeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_LicenseFeeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_LicenseFeeRepository != null)
       {
           _tblHCE_LicenseFeeRepository.Dispose();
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
 ~tblHCE_LicenseFeeService()
 {
     Dispose();
 }
}
}
