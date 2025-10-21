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
public class tblSpecialityService : ItblSpecialityService
{
private readonly ItblSpecialityRepository _tblSpecialityRepository;
private readonly IUnitofWork _unitOfWork;
public tblSpecialityService(ItblSpecialityRepository objtblSpecialityRepository, IUnitofWork unitOfWork)
{
 _tblSpecialityRepository = objtblSpecialityRepository;
 _unitOfWork = unitOfWork;
}
#region ItblSpecialityService Members
public IEnumerable<tblSpeciality> GettblSpecialitys()
{
 return _tblSpecialityRepository.GetAll();
}
public IQueryable<tblSpeciality> GettblSpecialitys(Expression<Func<tblSpeciality, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblSpecialityRepository.GetMany(where);
}
public tblSpeciality GettblSpecialityById(int id)
{
 return _tblSpecialityRepository.GetById(id);
}
public void InserttblSpeciality(tblSpeciality objtblSpeciality)
{
_tblSpecialityRepository.Add(objtblSpeciality);
_unitOfWork.Commit();
}
public void InsertBulktblSpeciality(IEnumerable<tblSpeciality> objtblSpeciality)
{
foreach (var item in objtblSpeciality)
{
 _tblSpecialityRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblSpeciality(tblSpeciality objtblSpeciality)
{
   _tblSpecialityRepository.Update(objtblSpeciality);
   _unitOfWork.Commit();
 }
public void DeletetblSpeciality(tblSpeciality objtblSpeciality)
{
    _tblSpecialityRepository.Delete(objtblSpeciality);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblSpecialityRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblSpecialityRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblSpecialityRepository != null)
       {
           _tblSpecialityRepository.Dispose();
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
 ~tblSpecialityService()
 {
     Dispose();
 }
}
}
