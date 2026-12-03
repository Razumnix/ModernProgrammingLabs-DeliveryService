using DeliveryService.Domain.Repositories;

namespace DeliveryService.Domain.Data;

public static class TestData
{
    public static InMemoryRepository<DeliveryOrder> CreateOrders()
    {
        var repository = new InMemoryRepository<DeliveryOrder>();

        Customer[] customers =
        [
            new Customer
            {
                Id = 1,
                Name = "Ivan Petrenko",
                Phone = "0501234567",
                Email = "ivan@example.com"
            },
            new Customer
            {
                Id = 2,
                Name = "Olena Shevchenko",
                Phone = "0631234567"
            },
            new Customer
            {
                Id = 3,
                Name = "Oleh Bondarenko",
                Phone = "0671234567"
            },
            new Customer
            {
                Id = 4,
                Name = "Anna Melnyk",
                Phone = "0931234567"
            },
            new Customer
            {
                Id = 5,
                Name = "Dmytro Tkachenko",
                Phone = "0991234567"
            }
        ];

        Courier[] couriers =
        [
            new Courier(1, "Andrii Kovalenko", "0671111111"),
            new Courier(2, "Maksym Boyko", "0672222222"),
            new Courier(3, "Roman Savchenko", "0673333333"),
            new Courier(4, "Viktor Kravchenko", "0674444444")
        ];

        string[] cities =
        [
            "Poltava",
            "Kyiv",
            "Kharkiv",
            "Lviv",
            "Dnipro"
        ];

        string[] descriptions =
        [
            "Books",
            "Clothes",
            "Equipment",
            "Electronics",
            "Documents"
        ];

        for (int i = 1; i <= 20; i++)
        {
            var customer = customers[(i - 1) % customers.Length];

            var courier = couriers[(i - 1) % couriers.Length];

            var address = new DeliveryAddress(
                cities[(i - 1) % cities.Length],
                "Central Street",
                i.ToString());

            var order = new DeliveryOrder(
                i, customer, address);

            order.AddParcel(new Parcel(
                i * 10 + 1,
                descriptions[(i - 1) % descriptions.Length],
                i * 1.5m));

            order.AddParcel(new Parcel(
                i * 10 + 2,
                "Accessories",
                i % 5 + 1m));

            IDeliveryMethod method = i % 2 == 0
                ? new ExpressDelivery()
                : new StandardDelivery();

            order.SetDeliveryMethod(method);

            if (i <= 12)
            {
                order.AssignCourier(courier);
                order.StartDelivery();
                order.CompleteDelivery();
            }
            else if (i <= 15)
            {
                order.AssignCourier(courier);
                order.StartDelivery();
            }
            else if (i <= 17)
            {
                order.AssignCourier(courier);
            }
            else if (i >= 19)
            {
                order.Cancel();
            }

            repository.Add(order);
        }

        return repository;
    }
}