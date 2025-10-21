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
public class tblVenueService : ItblVenueService
{
private readonly ItblVenueRepository _tblVenueRepository;
private readonly IUnitofWork _unitOfWork;
public tblVenueService(ItblVenueRepository objtblVenueRepository, IUnitofWork unitOfWork)
{
 _tblVenueRepository = objtblVenueRepository;
 _unitOfWork = unitOfWork;
}
#region ItblVenueService Members
public IEnumerable<tblVenue> GettblVenues()
{
 return _tblVenueRepository.GetAll();
}
public IQueryable<tblVenue> GettblVenues(Expression<Func<tblVenue, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblVenueRepository.GetMany(where);
}
public tblVenue GettblVenueById(int id)
{
 return _tblVenueRepository.GetById(id);
}
public void InserttblVenue(tblVenue objtblVenue)
{
_tblVenueRepository.Add(objtblVenue);
_unitOfWork.Commit();
}
public void InsertBulktblVenue(IEnumerable<tblVenue> objtblVenue)
{
foreach (var item in objtblVenue)
{
 _tblVenueRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblVenue(tblVenue objtblVenue)
{
   _tblVenueRepository.Update(objtblVenue);
   _unitOfWork.Commit();
 }
public void DeletetblVenue(tblVenue objtblVenue)
{
    _tblVenueRepository.Delete(objtblVenue);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblVenueRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblVenueRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblVenueRepository != null)
       {
           _tblVenueRepository.Dispose();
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
 ~tblVenueService()
 {
     Dispose();
 }
}
}
