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
public class tblHce_OffsiteService : ItblHce_OffsiteService
{
private readonly ItblHce_OffsiteRepository _tblHce_OffsiteRepository;
private readonly IUnitofWork _unitOfWork;
public tblHce_OffsiteService(ItblHce_OffsiteRepository objtblHce_OffsiteRepository, IUnitofWork unitOfWork)
{
 _tblHce_OffsiteRepository = objtblHce_OffsiteRepository;
 _unitOfWork = unitOfWork;
}
#region ItblHce_OffsiteService Members
public IEnumerable<tblHce_Offsite> GettblHce_Offsites()
{
 return _tblHce_OffsiteRepository.GetAll();
}
public IQueryable<tblHce_Offsite> GettblHce_Offsites(Expression<Func<tblHce_Offsite, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHce_OffsiteRepository.GetMany(where);
}
public tblHce_Offsite GettblHce_OffsiteById(int id)
{
 return _tblHce_OffsiteRepository.GetById(id);
}
public void InserttblHce_Offsite(tblHce_Offsite objtblHce_Offsite)
{
_tblHce_OffsiteRepository.Add(objtblHce_Offsite);
_unitOfWork.Commit();
}
public void InsertBulktblHce_Offsite(IEnumerable<tblHce_Offsite> objtblHce_Offsite)
{
foreach (var item in objtblHce_Offsite)
{
 _tblHce_OffsiteRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHce_Offsite(tblHce_Offsite objtblHce_Offsite)
{
   _tblHce_OffsiteRepository.Update(objtblHce_Offsite);
   _unitOfWork.Commit();
 }
public void DeletetblHce_Offsite(tblHce_Offsite objtblHce_Offsite)
{
    _tblHce_OffsiteRepository.Delete(objtblHce_Offsite);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHce_OffsiteRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHce_OffsiteRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHce_OffsiteRepository != null)
       {
           _tblHce_OffsiteRepository.Dispose();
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
 ~tblHce_OffsiteService()
 {
     Dispose();
 }
}
}
