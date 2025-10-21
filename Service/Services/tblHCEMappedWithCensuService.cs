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
public class tblHCEMappedWithCensuService : ItblHCEMappedWithCensuService
{
private readonly ItblHCEMappedWithCensuRepository _tblHCEMappedWithCensuRepository;
private readonly IUnitofWork _unitOfWork;
public tblHCEMappedWithCensuService(ItblHCEMappedWithCensuRepository objtblHCEMappedWithCensuRepository, IUnitofWork unitOfWork)
{
 _tblHCEMappedWithCensuRepository = objtblHCEMappedWithCensuRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHCEMappedWithCensuService Members
public IEnumerable<tblHCEMappedWithCensu> GettblHCEMappedWithCensus()
{
 return _tblHCEMappedWithCensuRepository.GetAll();
}
public IQueryable<tblHCEMappedWithCensu> GettblHCEMappedWithCensus(Expression<Func<tblHCEMappedWithCensu, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHCEMappedWithCensuRepository.GetMany(where);
}
public tblHCEMappedWithCensu GettblHCEMappedWithCensuById(int id)
{
 return _tblHCEMappedWithCensuRepository.GetById(id);
}
public void InserttblHCEMappedWithCensu(tblHCEMappedWithCensu objtblHCEMappedWithCensu)
{
_tblHCEMappedWithCensuRepository.Add(objtblHCEMappedWithCensu);
_unitOfWork.Commit();
}
public void InsertBulktblHCEMappedWithCensu(IEnumerable<tblHCEMappedWithCensu> objtblHCEMappedWithCensu)
{
foreach (var item in objtblHCEMappedWithCensu)
{
 _tblHCEMappedWithCensuRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHCEMappedWithCensu(tblHCEMappedWithCensu objtblHCEMappedWithCensu)
{
   _tblHCEMappedWithCensuRepository.Update(objtblHCEMappedWithCensu);
   _unitOfWork.Commit();
 }
public void DeletetblHCEMappedWithCensu(tblHCEMappedWithCensu objtblHCEMappedWithCensu)
{
    _tblHCEMappedWithCensuRepository.Delete(objtblHCEMappedWithCensu);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHCEMappedWithCensuRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHCEMappedWithCensuRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHCEMappedWithCensuRepository != null)
       {
           _tblHCEMappedWithCensuRepository.Dispose();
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
 ~tblHCEMappedWithCensuService()
 {
     Dispose();
 }
}
}
