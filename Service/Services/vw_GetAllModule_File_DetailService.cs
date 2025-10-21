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
public class vw_GetAllModule_File_DetailService : Ivw_GetAllModule_File_DetailService
{
private readonly Ivw_GetAllModule_File_DetailRepository _vw_GetAllModule_File_DetailRepository;
private readonly IUnitofWork _unitOfWork;
public vw_GetAllModule_File_DetailService(Ivw_GetAllModule_File_DetailRepository objvw_GetAllModule_File_DetailRepository, IUnitofWork unitOfWork)
{
 _vw_GetAllModule_File_DetailRepository = objvw_GetAllModule_File_DetailRepository;
 _unitOfWork = unitOfWork;
}
#region Ivw_GetAllModule_File_DetailService Members
public IEnumerable<vw_GetAllModule_File_Detail> Getvw_GetAllModule_File_Details()
{
 return _vw_GetAllModule_File_DetailRepository.GetAll();
}
public IQueryable<vw_GetAllModule_File_Detail> Getvw_GetAllModule_File_Details(Expression<Func<vw_GetAllModule_File_Detail, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _vw_GetAllModule_File_DetailRepository.GetMany(where);
}
public vw_GetAllModule_File_Detail Getvw_GetAllModule_File_DetailById(int id)
{
 return _vw_GetAllModule_File_DetailRepository.GetById(id);
}
public void Insertvw_GetAllModule_File_Detail(vw_GetAllModule_File_Detail objvw_GetAllModule_File_Detail)
{
_vw_GetAllModule_File_DetailRepository.Add(objvw_GetAllModule_File_Detail);
_unitOfWork.Commit();
}
public void InsertBulkvw_GetAllModule_File_Detail(IEnumerable<vw_GetAllModule_File_Detail> objvw_GetAllModule_File_Detail)
{
foreach (var item in objvw_GetAllModule_File_Detail)
{
 _vw_GetAllModule_File_DetailRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updatevw_GetAllModule_File_Detail(vw_GetAllModule_File_Detail objvw_GetAllModule_File_Detail)
{
   _vw_GetAllModule_File_DetailRepository.Update(objvw_GetAllModule_File_Detail);
   _unitOfWork.Commit();
 }
public void Deletevw_GetAllModule_File_Detail(vw_GetAllModule_File_Detail objvw_GetAllModule_File_Detail)
{
    _vw_GetAllModule_File_DetailRepository.Delete(objvw_GetAllModule_File_Detail);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _vw_GetAllModule_File_DetailRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _vw_GetAllModule_File_DetailRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_vw_GetAllModule_File_DetailRepository != null)
       {
           _vw_GetAllModule_File_DetailRepository.Dispose();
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
 ~vw_GetAllModule_File_DetailService()
 {
     Dispose();
 }
}
}
