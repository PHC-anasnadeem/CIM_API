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
public class tblOrgTypeService : ItblOrgTypeService
{
private readonly ItblOrgTypeRepository _tblOrgTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblOrgTypeService(ItblOrgTypeRepository objtblOrgTypeRepository, IUnitofWork unitOfWork)
{
 _tblOrgTypeRepository = objtblOrgTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblOrgTypeService Members
public IEnumerable<tblOrgType> GettblOrgTypes()
{
 return _tblOrgTypeRepository.GetAll();
}
public IQueryable<tblOrgType> GettblOrgTypes(Expression<Func<tblOrgType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblOrgTypeRepository.GetMany(where);
}
public tblOrgType GettblOrgTypeById(int id)
{
 return _tblOrgTypeRepository.GetById(id);
}
public void InserttblOrgType(tblOrgType objtblOrgType)
{
_tblOrgTypeRepository.Add(objtblOrgType);
_unitOfWork.Commit();
}
public void InsertBulktblOrgType(IEnumerable<tblOrgType> objtblOrgType)
{
foreach (var item in objtblOrgType)
{
 _tblOrgTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblOrgType(tblOrgType objtblOrgType)
{
   _tblOrgTypeRepository.Update(objtblOrgType);
   _unitOfWork.Commit();
 }
public void DeletetblOrgType(tblOrgType objtblOrgType)
{
    _tblOrgTypeRepository.Delete(objtblOrgType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblOrgTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblOrgTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblOrgTypeRepository != null)
       {
           _tblOrgTypeRepository.Dispose();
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
 ~tblOrgTypeService()
 {
     Dispose();
 }
}
}
