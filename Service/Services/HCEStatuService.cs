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
public class HCEStatuService : IHCEStatuService
{
private readonly IHCEStatuRepository _HCEStatuRepository;
private readonly IUnitofWork _unitOfWork;
public HCEStatuService(IHCEStatuRepository objHCEStatuRepository, IUnitofWork unitOfWork)
{
 _HCEStatuRepository = objHCEStatuRepository;
 _unitOfWork = unitOfWork;
}
#region IHCEStatuService Members
public IEnumerable<HCEStatu> GetHCEStatus()
{
 return _HCEStatuRepository.GetAll();
}
public IQueryable<HCEStatu> GetHCEStatus(Expression<Func<HCEStatu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _HCEStatuRepository.GetMany(where);
}
public HCEStatu GetHCEStatuById(int id)
{
 return _HCEStatuRepository.GetById(id);
}
public void InsertHCEStatu(HCEStatu objHCEStatu)
{
_HCEStatuRepository.Add(objHCEStatu);
_unitOfWork.Commit();
}
public void InsertBulkHCEStatu(IEnumerable<HCEStatu> objHCEStatu)
{
foreach (var item in objHCEStatu)
{
 _HCEStatuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateHCEStatu(HCEStatu objHCEStatu)
{
   _HCEStatuRepository.Update(objHCEStatu);
   _unitOfWork.Commit();
 }
public void DeleteHCEStatu(HCEStatu objHCEStatu)
{
    _HCEStatuRepository.Delete(objHCEStatu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _HCEStatuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _HCEStatuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_HCEStatuRepository != null)
       {
           _HCEStatuRepository.Dispose();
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
 ~HCEStatuService()
 {
     Dispose();
 }
}
}
