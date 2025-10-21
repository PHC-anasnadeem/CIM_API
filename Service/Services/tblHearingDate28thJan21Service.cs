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
public class tblHearingDate28thJan21Service : ItblHearingDate28thJan21Service
{
private readonly ItblHearingDate28thJan21Repository _tblHearingDate28thJan21Repository;
private readonly IUnitofWork _unitOfWork;
public tblHearingDate28thJan21Service(ItblHearingDate28thJan21Repository objtblHearingDate28thJan21Repository, IUnitofWork unitOfWork)
{
 _tblHearingDate28thJan21Repository = objtblHearingDate28thJan21Repository;
 _unitOfWork = unitOfWork;
}
#region ItblHearingDate28thJan21Service Members
public IEnumerable<tblHearingDate28thJan21> GettblHearingDate28thJan21s()
{
 return _tblHearingDate28thJan21Repository.GetAll();
}
public IQueryable<tblHearingDate28thJan21> GettblHearingDate28thJan21s(Expression<Func<tblHearingDate28thJan21, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHearingDate28thJan21Repository.GetMany(where);
}
public tblHearingDate28thJan21 GettblHearingDate28thJan21ById(int id)
{
 return _tblHearingDate28thJan21Repository.GetById(id);
}
public void InserttblHearingDate28thJan21(tblHearingDate28thJan21 objtblHearingDate28thJan21)
{
_tblHearingDate28thJan21Repository.Add(objtblHearingDate28thJan21);
_unitOfWork.Commit();
}
public void InsertBulktblHearingDate28thJan21(IEnumerable<tblHearingDate28thJan21> objtblHearingDate28thJan21)
{
foreach (var item in objtblHearingDate28thJan21)
{
 _tblHearingDate28thJan21Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHearingDate28thJan21(tblHearingDate28thJan21 objtblHearingDate28thJan21)
{
   _tblHearingDate28thJan21Repository.Update(objtblHearingDate28thJan21);
   _unitOfWork.Commit();
 }
public void DeletetblHearingDate28thJan21(tblHearingDate28thJan21 objtblHearingDate28thJan21)
{
    _tblHearingDate28thJan21Repository.Delete(objtblHearingDate28thJan21);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHearingDate28thJan21Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHearingDate28thJan21Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHearingDate28thJan21Repository != null)
       {
           _tblHearingDate28thJan21Repository.Dispose();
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
 ~tblHearingDate28thJan21Service()
 {
     Dispose();
 }
}
}
