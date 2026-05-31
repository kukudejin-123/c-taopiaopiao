using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace FrmLogin
{
    public class DBHelper
    {
        private static string connectionString =
            "Server=127.0.0.1;Port=3306;Database=c#;" +
            "Uid=root;Pwd=asdf785709076@;";

        /// <summary>
        /// 执行查询语句并返回 DataTable
        /// </summary>
        /// <param name="sql">SQL 查询语句</param>
        /// <returns>包含查询结果的 DataTable</returns>
        public static DataTable GetDataTable(string sql)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("数据库错误: " + ex.Message);
                    throw;
                }
            }
        }

        public static DataTable GetDataTable(string sql, Dictionary<string, object> parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    MySqlCommand cmd = new MySqlCommand(sql, connection);
                    foreach (var p in parameters)
                        cmd.Parameters.AddWithValue(p.Key, p.Value);
                    MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("数据库错误: " + ex.Message);
                    throw;
                }
            }
        }

        /// <summary>
        /// 执行增删改操作，返回受影响的行数
        /// </summary>
        /// <param name="sql">SQL 语句</param>
        /// <returns>受影响的行数</returns>
        public static int ExecuteNonQuery(string sql)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                return cmd.ExecuteNonQuery();
            }
        }

        public static int ExecuteNonQuery(string sql, Dictionary<string, object> parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                foreach (var p in parameters)
                    cmd.Parameters.AddWithValue(p.Key, p.Value);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object ExecuteScalar(string sql, Dictionary<string, object> parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();
                MySqlCommand cmd = new MySqlCommand(sql, connection);
                foreach (var p in parameters)
                    cmd.Parameters.AddWithValue(p.Key, p.Value);
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>
        /// 将超过30分钟未支付的订单标记为已取消，恢复余座、积分、优惠券
        /// </summary>
        public static void ExpireTimedOutOrders()
        {
            DataTable expired = GetDataTable(
                @"SELECT o.id, o.user_id, o.screening_id, o.total_amount,
                         (SELECT COUNT(*) FROM order_items oi WHERE oi.order_id = o.id) AS seat_count
                  FROM orders o
                  WHERE o.order_status = 0
                    AND TIMESTAMPDIFF(MINUTE, o.order_time, NOW()) >= 30");

            foreach (DataRow row in expired.Rows)
            {
                int orderId = Convert.ToInt32(row["id"]);
                int userId = Convert.ToInt32(row["user_id"]);
                int screeningId = Convert.ToInt32(row["screening_id"]);
                int seatCount = Convert.ToInt32(row["seat_count"]);
                decimal totalAmount = Convert.ToDecimal(row["total_amount"]);

                ExecuteNonQuery("UPDATE orders SET order_status=2, updated_at=NOW() WHERE id=" + orderId);

                if (screeningId > 0 && seatCount > 0)
                    ExecuteNonQuery("UPDATE screenings SET remaining_seats=remaining_seats+" + seatCount + " WHERE id=" + screeningId);

                int earnedPoints = Math.Max(1, (int)(totalAmount / 10));
                ExecuteNonQuery("UPDATE users SET points = GREATEST(points - " + earnedPoints + ", 0) WHERE id=" + userId);

                ExecuteNonQuery("UPDATE user_coupons SET status=0, use_time=NULL, order_id=NULL WHERE order_id=" + orderId);
            }
        }
    }
}