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
public class ExecutiveManagementService : IExecutiveManagementService
{
private readonly IExecutiveManagementRepository _ExecutiveManagementRepository;
private readonly IUnitofWork _unitOfWork;
public ExecutiveManagementService(IExecutiveManagementRepository objExecutiveManagementRepository, IUnitofWork unitOfWork)
{
 _ExecutiveManagementRepository = objExecutiveManagementRepository;
 _unitOfWork = unitOfWork;
}
#region IExecutiveManagementService Members
public IEnumerable<ExecutiveManagement> GetExecutiveManagements()
{
 return _ExecutiveManagementRepository.GetAll();
}
public IQueryable<ExecutiveManagement> GetExecutiveManagements(Expression<Func<ExecutiveManagement, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _ExecutiveManagementRepository.GetMany(where);
}
public ExecutiveManagement GetExecutiveManagementById(int id)
{
 return _ExecutiveManagementRepository.GetById(id);
}
public void InsertExecutiveManagement(ExecutiveManagement objExecutiveManagement)
{
_ExecutiveManagementRepository.Add(objExecutiveManagement);
_unitOfWork.Commit();
}
public void InsertBulkExecutiveManagement(IEnumerable<ExecutiveManagement> objExecutiveManagement)
{
foreach (var item in objExecutiveManagement)
{
 _ExecutiveManagementRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateExecutiveManagement(ExecutiveManagement objExecutiveManagement)
{
   _ExecutiveManagementRepository.Update(objExecutiveManagement);
   _unitOfWork.Commit();
 }
public void DeleteExecutiveManagement(ExecutiveManagement objExecutiveManagement)
{
    _ExecutiveManagementRepository.Delete(objExecutiveManagement);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _ExecutiveManagementRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _ExecutiveManagementRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_ExecutiveManagementRepository != null)
       {
           _ExecutiveManagementRepository.Dispose();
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
 ~ExecutiveManagementService()
 {
     Dispose();
 }
}
}
