using System;
using MySql.Data.MySqlClient;

namespace MFCServer1
{
    public static class DatabaseService
    {
        private static readonly string _connStr =
            "Server=127.0.0.1;Port=3306;Database=inspection;Uid=root;Pwd=1234;Charset=utf8mb4;";

        // RecordInspection()에서 호출하는 애
        public static void InsertInspection(
            DateTime time,
            string result,
            string topPath,
            string sidePath,
            string line // 지금은 안씀. 시그니처 맞추려고 남겨둔 거
        )
        {
            // result 문자열을 DB ENUM('정상','불량')에 맞춰 변환
            // '정상'만 정상, 나머지("비정상","에러")는 전부 '불량'
            string finalResultForDb;
            if (string.Equals(result, "정상", StringComparison.OrdinalIgnoreCase))
            {
                finalResultForDb = "정상";
            }
            else
            {
                finalResultForDb = "불량";
            }

            // defect_summary: 간단한 사유/상태 기록
            // (지금은 result 값만 그대로 넣지만, 나중에 Reason까지 넘겨받으면 거기 넣으면 됨)
            string defectSummary = result ?? "";

            using (var conn = new MySqlConnection(_connStr))
            {
                conn.Open();

                using (var tx = conn.BeginTransaction())
                {
                    try
                    {
                        long newInspectionId;

                        // 1) inspection 테이블 INSERT
                        using (var cmd = new MySqlCommand(@"
INSERT INTO inspection
(inspection_time, final_result, defect_summary)
VALUES
(@time, @final, @summary);
SELECT LAST_INSERT_ID();
", conn, tx))
                        {
                            cmd.Parameters.AddWithValue("@time", time);
                            cmd.Parameters.AddWithValue("@final", finalResultForDb);
                            cmd.Parameters.AddWithValue("@summary", defectSummary);

                            object scalar = cmd.ExecuteScalar();
                            newInspectionId = Convert.ToInt64(scalar);
                        }

                        // 2) inspection_image top
                        if (!string.IsNullOrEmpty(topPath))
                        {
                            using (var cmdTop = new MySqlCommand(@"
INSERT INTO inspection_image
(inspection_id, camera_type, file_path)
VALUES
(@id, 'top', @path);
", conn, tx))
                            {
                                cmdTop.Parameters.AddWithValue("@id", newInspectionId);
                                cmdTop.Parameters.AddWithValue("@path", topPath);
                                cmdTop.ExecuteNonQuery();
                            }
                        }

                        // 3) inspection_image side
                        if (!string.IsNullOrEmpty(sidePath))
                        {
                            using (var cmdSide = new MySqlCommand(@"
INSERT INTO inspection_image
(inspection_id, camera_type, file_path)
VALUES
(@id, 'side', @path);
", conn, tx))
                            {
                                cmdSide.Parameters.AddWithValue("@id", newInspectionId);
                                cmdSide.Parameters.AddWithValue("@path", sidePath);
                                cmdSide.ExecuteNonQuery();
                            }
                        }

                        // inspection_result는 아직 안넣음 (필요하면 나중에 확장)

                        tx.Commit();
                    }
                    catch (Exception ex)
                    {
                        tx.Rollback();
                        // ServerMonitor.PythonLastError 같은 데서 보고하는 쪽으로 흐르게 하려고
                        // 이 throw 유지해 두는 게 좋음. 지금 구조는 예외를 위로 던져서
                        // LastError 라벨에도 찍히게 되어 있음.
                        throw;
                    }
                }
            }
        }

        // (확장용)
        // private static void InsertInspectionDetail(...) { ... }
    }
}
