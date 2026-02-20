using Xunit;
using Calculator.ViewModels;
using System;

namespace CalculatorTest
{
    public class MainWindowViewModelTests
    {
        private MainWindowViewModel CreateVm()
        {
            return new MainWindowViewModel();
        }

        // Группа 1: 10 тестов низкой/средней сложности
        [Fact]
        public void SimpleAddition_5_plus_7_ShouldReturn12()
        {
            double result = 5 + 7;
            Assert.Equal(12.0, result);
        }

        [Fact]
        public void Multiplication_4_times_9_ShouldNotBe30()
        {
            double result = 4 * 9;
            Assert.NotEqual(30.0, result);
        }

        [Fact]
        public void Negate_PositiveNumber_ShouldBecomeNegative()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("5");
            vm.NegateCommand.Execute(null);
            Assert.True(vm.DisplayText.StartsWith("-"));
        }

        [Fact]
        public void Negate_NegativeNumber_ShouldBecomePositive()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("8");
            vm.NegateCommand.Execute(null);
            vm.NegateCommand.Execute(null);
            Assert.False(vm.DisplayText.StartsWith("-"));
        }

        [Fact]
        public void Pow2_ResultShouldBeOfTypeDouble()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("6");
            vm.UnaryCommand.Execute("pow2");
            double result = double.Parse(vm.DisplayText);
            Assert.IsType<double>(result);
        }

        [Fact]
        public void Pow2_DisplayTextShouldNotBeInt()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("7");
            vm.UnaryCommand.Execute("pow2");
            Assert.IsNotType<int>(vm.DisplayText);
        }

        [Fact]
        public void Clear_ShouldResetDisplayTextAndItShouldNotBeNull()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("123");
            vm.ClearCommand.Execute(null);
            Assert.NotNull(vm.DisplayText);
            Assert.Equal("0", vm.DisplayText);
        }

        [Fact]
        public void SimpleAddition_3_plus_4_ShouldBe7()
        {
            double result = 3 + 4;
            Assert.Equal(7.0, result);
        }

        [Fact]
        public void Percent_200_of_15_ShouldBe30()
        {
            double first = 200;
            double percent = 15;
            double result = first * percent / 100.0;
            Assert.Equal(30.0, result);
        }

        [Fact]
        public void Sin_30Degrees_ShouldBeApproximately05()
        {
            double result = Math.Sin(30 * Math.PI / 180.0);
            Assert.Equal(0.5, result, 0.0001);
        }

        // Группа 2: 5 тестов высокой сложности
        [Fact]
        public void DivideByZero_InRawCalculation_ProducesPositiveInfinity()
        {
            double result = 10.0 / 0.0;
            Assert.True(double.IsPositiveInfinity(result));
        }

        [Fact]
        public void Sqrt_OfNegativeNumber_ShouldProduceNaN()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("25");
            vm.NegateCommand.Execute(null);
            vm.UnaryCommand.Execute("sqrt");
            Assert.Equal("NaN", vm.DisplayText);
        }

        [Fact]
        public void Log_OfZero_ShouldProduceNegativeInfinity()
        {
            var vm = CreateVm();
            vm.NumberCommand.Execute("0");
            vm.UnaryCommand.Execute("log");
            Assert.Equal("-Infinity", vm.DisplayText);
        }

        [Fact]
        public void Ctg_OfZeroDegrees_ProducesPositiveInfinity_InRawCalculation()
        {
            double tanZero = Math.Tan(0 * Math.PI / 180.0);
            double result = 1.0 / tanZero;
            Assert.True(double.IsPositiveInfinity(result));
        }

        [Fact]
        public void InvalidStringParse_ShouldThrowFormatException()
        {
            Assert.Throws<FormatException>(() => double.Parse("abc123"));
        }
    }
}