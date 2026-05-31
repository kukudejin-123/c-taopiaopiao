using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace CinemaBooking
{
    /// <summary>
    /// 为电影生成精美的海报占位图（300x450）
    /// </summary>
    public static class PosterGenerator
    {
        private static readonly Dictionary<int, (string Title, string Genre, string Subtitle, Color BgColor, Color AccentColor)> MovieStyles = new()
        {
            { 1,  ("星际穿越2", "科幻·冒险", "时空回响",    Color.FromArgb(15, 25, 50),   Color.FromArgb(0, 180, 255)) },
            { 2,  ("长安三万里", "动画·历史", "诗酒长安",    Color.FromArgb(80, 40, 20),   Color.FromArgb(255, 200, 100)) },
            { 3,  ("无间道",     "犯罪·悬疑", "新秩序",      Color.FromArgb(20, 20, 25),   Color.FromArgb(200, 50, 50)) },
            { 4,  ("流浪地球3",  "科幻·灾难", "归途",        Color.FromArgb(10, 30, 60),   Color.FromArgb(0, 140, 255)) },
            { 5,  ("封神演义",   "奇幻·动作", "天命之战",    Color.FromArgb(50, 20, 10),   Color.FromArgb(255, 180, 50)) },
            { 6,  ("速度与激情12","动作·犯罪", "终极狂飙",   Color.FromArgb(40, 40, 45),   Color.FromArgb(255, 100, 30)) },
            { 7,  ("我不是药神2","剧情·家庭", "希望之光",    Color.FromArgb(25, 50, 30),   Color.FromArgb(100, 220, 80)) },
            { 8,  ("机器人总动员","动画·科幻","重生",        Color.FromArgb(30, 40, 60),   Color.FromArgb(100, 200, 255)) },
            { 9,  ("唐人街探案4","喜剧·悬疑", "伦敦迷案",    Color.FromArgb(50, 15, 40),   Color.FromArgb(255, 80, 180)) },
            { 10, ("孤注一掷2",  "犯罪·剧情", "数字货币",    Color.FromArgb(35, 10, 15),   Color.FromArgb(255, 60, 50)) },
        };

        public static string PostersDir => Path.Combine(AppContext.BaseDirectory, "Posters");

        /// <summary>
        /// 获取电影海报路径，如不存在则自动生成
        /// </summary>
        public static string GetPosterPath(int movieId)
        {
            Directory.CreateDirectory(PostersDir);
            string path = Path.Combine(PostersDir, $"movie_{movieId:D2}.jpg");
            if (!File.Exists(path))
                GeneratePoster(movieId, path);
            return path;
        }

        public static void GeneratePoster(int movieId, string savePath)
        {
            if (!MovieStyles.TryGetValue(movieId, out var info))
            {
                // 未知电影使用默认样式
                info = ("未知电影", "未知", "", Color.FromArgb(30, 30, 40), Color.FromArgb(150, 150, 180));
            }

            int w = 300, h = 450;
            using var bmp = new Bitmap(w, h);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAlias;

            // 背景渐变
            using var bgBrush = new LinearGradientBrush(
                new Point(0, 0), new Point(w, h), info.BgColor,
                Color.FromArgb(
                    Math.Min(255, info.BgColor.R + 25),
                    Math.Min(255, info.BgColor.G + 20),
                    Math.Min(255, info.BgColor.B + 35)));
            g.FillRectangle(bgBrush, 0, 0, w, h);

            // 光晕装饰
            using var glow1 = new SolidBrush(Color.FromArgb(12, info.AccentColor));
            g.FillEllipse(glow1, -50, -60, 230, 230);
            using var glow2 = new SolidBrush(Color.FromArgb(20, info.AccentColor));
            g.FillEllipse(glow2, 100, 280, 200, 200);

            // 顶部装饰线
            using var accentPen = new Pen(info.AccentColor, 3);
            g.DrawLine(accentPen, 30, 38, 130, 38);

            // 电影图标
            using var iconFont = new Font("Segoe MDL2 Assets", 26, FontStyle.Regular);
            using var iconBrush = new SolidBrush(info.AccentColor);
            g.DrawString("", iconFont, iconBrush, 30, 48);

            // 主标题
            using var titleFont = new Font("微软雅黑", 22, FontStyle.Bold);
            using var titleBrush = new SolidBrush(Color.White);
            g.DrawString(info.Title, titleFont, titleBrush, new Rectangle(25, 100, w - 50, 90));

            // 副标题
            if (!string.IsNullOrEmpty(info.Subtitle))
            {
                using var subFont = new Font("微软雅黑", 10, FontStyle.Regular);
                using var subBrush = new SolidBrush(Color.FromArgb(200, info.AccentColor));
                g.DrawString(info.Subtitle, subFont, subBrush, new Rectangle(25, 158, w - 50, 25));
            }

            // 类型标签
            int tagY = 345;
            using var tagBg = new SolidBrush(Color.FromArgb(170, info.AccentColor));
            g.FillRectangle(tagBg, 25, tagY, 105, 30);
            using var tagFont = new Font("微软雅黑", 9, FontStyle.Bold);
            using var tagBrush = new SolidBrush(Color.White);
            var tagRect = new Rectangle(25, tagY, 105, 30);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(info.Genre, tagFont, tagBrush, tagRect, sf);

            // 星级 + 评分
            using var starFont = new Font("微软雅黑", 11);
            using var starBrush = new SolidBrush(Color.FromArgb(255, 210, 80));
            g.DrawString("★★★★☆", starFont, starBrush, 25, 390);
            using var scoreFont = new Font("微软雅黑", 8);
            using var scoreBrush = new SolidBrush(Color.FromArgb(180, 180, 200));
            g.DrawString("8.5", scoreFont, scoreBrush, 107, 394);

            // 底部分隔
            using var linePen = new Pen(Color.FromArgb(50, info.AccentColor));
            g.DrawLine(linePen, 25, 420, w - 25, 420);
            using var bottomFont = new Font("微软雅黑", 7);
            using var bottomBrush = new SolidBrush(Color.FromArgb(120, 130, 150));
            g.DrawString("YUANBAO CINEMA", bottomFont, bottomBrush, 25, 425);

            // 细边框
            using var borderPen = new Pen(Color.FromArgb(30, 0, 0, 0));
            g.DrawRectangle(borderPen, 0, 0, w - 1, h - 1);

            bmp.Save(savePath, System.Drawing.Imaging.ImageFormat.Jpeg);
        }
    }
}
