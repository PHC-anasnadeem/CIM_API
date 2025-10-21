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
public class VerifiedfromFinance_oldService : IVerifiedfromFinance_oldService
{
private readonly IVerifiedfromFinance_oldRepository _VerifiedfromFinance_oldRepository;
private readonly IUnitofWork _unitOfWork;
public VerifiedfromFinance_oldService(IVerifiedfromFinance_oldRepository objVerifiedfromFinance_oldRepository, IUnitofWork unitOfWork)
{
 _VerifiedfromFinance_oldRepository = objVerifiedfromFinance_oldRepository;
 _unitOfWork = unitOfWork;
}
#region IVerifiedfromFinance_oldService Members
public IEnumerable<VerifiedfromFinance_old> GetVerifiedfromFinance_olds()
{
 return _VerifiedfromFinance_oldRepository.GetAll();
}
public IQueryable<VerifiedfromFinance_old> GetVerifiedfromFinance_olds(Expression<Func<VerifiedfromFinance_old, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _VerifiedfromFinance_oldRepository.GetMany(where);
}
public VerifiedfromFinance_old GetVerifiedfromFinance_oldById(int id)
{
 return _VerifiedfromFinance_oldRepository.GetById(id);
}
public void InsertVerifiedfromFinance_old(VerifiedfromFinance_old objVerifiedfromFinance_old)
{
_VerifiedfromFinance_oldRepository.Add(objVerifiedfromFinance_old);
_unitOfWork.Commit();
}
public void InsertBulkVerifiedfromFinance_old(IEnumerable<VerifiedfromFinance_old> objVerifiedfromFinance_old)
{
foreach (var item in objVerifiedfromFinance_old)
{
 _VerifiedfromFinance_oldRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateVerifiedfromFinance_old(VerifiedfromFinance_old objVerifiedfromFinance_old)
{
   _VerifiedfromFinance_oldRepository.Update(objVerifiedfromFinance_old);
   _unitOfWork.Commit();
 }
public void DeleteVerifiedfromFinance_old(VerifiedfromFinance_old objVerifiedfromFinance_old)
{
    _VerifiedfromFinance_oldRepository.Delete(objVerifiedfromFinance_old);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _VerifiedfromFinance_oldRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _VerifiedfromFinance_oldRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_VerifiedfromFinance_oldRepository != null)
       {
           _VerifiedfromFinance_oldRepository.Dispose();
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
 ~VerifiedfromFinance_oldService()
 {
     Dispose();
 }
}
}
