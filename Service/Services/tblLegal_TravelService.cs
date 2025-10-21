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
public class tblLegal_TravelService : ItblLegal_TravelService
{
private readonly ItblLegal_TravelRepository _tblLegal_TravelRepository;
private readonly IUnitofWork _unitOfWork;
public tblLegal_TravelService(ItblLegal_TravelRepository objtblLegal_TravelRepository, IUnitofWork unitOfWork)
{
 _tblLegal_TravelRepository = objtblLegal_TravelRepository;
 _unitOfWork = unitOfWork;
}
#region ItblLegal_TravelService Members
public IEnumerable<tblLegal_Travel> GettblLegal_Travels()
{
 return _tblLegal_TravelRepository.GetAll();
}
public IQueryable<tblLegal_Travel> GettblLegal_Travels(Expression<Func<tblLegal_Travel, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblLegal_TravelRepository.GetMany(where);
}
public tblLegal_Travel GettblLegal_TravelById(int id)
{
 return _tblLegal_TravelRepository.GetById(id);
}
public void InserttblLegal_Travel(tblLegal_Travel objtblLegal_Travel)
{
_tblLegal_TravelRepository.Add(objtblLegal_Travel);
_unitOfWork.Commit();
}
public void InsertBulktblLegal_Travel(IEnumerable<tblLegal_Travel> objtblLegal_Travel)
{
foreach (var item in objtblLegal_Travel)
{
 _tblLegal_TravelRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblLegal_Travel(tblLegal_Travel objtblLegal_Travel)
{
   _tblLegal_TravelRepository.Update(objtblLegal_Travel);
   _unitOfWork.Commit();
 }
public void DeletetblLegal_Travel(tblLegal_Travel objtblLegal_Travel)
{
    _tblLegal_TravelRepository.Delete(objtblLegal_Travel);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblLegal_TravelRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblLegal_TravelRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblLegal_TravelRepository != null)
       {
           _tblLegal_TravelRepository.Dispose();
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
 ~tblLegal_TravelService()
 {
     Dispose();
 }
}
}
