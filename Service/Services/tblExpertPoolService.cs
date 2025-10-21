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
public class tblExpertPoolService : ItblExpertPoolService
{
private readonly ItblExpertPoolRepository _tblExpertPoolRepository;
private readonly IUnitofWork _unitOfWork;
public tblExpertPoolService(ItblExpertPoolRepository objtblExpertPoolRepository, IUnitofWork unitOfWork)
{
 _tblExpertPoolRepository = objtblExpertPoolRepository;
 _unitOfWork = unitOfWork;
}
#region ItblExpertPoolService Members
public IEnumerable<tblExpertPool> GettblExpertPools()
{
 return _tblExpertPoolRepository.GetAll();
}
public IQueryable<tblExpertPool> GettblExpertPools(Expression<Func<tblExpertPool, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblExpertPoolRepository.GetMany(where);
}
public tblExpertPool GettblExpertPoolById(int id)
{
 return _tblExpertPoolRepository.GetById(id);
}
public void InserttblExpertPool(tblExpertPool objtblExpertPool)
{
_tblExpertPoolRepository.Add(objtblExpertPool);
_unitOfWork.Commit();
}
public void InsertBulktblExpertPool(IEnumerable<tblExpertPool> objtblExpertPool)
{
foreach (var item in objtblExpertPool)
{
 _tblExpertPoolRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblExpertPool(tblExpertPool objtblExpertPool)
{
   _tblExpertPoolRepository.Update(objtblExpertPool);
   _unitOfWork.Commit();
 }
public void DeletetblExpertPool(tblExpertPool objtblExpertPool)
{
    _tblExpertPoolRepository.Delete(objtblExpertPool);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblExpertPoolRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblExpertPoolRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblExpertPoolRepository != null)
       {
           _tblExpertPoolRepository.Dispose();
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
 ~tblExpertPoolService()
 {
     Dispose();
 }
}
}
