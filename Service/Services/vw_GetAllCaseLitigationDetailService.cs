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
public class vw_GetAllCaseLitigationDetailService : Ivw_GetAllCaseLitigationDetailService
{
private readonly Ivw_GetAllCaseLitigationDetailRepository _vw_GetAllCaseLitigationDetailRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllCaseLitigationDetailService(Ivw_GetAllCaseLitigationDetailRepository objvw_GetAllCaseLitigationDetailRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllCaseLitigationDetailRepository = objvw_GetAllCaseLitigationDetailRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllCaseLitigationDetailService Members
public IEnumerable<vw_GetAllCaseLitigationDetail> Getvw_GetAllCaseLitigationDetails()
{
 return _vw_GetAllCaseLitigationDetailRepository.GetAll();
}
public IQueryable<vw_GetAllCaseLitigationDetail> Getvw_GetAllCaseLitigationDetails(Expression<Func<vw_GetAllCaseLitigationDetail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllCaseLitigationDetailRepository.GetMany(where);
}
public vw_GetAllCaseLitigationDetail Getvw_GetAllCaseLitigationDetailById(int id)
{
 return _vw_GetAllCaseLitigationDetailRepository.GetById(id);
}
public void Insertvw_GetAllCaseLitigationDetail(vw_GetAllCaseLitigationDetail objvw_GetAllCaseLitigationDetail)
{
_vw_GetAllCaseLitigationDetailRepository.Add(objvw_GetAllCaseLitigationDetail);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllCaseLitigationDetail(IEnumerable<vw_GetAllCaseLitigationDetail> objvw_GetAllCaseLitigationDetail)
{
foreach (var item in objvw_GetAllCaseLitigationDetail)
{
 _vw_GetAllCaseLitigationDetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllCaseLitigationDetail(vw_GetAllCaseLitigationDetail objvw_GetAllCaseLitigationDetail)
{
   _vw_GetAllCaseLitigationDetailRepository.Update(objvw_GetAllCaseLitigationDetail);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllCaseLitigationDetail(vw_GetAllCaseLitigationDetail objvw_GetAllCaseLitigationDetail)
{
    _vw_GetAllCaseLitigationDetailRepository.Delete(objvw_GetAllCaseLitigationDetail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllCaseLitigationDetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllCaseLitigationDetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllCaseLitigationDetailRepository != null)
       {
           _vw_GetAllCaseLitigationDetailRepository.Dispose();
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
 ~vw_GetAllCaseLitigationDetailService()
 {
     Dispose();
 }
}
}
