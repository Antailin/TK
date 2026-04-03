using Microsoft.VisualStudio.TestTools.UnitTesting;
using TK;

namespace WindSpeedCalculator.Test
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        [Description("TC_AUTO_1: Корректный расчёт скорости в м/с (100 м / 10 с = 10 м/с)")]
        public void Calculate_MetersPerSecond_ReturnsCorrectSpeed()
        {
            double result = WindSpeedService.Calculate(100, 10, useKmPerHour: false);
            Assert.AreEqual(10.0, result, 0.001);
        }

        [TestMethod]
        [Description("TC_AUTO_2: Корректный расчёт скорости в км/ч (1000 м / 100 с = 36 км/ч)")]
        public void Calculate_KilometersPerHour_ReturnsCorrectSpeed()
        {
            double result = WindSpeedService.Calculate(1000, 100, useKmPerHour: true);
            Assert.AreEqual(36.0, result, 0.001);
        }

        [TestMethod]
        [Description("TC_AUTO_3: Результат в км/ч = результат в м/с × 3.6")]
        public void Calculate_KmhIsExactly3_6TimesMps()
        {
            uint distance = 500;
            uint time = 25;
            double mps = WindSpeedService.Calculate(distance, time, useKmPerHour: false);
            double kmh = WindSpeedService.Calculate(distance, time, useKmPerHour: true);
            Assert.AreEqual(mps * 3.6, kmh, 0.0001);
        }

        [TestMethod]
        [Description("TC_AUTO_4: Время = 0 должно вызвать ArgumentException")]
        [ExpectedException(typeof(ArgumentException))]
        public void Calculate_ZeroTime_ThrowsArgumentException()
        {
            WindSpeedService.Calculate(100, 0, useKmPerHour: false);
        }

        [TestMethod]
        [Description("TC_AUTO_5: Расстояние = 0 → скорость = 0 м/с")]
        public void Calculate_ZeroDistance_ReturnsZero()
        {
            double result = WindSpeedService.Calculate(0, 10, useKmPerHour: false);
            Assert.AreEqual(0.0, result, 0.0001);
        }

        [TestMethod]
        [Description("TC_AUTO_6: Расстояние = 0 → скорость = 0 км/ч")]
        public void Calculate_ZeroDistanceKmh_ReturnsZero()
        {
            double result = WindSpeedService.Calculate(0, 5, useKmPerHour: true);
            Assert.AreEqual(0.0, result, 0.0001);
        }

        [TestMethod]
        [Description("TC_AUTO_7: Большие значения (1 000 000 м / 1000 с = 1000 м/с)")]
        public void Calculate_LargeValues_ReturnsCorrectSpeed()
        {
            double result = WindSpeedService.Calculate(1_000_000, 1000, useKmPerHour: false);
            Assert.AreEqual(1000.0, result, 0.001);
        }

        [TestMethod]
        [Description("TC_AUTO_8: Время = 1 с → скорость равна расстоянию (300 м / 1 с = 300 м/с)")]
        public void Calculate_TimeEqualsOne_SpeedEqualsDistance()
        {
            double result = WindSpeedService.Calculate(300, 1, useKmPerHour: false);
            Assert.AreEqual(300.0, result, 0.001);
        }

        [TestMethod]
        [Description("TC_AUTO_9: Нецелый результат (10 м / 3 с ≈ 3.333 м/с)")]
        public void Calculate_NonIntegerResult_ReturnsCorrectDecimal()
        {
            double result = WindSpeedService.Calculate(10, 3, useKmPerHour: false);
            Assert.AreEqual(10.0 / 3.0, result, 0.0001);
        }

        [TestMethod]
        [Description("TC_AUTO_10: uint.MaxValue расстояние не вызывает переполнения")]
        public void Calculate_MaxDistanceValue_DoesNotOverflow()
        {
            double result = WindSpeedService.Calculate(uint.MaxValue, 1, useKmPerHour: false);
            Assert.AreEqual((double)uint.MaxValue, result, 1.0);
        }

        [TestMethod]
        [Description("TC_AUTO_11: ArgumentException при time=0 содержит корректный параметр")]
        public void Calculate_ZeroTime_ExceptionParamNameIsTimeSeconds()
        {
            try
            {
                WindSpeedService.Calculate(50, 0, useKmPerHour: false);
                Assert.Fail("Ожидалось исключение ArgumentException");
            }
            catch (ArgumentException ex)
            {
                Assert.AreEqual("timeSeconds", ex.ParamName);
            }
        }

        [TestMethod]
        [Description("TC_AUTO_12: Расстояние = Время → скорость = 1 м/с")]
        public void Calculate_DistanceEqualsTime_ReturnsOne()
        {
            uint val = 250;
            double result = WindSpeedService.Calculate(val, val, useKmPerHour: false);
            Assert.AreEqual(1.0, result, 0.0001);
        }
    }
}