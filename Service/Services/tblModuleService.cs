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
public class tblModuleService : ItblModuleService
{
private readonly ItblModuleRepository _tblModuleRepository;
private readonly IUnitofWork _unitOfWork;
public tblModuleService(ItblModuleRepository objtblModuleRepository, IUnitofWork unitOfWork)
{
 _tblModuleRepository = objtblModuleRepository;
 _unitOfWork = unitOfWork;
}
#region ItblModuleService Members
public IEnumerable<tblModule> GettblModules()
{
 return _tblModuleRepository.GetAll();
}
public IQueryable<tblModule> GettblModules(Expression<Func<tblModule, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblModuleRepository.GetMany(where);
}
public tblModule GettblModuleById(int id)
{
 return _tblModuleRepository.GetById(id);
}
public void InserttblModule(tblModule objtblModule)
{
_tblModuleRepository.Add(objtblModule);
_unitOfWork.Commit();
}
public void InsertBulktblModule(IEnumerable<tblModule> objtblModule)
{
foreach (var item in objtblModule)
{
 _tblModuleRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblModule(tblModule objtblModule)
{
   _tblModuleRepository.Update(objtblModule);
   _unitOfWork.Commit();
 }
public void DeletetblModule(tblModule objtblModule)
{
    _tblModuleRepository.Delete(objtblModule);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblModuleRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblModuleRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblModuleRepository != null)
       {
           _tblModuleRepository.Dispose();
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
 ~tblModuleService()
 {
     Dispose();
 }
}
}
