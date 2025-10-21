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
public class TestByAsimService : ITestByAsimService
{
private readonly ITestByAsimRepository _TestByAsimRepository;
private readonly IUnitofWork _unitOfWork;
public TestByAsimService(ITestByAsimRepository objTestByAsimRepository, IUnitofWork unitOfWork)
{
 _TestByAsimRepository = objTestByAsimRepository;
 _unitOfWork = unitOfWork;
}
#region ITestByAsimService Members
public IEnumerable<TestByAsim> GetTestByAsims()
{
 return _TestByAsimRepository.GetAll();
}
public IQueryable<TestByAsim> GetTestByAsims(Expression<Func<TestByAsim, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _TestByAsimRepository.GetMany(where);
}
public TestByAsim GetTestByAsimById(int id)
{
 return _TestByAsimRepository.GetById(id);
}
public void InsertTestByAsim(TestByAsim objTestByAsim)
{
_TestByAsimRepository.Add(objTestByAsim);
_unitOfWork.Commit();
}
public void InsertBulkTestByAsim(IEnumerable<TestByAsim> objTestByAsim)
{
foreach (var item in objTestByAsim)
{
 _TestByAsimRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateTestByAsim(TestByAsim objTestByAsim)
{
   _TestByAsimRepository.Update(objTestByAsim);
   _unitOfWork.Commit();
 }
public void DeleteTestByAsim(TestByAsim objTestByAsim)
{
    _TestByAsimRepository.Delete(objTestByAsim);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _TestByAsimRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _TestByAsimRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_TestByAsimRepository != null)
       {
           _TestByAsimRepository.Dispose();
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
 ~TestByAsimService()
 {
     Dispose();
 }
}
}
