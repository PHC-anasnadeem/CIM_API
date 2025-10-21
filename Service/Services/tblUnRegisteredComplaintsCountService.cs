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
public class tblUnRegisteredComplaintsCountService : ItblUnRegisteredComplaintsCountService
{
private readonly ItblUnRegisteredComplaintsCountRepository _tblUnRegisteredComplaintsCountRepository;
private readonly IUnitofWork _unitOfWork;
public tblUnRegisteredComplaintsCountService(ItblUnRegisteredComplaintsCountRepository objtblUnRegisteredComplaintsCountRepository, IUnitofWork unitOfWork)
{
 _tblUnRegisteredComplaintsCountRepository = objtblUnRegisteredComplaintsCountRepository;
 _unitOfWork = unitOfWork;
}
#region ItblUnRegisteredComplaintsCountService Members
public IEnumerable<tblUnRegisteredComplaintsCount> GettblUnRegisteredComplaintsCounts()
{
 return _tblUnRegisteredComplaintsCountRepository.GetAll();
}
public IQueryable<tblUnRegisteredComplaintsCount> GettblUnRegisteredComplaintsCounts(Expression<Func<tblUnRegisteredComplaintsCount, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblUnRegisteredComplaintsCountRepository.GetMany(where);
}
public tblUnRegisteredComplaintsCount GettblUnRegisteredComplaintsCountById(int id)
{
 return _tblUnRegisteredComplaintsCountRepository.GetById(id);
}
public void InserttblUnRegisteredComplaintsCount(tblUnRegisteredComplaintsCount objtblUnRegisteredComplaintsCount)
{
_tblUnRegisteredComplaintsCountRepository.Add(objtblUnRegisteredComplaintsCount);
_unitOfWork.Commit();
}
public void InsertBulktblUnRegisteredComplaintsCount(IEnumerable<tblUnRegisteredComplaintsCount> objtblUnRegisteredComplaintsCount)
{
foreach (var item in objtblUnRegisteredComplaintsCount)
{
 _tblUnRegisteredComplaintsCountRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblUnRegisteredComplaintsCount(tblUnRegisteredComplaintsCount objtblUnRegisteredComplaintsCount)
{
   _tblUnRegisteredComplaintsCountRepository.Update(objtblUnRegisteredComplaintsCount);
   _unitOfWork.Commit();
 }
public void DeletetblUnRegisteredComplaintsCount(tblUnRegisteredComplaintsCount objtblUnRegisteredComplaintsCount)
{
    _tblUnRegisteredComplaintsCountRepository.Delete(objtblUnRegisteredComplaintsCount);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblUnRegisteredComplaintsCountRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblUnRegisteredComplaintsCountRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblUnRegisteredComplaintsCountRepository != null)
       {
           _tblUnRegisteredComplaintsCountRepository.Dispose();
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
 ~tblUnRegisteredComplaintsCountService()
 {
     Dispose();
 }
}
}
