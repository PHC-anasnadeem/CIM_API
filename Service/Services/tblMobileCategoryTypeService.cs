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
public class tblMobileCategoryTypeService : ItblMobileCategoryTypeService
{
private readonly ItblMobileCategoryTypeRepository _tblMobileCategoryTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblMobileCategoryTypeService(ItblMobileCategoryTypeRepository objtblMobileCategoryTypeRepository, IUnitofWork unitOfWork)
{
 _tblMobileCategoryTypeRepository = objtblMobileCategoryTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileCategoryTypeService Members
public IEnumerable<tblMobileCategoryType> GettblMobileCategoryTypes()
{
 return _tblMobileCategoryTypeRepository.GetAll();
}
public IQueryable<tblMobileCategoryType> GettblMobileCategoryTypes(Expression<Func<tblMobileCategoryType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileCategoryTypeRepository.GetMany(where);
}
public tblMobileCategoryType GettblMobileCategoryTypeById(int id)
{
 return _tblMobileCategoryTypeRepository.GetById(id);
}
public void InserttblMobileCategoryType(tblMobileCategoryType objtblMobileCategoryType)
{
_tblMobileCategoryTypeRepository.Add(objtblMobileCategoryType);
_unitOfWork.Commit();
}
public void InsertBulktblMobileCategoryType(IEnumerable<tblMobileCategoryType> objtblMobileCategoryType)
{
foreach (var item in objtblMobileCategoryType)
{
 _tblMobileCategoryTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileCategoryType(tblMobileCategoryType objtblMobileCategoryType)
{
   _tblMobileCategoryTypeRepository.Update(objtblMobileCategoryType);
   _unitOfWork.Commit();
 }
public void DeletetblMobileCategoryType(tblMobileCategoryType objtblMobileCategoryType)
{
    _tblMobileCategoryTypeRepository.Delete(objtblMobileCategoryType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileCategoryTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileCategoryTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileCategoryTypeRepository != null)
       {
           _tblMobileCategoryTypeRepository.Dispose();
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
 ~tblMobileCategoryTypeService()
 {
     Dispose();
 }
}
}
