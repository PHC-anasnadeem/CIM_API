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
public class vw_GetAll_HCEs_Notice_DetailService : Ivw_GetAll_HCEs_Notice_DetailService
{
private readonly Ivw_GetAll_HCEs_Notice_DetailRepository _vw_GetAll_HCEs_Notice_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAll_HCEs_Notice_DetailService(Ivw_GetAll_HCEs_Notice_DetailRepository objvw_GetAll_HCEs_Notice_DetailRepository, IUnitofWork unitOfWork)
{
 _vw_GetAll_HCEs_Notice_DetailRepository = objvw_GetAll_HCEs_Notice_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAll_HCEs_Notice_DetailService Members
public IEnumerable<vw_GetAll_HCEs_Notice_Detail> Getvw_GetAll_HCEs_Notice_Details()
{
 return _vw_GetAll_HCEs_Notice_DetailRepository.GetAll();
}
public IQueryable<vw_GetAll_HCEs_Notice_Detail> Getvw_GetAll_HCEs_Notice_Details(Expression<Func<vw_GetAll_HCEs_Notice_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAll_HCEs_Notice_DetailRepository.GetMany(where);
}
public vw_GetAll_HCEs_Notice_Detail Getvw_GetAll_HCEs_Notice_DetailById(int id)
{
 return _vw_GetAll_HCEs_Notice_DetailRepository.GetById(id);
}
public void Insertvw_GetAll_HCEs_Notice_Detail(vw_GetAll_HCEs_Notice_Detail objvw_GetAll_HCEs_Notice_Detail)
{
_vw_GetAll_HCEs_Notice_DetailRepository.Add(objvw_GetAll_HCEs_Notice_Detail);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAll_HCEs_Notice_Detail(IEnumerable<vw_GetAll_HCEs_Notice_Detail> objvw_GetAll_HCEs_Notice_Detail)
{
foreach (var item in objvw_GetAll_HCEs_Notice_Detail)
{
 _vw_GetAll_HCEs_Notice_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAll_HCEs_Notice_Detail(vw_GetAll_HCEs_Notice_Detail objvw_GetAll_HCEs_Notice_Detail)
{
   _vw_GetAll_HCEs_Notice_DetailRepository.Update(objvw_GetAll_HCEs_Notice_Detail);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAll_HCEs_Notice_Detail(vw_GetAll_HCEs_Notice_Detail objvw_GetAll_HCEs_Notice_Detail)
{
    _vw_GetAll_HCEs_Notice_DetailRepository.Delete(objvw_GetAll_HCEs_Notice_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAll_HCEs_Notice_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAll_HCEs_Notice_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAll_HCEs_Notice_DetailRepository != null)
       {
           _vw_GetAll_HCEs_Notice_DetailRepository.Dispose();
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
 ~vw_GetAll_HCEs_Notice_DetailService()
 {
     Dispose();
 }
}
}
