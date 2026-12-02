using System;
using System.Text;
using UnityEngine;

namespace Vtcong.Utils
{
	public class TimeUtils
	{
		// mốc 01/01/2015 giờ máy, quy về UTC một lần: số giây tính trên UTC nên không lệch khi chuyển giờ mùa hè,
		// còn với múi giờ không có giờ mùa hè (như Việt Nam) giá trị trùng với bản cũ, dữ liệu đã lưu vẫn dùng được
		private static readonly DateTime Jan1st2015 = new DateTime(2015, 1, 1, 0, 0, 0, DateTimeKind.Local);
		private static readonly DateTime Jan1st2015Utc = Jan1st2015.ToUniversalTime();

		public static readonly string dateFormat = "dd/MMM/yyyy";
		public static readonly string timeFormat = "HH:mm:ss";

		public static readonly int secondsPerDay = 86400;
		public static readonly int secondsPerMinute = 60;
		public static readonly int secondsPerHour = 60 * 60;
		public static readonly int secondPerWeek = secondsPerDay * 7;
		private static readonly StringBuilder strBuilder = new StringBuilder();


		static int deltaSecondsWithServer { get; set; }

		/// <summary>Đồng bộ với giờ server (số giây từ 01/01/2015), các hàm Get... sau đó trả về giờ server.</summary>
		public static void Setup(int currentTimeServer)
		{
			int currentTimeClient = (int) SecondsSinceEpoch(DateTime.UtcNow);

			deltaSecondsWithServer = currentTimeServer - currentTimeClient;

#if UNITY_EDITOR
			Debug.Log("Delta seconds with server: " + TimeUtils.deltaSecondsWithServer);
#endif
		}

		private static double SecondsSinceEpoch(DateTime time) => (time.ToUniversalTime() - Jan1st2015Utc).TotalSeconds;

		#region Convert

		/// <summary>Số giây từ 01/01/2015 tới <paramref name="time"/>. Thời điểm trước 2015 trả về 0.</summary>
		public static ulong ConvertToTimeInSecond(DateTime time)
		{
			double seconds = SecondsSinceEpoch(time);
			return seconds <= 0 ? 0UL : (ulong) seconds;
		}

		public static DateTime ConvertToDateTime(int timeSecond)
		{
			return Jan1st2015Utc.AddSeconds(timeSecond).ToLocalTime();
		}

		public static DateTime ConvertToDateTimeLong(long timeSecond)
		{
			return Jan1st2015Utc.AddSeconds(timeSecond).ToLocalTime();
		}

		public static long ConvertToTimeInSecondLong(DateTime time)
		{
			return (long) SecondsSinceEpoch(time);
		}

		#endregion

		#region Get Time

		public static int GetCurrentTimeInSecond()
		{
			int now = (int) SecondsSinceEpoch(DateTime.UtcNow);
			now += deltaSecondsWithServer;

			return now;
		}

		public static long GetCurrentTimeInMilisecond()
		{
			long now = (long) (DateTime.UtcNow - Jan1st2015Utc).TotalMilliseconds;
			now += deltaSecondsWithServer * 1000L;

			return now;
		}

		public static DateTime GetCurrentDateTime()
		{
			DateTime now = DateTime.Now;
			now = now.AddSeconds(deltaSecondsWithServer);

			return now;
		}

		public static ulong GetTodayMidnightTimeInSecond()
		{
			DateTime now = DateTime.Now.AddSeconds(deltaSecondsWithServer);
			DateTime midNightTime = new DateTime(now.Year, now.Month, now.Day, 0, 0, 0, DateTimeKind.Local);

			return ConvertToTimeInSecond(midNightTime);
		}

		public static ulong GetMidnightTimeOfDate(DateTime date)
		{
			DateTime midNightTime = new DateTime(date.Year, date.Month, date.Day, 0, 0, 0, date.Kind);

			return ConvertToTimeInSecond(midNightTime);
		}

		#endregion

		public static string GetDateTimeFormat()
		{
			return TimeUtils.dateFormat + " " + TimeUtils.timeFormat;
		}

		public static DateTime NextDayOfWeek(DateTime from, DayOfWeek dayOfWeek)
		{
			int start = (int) from.DayOfWeek;
			int target = (int) dayOfWeek;

			if (target <= start)
				target += 7;

			return from.AddDays(target - start);
		}

		public static string GetDayOfWeekName(int day)
		{
			switch (day)
			{
				case 0: return "Sunday";
				case 1: return "Monday";
				case 2: return "Tuesday";
				case 3: return "Wednesday";
				case 4: return "Thursday";
				case 5: return "Friday";
				case 6: return "Saturday";
				default: return string.Empty;
			}
		}

		/// <summary>Hai đơn vị lớn nhất khác 0: "1d:2h", "2h:30m", "30m 5s", "45s". Không dương thì "0s".</summary>
		public static string FormatTime(long timeInSeconds)
		{
			if (timeInSeconds <= 0) return "0s";

			strBuilder.Clear();
			TimeSpan timeSpan = TimeSpan.FromSeconds(timeInSeconds);
			int parts = 0;
			string separator = null;

			Append((int) timeSpan.TotalDays, "d", ":");
			Append(timeSpan.Hours, "h", ":");
			Append(timeSpan.Minutes, "m", " ");
			Append(timeSpan.Seconds, "s", null);

			return strBuilder.ToString();

			void Append(int value, string unit, string nextSeparator)
			{
				if (parts >= 2 || value <= 0) return;
				if (parts == 1) strBuilder.Append(separator);
				strBuilder.Append(value).Append(unit);
				separator = nextSeparator;
				parts++;
			}
		}

		public static DateTime GetThisWeekDay(DateTime currentDate, DayOfWeek dow)
		{
			int currentDay = (int) currentDate.DayOfWeek, gotoDay = (int) dow;
			currentDay = currentDate.DayOfWeek == DayOfWeek.Sunday ? 7 : (int) currentDate.DayOfWeek;
			return currentDate.AddDays(0).AddDays(gotoDay - currentDay);
		}

		public static DateTime GetNextWeekDay(DateTime currentDate, DayOfWeek dow)
		{
			int currentDay = (int) currentDate.DayOfWeek, gotoDay = (int) dow;
			currentDay = currentDate.DayOfWeek == DayOfWeek.Sunday ? 7 : (int) currentDate.DayOfWeek;
			return currentDate.AddDays(7).AddDays(gotoDay - currentDay);
		}

		public static DateTime GetPreviousWeekDay(DateTime currentDate, DayOfWeek dow)
		{
			int currentDay = (int) currentDate.DayOfWeek, gotoDay = (int) dow;
			currentDay = currentDate.DayOfWeek == DayOfWeek.Sunday ? 7 : (int) currentDate.DayOfWeek;
			return currentDate.AddDays(-7).AddDays(gotoDay - currentDay);
		}

		public static DateTime StartOfWeek(DateTime dt, DayOfWeek startOfWeek)
		{
			int diff = (7 + (dt.DayOfWeek - startOfWeek)) % 7;
			return dt.AddDays(-1 * diff).Date;
		}
	}
}
