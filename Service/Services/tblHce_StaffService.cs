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
public class tblHce_StaffService : ItblHce_StaffService
{
private readonly ItblHce_StaffRepository _tblHce_StaffRepository;
private readonly IUnitofWork _unitOfWork;
public tblHce_StaffService(ItblHce_StaffRepository objtblHce_StaffRepository, IUnitofWork unitOfWork)
{
 _tblHce_StaffRepository = objtblHce_StaffRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHce_StaffService Members
public IEnumerable<tblHce_Staff> GettblHce_Staffs()
{
 return _tblHce_StaffRepository.GetAll();
}
public IQueryable<tblHce_Staff> GettblHce_Staffs(Expression<Func<tblHce_Staff, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHce_StaffRepository.GetMany(where);
}
public tblHce_Staff GettblHce_StaffById(int id)
{
 return _tblHce_StaffRepository.GetById(id);
}
public void InserttblHce_Staff(tblHce_Staff objtblHce_Staff)
{
_tblHce_StaffRepository.Add(objtblHce_Staff);
_unitOfWork.Commit();
}
public void InsertBulktblHce_Staff(IEnumerable<tblHce_Staff> objtblHce_Staff)
{
foreach (var item in objtblHce_Staff)
{
 _tblHce_StaffRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHce_Staff(tblHce_Staff objtblHce_Staff)
{
   _tblHce_StaffRepository.Update(objtblHce_Staff);
   _unitOfWork.Commit();
 }
public void DeletetblHce_Staff(tblHce_Staff objtblHce_Staff)
{
    _tblHce_StaffRepository.Delete(objtblHce_Staff);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHce_StaffRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHce_StaffRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHce_StaffRepository != null)
       {
           _tblHce_StaffRepository.Dispose();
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
 ~tblHce_StaffService()
 {
     Dispose();
 }
}
}
