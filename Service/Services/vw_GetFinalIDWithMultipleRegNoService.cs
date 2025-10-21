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
public class vw_GetFinalIDWithMultipleRegNoService : Ivw_GetFinalIDWithMultipleRegNoService
{
private readonly Ivw_GetFinalIDWithMultipleRegNoRepository _vw_GetFinalIDWithMultipleRegNoRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetFinalIDWithMultipleRegNoService(Ivw_GetFinalIDWithMultipleRegNoRepository objvw_GetFinalIDWithMultipleRegNoRepository, IUnitofWork unitOfWork)
{
 _vw_GetFinalIDWithMultipleRegNoRepository = objvw_GetFinalIDWithMultipleRegNoRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetFinalIDWithMultipleRegNoService Members
public IEnumerable<vw_GetFinalIDWithMultipleRegNo> Getvw_GetFinalIDWithMultipleRegNos()
{
 return _vw_GetFinalIDWithMultipleRegNoRepository.GetAll();
}
public IQueryable<vw_GetFinalIDWithMultipleRegNo> Getvw_GetFinalIDWithMultipleRegNos(Expression<Func<vw_GetFinalIDWithMultipleRegNo, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetFinalIDWithMultipleRegNoRepository.GetMany(where);
}
public vw_GetFinalIDWithMultipleRegNo Getvw_GetFinalIDWithMultipleRegNoById(int id)
{
 return _vw_GetFinalIDWithMultipleRegNoRepository.GetById(id);
}
public void Insertvw_GetFinalIDWithMultipleRegNo(vw_GetFinalIDWithMultipleRegNo objvw_GetFinalIDWithMultipleRegNo)
{
_vw_GetFinalIDWithMultipleRegNoRepository.Add(objvw_GetFinalIDWithMultipleRegNo);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetFinalIDWithMultipleRegNo(IEnumerable<vw_GetFinalIDWithMultipleRegNo> objvw_GetFinalIDWithMultipleRegNo)
{
foreach (var item in objvw_GetFinalIDWithMultipleRegNo)
{
 _vw_GetFinalIDWithMultipleRegNoRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetFinalIDWithMultipleRegNo(vw_GetFinalIDWithMultipleRegNo objvw_GetFinalIDWithMultipleRegNo)
{
   _vw_GetFinalIDWithMultipleRegNoRepository.Update(objvw_GetFinalIDWithMultipleRegNo);
   _unitOfWork.Commit();
 }
public void Deletevw_GetFinalIDWithMultipleRegNo(vw_GetFinalIDWithMultipleRegNo objvw_GetFinalIDWithMultipleRegNo)
{
    _vw_GetFinalIDWithMultipleRegNoRepository.Delete(objvw_GetFinalIDWithMultipleRegNo);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetFinalIDWithMultipleRegNoRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetFinalIDWithMultipleRegNoRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetFinalIDWithMultipleRegNoRepository != null)
       {
           _vw_GetFinalIDWithMultipleRegNoRepository.Dispose();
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
 ~vw_GetFinalIDWithMultipleRegNoService()
 {
     Dispose();
 }
}
}
