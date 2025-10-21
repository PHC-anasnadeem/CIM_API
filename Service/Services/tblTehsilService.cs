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
public class tblTehsilService : ItblTehsilService
{
private readonly ItblTehsilRepository _tblTehsilRepository;
private readonly IUnitofWork _unitOfWork;
public tblTehsilService(ItblTehsilRepository objtblTehsilRepository, IUnitofWork unitOfWork)
{
 _tblTehsilRepository = objtblTehsilRepository;
 _unitOfWork = unitOfWork;
}
#region ItblTehsilService Members
public IEnumerable<tblTehsil> GettblTehsils()
{
 return _tblTehsilRepository.GetAll();
}
public IQueryable<tblTehsil> GettblTehsils(Expression<Func<tblTehsil, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblTehsilRepository.GetMany(where);
}
public tblTehsil GettblTehsilById(int id)
{
 return _tblTehsilRepository.GetById(id);
}
public void InserttblTehsil(tblTehsil objtblTehsil)
{
_tblTehsilRepository.Add(objtblTehsil);
_unitOfWork.Commit();
}
public void InsertBulktblTehsil(IEnumerable<tblTehsil> objtblTehsil)
{
foreach (var item in objtblTehsil)
{
 _tblTehsilRepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblTehsil(tblTehsil objtblTehsil)
{
   _tblTehsilRepository.Update(objtblTehsil);
   _unitOfWork.Commit();
 }
public void DeletetblTehsil(tblTehsil objtblTehsil)
{
    _tblTehsilRepository.Delete(objtblTehsil);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblTehsilRepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblTehsilRepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblTehsilRepository != null)
       {
           _tblTehsilRepository.Dispose();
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
 ~tblTehsilService()
 {
     Dispose();
 }
}
}
