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
public class tblInspectionTypeService : ItblInspectionTypeService
{
private readonly ItblInspectionTypeRepository _tblInspectionTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblInspectionTypeService(ItblInspectionTypeRepository objtblInspectionTypeRepository, IUnitofWork unitOfWork)
{
 _tblInspectionTypeRepository = objtblInspectionTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblInspectionTypeService Members
public IEnumerable<tblInspectionType> GettblInspectionTypes()
{
 return _tblInspectionTypeRepository.GetAll();
}
public IQueryable<tblInspectionType> GettblInspectionTypes(Expression<Func<tblInspectionType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblInspectionTypeRepository.GetMany(where);
}
public tblInspectionType GettblInspectionTypeById(int id)
{
 return _tblInspectionTypeRepository.GetById(id);
}
public void InserttblInspectionType(tblInspectionType objtblInspectionType)
{
_tblInspectionTypeRepository.Add(objtblInspectionType);
_unitOfWork.Commit();
}
public void InsertBulktblInspectionType(IEnumerable<tblInspectionType> objtblInspectionType)
{
foreach (var item in objtblInspectionType)
{
 _tblInspectionTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblInspectionType(tblInspectionType objtblInspectionType)
{
   _tblInspectionTypeRepository.Update(objtblInspectionType);
   _unitOfWork.Commit();
 }
public void DeletetblInspectionType(tblInspectionType objtblInspectionType)
{
    _tblInspectionTypeRepository.Delete(objtblInspectionType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblInspectionTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblInspectionTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblInspectionTypeRepository != null)
       {
           _tblInspectionTypeRepository.Dispose();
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
 ~tblInspectionTypeService()
 {
     Dispose();
 }
}
}
