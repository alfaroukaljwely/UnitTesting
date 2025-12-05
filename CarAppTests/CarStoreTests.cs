using CarsApp;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarAppTests
{
    [TestClass]
    public class CarStoreTests
    {
        [ClassInitialize]
        public static void CarStoreTestsInit(TestContext context)
        {
            context.WriteLine("car store class init");
        }

        #region Collection Assert

        // For Demo
        [TestMethod]
        public void GetAllStoreCars_EqualCarsSameOrder_Equal()
        {
            // Arrange
            var car1 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore1 = new CarStore(new List<Car> { car1, car2 });

            var car3 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car4 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore2 = new CarStore(new List<Car> { car3, car4 });


            // Act
            var store1Cars = carStore1.GetAllStoreCars();
            var store2Cars = carStore2.GetAllStoreCars();

            // Assert
            CollectionAssert.AreEqual(store1Cars, store2Cars);
        }

        // For Demo
        [TestMethod]
        public void GetAllStoreCars_EqualCarsSameOrder_NotEquivalent()
        {
            // Arrange
            var car1 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore1 = new CarStore(new List<Car> { car1, car2 });

            var car3 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car4 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore2 = new CarStore(new List<Car> { car3, car4 });


            // Act
            var store1Cars = carStore1.GetAllStoreCars();
            var store2Cars = carStore2.GetAllStoreCars();

            // Assert
            CollectionAssert.AreNotEquivalent(store1Cars, store2Cars);
        }

        // For Demo
        [TestMethod]
        public void GetAllStoreCars_SameCarsDifferentOrder_Equivalent()
        {
            // Arrange
            var car1 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore1 = new CarStore(new List<Car> { car1, car2 });

            var carStore2 = new CarStore(new List<Car> { car2, car1 });


            // Act
            var store1Cars = carStore1.GetAllStoreCars();
            var store2Cars = carStore2.GetAllStoreCars();

            // Assert
            CollectionAssert.AreEquivalent(store1Cars, store2Cars);
        }

        // For Demo
        [TestMethod]
        public void GetAllStoreCars_SameCarsDifferentOrder_NotEqual()
        {
            // Arrange
            var car1 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore1 = new CarStore(new List<Car> { car1, car2 });

            var carStore2 = new CarStore(new List<Car> { car2, car1 });


            // Act
            var store1Cars = carStore1.GetAllStoreCars();
            var store2Cars = carStore2.GetAllStoreCars();

            // Assert
            CollectionAssert.AreNotEqual(store1Cars, store2Cars);
        }


        [TestMethod]
        public void GetAllStoreCars_HasAudiAndToyota_ReturnSameCars()
        {
            // Arrange
            var car1 = new Car(CarType.Audi, 20, DrivingMode.Forward);
            var car2 = new Car(CarType.Toyota, 10, DrivingMode.Reverse);
            var carStore1 = new CarStore(new List<Car> { car1, car2 });

            // Act
            var store1Cars = carStore1.GetAllStoreCars();

            // Assert
            var expected = new List<Car>() { car1, car2 };
            CollectionAssert.AreEquivalent(store1Cars, expected);
        }

        //2 Unit tests using CollectionAssert Class
        [TestMethod]
        public void AddCars_AddTwoCars_ListsAreEqual()
        {
            // Arrange
            var car1 = new Car(CarType.BMW, 30, DrivingMode.Forward);
            var car2 = new Car(CarType.Mercedes, 40, DrivingMode.Reverse);
            var store = new CarStore();

            var expected = new List<Car> { car1, car2 };

            // Act
            store.AddCars(expected);

            // Assert
            CollectionAssert.AreEqual(expected, store.GetAllStoreCars());
        }

        [TestMethod]
        public void AddCars_AddTwoCarsDifferentOrder_ListsAreEquivalent()
        {
            // Arrange
            var car1 = new Car(CarType.BMW, 30, DrivingMode.Forward);
            var car2 = new Car(CarType.Mercedes, 40, DrivingMode.Reverse);

            var store = new CarStore();
            store.AddCars(new List<Car> { car1, car2 });

            var expected = new List<Car> { car2, car1 };

            // Act
            var actual = store.GetAllStoreCars();

            // Assert
            CollectionAssert.AreEquivalent(expected, actual);
        }
        // End of Collection Assert



        #endregion

    }
}
