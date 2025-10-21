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
public class tblBHUStaffResidenceStatuService : ItblBHUStaffResidenceStatuService
{
private readonly ItblBHUStaffResidenceStatuRepository _tblBHUStaffResidenceStatuRepository;
private readonly IUnitofWork _unitOfWork;
public tblBHUStaffResidenceStatuService(ItblBHUStaffResidenceStatuRepository objtblBHUStaffResidenceStatuRepository, IUnitofWork unitOfWork)
{
 _tblBHUStaffResidenceStatuRepository = objtblBHUStaffResidenceStatuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblBHUStaffResidenceStatuService Members
public IEnumerable<tblBHUStaffResidenceStatu> GettblBHUStaffResidenceStatus()
{
 return _tblBHUStaffResidenceStatuRepository.GetAll();
}
public IQueryable<tblBHUStaffResidenceStatu> GettblBHUStaffResidenceStatus(Expression<Func<tblBHUStaffResidenceStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblBHUStaffResidenceStatuRepository.GetMany(where);
}
public tblBHUStaffResidenceStatu GettblBHUStaffResidenceStatuById(int id)
{
 return _tblBHUStaffResidenceStatuRepository.GetById(id);
}
public void InserttblBHUStaffResidenceStatu(tblBHUStaffResidenceStatu objtblBHUStaffResidenceStatu)
{
_tblBHUStaffResidenceStatuRepository.Add(objtblBHUStaffResidenceStatu);
_unitOfWork.Commit();
}
public void InsertBulktblBHUStaffResidenceStatu(IEnumerable<tblBHUStaffResidenceStatu> objtblBHUStaffResidenceStatu)
{
foreach (var item in objtblBHUStaffResidenceStatu)
{
 _tblBHUStaffResidenceStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblBHUStaffResidenceStatu(tblBHUStaffResidenceStatu objtblBHUStaffResidenceStatu)
{
   _tblBHUStaffResidenceStatuRepository.Update(objtblBHUStaffResidenceStatu);
   _unitOfWork.Commit();
 }
public void DeletetblBHUStaffResidenceStatu(tblBHUStaffResidenceStatu objtblBHUStaffResidenceStatu)
{
    _tblBHUStaffResidenceStatuRepository.Delete(objtblBHUStaffResidenceStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblBHUStaffResidenceStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblBHUStaffResidenceStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblBHUStaffResidenceStatuRepository != null)
       {
           _tblBHUStaffResidenceStatuRepository.Dispose();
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
 ~tblBHUStaffResidenceStatuService()
 {
     Dispose();
 }
}
}
