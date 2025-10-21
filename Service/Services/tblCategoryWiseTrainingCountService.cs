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
public class tblCategoryWiseTrainingCountService : ItblCategoryWiseTrainingCountService
{
private readonly ItblCategoryWiseTrainingCountRepository _tblCategoryWiseTrainingCountRepository;
private readonly IUnitofWork _unitOfWork;
public tblCategoryWiseTrainingCountService(ItblCategoryWiseTrainingCountRepository objtblCategoryWiseTrainingCountRepository, IUnitofWork unitOfWork)
{
 _tblCategoryWiseTrainingCountRepository = objtblCategoryWiseTrainingCountRepository;
 _unitOfWork = unitOfWork;
}
#region ItblCategoryWiseTrainingCountService Members
public IEnumerable<tblCategoryWiseTrainingCount> GettblCategoryWiseTrainingCounts()
{
 return _tblCategoryWiseTrainingCountRepository.GetAll();
}
public IQueryable<tblCategoryWiseTrainingCount> GettblCategoryWiseTrainingCounts(Expression<Func<tblCategoryWiseTrainingCount, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCategoryWiseTrainingCountRepository.GetMany(where);
}
public tblCategoryWiseTrainingCount GettblCategoryWiseTrainingCountById(int id)
{
 return _tblCategoryWiseTrainingCountRepository.GetById(id);
}
public void InserttblCategoryWiseTrainingCount(tblCategoryWiseTrainingCount objtblCategoryWiseTrainingCount)
{
_tblCategoryWiseTrainingCountRepository.Add(objtblCategoryWiseTrainingCount);
_unitOfWork.Commit();
}
public void InsertBulktblCategoryWiseTrainingCount(IEnumerable<tblCategoryWiseTrainingCount> objtblCategoryWiseTrainingCount)
{
foreach (var item in objtblCategoryWiseTrainingCount)
{
 _tblCategoryWiseTrainingCountRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCategoryWiseTrainingCount(tblCategoryWiseTrainingCount objtblCategoryWiseTrainingCount)
{
   _tblCategoryWiseTrainingCountRepository.Update(objtblCategoryWiseTrainingCount);
   _unitOfWork.Commit();
 }
public void DeletetblCategoryWiseTrainingCount(tblCategoryWiseTrainingCount objtblCategoryWiseTrainingCount)
{
    _tblCategoryWiseTrainingCountRepository.Delete(objtblCategoryWiseTrainingCount);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCategoryWiseTrainingCountRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCategoryWiseTrainingCountRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCategoryWiseTrainingCountRepository != null)
       {
           _tblCategoryWiseTrainingCountRepository.Dispose();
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
 ~tblCategoryWiseTrainingCountService()
 {
     Dispose();
 }
}
}
