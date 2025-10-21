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
public class tblQuackActionTypeService : ItblQuackActionTypeService
{
private readonly ItblQuackActionTypeRepository _tblQuackActionTypeRepository;
private readonly IUnitofWork _unitOfWork;
public tblQuackActionTypeService(ItblQuackActionTypeRepository objtblQuackActionTypeRepository, IUnitofWork unitOfWork)
{
 _tblQuackActionTypeRepository = objtblQuackActionTypeRepository;
 _unitOfWork = unitOfWork;
}
#region ItblQuackActionTypeService Members
public IEnumerable<tblQuackActionType> GettblQuackActionTypes()
{
 return _tblQuackActionTypeRepository.GetAll();
}
public IQueryable<tblQuackActionType> GettblQuackActionTypes(Expression<Func<tblQuackActionType, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblQuackActionTypeRepository.GetMany(where);
}
public tblQuackActionType GettblQuackActionTypeById(int id)
{
 return _tblQuackActionTypeRepository.GetById(id);
}
public void InserttblQuackActionType(tblQuackActionType objtblQuackActionType)
{
_tblQuackActionTypeRepository.Add(objtblQuackActionType);
_unitOfWork.Commit();
}
public void InsertBulktblQuackActionType(IEnumerable<tblQuackActionType> objtblQuackActionType)
{
foreach (var item in objtblQuackActionType)
{
 _tblQuackActionTypeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblQuackActionType(tblQuackActionType objtblQuackActionType)
{
   _tblQuackActionTypeRepository.Update(objtblQuackActionType);
   _unitOfWork.Commit();
 }
public void DeletetblQuackActionType(tblQuackActionType objtblQuackActionType)
{
    _tblQuackActionTypeRepository.Delete(objtblQuackActionType);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblQuackActionTypeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblQuackActionTypeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblQuackActionTypeRepository != null)
       {
           _tblQuackActionTypeRepository.Dispose();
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
 ~tblQuackActionTypeService()
 {
     Dispose();
 }
}
}
