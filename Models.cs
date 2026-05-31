using System.Data;

namespace CinemaBooking
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Genre { get; set; } = "";
        public int Duration { get; set; }
        public string PosterUrl { get; set; } = "";
        public string Description { get; set; } = "";
        public int Status { get; set; }
        public string ReleaseDate { get; set; } = "";

        public static Movie FromDataRow(DataRow row) => new Movie
        {
            Id = Convert.ToInt32(row["id"]),
            Title = row["title"].ToString() ?? "",
            Genre = row["genre"].ToString() ?? "",
            Duration = Convert.ToInt32(row["duration"]),
            PosterUrl = row["poster_url"].ToString() ?? "",
            Description = row["description"].ToString() ?? "",
            Status = Convert.ToInt32(row["status"]),
            ReleaseDate = row["release_date"]?.ToString() ?? ""
        };
    }

    public class Cinema
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Address { get; set; } = "";
        public string City { get; set; } = "";
        public string Phone { get; set; } = "";
        public string BusinessHours { get; set; } = "";
        public string Facilities { get; set; } = "";

        public static Cinema FromDataRow(DataRow row) => new Cinema
        {
            Id = Convert.ToInt32(row["id"]),
            Name = row["name"].ToString() ?? "",
            Address = row["address"].ToString() ?? "",
            City = row["city"].ToString() ?? "",
            Phone = row["phone"].ToString() ?? "",
            BusinessHours = row["business_hours"].ToString() ?? "",
            Facilities = row["facilities"].ToString() ?? ""
        };
    }

    public class CinemaHall
    {
        public int Id { get; set; }
        public string HallNumber { get; set; } = "";
        public string HallName { get; set; } = "";
        public int CinemaId { get; set; }
        public string HallType { get; set; } = "";
        public int TotalSeats { get; set; }
    }

    public class Screening
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        public int MovieId { get; set; }
        public string ShowDate { get; set; } = "";
        public string StartTime { get; set; } = "";
        public string EndTime { get; set; } = "";
        public decimal BasePrice { get; set; }
        public int Status { get; set; }
        public int RemainingSeats { get; set; }
        public int TotalSeats { get; set; }
        public string MovieTitle { get; set; } = "";
        public string HallName { get; set; } = "";
        public int CinemaId { get; set; }
        public string CinemaName { get; set; } = "";
        public string HallType { get; set; } = "";

        public static Screening FromDataRow(DataRow row) => new Screening
        {
            Id = Convert.ToInt32(row["id"]),
            HallId = Convert.ToInt32(row["hall_id"]),
            MovieId = Convert.ToInt32(row["movie_id"]),
            ShowDate = row["show_date"].ToString() ?? "",
            StartTime = row["start_time"].ToString() ?? "",
            EndTime = row["end_time"].ToString() ?? "",
            BasePrice = Convert.ToDecimal(row["base_price"]),
            Status = Convert.ToInt32(row["status"]),
            RemainingSeats = Convert.ToInt32(row["remaining_seats"]),
            TotalSeats = Convert.ToInt32(row["total_seats"]),
            MovieTitle = row.Table.Columns.Contains("movie_title") ? (row["movie_title"].ToString() ?? "") : "",
            HallName = row.Table.Columns.Contains("hall_name") ? (row["hall_name"].ToString() ?? "") : "",
            HallType = row.Table.Columns.Contains("hall_type") ? (row["hall_type"].ToString() ?? "") : "",
            CinemaId = row.Table.Columns.Contains("cinema_id") ? Convert.ToInt32(row["cinema_id"]) : 0,
            CinemaName = row.Table.Columns.Contains("cinema_name") ? (row["cinema_name"].ToString() ?? "") : "",
        };
    }

    public class Seat
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        public string SeatCode { get; set; } = "";
        public string RowNum { get; set; } = "";
        public int ColNum { get; set; }
        public string SeatType { get; set; } = "";
        public int SeatStatus { get; set; }
        public decimal PriceMultiplier { get; set; }

        public static Seat FromDataRow(DataRow row) => new Seat
        {
            Id = Convert.ToInt32(row["id"]),
            HallId = Convert.ToInt32(row["hall_id"]),
            SeatCode = row["seat_code"].ToString() ?? "",
            RowNum = row["row_num"].ToString() ?? "",
            ColNum = Convert.ToInt32(row["col_num"]),
            SeatType = row["seat_type"].ToString() ?? "",
            SeatStatus = Convert.ToInt32(row["seat_status"]),
            PriceMultiplier = Convert.ToDecimal(row["price_multiplier"])
        };
    }

    public class OrderInfo
    {
        public int Id { get; set; }
        public string OrderNo { get; set; } = "";
        public int UserId { get; set; }
        public int ScreeningId { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal PayAmount { get; set; }
        public int OrderStatus { get; set; }
        public string OrderTime { get; set; } = "";
        public string MovieTitle { get; set; } = "";
        public string CinemaName { get; set; } = "";
        public string HallName { get; set; } = "";
        public string ShowDate { get; set; } = "";
        public string StartTime { get; set; } = "";
        public string SeatInfo { get; set; } = "";

        public static OrderInfo FromDataRow(DataRow row) => new OrderInfo
        {
            Id = Convert.ToInt32(row["id"]),
            OrderNo = row["order_no"].ToString() ?? "",
            UserId = Convert.ToInt32(row["user_id"]),
            ScreeningId = Convert.ToInt32(row["screening_id"]),
            TotalAmount = Convert.ToDecimal(row["total_amount"]),
            PayAmount = Convert.ToDecimal(row["pay_amount"]),
            OrderStatus = Convert.ToInt32(row["order_status"]),
            OrderTime = row["order_time"].ToString() ?? "",
            MovieTitle = row.Table.Columns.Contains("movie_title") ? (row["movie_title"].ToString() ?? "") : "",
            CinemaName = row.Table.Columns.Contains("cinema_name") ? (row["cinema_name"].ToString() ?? "") : "",
            HallName = row.Table.Columns.Contains("hall_name") ? (row["hall_name"].ToString() ?? "") : "",
            ShowDate = row.Table.Columns.Contains("show_date") ? (row["show_date"].ToString() ?? "") : "",
            StartTime = row.Table.Columns.Contains("start_time") ? (row["start_time"].ToString() ?? "") : "",
            SeatInfo = row.Table.Columns.Contains("seat_info") ? (row["seat_info"].ToString() ?? "") : "",
        };
    }

    public class Coupon
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Type { get; set; } = "discount";
        public decimal Value { get; set; }
        public decimal MinAmount { get; set; }
        public int ExpireDays { get; set; }
    }

    public class UserCoupon
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CouponId { get; set; }
        public int Status { get; set; }
        public string GetTime { get; set; } = "";
        public string CouponName { get; set; } = "";
        public string Type { get; set; } = "";
        public decimal Value { get; set; }
        public decimal MinAmount { get; set; }
        public string UseTime { get; set; } = "";
    }

    public static class CurrentUser
    {
        public static int UserId { get; set; }
        public static string Username { get; set; } = "";
        public static string Phone { get; set; } = "";
        public static int Points { get; set; }

        public static bool IsLoggedIn => UserId > 0;
    }
}
