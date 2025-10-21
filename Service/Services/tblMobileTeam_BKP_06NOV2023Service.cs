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
public class tblMobileTeam_BKP_06NOV2023Service : ItblMobileTeam_BKP_06NOV2023Service
{
private readonly ItblMobileTeam_BKP_06NOV2023Repository _tblMobileTeam_BKP_06NOV2023Repository;
private readonly IUnitofWork _unitOfWork;
public tblMobileTeam_BKP_06NOV2023Service(ItblMobileTeam_BKP_06NOV2023Repository objtblMobileTeam_BKP_06NOV2023Repository, IUnitofWork unitOfWork)
{
 _tblMobileTeam_BKP_06NOV2023Repository = objtblMobileTeam_BKP_06NOV2023Repository;
 _unitOfWork = unitOfWork;
}
#region ItblMobileTeam_BKP_06NOV2023Service Members
public IEnumerable<tblMobileTeam_BKP_06NOV2023> GettblMobileTeam_BKP_06NOV2023s()
{
 return _tblMobileTeam_BKP_06NOV2023Repository.GetAll();
}
public IQueryable<tblMobileTeam_BKP_06NOV2023> GettblMobileTeam_BKP_06NOV2023s(Expression<Func<tblMobileTeam_BKP_06NOV2023, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblMobileTeam_BKP_06NOV2023Repository.GetMany(where);
}
public tblMobileTeam_BKP_06NOV2023 GettblMobileTeam_BKP_06NOV2023ById(int id)
{
 return _tblMobileTeam_BKP_06NOV2023Repository.GetById(id);
}
public void InserttblMobileTeam_BKP_06NOV2023(tblMobileTeam_BKP_06NOV2023 objtblMobileTeam_BKP_06NOV2023)
{
_tblMobileTeam_BKP_06NOV2023Repository.Add(objtblMobileTeam_BKP_06NOV2023);
_unitOfWork.Commit();
}
public void InsertBulktblMobileTeam_BKP_06NOV2023(IEnumerable<tblMobileTeam_BKP_06NOV2023> objtblMobileTeam_BKP_06NOV2023)
{
foreach (var item in objtblMobileTeam_BKP_06NOV2023)
{
 _tblMobileTeam_BKP_06NOV2023Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblMobileTeam_BKP_06NOV2023(tblMobileTeam_BKP_06NOV2023 objtblMobileTeam_BKP_06NOV2023)
{
   _tblMobileTeam_BKP_06NOV2023Repository.Update(objtblMobileTeam_BKP_06NOV2023);
   _unitOfWork.Commit();
 }
public void DeletetblMobileTeam_BKP_06NOV2023(tblMobileTeam_BKP_06NOV2023 objtblMobileTeam_BKP_06NOV2023)
{
    _tblMobileTeam_BKP_06NOV2023Repository.Delete(objtblMobileTeam_BKP_06NOV2023);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblMobileTeam_BKP_06NOV2023Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblMobileTeam_BKP_06NOV2023Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblMobileTeam_BKP_06NOV2023Repository != null)
       {
           _tblMobileTeam_BKP_06NOV2023Repository.Dispose();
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
 ~tblMobileTeam_BKP_06NOV2023Service()
 {
     Dispose();
 }
}
}
