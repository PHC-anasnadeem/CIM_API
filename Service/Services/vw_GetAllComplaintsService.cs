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
public class vw_GetAllComplaintsService : Ivw_GetAllComplaintsService
{
private readonly Ivw_GetAllComplaintsRepository _vw_GetAllComplaintsRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllComplaintsService(Ivw_GetAllComplaintsRepository objvw_GetAllComplaintsRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllComplaintsRepository = objvw_GetAllComplaintsRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllComplaintsService Members
public IEnumerable<vw_GetAllComplaints> Getvw_GetAllComplaintss()
{
 return _vw_GetAllComplaintsRepository.GetAll();
}
public IQueryable<vw_GetAllComplaints> Getvw_GetAllComplaintss(Expression<Func<vw_GetAllComplaints, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllComplaintsRepository.GetMany(where);
}
public vw_GetAllComplaints Getvw_GetAllComplaintsById(int id)
{
 return _vw_GetAllComplaintsRepository.GetById(id);
}
public void Insertvw_GetAllComplaints(vw_GetAllComplaints objvw_GetAllComplaints)
{
_vw_GetAllComplaintsRepository.Add(objvw_GetAllComplaints);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllComplaints(IEnumerable<vw_GetAllComplaints> objvw_GetAllComplaints)
{
foreach (var item in objvw_GetAllComplaints)
{
 _vw_GetAllComplaintsRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllComplaints(vw_GetAllComplaints objvw_GetAllComplaints)
{
   _vw_GetAllComplaintsRepository.Update(objvw_GetAllComplaints);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllComplaints(vw_GetAllComplaints objvw_GetAllComplaints)
{
    _vw_GetAllComplaintsRepository.Delete(objvw_GetAllComplaints);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllComplaintsRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllComplaintsRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllComplaintsRepository != null)
       {
           _vw_GetAllComplaintsRepository.Dispose();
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
 ~vw_GetAllComplaintsService()
 {
     Dispose();
 }
}
}
