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
public interface ItblArtist_Detail_Backup_1stAug2022Service : IDisposable
{
 IEnumerable<tblArtist_Detail_Backup_1stAug2022> GettblArtist_Detail_Backup_1stAug2022s();
IQueryable<tblArtist_Detail_Backup_1stAug2022> GettblArtist_Detail_Backup_1stAug2022s(Expression<Func<tblArtist_Detail_Backup_1stAug2022, bool>> where);
tblArtist_Detail_Backup_1stAug2022 GettblArtist_Detail_Backup_1stAug2022ById(int id);
void InserttblArtist_Detail_Backup_1stAug2022(tblArtist_Detail_Backup_1stAug2022 objtblArtist_Detail_Backup_1stAug2022);
void InsertBulktblArtist_Detail_Backup_1stAug2022(IEnumerable<tblArtist_Detail_Backup_1stAug2022> objtblArtist_Detail_Backup_1stAug2022);
void UpdatetblArtist_Detail_Backup_1stAug2022(tblArtist_Detail_Backup_1stAug2022 objtblArtist_Detail_Backup_1stAug2022);
void DeletetblArtist_Detail_Backup_1stAug2022(tblArtist_Detail_Backup_1stAug2022 objtblArtist_Detail_Backup_1stAug2022);
DataSet ExcuteSp(string query, List<SqlParameter> Parameters, int dataTableCount = 1);
dynamic ExecuteScalar(string query, SqlParameter[] Parameters);
}
}
