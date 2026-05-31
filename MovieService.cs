using FrmLogin;

namespace CinemaBooking
{
    public static class MovieService
    {
        /// <summary>
        /// 根据 release_date 和 show_end_date 自动更新电影状态
        /// 规则：未到上映日 → 0(即将上映), 超过下映日 → 2(已下架), 在映期内 → 1(上映中)
        /// 返回 (上线数量, 下架数量) 的元组
        /// </summary>
        public static (int published, int unpublished) AutoUpdateStatus()
        {
            int published = 0, unpublished = 0;

            try
            {
                // 统计即将变更的记录数
                var countDt = DBHelper.GetDataTable(@"
                    SELECT
                        SUM(CASE WHEN release_date <= CURDATE() AND show_end_date >= CURDATE() AND status != 1 THEN 1 ELSE 0 END) AS to_publish,
                        SUM(CASE WHEN show_end_date < CURDATE() AND status != 2 THEN 1 ELSE 0 END) AS to_unpublish
                    FROM movies");

                if (countDt.Rows.Count > 0)
                {
                    published = Convert.ToInt32(countDt.Rows[0]["to_publish"] ?? 0);
                    unpublished = Convert.ToInt32(countDt.Rows[0]["to_unpublish"] ?? 0);
                }

                // 执行更新
                DBHelper.ExecuteNonQuery(@"
                    UPDATE movies SET status = 1
                    WHERE release_date <= CURDATE()
                    AND (show_end_date >= CURDATE() OR show_end_date IS NULL)
                    AND status != 1");

                DBHelper.ExecuteNonQuery(@"
                    UPDATE movies SET status = 2
                    WHERE show_end_date < CURDATE()
                    AND status != 2");

                DBHelper.ExecuteNonQuery(@"
                    UPDATE movies SET status = 0
                    WHERE release_date > CURDATE()
                    AND status != 0");
            }
            catch (Exception ex)
            {
                throw new Exception("自动上下架更新失败: " + ex.Message);
            }

            return (published, unpublished);
        }

        /// <summary>
        /// 同步更新 screenings 表中已下架电影的场次状态
        /// 将已下架电影且日期在当前日期之后的场次关闭（status=0）
        /// </summary>
        public static int CloseExpiredScreenings()
        {
            try
            {
                string sql = @"
                    UPDATE screenings s
                    INNER JOIN movies m ON m.id = s.movie_id
                    SET s.status = 0
                    WHERE m.status = 2 AND s.show_date >= CURDATE() AND s.status = 1";

                return DBHelper.ExecuteNonQuery(sql);
            }
            catch
            {
                return 0;
            }
        }
    }
}
