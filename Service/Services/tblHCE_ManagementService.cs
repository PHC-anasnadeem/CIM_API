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
public class tblHCE_ManagementService : ItblHCE_ManagementService
{
private readonly ItblHCE_ManagementRepository _tblHCE_ManagementRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCE_ManagementService(ItblHCE_ManagementRepository objtblHCE_ManagementRepository, IUnitofWork unitOfWork)
{
 _tblHCE_ManagementRepository = objtblHCE_ManagementRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCE_ManagementService Members
public IEnumerable<tblHCE_Management> GettblHCE_Managements()
{
 return _tblHCE_ManagementRepository.GetAll();
}
public IQueryable<tblHCE_Management> GettblHCE_Managements(Expression<Func<tblHCE_Management, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCE_ManagementRepository.GetMany(where);
}
public tblHCE_Management GettblHCE_ManagementById(int id)
{
 return _tblHCE_ManagementRepository.GetById(id);
}
public void InserttblHCE_Management(tblHCE_Management objtblHCE_Management)
{
_tblHCE_ManagementRepository.Add(objtblHCE_Management);
_unitOfWork.Commit();
}
public void InsertBulktblHCE_Management(IEnumerable<tblHCE_Management> objtblHCE_Management)
{
foreach (var item in objtblHCE_Management)
{
 _tblHCE_ManagementRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCE_Management(tblHCE_Management objtblHCE_Management)
{
   _tblHCE_ManagementRepository.Update(objtblHCE_Management);
   _unitOfWork.Commit();
 }
public void DeletetblHCE_Management(tblHCE_Management objtblHCE_Management)
{
    _tblHCE_ManagementRepository.Delete(objtblHCE_Management);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCE_ManagementRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCE_ManagementRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCE_ManagementRepository != null)
       {
           _tblHCE_ManagementRepository.Dispose();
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
 ~tblHCE_ManagementService()
 {
     Dispose();
 }
}
}
