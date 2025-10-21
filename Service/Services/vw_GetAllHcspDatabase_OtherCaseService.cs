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
public class vw_GetAllHcspDatabase_OtherCaseService : Ivw_GetAllHcspDatabase_OtherCaseService
{
private readonly Ivw_GetAllHcspDatabase_OtherCaseRepository _vw_GetAllHcspDatabase_OtherCaseRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllHcspDatabase_OtherCaseService(Ivw_GetAllHcspDatabase_OtherCaseRepository objvw_GetAllHcspDatabase_OtherCaseRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllHcspDatabase_OtherCaseRepository = objvw_GetAllHcspDatabase_OtherCaseRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllHcspDatabase_OtherCaseService Members
public IEnumerable<vw_GetAllHcspDatabase_OtherCase> Getvw_GetAllHcspDatabase_OtherCases()
{
 return _vw_GetAllHcspDatabase_OtherCaseRepository.GetAll();
}
public IQueryable<vw_GetAllHcspDatabase_OtherCase> Getvw_GetAllHcspDatabase_OtherCases(Expression<Func<vw_GetAllHcspDatabase_OtherCase, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllHcspDatabase_OtherCaseRepository.GetMany(where);
}
public vw_GetAllHcspDatabase_OtherCase Getvw_GetAllHcspDatabase_OtherCaseById(int id)
{
 return _vw_GetAllHcspDatabase_OtherCaseRepository.GetById(id);
}
public void Insertvw_GetAllHcspDatabase_OtherCase(vw_GetAllHcspDatabase_OtherCase objvw_GetAllHcspDatabase_OtherCase)
{
_vw_GetAllHcspDatabase_OtherCaseRepository.Add(objvw_GetAllHcspDatabase_OtherCase);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllHcspDatabase_OtherCase(IEnumerable<vw_GetAllHcspDatabase_OtherCase> objvw_GetAllHcspDatabase_OtherCase)
{
foreach (var item in objvw_GetAllHcspDatabase_OtherCase)
{
 _vw_GetAllHcspDatabase_OtherCaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllHcspDatabase_OtherCase(vw_GetAllHcspDatabase_OtherCase objvw_GetAllHcspDatabase_OtherCase)
{
   _vw_GetAllHcspDatabase_OtherCaseRepository.Update(objvw_GetAllHcspDatabase_OtherCase);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllHcspDatabase_OtherCase(vw_GetAllHcspDatabase_OtherCase objvw_GetAllHcspDatabase_OtherCase)
{
    _vw_GetAllHcspDatabase_OtherCaseRepository.Delete(objvw_GetAllHcspDatabase_OtherCase);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllHcspDatabase_OtherCaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllHcspDatabase_OtherCaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllHcspDatabase_OtherCaseRepository != null)
       {
           _vw_GetAllHcspDatabase_OtherCaseRepository.Dispose();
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
 ~vw_GetAllHcspDatabase_OtherCaseService()
 {
     Dispose();
 }
}
}
