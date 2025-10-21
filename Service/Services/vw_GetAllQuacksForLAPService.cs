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
public class vw_GetAllQuacksForLAPService : Ivw_GetAllQuacksForLAPService
{
private readonly Ivw_GetAllQuacksForLAPRepository _vw_GetAllQuacksForLAPRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllQuacksForLAPService(Ivw_GetAllQuacksForLAPRepository objvw_GetAllQuacksForLAPRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllQuacksForLAPRepository = objvw_GetAllQuacksForLAPRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllQuacksForLAPService Members
public IEnumerable<vw_GetAllQuacksForLAP> Getvw_GetAllQuacksForLAPs()
{
 return _vw_GetAllQuacksForLAPRepository.GetAll();
}
public IQueryable<vw_GetAllQuacksForLAP> Getvw_GetAllQuacksForLAPs(Expression<Func<vw_GetAllQuacksForLAP, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllQuacksForLAPRepository.GetMany(where);
}
public vw_GetAllQuacksForLAP Getvw_GetAllQuacksForLAPById(int id)
{
 return _vw_GetAllQuacksForLAPRepository.GetById(id);
}
public void Insertvw_GetAllQuacksForLAP(vw_GetAllQuacksForLAP objvw_GetAllQuacksForLAP)
{
_vw_GetAllQuacksForLAPRepository.Add(objvw_GetAllQuacksForLAP);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllQuacksForLAP(IEnumerable<vw_GetAllQuacksForLAP> objvw_GetAllQuacksForLAP)
{
foreach (var item in objvw_GetAllQuacksForLAP)
{
 _vw_GetAllQuacksForLAPRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllQuacksForLAP(vw_GetAllQuacksForLAP objvw_GetAllQuacksForLAP)
{
   _vw_GetAllQuacksForLAPRepository.Update(objvw_GetAllQuacksForLAP);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllQuacksForLAP(vw_GetAllQuacksForLAP objvw_GetAllQuacksForLAP)
{
    _vw_GetAllQuacksForLAPRepository.Delete(objvw_GetAllQuacksForLAP);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllQuacksForLAPRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllQuacksForLAPRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllQuacksForLAPRepository != null)
       {
           _vw_GetAllQuacksForLAPRepository.Dispose();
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
 ~vw_GetAllQuacksForLAPService()
 {
     Dispose();
 }
}
}
