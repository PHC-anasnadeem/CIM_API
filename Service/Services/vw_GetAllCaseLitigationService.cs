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
public class vw_GetAllCaseLitigationService : Ivw_GetAllCaseLitigationService
{
private readonly Ivw_GetAllCaseLitigationRepository _vw_GetAllCaseLitigationRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllCaseLitigationService(Ivw_GetAllCaseLitigationRepository objvw_GetAllCaseLitigationRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllCaseLitigationRepository = objvw_GetAllCaseLitigationRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllCaseLitigationService Members
public IEnumerable<vw_GetAllCaseLitigation> Getvw_GetAllCaseLitigations()
{
 return _vw_GetAllCaseLitigationRepository.GetAll();
}
public IQueryable<vw_GetAllCaseLitigation> Getvw_GetAllCaseLitigations(Expression<Func<vw_GetAllCaseLitigation, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllCaseLitigationRepository.GetMany(where);
}
public vw_GetAllCaseLitigation Getvw_GetAllCaseLitigationById(int id)
{
 return _vw_GetAllCaseLitigationRepository.GetById(id);
}
public void Insertvw_GetAllCaseLitigation(vw_GetAllCaseLitigation objvw_GetAllCaseLitigation)
{
_vw_GetAllCaseLitigationRepository.Add(objvw_GetAllCaseLitigation);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllCaseLitigation(IEnumerable<vw_GetAllCaseLitigation> objvw_GetAllCaseLitigation)
{
foreach (var item in objvw_GetAllCaseLitigation)
{
 _vw_GetAllCaseLitigationRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllCaseLitigation(vw_GetAllCaseLitigation objvw_GetAllCaseLitigation)
{
   _vw_GetAllCaseLitigationRepository.Update(objvw_GetAllCaseLitigation);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllCaseLitigation(vw_GetAllCaseLitigation objvw_GetAllCaseLitigation)
{
    _vw_GetAllCaseLitigationRepository.Delete(objvw_GetAllCaseLitigation);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllCaseLitigationRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllCaseLitigationRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllCaseLitigationRepository != null)
       {
           _vw_GetAllCaseLitigationRepository.Dispose();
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
 ~vw_GetAllCaseLitigationService()
 {
     Dispose();
 }
}
}
