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
public class vw_GetCensusAllData_NEWService : Ivw_GetCensusAllData_NEWService
{
private readonly Ivw_GetCensusAllData_NEWRepository _vw_GetCensusAllData_NEWRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetCensusAllData_NEWService(Ivw_GetCensusAllData_NEWRepository objvw_GetCensusAllData_NEWRepository, IUnitofWork unitOfWork)
{
 _vw_GetCensusAllData_NEWRepository = objvw_GetCensusAllData_NEWRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetCensusAllData_NEWService Members
public IEnumerable<vw_GetCensusAllData_NEW> Getvw_GetCensusAllData_NEWs()
{
 return _vw_GetCensusAllData_NEWRepository.GetAll();
}
public IQueryable<vw_GetCensusAllData_NEW> Getvw_GetCensusAllData_NEWs(Expression<Func<vw_GetCensusAllData_NEW, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetCensusAllData_NEWRepository.GetMany(where);
}
public vw_GetCensusAllData_NEW Getvw_GetCensusAllData_NEWById(int id)
{
 return _vw_GetCensusAllData_NEWRepository.GetById(id);
}
public void Insertvw_GetCensusAllData_NEW(vw_GetCensusAllData_NEW objvw_GetCensusAllData_NEW)
{
_vw_GetCensusAllData_NEWRepository.Add(objvw_GetCensusAllData_NEW);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetCensusAllData_NEW(IEnumerable<vw_GetCensusAllData_NEW> objvw_GetCensusAllData_NEW)
{
foreach (var item in objvw_GetCensusAllData_NEW)
{
 _vw_GetCensusAllData_NEWRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetCensusAllData_NEW(vw_GetCensusAllData_NEW objvw_GetCensusAllData_NEW)
{
   _vw_GetCensusAllData_NEWRepository.Update(objvw_GetCensusAllData_NEW);
   _unitOfWork.Commit();
 }
public void Deletevw_GetCensusAllData_NEW(vw_GetCensusAllData_NEW objvw_GetCensusAllData_NEW)
{
    _vw_GetCensusAllData_NEWRepository.Delete(objvw_GetCensusAllData_NEW);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetCensusAllData_NEWRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetCensusAllData_NEWRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetCensusAllData_NEWRepository != null)
       {
           _vw_GetCensusAllData_NEWRepository.Dispose();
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
 ~vw_GetCensusAllData_NEWService()
 {
     Dispose();
 }
}
}
