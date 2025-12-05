using CarsApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace CarAppTests
{
    [TestClass]
    public class CarTests
    {
        public TestContext TestContext { get; set; }
        private Car _car;

        [ClassInitialize]
        public static void CarTestsInit(TestContext context) 
        {
            context.WriteLine("car class init");
        }

        [ClassCleanup]
        public static void CarTestsCleanup() 
        { }

        [TestInitialize]
        public void TestInitialize() 
        {
            _car = new Car();
            TestContext.WriteLine("Test init");
        }

        [TestCleanup]
        public void TestCleanUp()
        {
            TestContext.WriteLine("Test clean up");
        }

        public CarTests()
        {
            Console.WriteLine("CTOR");
        }


        #region Assert
        [Owner("Ahmed")]
        [Priority(1)]
        [TestCategory("UnitTest")]
        [TestMethod]
        public void TimeToCoverProvidedDistance_Distance100Velocity25_Time4()
        {
            // Arrange
            var car = new Car();
            car.Velocity = 25;

            // Act
            var actualResult = car.TimeToCoverProvidedDistance(100);

            // Assert
            Assert.AreEqual(4, actualResult); // 100 / 25 = 4
        }

        // For Demo
        [Owner("Ahmed")]
        [Priority(2)]
        [TestCategory("Lab")]
        [TestMethod]
        public void TwoCars_DifferentInstancesSameState_NotSame()
        {
            // Arrange
            var car1 = new Car(CarType.Toyota, 10, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Forward);

            // Act


            // Assert
            Assert.AreNotSame(car1, car2);
        }

        // For Demo
        [Ignore]
        [TestMethod]
        public void TwoCars_DifferentInstancesSameState_Equal()
        {
            // Arrange
            var car1 = new Car(CarType.Toyota, 10, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Forward);

            // Act


            // Assert
            Assert.AreEqual(car1, car2);
        }

        [TestMethod]
        public void GetMyCar_ExistingInstance_NotNull()
        {
            Car car = new Car();

            var myCar = car.GetMyCar();

            Assert.IsNotNull(myCar);
        }

        [TestMethod]
        public void GetMyCar_ExistingInstance_IsCar()
        {
            Car car = new Car();

            var myCar = car.GetMyCar();

            Assert.IsInstanceOfType(myCar, typeof(Car));
        }

        [TestMethod]
        public void IsStopped_Velocity0_True()
        {
            var car = new Car(CarType.Toyota, 0, DrivingMode.Forward);

            var actualIsStopped = car.IsStopped();

            Assert.IsTrue(actualIsStopped);
        }

        // 4 Unit tests using Assert class
        [TestMethod]
        public void Stop_WhenCalled_VelocityBecomesZero()
        {
            // Arrange
            var car = new Car(CarType.BMW, 50, DrivingMode.Forward);

            // Act
            car.Stop();
            // Assert
            Assert.AreEqual(0, car.Velocity);// Velocity should be 0 after stopping
        }

        [TestMethod]
        public void Brake_BMW_VelocityReducedBy15()
        {
            // Arrange
            var car = new Car(CarType.BMW, 50, DrivingMode.Forward);

            // Act
            car.Brake();

            // Assert
            Assert.AreEqual(35, car.Velocity); // 50 - 15 = 35
        }

        [TestMethod]
        public void Accelerate_Toyota_IncreaseVelocityBy10()
        {
            // Arrange
            var car = new Car(CarType.Toyota, 20, DrivingMode.Forward);

            // Act
            car.Accelerate();

            // Assert
            Assert.AreEqual(30, car.Velocity);  // 20 + 10 = 30
        }

        [TestMethod]
        public void TimeToCoverProvidedDistance_Distance200Velocity50_Time4()
        {
            // Arrange
            var car = new Car();
            car.Velocity = 50;

            // Act
            var actualResult = car.TimeToCoverProvidedDistance(200);

            // Assert
            Assert.AreEqual(4, actualResult);// 200 / 50 = 4
        }
        // END of 4 Unit tests use Assert class

        #endregion


        #region Exception

        [ExpectedException(typeof(NotImplementedException))]
        [TestMethod]
        public void Accelerate_Honda_ThrowNotImplementException()
        {
            var car = new Car();
            car.Type = CarType.Honda;

            car.Accelerate();
        }

        #endregion


        #region String Assert
        [TestMethod]
        public void GetDirection_ForwardMode_ReturnForward()
        {
            var car = new Car();
            car.DrivingMode = DrivingMode.Forward;

            var actualDirection = car.GetDirection();

            StringAssert.Matches(actualDirection, new System.Text.RegularExpressions.Regex("Forward"));
        }

        // 2 Unit tests using StringAssert Class
        [TestMethod]
        public void CheckFuelStatus_Fuel100_ReturnFullTank()
        {
            // Arrange
            var car = new Car();
            car.FuelLevel = 100;

            // Act
            var result = car.CheckFuelStatus();

            // Assert
            StringAssert.Contains(result, "Full Tank");
        }

        [TestMethod]
        public void CheckFuelStatus_Fuel0_ReturnEmptyTank()
        {
            // Arrange
            var car = new Car();
            car.FuelLevel = 0;
            // Act
            var result = car.CheckFuelStatus();
            // Assert
            StringAssert.Contains(result, "Empty Tank");
        }
        [TestMethod]
        public void CheckFuelStatus_FuelBelow100_ReturnNotFull()
        {
            // Arrange
            var car = new Car();
            car.FuelLevel = 60;

            // Act
            var result = car.CheckFuelStatus();

            // Assert
            StringAssert.Matches(result, new System.Text.RegularExpressions.Regex("Not Full"));
        }

        [TestMethod]
        public void GetDirection_ReverseMode_ReturnReverse()
        {
            // Arrange
            var car = new Car();
            car.DrivingMode = DrivingMode.Reverse;

            // Act
            var direction = car.GetDirection();

            // Assert
            StringAssert.Contains(direction, "Reverse");
        }

        [TestMethod]
        public void GetDirection_ParkMode_ReturnParked()
        {
            // Arrange
            var car = new Car();
            car.DrivingMode = DrivingMode.Park;
            // Act
            var direction = car.GetDirection();
            // Assert
            StringAssert.Equals(direction, "Parked");
        }
        // END of 2 Unit tests using StringAssert Class

        #endregion
    }
}
