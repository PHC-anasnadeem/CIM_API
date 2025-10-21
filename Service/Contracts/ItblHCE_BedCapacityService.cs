using System;
using System.Collections.Generic;
using DataAccess.BLL;
using System.Collections;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Linq.Expressions;
using System.Linq;
namespace Service.Contracts
{
public interface ItblHCE_BedCapacityService : IDisposable
{
 IEnumerable<tblHCE_BedCapacity> GettblHCE_BedCapacitys();
IQueryable<tblHCE_BedCapacity> GettblHCE_BedCapacitys(Expression<Func<tblHCE_BedCapacity, bool>> where);
tblHCE_BedCapacity GettblHCE_BedCapacityById(int id);
void InserttblHCE_BedCapacity(tblHCE_BedCapacity objtblHCE_BedCapacity);
void InsertBulktblHCE_BedCapacity(IEnumerable<tblHCE_BedCapacity> objtblHCE_BedCapacity);
void UpdatetblHCE_BedCapacity(tblHCE_BedCapacity objtblHCE_BedCapacity);
void DeletetblHCE_BedCapacity(tblHCE_BedCapacity objtblHCE_BedCapacity);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
