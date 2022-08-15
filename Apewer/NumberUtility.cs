using Apewer.Internals;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Apewer
{

    /// <summary>数值实用工具。</summary>
    public static class NumberUtility
    {

        #region 随机数。

        /// <summary>用于生成随机数的时钟位置。</summary>
        private static int RandomSeed = 327680;

        private static void RandomInit()
        {
            var now = DateTime.Now;
            var timer = (float)((double)(checked((60 * now.Hour + now.Minute) * 60 + now.Second)) + (double)now.Millisecond / 1000.0);
            int num1 = RandomSeed;
            int num2 = BitConverter.ToInt32(BitConverter.GetBytes(timer), 0);
            num2 = ((num2 & 65535) ^ num2 >> 16) << 8;
            num1 = (num1 & -16776961) | num2;
            RandomSeed = num1;
        }

        /// <summary>生成不大于 1 的随机数，最小为 0。</summary>
        public static float Random(float max = 1F)
        {
            RandomInit();
            int num1 = RandomSeed;
            if ((double)max != 0.0)
            {
                if ((double)max < 0.0)
                {
                    num1 = BitConverter.ToInt32(BitConverter.GetBytes(max), 0);
                    long vnum2 = (long)num1;
                    vnum2 &= unchecked((long)((ulong)-1));
                    num1 = checked((int)(vnum2 + (vnum2 >> 24) & 16777215L));
                }
                num1 = checked((int)(unchecked((long)num1) * 1140671485L + 12820163L & 16777215L));
            }
            RandomSeed = num1;
            return (float)num1 / 16777216f;
        }

        /// <summary>生成随机整数，包含最小值和最大值。</summary>
        /// <param name="min">最小值。</param>
        /// <param name="max">最大值。</param>
        /// <returns></returns>
        public static int Random(int max, int min = 0)
        {
            if (max == min) return max;
            if (max < min)
            {
                var temp = max;
                max = min;
                min = temp;
            }
            var rate = (max - min + 1) * Random();
            var result = min + (int)rate;
            return result;
        }

        /// <summary>对数组填充随机数。<br />0 &lt;= value &lt; 1.0</summary>
        public static void Random(float[] array, int offset = 0, int count = -1)
        {
            if (array == null) return;
            if (count == 0) return;
            var length = array.LongLength;
            var end = length;
            if (count > 0) end = offset + count;
            if (end > length) end = length;

            RandomInit();
            var max = 1.0;
            for (var i = offset; i < end; i++)
            {
                if (i < 0) continue;

                int num1 = RandomSeed;
                if ((double)max != 0.0)
                {
                    if ((double)max < 0.0)
                    {
                        num1 = BitConverter.ToInt32(BitConverter.GetBytes(max), 0);
                        long vnum2 = (long)num1;
                        vnum2 &= unchecked((long)((ulong)-1));
                        num1 = checked((int)(vnum2 + (vnum2 >> 24) & 16777215L));
                    }
                    num1 = checked((int)(unchecked((long)num1) * 1140671485L + 12820163L & 16777215L));
                }
                RandomSeed = num1;
                array[i] = (float)num1 / 16777216f;
            }
        }

        /// <summary>对数组填充随机数。<br />0 &lt;= value &lt;= 255</summary>
        public static void Random(byte[] array, int offset = 0, int count = -1) { }

        static ulong UuidGetSystemTime(DateTime dt)
        {
            /* UUID system time starts at October 15, 1582 */
            // const long TICKS_PER_CLOCK_TICK = 1000L;
            const long SECSPERDAY = 86400L;
            const long TICKSPERSEC = 10000000L;
            const long SECS_15_OCT_1582_TO_1601 = (17 + 30 + 31 + 365 * 18 + 5) * SECSPERDAY;
            const long TICKS_15_OCT_1582_TO_1601 = SECS_15_OCT_1582_TO_1601 * TICKSPERSEC;

            var ticks = dt.Ticks;
            ticks += (17 + 30 + 31 + 365 * 18 + 5) * SECSPERDAY;
            ticks += TICKS_15_OCT_1582_TO_1601;

            return default;
        }

        /// <summary>生成 GUID。</summary>
        static byte[] NewGuid()
        {
            // DWORD Data1 // 随机数
            // WORD Data2 // 和时间相关
            // WORD Data3 // 和时间相关
            // BYTE Data4[8] // 和网卡 MAC 相关

            var guid = new byte[16];

            // 全部生成随机数。
            for (var i = 0; i < 16; i++) guid[i] = Convert.ToByte(NumberUtility.Random(255, 0));

            guid[6] &= 0x0f;
            guid[6] |= 0x04;
            guid[7] &= 0xff;
            guid[7] |= 0x00;
            guid[8] &= 0x3f;
            guid[8] |= 0x80;
            return guid;
        }

        #endregion

        #region Restrict 约束值范围。

        /// <summary>约束值范围，若源值不在范围中，则修改为接近的值。</summary>
        public static T Restrict<T>(T origin, T min, T max) where T : IComparable
        {
            try
            {
                // 检查条件 min > max : 返回原始值。
                var condition = min.CompareTo(max);
                if (condition > 0) return origin;

                if (origin.CompareTo(min) < 0) return min;
                if (origin.CompareTo(max) > 0) return max;
                return origin;
            }
            catch { }

            return origin;
        }

        #endregion

        /// <summary>平均值。</summary>
        public static double Average(params double[] values)
        {
            var amount = 0d;
            foreach (var i in values) amount += i;
            return amount / Convert.ToDouble(values.Length);
        }

        #region 最小值、最大值。

        private static T GetMost<T>(Func<T, T, bool> replace, T[] values)
        {
            if (values == null) return default;

            var length = values.LongLength;
            if (length == 0L) return default;
            if (length == 1L) return values[0L];

            var most = values[0];
            for (var i = 1L; i < length; i++)
            {
                var value = values[i];
                if (value == null) continue;
                if (most == null)
                {
                    most = value;
                }
                else
                {
                    var doReplace = replace(most, value);
                    if (doReplace) most = value;
                }
            }
            return most;
        }

        // 无法输出正确结果。
        // public static T GetMin<T>(params IComparable[] values)
        // {
        //     var result = GetMost((a, b) => a.CompareTo(b) == 1, values);
        //     return result == null ? default : (T)result;
        // }

        // 无法输出正确结果。
        // public static T GetMin<T>(params IComparable<T>[] values)
        // {
        //     var result = GetMost((a, b) => a.CompareTo((T)b) == 1, values);
        //     return result == null ? default : (T)result;
        // }

        // 无法输出正确结果。
        // public static T GetMax<T>(params IComparable[] values)
        // {
        //     var result = GetMost((a, b) => a.CompareTo(b) == -1, values);
        //     return result == null ? default : (T)result;
        // }

        // 无法输出正确结果。
        // public static T GetMax<T>(params IComparable<T>[] values)
        // {
        //     var result = GetMost((a, b) => a.CompareTo((T)b) == -1, values);
        //     return result == null ? default : (T)result;
        // }

        /// <summary>最小值。</summary>
        public static byte Min(params byte[] values) => GetMost((a, b) => a > b, values);

        /// <summary>最小值。</summary>
        public static int Min(params int[] values) => GetMost((a, b) => a > b, values);

        /// <summary>最小值。</summary>
        public static long Min(params long[] values) => GetMost((a, b) => a > b, values);

        /// <summary>最小值。</summary>
        public static float Min(params float[] values) => GetMost((a, b) => a > b, values);

        /// <summary>最小值。</summary>
        public static double Min(params double[] values) => GetMost((a, b) => a > b, values);

        /// <summary>最小值。</summary>
        public static decimal Min(params decimal[] values) => GetMost((a, b) => a > b, values);

        /// <summary>最大值。</summary>
        public static byte Max(params byte[] values) => GetMost((a, b) => a < b, values);

        /// <summary>最大值。</summary>
        public static int Max(params int[] values) => GetMost((a, b) => a < b, values);

        /// <summary>最大值。</summary>
        public static long Max(params long[] values) => GetMost((a, b) => a < b, values);

        /// <summary>最大值。</summary>
        public static float Max(params float[] values) => GetMost((a, b) => a < b, values);

        /// <summary>最大值。</summary>
        public static double Max(params double[] values) => GetMost((a, b) => a < b, values);

        /// <summary>最大值。</summary>
        public static decimal Max(params decimal[] values) => GetMost((a, b) => a < b, values);

        #endregion

        /// <summary>Pearson Correlation Coefficient 皮尔逊相关系数。计算两个数组的相似度。数组长度不相等时，以 0 填充不足的长度。</summary>
        /// <remarks>
        /// <para>0.8 ~ 1.0 : 极强相关</para>
        /// <para>0.6 ~ 0.8 : 强相关</para>
        /// <para>0.4 ~ 0.6 : 中等程度相关</para>
        /// <para>0.2 ~ 0.4 : 弱相关</para>
        /// <para>0.0 ~ 0.2 : 极弱相关或无相关</para>
        /// </remarks>
        /// <exception cref="ArgumentException"></exception>
        public static double Pearson(double[] bytes1, double[] bytes2)
        {
            var length1 = bytes1 == null ? 0L : bytes1.LongLength;
            var length2 = bytes2 == null ? 0L : bytes2.LongLength;
            var length = Math.Max(length1, length2);
            if (length < 1) return 1D;

            var x = new double[length];
            var y = new double[length];
            for (var i = 0L; i < length; i++)
            {
                if (i < length1) x[i] = bytes1[i];
                if (i < length2) y[i] = bytes2[i];
            }

            int n = x.Length; // 数组长度。
            double s = 0d; // 分子。
            double m1 = 0d, m2 = 0d; // 分母。

            double xa = Average(x);
            double ya = Average(y);
            for (int i = 0; i < n; i++)
            {
                s += (x[i] - xa) * (y[i] - ya);
                m1 += Math.Pow(x[i] - xa, 2);
                m2 += Math.Pow(y[i] - ya, 2);
            }

            double r = s / (Math.Sqrt(m1) * Math.Sqrt(m2));
            return r;
        }

        #region 从 String 转为数值。

        // 修剪数值字符串。
        private static string Trim(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            const string allowed = "0123456789.%+-Ee。";
            var input = text.Length;
            var output = 0;
            var chars = new char[input];
            for (var i = 0; i < text.Length; i++)
            {
                var c = text[i];
                if (c == '。') c = '.';
                else if (allowed.IndexOf(c) < 0) continue;
                chars[output] = c;
                output += 1;
            }
            if (output == input) return text;
            if (output < 1) return null;
            return new string(chars, 0, output);
        }

        private static T GetNumber<T>(object @object, Func<string, T> convert, Func<T, double, T> percent = null)
        {
            if (@object == null) return default(T);
            if (@object is T) return (T)@object;
            var text = (@object is string) ? (string)@object : @object.ToString();
            var trim = Trim(text);
            if (trim == null) return default;

            // 获取百分号的个数。
            var pow = 0;
            while (trim.Length > 0 && trim.EndsWith("%"))
            {
                trim = trim.Substring(0, trim.Length - 1);
                pow += 1;
            }
            if (trim.Length < 1) return default;

            // 转换。
            try
            {
                var value = convert(trim);
                if (pow > 0 && percent != null)
                {
                    var denominator = Math.Pow(100, pow);
                    value = percent(value, denominator);
                }
                return value;
            }
            catch { return default; }
        }

        private static decimal DecimalAsFloat(string text)
        {
            try { return Convert.ToDecimal(text); } catch { }
            try { return decimal.Parse(text, NumberStyles.Float); } catch { }
            return default(decimal);
        }

        /// <summary>获取布尔对象。</summary>
        public static bool Boolean(object any)
        {
            if (any.IsNull()) return false;
            if (any is bool _bool) return _bool;
            if (any is byte _byte) return _byte == 1;
            if (any is sbyte _sbyte) return _sbyte == 1;
            if (any is short _short) return _short == 1;
            if (any is ushort _ushort) return _ushort == 1;
            if (any is int _int) return _int == 1;
            if (any is uint _uint) return _uint == 1;
            if (any is long _long) return _long == 1;
            if (any is ulong _ulong) return _ulong == 1;
            if (any is float _float) return _float == 1;
            if (any is double _double) return _double == 1;
            if (any is decimal _decimal) return _decimal == 1;
            if (any is string _string)
            {
                var lower = TextUtility.Lower(_string);
                if (lower == "true" || lower == "yes" || lower == "y" || lower == "1") return true;
            }
            return false;
        }

        /// <summary>获取单精度浮点对象。</summary>
        public static float Float(object number) => GetNumber(number, Convert.ToSingle, (v, d) => v / Convert.ToSingle(d));

        /// <summary>获取单精度浮点对象。</summary>
        public static float Single(object number) => GetNumber(number, Convert.ToSingle, (v, d) => v / Convert.ToSingle(d));

        /// <summary>获取双精度浮点对象。</summary>
        public static double Double(object number) => GetNumber(number, Convert.ToDouble, (v, d) => v / d);

        /// <summary>获取 Decimal 对象。</summary>
        public static decimal Decimal(object number) => GetNumber(number, DecimalAsFloat, (v, d) => v / Convert.ToDecimal(d));

        /// <summary>获取 Byte 对象。</summary>
        public static byte Byte(object number) => GetNumber(number, Convert.ToByte);

        /// <summary>获取 SByte 对象。</summary>
        public static sbyte SByte(object number) => GetNumber(number, Convert.ToSByte);

        /// <summary>获取 Int16 对象。</summary>
        public static short Int16(object number) => GetNumber(number, Convert.ToInt16);

        /// <summary>获取 UInt16 对象。</summary>
        public static ushort UInt16(object number) => GetNumber(number, Convert.ToUInt16);

        /// <summary>获取 Int32 对象。</summary>
        public static int Int32(object number) => GetNumber(number, Convert.ToInt32);

        /// <summary>获取 UInt32 对象。</summary>
        public static uint UInt32(object number) => GetNumber(number, Convert.ToUInt32);

        /// <summary>获取 Int64 对象。</summary>
        public static long Int64(object number) => GetNumber(number, Convert.ToInt64);

        /// <summary>获取 UInt64 对象。</summary>
        public static ulong UInt64(object number) => GetNumber(number, Convert.ToUInt64);

        #endregion

    }

}
