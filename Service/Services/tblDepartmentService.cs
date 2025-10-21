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
public class tblDepartmentService : ItblDepartmentService
{
private readonly ItblDepartmentRepository _tblDepartmentRepository;
private readonly IUnitofWork _unitOfWork;
public tblDepartmentService(ItblDepartmentRepository objtblDepartmentRepository, IUnitofWork unitOfWork)
{
 _tblDepartmentRepository = objtblDepartmentRepository;
 _unitOfWork = unitOfWork;
}
#region ItblDepartmentService Members
public IEnumerable<tblDepartment> GettblDepartments()
{
 return _tblDepartmentRepository.GetAll();
}
public IQueryable<tblDepartment> GettblDepartments(Expression<Func<tblDepartment, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblDepartmentRepository.GetMany(where);
}
public tblDepartment GettblDepartmentById(int id)
{
 return _tblDepartmentRepository.GetById(id);
}
public void InserttblDepartment(tblDepartment objtblDepartment)
{
_tblDepartmentRepository.Add(objtblDepartment);
_unitOfWork.Commit();
}
public void InsertBulktblDepartment(IEnumerable<tblDepartment> objtblDepartment)
{
foreach (var item in objtblDepartment)
{
 _tblDepartmentRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblDepartment(tblDepartment objtblDepartment)
{
   _tblDepartmentRepository.Update(objtblDepartment);
   _unitOfWork.Commit();
 }
public void DeletetblDepartment(tblDepartment objtblDepartment)
{
    _tblDepartmentRepository.Delete(objtblDepartment);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblDepartmentRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblDepartmentRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblDepartmentRepository != null)
       {
           _tblDepartmentRepository.Dispose();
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
 ~tblDepartmentService()
 {
     Dispose();
 }
}
}
