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
public class tblLicenseFeeService : ItblLicenseFeeService
{
private readonly ItblLicenseFeeRepository _tblLicenseFeeRepository;
private readonly IUnitofWork _unitOfWork;
public tblLicenseFeeService(ItblLicenseFeeRepository objtblLicenseFeeRepository, IUnitofWork unitOfWork)
{
 _tblLicenseFeeRepository = objtblLicenseFeeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLicenseFeeService Members
public IEnumerable<tblLicenseFee> GettblLicenseFees()
{
 return _tblLicenseFeeRepository.GetAll();
}
public IQueryable<tblLicenseFee> GettblLicenseFees(Expression<Func<tblLicenseFee, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLicenseFeeRepository.GetMany(where);
}
public tblLicenseFee GettblLicenseFeeById(int id)
{
 return _tblLicenseFeeRepository.GetById(id);
}
public void InserttblLicenseFee(tblLicenseFee objtblLicenseFee)
{
_tblLicenseFeeRepository.Add(objtblLicenseFee);
_unitOfWork.Commit();
}
public void InsertBulktblLicenseFee(IEnumerable<tblLicenseFee> objtblLicenseFee)
{
foreach (var item in objtblLicenseFee)
{
 _tblLicenseFeeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLicenseFee(tblLicenseFee objtblLicenseFee)
{
   _tblLicenseFeeRepository.Update(objtblLicenseFee);
   _unitOfWork.Commit();
 }
public void DeletetblLicenseFee(tblLicenseFee objtblLicenseFee)
{
    _tblLicenseFeeRepository.Delete(objtblLicenseFee);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLicenseFeeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLicenseFeeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLicenseFeeRepository != null)
       {
           _tblLicenseFeeRepository.Dispose();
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
 ~tblLicenseFeeService()
 {
     Dispose();
 }
}
}
