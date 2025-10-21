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
public class vw_GetAllHcspDatabaseService : Ivw_GetAllHcspDatabaseService
{
private readonly Ivw_GetAllHcspDatabaseRepository _vw_GetAllHcspDatabaseRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllHcspDatabaseService(Ivw_GetAllHcspDatabaseRepository objvw_GetAllHcspDatabaseRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllHcspDatabaseRepository = objvw_GetAllHcspDatabaseRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllHcspDatabaseService Members
public IEnumerable<vw_GetAllHcspDatabase> Getvw_GetAllHcspDatabases()
{
 return _vw_GetAllHcspDatabaseRepository.GetAll();
}
public IQueryable<vw_GetAllHcspDatabase> Getvw_GetAllHcspDatabases(Expression<Func<vw_GetAllHcspDatabase, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllHcspDatabaseRepository.GetMany(where);
}
public vw_GetAllHcspDatabase Getvw_GetAllHcspDatabaseById(int id)
{
 return _vw_GetAllHcspDatabaseRepository.GetById(id);
}
public void Insertvw_GetAllHcspDatabase(vw_GetAllHcspDatabase objvw_GetAllHcspDatabase)
{
_vw_GetAllHcspDatabaseRepository.Add(objvw_GetAllHcspDatabase);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllHcspDatabase(IEnumerable<vw_GetAllHcspDatabase> objvw_GetAllHcspDatabase)
{
foreach (var item in objvw_GetAllHcspDatabase)
{
 _vw_GetAllHcspDatabaseRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllHcspDatabase(vw_GetAllHcspDatabase objvw_GetAllHcspDatabase)
{
   _vw_GetAllHcspDatabaseRepository.Update(objvw_GetAllHcspDatabase);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllHcspDatabase(vw_GetAllHcspDatabase objvw_GetAllHcspDatabase)
{
    _vw_GetAllHcspDatabaseRepository.Delete(objvw_GetAllHcspDatabase);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllHcspDatabaseRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllHcspDatabaseRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllHcspDatabaseRepository != null)
       {
           _vw_GetAllHcspDatabaseRepository.Dispose();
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
 ~vw_GetAllHcspDatabaseService()
 {
     Dispose();
 }
}
}
