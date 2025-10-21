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
public class tblHCETypeService : ItblHCETypeService
{
private readonly ItblHCETypeRepository _tblHCETypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCETypeService(ItblHCETypeRepository objtblHCETypeRepository, IUnitofWork unitOfWork)
{
 _tblHCETypeRepository = objtblHCETypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCETypeService Members
public IEnumerable<tblHCEType> GettblHCETypes()
{
 return _tblHCETypeRepository.GetAll();
}
public IQueryable<tblHCEType> GettblHCETypes(Expression<Func<tblHCEType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCETypeRepository.GetMany(where);
}
public tblHCEType GettblHCETypeById(int id)
{
 return _tblHCETypeRepository.GetById(id);
}
public void InserttblHCEType(tblHCEType objtblHCEType)
{
_tblHCETypeRepository.Add(objtblHCEType);
_unitOfWork.Commit();
}
public void InsertBulktblHCEType(IEnumerable<tblHCEType> objtblHCEType)
{
foreach (var item in objtblHCEType)
{
 _tblHCETypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCEType(tblHCEType objtblHCEType)
{
   _tblHCETypeRepository.Update(objtblHCEType);
   _unitOfWork.Commit();
 }
public void DeletetblHCEType(tblHCEType objtblHCEType)
{
    _tblHCETypeRepository.Delete(objtblHCEType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCETypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCETypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCETypeRepository != null)
       {
           _tblHCETypeRepository.Dispose();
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
 ~tblHCETypeService()
 {
     Dispose();
 }
}
}
