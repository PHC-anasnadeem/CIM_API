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
public class vw_Legal_Complaint_ListService : Ivw_Legal_Complaint_ListService
{
private readonly Ivw_Legal_Complaint_ListRepository _vw_Legal_Complaint_ListRepository;
private readonly IUnitofWork _unitOfWork;
public vw_Legal_Complaint_ListService(Ivw_Legal_Complaint_ListRepository objvw_Legal_Complaint_ListRepository, IUnitofWork unitOfWork)
{
 _vw_Legal_Complaint_ListRepository = objvw_Legal_Complaint_ListRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_Legal_Complaint_ListService Members
public IEnumerable<vw_Legal_Complaint_List> Getvw_Legal_Complaint_Lists()
{
 return _vw_Legal_Complaint_ListRepository.GetAll();
}
public IQueryable<vw_Legal_Complaint_List> Getvw_Legal_Complaint_Lists(Expression<Func<vw_Legal_Complaint_List, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_Legal_Complaint_ListRepository.GetMany(where);
}
public vw_Legal_Complaint_List Getvw_Legal_Complaint_ListById(int id)
{
 return _vw_Legal_Complaint_ListRepository.GetById(id);
}
public void Insertvw_Legal_Complaint_List(vw_Legal_Complaint_List objvw_Legal_Complaint_List)
{
_vw_Legal_Complaint_ListRepository.Add(objvw_Legal_Complaint_List);
_unitOfWork.Commit();
}
public void InsertBulkvw_Legal_Complaint_List(IEnumerable<vw_Legal_Complaint_List> objvw_Legal_Complaint_List)
{
foreach (var item in objvw_Legal_Complaint_List)
{
 _vw_Legal_Complaint_ListRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_Legal_Complaint_List(vw_Legal_Complaint_List objvw_Legal_Complaint_List)
{
   _vw_Legal_Complaint_ListRepository.Update(objvw_Legal_Complaint_List);
   _unitOfWork.Commit();
 }
public void Deletevw_Legal_Complaint_List(vw_Legal_Complaint_List objvw_Legal_Complaint_List)
{
    _vw_Legal_Complaint_ListRepository.Delete(objvw_Legal_Complaint_List);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_Legal_Complaint_ListRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_Legal_Complaint_ListRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_Legal_Complaint_ListRepository != null)
       {
           _vw_Legal_Complaint_ListRepository.Dispose();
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
 ~vw_Legal_Complaint_ListService()
 {
     Dispose();
 }
}
}
