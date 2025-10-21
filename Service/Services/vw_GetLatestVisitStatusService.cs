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
public class vw_GetLatestVisitStatusService : Ivw_GetLatestVisitStatusService
{
private readonly Ivw_GetLatestVisitStatusRepository _vw_GetLatestVisitStatusRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetLatestVisitStatusService(Ivw_GetLatestVisitStatusRepository objvw_GetLatestVisitStatusRepository, IUnitofWork unitOfWork)
{
 _vw_GetLatestVisitStatusRepository = objvw_GetLatestVisitStatusRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetLatestVisitStatusService Members
public IEnumerable<vw_GetLatestVisitStatus> Getvw_GetLatestVisitStatuss()
{
 return _vw_GetLatestVisitStatusRepository.GetAll();
}
public IQueryable<vw_GetLatestVisitStatus> Getvw_GetLatestVisitStatuss(Expression<Func<vw_GetLatestVisitStatus, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetLatestVisitStatusRepository.GetMany(where);
}
public vw_GetLatestVisitStatus Getvw_GetLatestVisitStatusById(int id)
{
 return _vw_GetLatestVisitStatusRepository.GetById(id);
}
public void Insertvw_GetLatestVisitStatus(vw_GetLatestVisitStatus objvw_GetLatestVisitStatus)
{
_vw_GetLatestVisitStatusRepository.Add(objvw_GetLatestVisitStatus);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetLatestVisitStatus(IEnumerable<vw_GetLatestVisitStatus> objvw_GetLatestVisitStatus)
{
foreach (var item in objvw_GetLatestVisitStatus)
{
 _vw_GetLatestVisitStatusRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetLatestVisitStatus(vw_GetLatestVisitStatus objvw_GetLatestVisitStatus)
{
   _vw_GetLatestVisitStatusRepository.Update(objvw_GetLatestVisitStatus);
   _unitOfWork.Commit();
 }
public void Deletevw_GetLatestVisitStatus(vw_GetLatestVisitStatus objvw_GetLatestVisitStatus)
{
    _vw_GetLatestVisitStatusRepository.Delete(objvw_GetLatestVisitStatus);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetLatestVisitStatusRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetLatestVisitStatusRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetLatestVisitStatusRepository != null)
       {
           _vw_GetLatestVisitStatusRepository.Dispose();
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
 ~vw_GetLatestVisitStatusService()
 {
     Dispose();
 }
}
}
