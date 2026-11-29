using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TillersTillTheEnd
{
    internal class Program
    {
        public abstract class User
        {
            protected int userID;
            protected string name;
            private string contactNumber;
            private string email;
            private string password;

            public User()
            {
            }

            public void Login()
            {
            }

            public void Logout()
            {
            }

            public void Registration()
            {
            }
        }

        public class Harvester : User
        {
            private string harvesterID;
            private string produceLocation;

            public Harvester()
            {
            }

            public void CreateOrder()
            {
            }

            public void ViewPendingOrder()
            {
            }

            public void ViewCompletedOrders()
            {
            }

            public void CancelOrder()
            {
            }

            public void ViewProduce()
            {
            }
        }

        public class LGU : User
        {
            private int psgc_code;
            private string lguLocation;

            public LGU()
            {
            }

            public void ViewCompletedOrders()
            {
            }

            public void TransactionPayment()
            {
            }
        }

        public class Trucker : User
        {
            private int truckerLicense;

            public Trucker()
            {
            }
            public void ViewOrders()
            {
            }

            public void AcceptOrder()
            {
            }

            public void ViewAssignedOrder()
            {
            }

            public void ViewCompletedOrder()
            {
            }

            public void ViewTripMenu()
            {
            }
        }
        public class Truck
        {
            private int truckerID;
            private int truckID;
            private string plateNumber;
            private string model;
            private string truckType;
            private decimal capacity;

            public Truck()
            {
            }
        }
        public class Produce
        {
            private int produceID;
            private int harvesterID;
            private string produceName;
            private decimal pricePerUnit;
            private double quantity;
            private DateTime harvestDate;
            private string availabilityStatus;

            public Produce()
            {
            }

            public void AddProduce()
            {
            }

            public void RemoveProduce()
            {
            }

            public void UpdateProduce()
            {
            }
        }

        public class Order
        {
            private int orderID;
            private int harvesterID;
            private int truckerID;
            private string plateNumber;
            private int produceID;
            private double quantityOrdered;
            private decimal totalPrice;
            private string orderStatus;
            private DateTime orderDate;
            private string originLocation;
            private string destinationLocation;

            public Order()
            {
            }
        }

        public class Transaction
        {
            private int transactionID;
            private int orderID;
            private decimal productAmount;
            private decimal transportFee;
            private decimal totalAmount;
            private string paymentMethod;
            private string paymentStatus;
            private DateTime transactionDate;

            public Transaction()
            {
            }
        }

        public class Trip
        {
            private int tripID;
            private int orderID;
            private int truckerID;
            private DateTime departureDate;
            private DateTime arrivalDate;
            private string pickupLocation;
            private string dropOffLocation;
            private string tripStatus;

            public Trip()
            {
            }

            public void StartTrip()
            {
            }

            public void EndTrip()
            {
            }

            public void ViewTripDetails()
            {
            }
        }
        static void Main(string[] args)
        {
        }
    }
}
