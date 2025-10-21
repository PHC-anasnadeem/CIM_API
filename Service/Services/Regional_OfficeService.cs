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
public class Regional_OfficeService : IRegional_OfficeService
{
private readonly IRegional_OfficeRepository _Regional_OfficeRepository;
private readonly IUnitofWork _unitOfWork;
public Regional_OfficeService(IRegional_OfficeRepository objRegional_OfficeRepository, IUnitofWork unitOfWork)
{
 _Regional_OfficeRepository = objRegional_OfficeRepository;
 _unitOfWork = unitOfWork;
}
#region IRegional_OfficeService Members
public IEnumerable<Regional_Office> GetRegional_Offices()
{
 return _Regional_OfficeRepository.GetAll();
}
public IQueryable<Regional_Office> GetRegional_Offices(Expression<Func<Regional_Office, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _Regional_OfficeRepository.GetMany(where);
}
public Regional_Office GetRegional_OfficeById(int id)
{
 return _Regional_OfficeRepository.GetById(id);
}
public void InsertRegional_Office(Regional_Office objRegional_Office)
{
_Regional_OfficeRepository.Add(objRegional_Office);
_unitOfWork.Commit();
}
public void InsertBulkRegional_Office(IEnumerable<Regional_Office> objRegional_Office)
{
foreach (var item in objRegional_Office)
{
 _Regional_OfficeRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdateRegional_Office(Regional_Office objRegional_Office)
{
   _Regional_OfficeRepository.Update(objRegional_Office);
   _unitOfWork.Commit();
 }
public void DeleteRegional_Office(Regional_Office objRegional_Office)
{
    _Regional_OfficeRepository.Delete(objRegional_Office);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _Regional_OfficeRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _Regional_OfficeRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_Regional_OfficeRepository != null)
       {
           _Regional_OfficeRepository.Dispose();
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
 ~Regional_OfficeService()
 {
     Dispose();
 }
}
}
