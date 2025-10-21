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
public class HCEFileReceivedCountService : IHCEFileReceivedCountService
{
private readonly IHCEFileReceivedCountRepository _HCEFileReceivedCountRepository;
private readonly IUnitofWork _unitOfWork;
public HCEFileReceivedCountService(IHCEFileReceivedCountRepository objHCEFileReceivedCountRepository, IUnitofWork unitOfWork)
{
 _HCEFileReceivedCountRepository = objHCEFileReceivedCountRepository;
 _unitOfWork = unitOfWork;
}
#region IHCEFileReceivedCountService Members
public IEnumerable<HCEFileReceivedCount> GetHCEFileReceivedCounts()
{
 return _HCEFileReceivedCountRepository.GetAll();
}
public IQueryable<HCEFileReceivedCount> GetHCEFileReceivedCounts(Expression<Func<HCEFileReceivedCount, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _HCEFileReceivedCountRepository.GetMany(where);
}
public HCEFileReceivedCount GetHCEFileReceivedCountById(int id)
{
 return _HCEFileReceivedCountRepository.GetById(id);
}
public void InsertHCEFileReceivedCount(HCEFileReceivedCount objHCEFileReceivedCount)
{
_HCEFileReceivedCountRepository.Add(objHCEFileReceivedCount);
_unitOfWork.Commit();
}
public void InsertBulkHCEFileReceivedCount(IEnumerable<HCEFileReceivedCount> objHCEFileReceivedCount)
{
foreach (var item in objHCEFileReceivedCount)
{
 _HCEFileReceivedCountRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateHCEFileReceivedCount(HCEFileReceivedCount objHCEFileReceivedCount)
{
   _HCEFileReceivedCountRepository.Update(objHCEFileReceivedCount);
   _unitOfWork.Commit();
 }
public void DeleteHCEFileReceivedCount(HCEFileReceivedCount objHCEFileReceivedCount)
{
    _HCEFileReceivedCountRepository.Delete(objHCEFileReceivedCount);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _HCEFileReceivedCountRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _HCEFileReceivedCountRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_HCEFileReceivedCountRepository != null)
       {
           _HCEFileReceivedCountRepository.Dispose();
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
 ~HCEFileReceivedCountService()
 {
     Dispose();
 }
}
}
