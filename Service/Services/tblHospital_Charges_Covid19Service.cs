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
public class tblHospital_Charges_Covid19Service : ItblHospital_Charges_Covid19Service
{
private readonly ItblHospital_Charges_Covid19Repository _tblHospital_Charges_Covid19Repository;
private readonly IUnitofWork _unitOfWork;
public tblHospital_Charges_Covid19Service(ItblHospital_Charges_Covid19Repository objtblHospital_Charges_Covid19Repository, IUnitofWork unitOfWork)
{
 _tblHospital_Charges_Covid19Repository = objtblHospital_Charges_Covid19Repository;
 _unitOfWork = unitOfWork;
}
#region ItblHospital_Charges_Covid19Service Members
public IEnumerable<tblHospital_Charges_Covid19> GettblHospital_Charges_Covid19s()
{
 return _tblHospital_Charges_Covid19Repository.GetAll();
}
public IQueryable<tblHospital_Charges_Covid19> GettblHospital_Charges_Covid19s(Expression<Func<tblHospital_Charges_Covid19, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblHospital_Charges_Covid19Repository.GetMany(where);
}
public tblHospital_Charges_Covid19 GettblHospital_Charges_Covid19ById(int id)
{
 return _tblHospital_Charges_Covid19Repository.GetById(id);
}
public void InserttblHospital_Charges_Covid19(tblHospital_Charges_Covid19 objtblHospital_Charges_Covid19)
{
_tblHospital_Charges_Covid19Repository.Add(objtblHospital_Charges_Covid19);
_unitOfWork.Commit();
}
public void InsertBulktblHospital_Charges_Covid19(IEnumerable<tblHospital_Charges_Covid19> objtblHospital_Charges_Covid19)
{
foreach (var item in objtblHospital_Charges_Covid19)
{
 _tblHospital_Charges_Covid19Repository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblHospital_Charges_Covid19(tblHospital_Charges_Covid19 objtblHospital_Charges_Covid19)
{
   _tblHospital_Charges_Covid19Repository.Update(objtblHospital_Charges_Covid19);
   _unitOfWork.Commit();
 }
public void DeletetblHospital_Charges_Covid19(tblHospital_Charges_Covid19 objtblHospital_Charges_Covid19)
{
    _tblHospital_Charges_Covid19Repository.Delete(objtblHospital_Charges_Covid19);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblHospital_Charges_Covid19Repository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblHospital_Charges_Covid19Repository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblHospital_Charges_Covid19Repository != null)
       {
           _tblHospital_Charges_Covid19Repository.Dispose();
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
 ~tblHospital_Charges_Covid19Service()
 {
     Dispose();
 }
}
}
