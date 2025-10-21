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
public class vw_GetAllRegWithStaffDetailService : Ivw_GetAllRegWithStaffDetailService
{
private readonly Ivw_GetAllRegWithStaffDetailRepository _vw_GetAllRegWithStaffDetailRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllRegWithStaffDetailService(Ivw_GetAllRegWithStaffDetailRepository objvw_GetAllRegWithStaffDetailRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllRegWithStaffDetailRepository = objvw_GetAllRegWithStaffDetailRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllRegWithStaffDetailService Members
public IEnumerable<vw_GetAllRegWithStaffDetail> Getvw_GetAllRegWithStaffDetails()
{
 return _vw_GetAllRegWithStaffDetailRepository.GetAll();
}
public IQueryable<vw_GetAllRegWithStaffDetail> Getvw_GetAllRegWithStaffDetails(Expression<Func<vw_GetAllRegWithStaffDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllRegWithStaffDetailRepository.GetMany(where);
}
public vw_GetAllRegWithStaffDetail Getvw_GetAllRegWithStaffDetailById(int id)
{
 return _vw_GetAllRegWithStaffDetailRepository.GetById(id);
}
public void Insertvw_GetAllRegWithStaffDetail(vw_GetAllRegWithStaffDetail objvw_GetAllRegWithStaffDetail)
{
_vw_GetAllRegWithStaffDetailRepository.Add(objvw_GetAllRegWithStaffDetail);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllRegWithStaffDetail(IEnumerable<vw_GetAllRegWithStaffDetail> objvw_GetAllRegWithStaffDetail)
{
foreach (var item in objvw_GetAllRegWithStaffDetail)
{
 _vw_GetAllRegWithStaffDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllRegWithStaffDetail(vw_GetAllRegWithStaffDetail objvw_GetAllRegWithStaffDetail)
{
   _vw_GetAllRegWithStaffDetailRepository.Update(objvw_GetAllRegWithStaffDetail);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllRegWithStaffDetail(vw_GetAllRegWithStaffDetail objvw_GetAllRegWithStaffDetail)
{
    _vw_GetAllRegWithStaffDetailRepository.Delete(objvw_GetAllRegWithStaffDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllRegWithStaffDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllRegWithStaffDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllRegWithStaffDetailRepository != null)
       {
           _vw_GetAllRegWithStaffDetailRepository.Dispose();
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
 ~vw_GetAllRegWithStaffDetailService()
 {
     Dispose();
 }
}
}
