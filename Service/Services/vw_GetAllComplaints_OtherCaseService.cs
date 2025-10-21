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
public class vw_GetAllComplaints_OtherCaseService : Ivw_GetAllComplaints_OtherCaseService
{
private readonly Ivw_GetAllComplaints_OtherCaseRepository _vw_GetAllComplaints_OtherCaseRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllComplaints_OtherCaseService(Ivw_GetAllComplaints_OtherCaseRepository objvw_GetAllComplaints_OtherCaseRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllComplaints_OtherCaseRepository = objvw_GetAllComplaints_OtherCaseRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllComplaints_OtherCaseService Members
public IEnumerable<vw_GetAllComplaints_OtherCase> Getvw_GetAllComplaints_OtherCases()
{
 return _vw_GetAllComplaints_OtherCaseRepository.GetAll();
}
public IQueryable<vw_GetAllComplaints_OtherCase> Getvw_GetAllComplaints_OtherCases(Expression<Func<vw_GetAllComplaints_OtherCase, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllComplaints_OtherCaseRepository.GetMany(where);
}
public vw_GetAllComplaints_OtherCase Getvw_GetAllComplaints_OtherCaseById(int id)
{
 return _vw_GetAllComplaints_OtherCaseRepository.GetById(id);
}
public void Insertvw_GetAllComplaints_OtherCase(vw_GetAllComplaints_OtherCase objvw_GetAllComplaints_OtherCase)
{
_vw_GetAllComplaints_OtherCaseRepository.Add(objvw_GetAllComplaints_OtherCase);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllComplaints_OtherCase(IEnumerable<vw_GetAllComplaints_OtherCase> objvw_GetAllComplaints_OtherCase)
{
foreach (var item in objvw_GetAllComplaints_OtherCase)
{
 _vw_GetAllComplaints_OtherCaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllComplaints_OtherCase(vw_GetAllComplaints_OtherCase objvw_GetAllComplaints_OtherCase)
{
   _vw_GetAllComplaints_OtherCaseRepository.Update(objvw_GetAllComplaints_OtherCase);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllComplaints_OtherCase(vw_GetAllComplaints_OtherCase objvw_GetAllComplaints_OtherCase)
{
    _vw_GetAllComplaints_OtherCaseRepository.Delete(objvw_GetAllComplaints_OtherCase);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllComplaints_OtherCaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllComplaints_OtherCaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllComplaints_OtherCaseRepository != null)
       {
           _vw_GetAllComplaints_OtherCaseRepository.Dispose();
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
 ~vw_GetAllComplaints_OtherCaseService()
 {
     Dispose();
 }
}
}
