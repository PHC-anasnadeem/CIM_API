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
public class tblCosting_Pricing_PrivateHCEService : ItblCosting_Pricing_PrivateHCEService
{
private readonly ItblCosting_Pricing_PrivateHCERepository _tblCosting_Pricing_PrivateHCERepository;
private readonly IUnitofWork _unitOfWork;
public tblCosting_Pricing_PrivateHCEService(ItblCosting_Pricing_PrivateHCERepository objtblCosting_Pricing_PrivateHCERepository, IUnitofWork unitOfWork)
{
 _tblCosting_Pricing_PrivateHCERepository = objtblCosting_Pricing_PrivateHCERepository;
 _unitOfWork = unitOfWork;
}
#region ItblCosting_Pricing_PrivateHCEService Members
public IEnumerable<tblCosting_Pricing_PrivateHCE> GettblCosting_Pricing_PrivateHCEs()
{
 return _tblCosting_Pricing_PrivateHCERepository.GetAll();
}
public IQueryable<tblCosting_Pricing_PrivateHCE> GettblCosting_Pricing_PrivateHCEs(Expression<Func<tblCosting_Pricing_PrivateHCE, bool>> where)
{
if (@where == null) throw new ArgumentException("where");
return _tblCosting_Pricing_PrivateHCERepository.GetMany(where);
}
public tblCosting_Pricing_PrivateHCE GettblCosting_Pricing_PrivateHCEById(int id)
{
 return _tblCosting_Pricing_PrivateHCERepository.GetById(id);
}
public void InserttblCosting_Pricing_PrivateHCE(tblCosting_Pricing_PrivateHCE objtblCosting_Pricing_PrivateHCE)
{
_tblCosting_Pricing_PrivateHCERepository.Add(objtblCosting_Pricing_PrivateHCE);
_unitOfWork.Commit();
}
public void InsertBulktblCosting_Pricing_PrivateHCE(IEnumerable<tblCosting_Pricing_PrivateHCE> objtblCosting_Pricing_PrivateHCE)
{
foreach (var item in objtblCosting_Pricing_PrivateHCE)
{
 _tblCosting_Pricing_PrivateHCERepository.Add(item);
}
_unitOfWork.Commit();
}
public void UpdatetblCosting_Pricing_PrivateHCE(tblCosting_Pricing_PrivateHCE objtblCosting_Pricing_PrivateHCE)
{
   _tblCosting_Pricing_PrivateHCERepository.Update(objtblCosting_Pricing_PrivateHCE);
   _unitOfWork.Commit();
 }
public void DeletetblCosting_Pricing_PrivateHCE(tblCosting_Pricing_PrivateHCE objtblCosting_Pricing_PrivateHCE)
{
    _tblCosting_Pricing_PrivateHCERepository.Delete(objtblCosting_Pricing_PrivateHCE);
    _unitOfWork.Commit();
}
public DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1)
{
    return _tblCosting_Pricing_PrivateHCERepository.ExcuteSp(query, Parameters, dataTableCount);
}
 public dynamic ExecuteScalar(string query, SqlParameter[] Parameters)
 {
    return _tblCosting_Pricing_PrivateHCERepository.ExecuteScalar(query, Parameters);
}
#endregion
public virtual void Dispose(bool disposing)
{
   if (disposing)
   {
       if (_tblCosting_Pricing_PrivateHCERepository != null)
       {
           _tblCosting_Pricing_PrivateHCERepository.Dispose();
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
 ~tblCosting_Pricing_PrivateHCEService()
 {
     Dispose();
 }
}
}
