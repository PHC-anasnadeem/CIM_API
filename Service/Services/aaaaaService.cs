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
public class aaaaaService : IaaaaaService
{
private readonly IaaaaaRepository _aaaaaRepository;
private readonly IUnitofWork _unitOfWork;
public aaaaaService(IaaaaaRepository objaaaaaRepository, IUnitofWork unitOfWork)
{
 _aaaaaRepository = objaaaaaRepository;
 _unitOfWork = unitOfWork;
}
#region IaaaaaService Members
public IEnumerable<aaaaa> Getaaaaas()
{
 return _aaaaaRepository.GetAll();
}
public IQueryable<aaaaa> Getaaaaas(Expression<Func<aaaaa, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _aaaaaRepository.GetMany(where);
}
public aaaaa GetaaaaaById(int id)
{
 return _aaaaaRepository.GetById(id);
}
public void Insertaaaaa(aaaaa objaaaaa)
{
_aaaaaRepository.Add(objaaaaa);
_unitOfWork.Commit();
}
public void InsertBulkaaaaa(IEnumerable<aaaaa> objaaaaa)
{
foreach (var item in objaaaaa)
{
 _aaaaaRepository.Add(item);
}
_unitOfWork.Commit();
}
public void Updateaaaaa(aaaaa objaaaaa)
{
   _aaaaaRepository.Update(objaaaaa);
   _unitOfWork.Commit();
 }
public void Deleteaaaaa(aaaaa objaaaaa)
{
    _aaaaaRepository.Delete(objaaaaa);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _aaaaaRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _aaaaaRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_aaaaaRepository != null)
       {
           _aaaaaRepository.Dispose();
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
 ~aaaaaService()
 {
     Dispose();
 }
}
}
