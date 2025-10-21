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
public class vw_GetAllQuackSealedRegisteredService : Ivw_GetAllQuackSealedRegisteredService
{
private readonly Ivw_GetAllQuackSealedRegisteredRepository _vw_GetAllQuackSealedRegisteredRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllQuackSealedRegisteredService(Ivw_GetAllQuackSealedRegisteredRepository objvw_GetAllQuackSealedRegisteredRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllQuackSealedRegisteredRepository = objvw_GetAllQuackSealedRegisteredRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllQuackSealedRegisteredService Members
public IEnumerable<vw_GetAllQuackSealedRegistered> Getvw_GetAllQuackSealedRegistereds()
{
 return _vw_GetAllQuackSealedRegisteredRepository.GetAll();
}
public IQueryable<vw_GetAllQuackSealedRegistered> Getvw_GetAllQuackSealedRegistereds(Expression<Func<vw_GetAllQuackSealedRegistered, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllQuackSealedRegisteredRepository.GetMany(where);
}
public vw_GetAllQuackSealedRegistered Getvw_GetAllQuackSealedRegisteredById(int id)
{
 return _vw_GetAllQuackSealedRegisteredRepository.GetById(id);
}
public void Insertvw_GetAllQuackSealedRegistered(vw_GetAllQuackSealedRegistered objvw_GetAllQuackSealedRegistered)
{
_vw_GetAllQuackSealedRegisteredRepository.Add(objvw_GetAllQuackSealedRegistered);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllQuackSealedRegistered(IEnumerable<vw_GetAllQuackSealedRegistered> objvw_GetAllQuackSealedRegistered)
{
foreach (var item in objvw_GetAllQuackSealedRegistered)
{
 _vw_GetAllQuackSealedRegisteredRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllQuackSealedRegistered(vw_GetAllQuackSealedRegistered objvw_GetAllQuackSealedRegistered)
{
   _vw_GetAllQuackSealedRegisteredRepository.Update(objvw_GetAllQuackSealedRegistered);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllQuackSealedRegistered(vw_GetAllQuackSealedRegistered objvw_GetAllQuackSealedRegistered)
{
    _vw_GetAllQuackSealedRegisteredRepository.Delete(objvw_GetAllQuackSealedRegistered);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllQuackSealedRegisteredRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllQuackSealedRegisteredRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllQuackSealedRegisteredRepository != null)
       {
           _vw_GetAllQuackSealedRegisteredRepository.Dispose();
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
 ~vw_GetAllQuackSealedRegisteredService()
 {
     Dispose();
 }
}
}
