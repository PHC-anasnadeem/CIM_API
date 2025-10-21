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
public class tbBHUInfo_ResidenceStatusService : ItbBHUInfo_ResidenceStatusService
{
private readonly ItbBHUInfo_ResidenceStatusRepository _tbBHUInfo_ResidenceStatusRepository;
private readonly IUnitofWork _unitOfWork;
public tbBHUInfo_ResidenceStatusService(ItbBHUInfo_ResidenceStatusRepository objtbBHUInfo_ResidenceStatusRepository, IUnitofWork unitOfWork)
{
 _tbBHUInfo_ResidenceStatusRepository = objtbBHUInfo_ResidenceStatusRepository;
 _unitOfWork = unitOfWork;
}
#region ItbBHUInfo_ResidenceStatusService Members
public IEnumerable<tbBHUInfo_ResidenceStatus> GettbBHUInfo_ResidenceStatuss()
{
 return _tbBHUInfo_ResidenceStatusRepository.GetAll();
}
public IQueryable<tbBHUInfo_ResidenceStatus> GettbBHUInfo_ResidenceStatuss(Expression<Func<tbBHUInfo_ResidenceStatus, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tbBHUInfo_ResidenceStatusRepository.GetMany(where);
}
public tbBHUInfo_ResidenceStatus GettbBHUInfo_ResidenceStatusById(int id)
{
 return _tbBHUInfo_ResidenceStatusRepository.GetById(id);
}
public void InserttbBHUInfo_ResidenceStatus(tbBHUInfo_ResidenceStatus objtbBHUInfo_ResidenceStatus)
{
_tbBHUInfo_ResidenceStatusRepository.Add(objtbBHUInfo_ResidenceStatus);
_unitOfWork.Commit();
}
public void InsertBulktbBHUInfo_ResidenceStatus(IEnumerable<tbBHUInfo_ResidenceStatus> objtbBHUInfo_ResidenceStatus)
{
foreach (var item in objtbBHUInfo_ResidenceStatus)
{
 _tbBHUInfo_ResidenceStatusRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetbBHUInfo_ResidenceStatus(tbBHUInfo_ResidenceStatus objtbBHUInfo_ResidenceStatus)
{
   _tbBHUInfo_ResidenceStatusRepository.Update(objtbBHUInfo_ResidenceStatus);
   _unitOfWork.Commit();
 }
public void DeletetbBHUInfo_ResidenceStatus(tbBHUInfo_ResidenceStatus objtbBHUInfo_ResidenceStatus)
{
    _tbBHUInfo_ResidenceStatusRepository.Delete(objtbBHUInfo_ResidenceStatus);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tbBHUInfo_ResidenceStatusRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tbBHUInfo_ResidenceStatusRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tbBHUInfo_ResidenceStatusRepository != null)
       {
           _tbBHUInfo_ResidenceStatusRepository.Dispose();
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
 ~tbBHUInfo_ResidenceStatusService()
 {
     Dispose();
 }
}
}
