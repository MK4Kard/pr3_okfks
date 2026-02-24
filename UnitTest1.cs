using CinemaTicketSystem;

namespace CinemaTicketSystemTests
{
    public class UnitTest1
    {
        [Fact]
        public void CalculatePrice_Return300_ForClient()
        {
            const decimal actualPrice = 300;
            
            var ticket = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(3)]
        [InlineData(5)]
        public void CalculatePrice_ReturnZero_ForChildUnder6(int age)
        {
            const decimal actualPrice = 0;

            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Fact]
        public void CalculatePrice_ReturnZero_ForChildUnder6IsVIP()
        {
            const decimal actualPrice = 0;

            var ticket = new TicketRequest
            {
                Age = 4,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(6)]
        [InlineData(10)]
        [InlineData(17)]
        public void CalculatePrice_Return180_ForChildOlder5(int age)
        {
            const decimal actualPrice = 180;

            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(17)]
        [InlineData(18)]
        [InlineData(21)]
        [InlineData(25)]
        [InlineData(30)]
        public void CalculatePrice_Return240_ForStudent(int age)
        {
            const decimal actualPrice = 240;

            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Fact]
        public void CalculatePrice_Return300_ForClientIsNotStudentOlder17Under26()
        {
            const decimal actualPrice = 300;

            var ticket = new TicketRequest
            {
                Age = 20,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(5, 0)]
        [InlineData(10, 180)]
        [InlineData(70, 150)]
        public void CalculatePrice_ReturnActualPrice_ForClientIsStudentInWednesday(int age, decimal actualPrice)
        {
            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(65)]
        [InlineData(67)]
        [InlineData(70)]
        [InlineData(90)]
        public void CalculatePrice_Return150_ForPensioner(int age)
        {
            const decimal actualPrice = 150;

            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = true,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        //[Fact]
        //public void CalculatePrice_Return210_OnWednesday()
        //{
        //    var ticket = new TicketRequest
        //    {
        //        Age = 30,
        //        IsStudent = false,
        //        IsVip = false,
        //        Day = DayOfWeek.Wednesday,
        //        SessionTime = new TimeSpan(14, 0, 0)
        //    };

        //    var calc = new TicketPriceCalculator();
        //    var price = calc.CalculatePrice(ticket);

        //    Assert.Equal(210, price);
        //}

        [Theory]
        [InlineData(DayOfWeek.Monday, 300)]
        [InlineData(DayOfWeek.Tuesday, 300)]
        [InlineData(DayOfWeek.Thursday, 300)]
        [InlineData(DayOfWeek.Wednesday, 210)]
        [InlineData(DayOfWeek.Friday, 300)]
        [InlineData(DayOfWeek.Sunday, 300)]
        [InlineData(DayOfWeek.Saturday, 300)]
        public void CalculatePrice_Return300_DuringTheWeek(DayOfWeek day, decimal actualPrice)
        {
            var ticket = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = false,
                Day = day,
                SessionTime = new TimeSpan(14, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Fact]
        public void CalculatePrice_Return255_InTheMorning()
        {
            const decimal actualPrice = 255;

            var ticket = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Fact]
        public void CalculatePrice_Return600_IsVIP()
        {
            const decimal actualPrice = 600;

            var ticket = new TicketRequest
            {
                Age = 30,
                IsStudent = false,
                IsVip = true,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(15, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(5, 0, false)]
        [InlineData(10, 180, false)]
        [InlineData(18, 210, true)]
        [InlineData(36, 210, false)]
        [InlineData(70, 150, false)]
        public void CalculatePrice_ReturnActualPrice_ForMultipleDiscounts(int age, decimal actualPrice, bool student)
        {
            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = student,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(5, 0, false)]
        [InlineData(10, 360, false)]
        [InlineData(18, 420, true)]
        [InlineData(36, 420, false)]
        [InlineData(70, 300, false)]
        public void CalculatePrice_ReturnActualPrice_ForMultipleDiscountsIsVIP(int age, decimal actualPrice, bool student)
        {
            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = student,
                IsVip = true,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(120, 150)]
        public void WithoutGointBeyondTheBorders_MinimalAgeAndMaximalAge_Calculate(int age, decimal actualPrice)
        {
            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Monday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var calc = new TicketPriceCalculator();
            var price = calc.CalculatePrice(ticket);

            Assert.Equal(actualPrice, price);
        }

        [Theory]
        [InlineData(-10)]
        [InlineData(1200)]
        public void MinimalAgeAndMaximalAge_ReturnTrue(int age)
        {
            var ticket = new TicketRequest
            {
                Age = age,
                IsStudent = false,
                IsVip = false,
                Day = DayOfWeek.Wednesday,
                SessionTime = new TimeSpan(10, 0, 0)
            };

            var calc = new TicketPriceCalculator();

            Assert.Throws<ArgumentOutOfRangeException>(() => calc.CalculatePrice(ticket));
        }

        [Fact]
        public void NullRequest_ThrowsException_ReturnTrue()
        {
            var calc = new TicketPriceCalculator();

            Assert.Throws<ArgumentNullException>(() => calc.CalculatePrice(null));
        }
    }
}